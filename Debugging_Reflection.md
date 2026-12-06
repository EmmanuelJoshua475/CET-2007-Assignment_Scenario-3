# Debugging Reflection: Room ID Case-Sensitivity Bug in Overlap Detection

## Problem Encountered
During testing of the booking system, an unexpected issue emerged: when attempting to create a second booking in the same room using a different case for the room ID (e.g., "a" instead of "A"), the system **failed to detect the time overlap conflict**. The booking was incorrectly allowed because the overlap check was using exact string equality (`==`) for room ID comparison instead of case-insensitive comparison. This violates the test case **I-01** which expects that uppercase and lowercase room IDs should be treated as equivalent.

## Root Cause
The problem was in `BookingService.cs` at line 106-107, within the `CheckSuitability()` method:
```csharp
if (existingBooking.RoomId == room.Id && existingBooking.Session.Date == session.Date &&
    BookingRules.Overlaps(session.StartTime, session.EndTime, ...))
```
The code used `==` (case-sensitive comparison) for room IDs, while the `FindRoom()` method at line 53 uses `StringComparison.OrdinalIgnoreCase`. This inconsistency meant that a booking in room "A" would not prevent overlapping bookings in room "a". Meanwhile, the stored room ID in `FindRoom()` was trimmed and case-normalized, but the buffered `existingBooking.RoomId` retained its original case.

## Identification Using VS Debugging Tools
1. **Breakpoints**: Set a breakpoint at line 106 in `BookingService.CheckSuitability()`
2. **Watch Window**: Added `existingBooking.RoomId`, `room.Id`, and their equality check to observe the comparison
3. **Step Over**: Traced through the test **I-01** (`CreateBooking_RetryOccupiedRoom_PreservesFirstBooking`) with room ID "a" and "A"
4. **Immediate Window**: Executed `"A" == "a"` which returned `false`, confirming case sensitivity was the culprit
5. **Call Stack**: Reviewed the path from the test into `CheckSuitability()` to confirm which comparison was failing
6. **Debug Output**: Added temporary debug logs showing `existingBooking.RoomId = "A"` but `room.Id = "a"`, proving the mismatch

## Resolution
Changed line 106 from case-sensitive equality to case-insensitive comparison:
```csharp
// Before (incorrect):
if (existingBooking.RoomId == room.Id && ...

// After (correct):
if (string.Equals(existingBooking.RoomId, room.Id, StringComparison.OrdinalIgnoreCase) && ...
```
This ensures consistency with the `FindRoom()` method's case-insensitive behavior and aligns with the system's design principle that room IDs like "STD-101", "std-101", and "Std-101" all refer to the same room.

## Verification
Ran test **I-01** (`CreateBooking_RetryOccupiedRoom_PreservesFirstBooking`) which now passes:
- First booking with room ID "a" succeeds ✓
- Second booking with room ID "A" (uppercase) is correctly rejected as overlapping ✓
- Only one booking is preserved in the catalogue ✓
- Rejection log entry is correctly recorded ✓

All integration tests in `BookingServiceTests` now pass, confirming that case-insensitive room matching is working correctly throughout the booking workflow.
