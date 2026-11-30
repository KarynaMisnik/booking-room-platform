import { useState } from "react";
import type { Booking, UpdateBookingDto } from "../types/booking";
import type { Room } from "../types/room";

interface Props {
  booking: Booking;
  rooms: Room[];
  onSubmit: (dto: UpdateBookingDto) => Promise<void>;
  onCancel: () => void;
}

export default function BookingEditForm({
  booking,
  rooms,
  onSubmit,
  onCancel,
}: Props) {
  const [guestName, setGuestName] = useState(booking.guestName);
  const [roomId, setRoomId] = useState(booking.roomId);
  const [checkIn, setCheckIn] = useState(booking.checkIn.slice(0, 10));
  const [checkOut, setCheckOut] = useState(booking.checkOut.slice(0, 10));

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    await onSubmit({
      guestName: guestName.trim(),
      roomId,
      checkIn: `${checkIn}T00:00:00Z`,
      checkOut: `${checkOut}T00:00:00Z`,
    });
  }

  return (
    <form className="form-grid booking-edit-form" onSubmit={handleSubmit}>
      <label>
        Guest name
        <input
          value={guestName}
          onChange={(e) => setGuestName(e.target.value)}
          required
          maxLength={100}
        />
      </label>

      <label>
        Guest email
        <input value={booking.guestEmail} readOnly />
      </label>

      <label>
        Room
        <select
          value={roomId}
          onChange={(e) => setRoomId(Number(e.target.value))}
          required
        >
          {rooms.map((room) => (
            <option key={room.id} value={room.id}>
              {room.name}
            </option>
          ))}
        </select>
      </label>

      <label>
        Check-in
        <input
          type="date"
          value={checkIn}
          onChange={(e) => setCheckIn(e.target.value)}
          required
        />
      </label>

      <label>
        Check-out
        <input
          type="date"
          value={checkOut}
          onChange={(e) => setCheckOut(e.target.value)}
          required
        />
      </label>

      <button className="button button-primary" type="submit">Save changes</button>
      <button className="button button-secondary" type="button" onClick={onCancel}>
        Cancel
      </button>
    </form>
  );
}
