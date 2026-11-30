import { useState } from "react";
import type { Room } from "../types/room";
import type { CreateRoomBlockDto } from "../types/roomBlock";

interface Props {
  rooms: Room[];
  onSubmit: (dto: CreateRoomBlockDto) => Promise<void>;
}

export default function RoomBlockForm({ rooms, onSubmit }: Props) {
  const [roomId, setRoomId] = useState(0);
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [reason, setReason] = useState("");

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    await onSubmit({
      roomId,
      startDate,
      endDate,
      reason: reason.trim(),
    });
  }

  return (
    <form className="form-grid room-block-form" onSubmit={handleSubmit}>
      <label>
        Room
        <select
          value={roomId || ""}
          onChange={(e) => setRoomId(Number(e.target.value))}
          required
        >
          <option value="">Select a room</option>

          {rooms.map((room) => (
            <option key={room.id} value={room.id}>
              {room.name}
            </option>
          ))}
        </select>
      </label>

      <label>
        Start date
        <input
          type="date"
          value={startDate}
          onChange={(e) => setStartDate(e.target.value)}
          required
        />
      </label>

      <label>
        End date
        <input
          type="date"
          value={endDate}
          onChange={(e) => setEndDate(e.target.value)}
          required
        />
      </label>

      <label>
        Reason
        <textarea
          value={reason}
          onChange={(e) => setReason(e.target.value)}
          maxLength={250}
          required
        />
      </label>

      <button className="button button-primary" type="submit">Block room</button>
    </form>
  );
}
