import { useEffect, useState } from "react";
import { getRooms, type Room } from "../services/api";
import type { BookingDetails, GuestUpdateBookingDto } from "../types/booking";

type Props = {
  booking: BookingDetails;
  token: string;
  onSave: (booking: GuestUpdateBookingDto) => Promise<void>;
  onCancel: () => void;
};

function BookingEditForm({ booking, token, onSave, onCancel }: Props) {
  const [rooms, setRooms] = useState<Room[]>([]);
  const [guestName, setGuestName] = useState(booking.guestName);
  const [roomId, setRoomId] = useState(booking.roomId);
  const [checkIn, setCheckIn] = useState(booking.checkIn.slice(0, 10));
  const [checkOut, setCheckOut] = useState(booking.checkOut.slice(0, 10));
  const [error, setError] = useState("");

  useEffect(() => {
    getRooms()
      .then(setRooms)
      .catch(() => setError("Could not load rooms."));
  }, []);

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setError("");

    try {
      await onSave({
        managementToken: token,
        guestName,
        roomId,
        checkIn: `${checkIn}T00:00:00Z`,
        checkOut: `${checkOut}T00:00:00Z`,
      });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Update failed.");
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <h3>Edit reservation</h3>

      {error && <p role="alert">{error}</p>}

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
        Email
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

      <button type="submit">Save changes</button>

      <button type="button" onClick={onCancel}>
        Discard changes
      </button>
    </form>
  );
}

export default BookingEditForm;
