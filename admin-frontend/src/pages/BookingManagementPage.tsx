import { useEffect, useState } from "react";
import type { Booking, UpdateBookingDto } from "../types/booking";
import type { Room } from "../types/room";
import {
  getBookings,
  cancelBooking,
  updateBooking,
  getAvailableRoomOptions,
  updateBookingStatus,
} from "../services/bookingService";
import BookingEditForm from "../components/BookingEditForm";

export default function BookingManagementPage() {
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [error, setError] = useState("");
  const [selectedBooking, setSelectedBooking] = useState<Booking | null>(null);
  const [rooms, setRooms] = useState<Room[]>([]);

  useEffect(() => {
    async function loadBookings() {
      try {
        const data = await getBookings();
        setBookings(data);
      } catch {
        setError("Failed to load bookings");
      }
    }

    loadBookings();
  }, []);

  async function handleCancelBooking(id: number) {
    if (!window.confirm("Are you sure you want to cancel this booking?"))
      return;

    try {
      setError("");
      await cancelBooking(id);

      setBookings((prev) =>
        prev.map((booking) =>
          booking.id === id ? { ...booking, status: "Cancelled" } : booking,
        ),
      );
    } catch {
      setError("Failed to cancel booking");
    }
  }

  async function handleEditBooking(booking: Booking) {
    try {
      setError("");
      const data = await getAvailableRoomOptions();

      setRooms(data);
      setSelectedBooking(booking);
    } catch {
      setError("Failed to load rooms");
    }
  }

  async function handleUpdateBooking(dto: UpdateBookingDto) {
    if (!selectedBooking) return;

    try {
      setError("");

      await updateBooking(selectedBooking.id, dto);

      const data = await getBookings();
      setBookings(data);

      setSelectedBooking(null);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to update booking");
    }
  }

  async function handleStatusChange(
    id: number,
    status: "Pending" | "Confirmed",
  ) {
    try {
      setError("");

      await updateBookingStatus(id, status);

      setBookings((prev) =>
        prev.map((booking) =>
          booking.id === id ? { ...booking, status } : booking,
        ),
      );
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Failed to update booking status",
      );
    }
  }

  return (
    <section className="dashboard-section">
      <h2>Booking Management</h2>

      {error && <p className="error-message" role="alert">{error}</p>}

      {selectedBooking && (
        <BookingEditForm
          key={selectedBooking.id}
          booking={selectedBooking}
          rooms={rooms}
          onSubmit={handleUpdateBooking}
          onCancel={() => setSelectedBooking(null)}
        />
      )}

      <div className="table-card table-scroll"><table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Room</th>
            <th>Guest</th>
            <th>Email</th>
            <th>Check-in</th>
            <th>Check-out</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>

        <tbody>
          {bookings.map((booking) => (
            <tr key={booking.id}>
              <td>{booking.id}</td>
              <td>{booking.roomName}</td>
              <td>{booking.guestName}</td>
              <td>{booking.guestEmail}</td>
              <td>{booking.checkIn.slice(0, 10)}</td>
              <td>{booking.checkOut.slice(0, 10)}</td>
              <td>
                {booking.status === "Cancelled" ? (
                  <span>Cancelled</span>
                ) : (
                  <select
                    value={booking.status}
                    onChange={(e) =>
                      handleStatusChange(
                        booking.id,
                        e.target.value as "Pending" | "Confirmed",
                      )
                    }
                  >
                    <option value="Pending">Pending</option>
                    <option value="Confirmed">Confirmed</option>
                  </select>
                )}
              </td>
              <td>
                <button
                  onClick={() => handleEditBooking(booking)}
                  disabled={booking.status === "Cancelled"}
                >
                  Edit
                </button>
                <button
                  onClick={() => handleCancelBooking(booking.id)}
                  disabled={booking.status === "Cancelled"}
                >
                  Cancel
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table></div>
    </section>
  );
}
