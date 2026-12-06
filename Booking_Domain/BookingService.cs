using System;
using System.Collections.Generic;

namespace UniversityBooking
{
    /// <summary>Maintains the room catalogue and commits conflict-free teaching sessions.</summary>
    public sealed class BookingService
    {
        private readonly IBookingStore store;
        private readonly List<Room> rooms = new List<Room>();
        private readonly List<Booking> bookings = new List<Booking>();

        /// <summary>Loads and checks the entire catalogue, including previously saved bookings.</summary>
        public BookingService(IBookingStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            BookingData data = store.Load();
            if (data == null || data.Rooms == null || data.Bookings == null)
                throw new BookingException("Room and booking lists are required.");
            foreach (RoomRecord record in data.Rooms)
            {
                Room room = RoomFactory.Create(record);
                if (FindRoom(room.Id) != null)
                    throw new BookingException("Duplicate room ID: " + room.Id);
                rooms.Add(room);
                LogActivity("Created room " + room.Id + " (capacity " + room.Capacity + ")");
            }
            foreach (Booking saved in data.Bookings)
            {
                if (saved == null)
                    throw new BookingException("Empty booking record.");
                bookings.Add(Prepare(saved.RoomId, saved.Session));
            }
        }

        /// <summary>Gets a warning if the latest create request could not write its activity log.</summary>
        public string LastLogWarning { get; private set; }

        /// <summary>Returns rooms in catalogue order.</summary>
        public List<Room> GetRooms() { return new List<Room>(rooms); }

        /// <summary>Returns independent copies of current bookings.</summary>
        public List<Booking> GetBookings()
        {
            return bookings.ConvertAll(b => new Booking { RoomId = b.RoomId, Session = BookingRules.CopySession(b.Session) });
        }

        private Room FindRoom(string id)
        {
            return rooms.Find(r => string.Equals(r.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Scans the catalogue for an exact ID or part of a room name.</summary>
        public List<Room> SearchRooms(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new BookingException("Enter a room ID or name.");
            string term = query.Trim();
            var matches = new List<Room>();
            foreach (Room room in rooms)
                if (room.Id.Equals(term, StringComparison.OrdinalIgnoreCase) ||
                    room.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    matches.Add(room);
            return matches;
        }

        /// <summary>Uses stable insertion sort to return rooms in ascending capacity order.</summary>
        public List<Room> SortRoomsByCapacity()
        {
            var sorted = GetRooms();
            for (int i = 1; i < sorted.Count; i++)
            {
                Room next = sorted[i];
                int j = i;
                while (j > 0 && sorted[j - 1].Capacity > next.Capacity)
                {
                    sorted[j] = sorted[j - 1];
                    j--;
                }
                sorted[j] = next;
            }
            return sorted;
        }

        /// <summary>Returns the first unmet requirement, or null when the room is available.</summary>
        public string CheckSuitability(string roomId, TeachingSession session)
        {
            Room room = FindRoom(roomId);
            if (room == null)
                return "Unknown room: " + roomId;
            string reason = room.CheckSuitability(session);
            if (reason != null)
                return reason;
            foreach (Booking other in bookings)
                if (other.RoomId == room.Id && other.Session.Date == session.Date &&
                    BookingRules.Overlaps(session.StartTime, session.EndTime, other.Session.StartTime, other.Session.EndTime))
                    return "Requested time overlaps " + other.Session.ModuleName + " in " + room.Id + ".";
            return null;
        }

        private Booking Prepare(string roomId, TeachingSession session)
        {
            string reason = CheckSuitability(roomId, session);
            if (reason != null)
                throw new BookingException(reason);
            return new Booking { RoomId = FindRoom(roomId).Id, Session = BookingRules.CopySession(session) };
        }

        /// <summary>Validates and saves one booking before making it visible to staff.</summary>
        /// <exception cref="BookingException">The room or session is unsuitable.</exception>
        /// <exception cref="StorageException">The new snapshot could not be saved.</exception>
        public void CreateBooking(string roomId, TeachingSession session)
        {
            LastLogWarning = null;
            Booking booking;
            try
            {
                booking = Prepare(roomId, session);
                var snapshot = new BookingData { Rooms = rooms.ConvertAll(r => r.ToRecord()), Bookings = GetBookings() };
                snapshot.Bookings.Add(new Booking { RoomId = booking.RoomId, Session = BookingRules.CopySession(booking.Session) });
                store.Save(snapshot);
            }
            catch (BookingException error)
            {
                Log("Rejected " + roomId + ": " + error.Message);
                throw;
            }
            catch (StorageException error)
            {
                Log("Save failed for " + roomId + ": " + error.Message);
                throw;
            }
            bookings.Add(booking);
            Log("Booked " + booking.RoomId + " " + booking.Session.ModuleName + " " + session.Date + " " + session.StartTime + "-" + session.EndTime);
        }

        private void Log(string message)
        {
            try { store.WriteLog(message); }
            catch (StorageException error) { LastLogWarning = error.Message; }
        }
    }
}
