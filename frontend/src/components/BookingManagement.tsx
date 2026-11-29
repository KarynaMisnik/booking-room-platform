import { useEffect, useState } from "react";
import {
  getBookingDetails,
  cancelBooking,
  updateBooking,
} from "../services/api";

import type { BookingDetails, GuestUpdateBookingDto } from "../types/booking";

import BookingEditForm from "./BookingEditForm";

function BookingManagement() {
  const params = new URLSearchParams(window.location.hash.slice(1));
  const token = params.get("token");

  const [booking, setBooking] = useState<BookingDetails | null>(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [isEditing, setIsEditing] = useState(false);

  useEffect(() => {
    if (!token) {
      setError("Management token is missing.");
      setLoading(false);
      return;
    }

    getBookingDetails(token)
      .then(setBooking)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [token]);

  async function handleCancelBooking() {
    if (!token || !booking) return;

    if (!window.confirm("Are you sure you want to cancel your reservation?"))
      return;

    setError("");

    try {
      await cancelBooking(token);

      const updatedBooking = await getBookingDetails(token);
      setBooking(updatedBooking);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Cancellation failed.");
    }
  }

  async function handleUpdateBooking(dto: GuestUpdateBookingDto) {
    if (!token) return;

    await updateBooking(dto);

    const updatedBooking = await getBookingDetails(token);
    setBooking(updatedBooking);
    setIsEditing(false);
  }

  return (
    <section className="booking-management">
      <h2>Manage your reservation</h2>

      {loading && <p>Loading reservation...</p>}
      {error && <p>{error}</p>}

      {booking && (
        <div>
          <p>Booking ID: {booking.id}</p>
          <p>Room: {booking.roomName}</p>
          <p>Guest: {booking.guestName}</p>
          <p>Email: {booking.guestEmail}</p>
          <p>Check-in: {booking.checkIn.slice(0, 10)}</p>
          <p>Check-out: {booking.checkOut.slice(0, 10)}</p>
          <p>Status: {booking.status}</p>

          <button
            onClick={() => setIsEditing(true)}
            disabled={booking.status === "Cancelled" || isEditing}
          >
            Edit reservation
          </button>
          {isEditing && token && booking.status !== "Cancelled" && (
            <BookingEditForm
              booking={booking}
              token={token}
              onSave={handleUpdateBooking}
              onCancel={() => setIsEditing(false)}
            />
          )}

          <button
            onClick={handleCancelBooking}
            disabled={booking.status === "Cancelled" || isEditing}
          >
            Cancel reservation
          </button>
        </div>
      )}
    </section>
  );
}

export default BookingManagement;
