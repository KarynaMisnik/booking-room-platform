import { useEffect, useState } from "react";
import type { Room } from "../types/room";
import type { RoomBlock, CreateRoomBlockDto } from "../types/roomBlock";
import { getAvailableRoomOptions } from "../services/bookingService";
import {
  getRoomBlocks,
  createRoomBlock,
  deleteRoomBlock,
} from "../services/roomBlockService";
import RoomBlockForm from "../components/RoomBlockForm";

export default function RoomBlockManagementPage() {
  const [blocks, setBlocks] = useState<RoomBlock[]>([]);
  const [rooms, setRooms] = useState<Room[]>([]);
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadData() {
      try {
        setBlocks(await getRoomBlocks());
        setRooms(await getAvailableRoomOptions());
      } catch {
        setError("Failed to load room blocks or rooms");
      }
    }

    loadData();
  }, []);

  async function handleCreateBlock(dto: CreateRoomBlockDto) {
    try {
      setError("");

      await createRoomBlock(dto);
      setBlocks(await getRoomBlocks());
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to block room");
    }
  }

  async function handleDeleteBlock(id: number) {
    if (!window.confirm("Are you sure you want to remove this room block?"))
      return;

    try {
      setError("");

      await deleteRoomBlock(id);

      setBlocks((prev) => prev.filter((block) => block.id !== id));
    } catch {
      setError("Failed to remove room block");
    }
  }

  return (
    <section className="dashboard-section">
      <h2>Room Block Management</h2>

      {error && <p className="error-message" role="alert">{error}</p>}

      <div className="form-card"><RoomBlockForm rooms={rooms} onSubmit={handleCreateBlock} /></div>

      <h3>Existing Room Blocks</h3>

      <div className="table-card table-scroll"><table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Room</th>
            <th>Start date</th>
            <th>End date</th>
            <th>Reason</th>
            <th>Actions</th>
          </tr>
        </thead>

        <tbody>
          {blocks.map((block) => (
            <tr key={block.id}>
              <td>{block.id}</td>
              <td>{block.roomName}</td>
              <td>{block.startDate.slice(0, 10)}</td>
              <td>{block.endDate.slice(0, 10)}</td>
              <td>{block.reason}</td>
              <td>
                <button onClick={() => handleDeleteBlock(block.id)}>
                  Unblock
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table></div>
    </section>
  );
}
