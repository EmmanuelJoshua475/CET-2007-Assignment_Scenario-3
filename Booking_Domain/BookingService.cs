using System;
using System.Collections.Generic;

namespace UniversityBooking
{
    /// <summary>Keeps track of rooms and checks booking requests against the timetable.</summary>
    public sealed class BookingService
    {
        private readonly IBookingStore store;
        private readonly List<Room> rooms = new List<Room>();
        private readonly List<Booking> bookings = new List<Booking>();

        /// <summary>Reads the rooms first, then checks the saved bookings against them.</summary>
        public BookingService(IBookingStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            BookingData catalogue = store.Load();
            if (catalogue == null || catalogue.Rooms == null || catalogue.Bookings == null)
                throw new BookingException("The catalogue needs both a room list and a booking list.");
            foreach (RoomRecord record in catalogue.Rooms)
            {
                Room room = RoomFactory.Create(record);
                if (FindRoom(room.Id) != null)
                    throw new BookingException("Duplicate room ID: " + room.Id);
                rooms.Add(room);
                LogActivity("Created room " + room.Id + " (capacity " + room.Capacity + ")");
            }
            foreach (Booking savedBooking in catalogue.Bookings)
            {
                if (savedBooking == null)
                    throw new BookingException("The booking list contains an empty entry.");
                bookings.Add(BuildBooking(savedBooking.RoomId, savedBooking.Session));
            }
        }

        /// <summary>The log error from loading rooms or the latest booking attempt, if any.</summary>
        public string LastLogWarning { get; private set; }

        /// <summary>Lists rooms in their original catalogue order.</summary>
        public List<Room> GetRooms() { return new List<Room>(rooms); }

        /// <summary>Returns copies so callers can change them without changing the bookings.</summary>
        public List<Booking> GetBookings()
        {
            return bookings.ConvertAll(booking => new Booking { RoomId = booking.RoomId, Session = BookingRules.CopySession(booking.Session) });
        }

        private Room FindRoom(string id)
        {
            return rooms.Find(room => string.Equals(room.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Checks each room for a matching ID or a name containing the search text.</summary>
        public List<Room> SearchRooms(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new BookingException("Enter the room ID or part of the room name.");
            string searchTerm = query.Trim();
            var matches = new List<Room>();
            foreach (Room room in rooms)
                if (room.Id.Equals(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    room.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                    matches.Add(room);
            return matches;
        }

        /// <summary>Uses bubble sort to list smaller rooms first. Rooms of equal size keep their order.</summary>
        public List<Room> SortRoomsByCapacity()
        {
            var sortedRooms = GetRooms();
            for (int lastUnsortedIndex = sortedRooms.Count - 1; lastUnsortedIndex > 0; lastUnsortedIndex--)
            {
                bool swapped = false;
                for (int i = 0; i < lastUnsortedIndex; i++)
                {
                    if (sortedRooms[i].Capacity > sortedRooms[i + 1].Capacity)
                    {
                        Room largerRoom = sortedRooms[i];
                        sortedRooms[i] = sortedRooms[i + 1];
                        sortedRooms[i + 1] = largerRoom;
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
            return sortedRooms;
        }

        /// <summary>Returns the first reason a room cannot be booked, or null if it is available.</summary>
        public string CheckSuitability(string roomId, TeachingSession session)
        {
            Room room = FindRoom(roomId);
            if (room == null)
                return "Unknown room: " + roomId;
            string reason = room.CheckSuitability(session);
            if (reason != null)
                return reason;
            foreach (Booking existingBooking in bookings)
                if (string.Equals(existingBooking.RoomId, room.Id, StringComparison.OrdinalIgnoreCase) &&
                    existingBooking.Session.Date == session.Date &&
                    BookingRules.Overlaps(session.StartTime, session.EndTime, existingBooking.Session.StartTime, existingBooking.Session.EndTime))
                    return "This session overlaps " + existingBooking.Session.ModuleName + " in " + room.Id + ".";
            return null;
        }

        private Booking BuildBooking(string roomId, TeachingSession session)
        {
            string reason = CheckSuitability(roomId, session);
            if (reason != null)
                throw new BookingException(reason);
            return new Booking { RoomId = FindRoom(roomId).Id, Session = BookingRules.CopySession(session) };
        }

        /// <summary>Checks the request and saves it before adding it to the booking list.</summary>
        /// <exception cref="BookingException">The room cannot be booked for this session.</exception>
        /// <exception cref="StorageException">The updated catalogue could not be saved.</exception>
        public void CreateBooking(string roomId, TeachingSession session)
        {
            LastLogWarning = null;
            Booking booking;
            try
            {
                booking = BuildBooking(roomId, session);
                var catalogueToSave = new BookingData { Rooms = rooms.ConvertAll(room => room.ToRoomRecord()), Bookings = GetBookings() };
                catalogueToSave.Bookings.Add(new Booking { RoomId = booking.RoomId, Session = BookingRules.CopySession(booking.Session) });
                store.Save(catalogueToSave);
            }
            catch (BookingException error)
            {
                LogActivity("Rejected booking for " + roomId + ": " + error.Message);
                throw;
            }
            catch (StorageException error)
            {
                LogActivity("Could not save the booking for " + roomId + ": " + error.Message);
                throw;
            }
            bookings.Add(booking);
            LogActivity("Booked " + booking.RoomId + " " + booking.Session.ModuleName + " " + session.Date + " " + session.StartTime + "-" + session.EndTime);
        }

        private void LogActivity(string message)
        {
            try { store.WriteLog(message); }
            catch (StorageException error) { LastLogWarning = error.Message; }
        }
    }
}
