import { useEffect, useState } from "react";
import "./App.css";
import RoomCard from "./components/RoomCard";
import { getRooms, getAvailableRooms, type Room } from "./services/api";

function App() {
  const [rooms, setRooms] = useState<Room[]>([]);
  const [openRoomId, setOpenRoomId] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState("");
  const [checkIn, setCheckIn] = useState("");
  const [checkOut, setCheckOut] = useState("");
  const [isFiltered, setIsFiltered] = useState(false);
  const [searchedDates, setSearchedDates] = useState<{
    checkIn: string;
    checkOut: string;
  } | null>(null);

  useEffect(() => {
    getRooms()
      .then(setRooms)
      .catch(() => setError("Could not load rooms from the backend"))
      .finally(() => setIsLoading(false));
  }, []);

  async function handleSearch() {
    setError("");

    if (!checkIn || !checkOut) {
      setError("Please select both dates.");
      return;
    }

    if (checkOut <= checkIn) {
      setError("Check-out must be after check-in.");
      return;
    }

    setIsLoading(true);
    setOpenRoomId(null);

    try {
      const availableRooms = await getAvailableRooms(checkIn, checkOut);

      setRooms(availableRooms);
      setSearchedDates({ checkIn, checkOut });
      setIsFiltered(true);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Could not check room availability.",
      );
    } finally {
      setIsLoading(false);
    }
  }

  async function handleReset() {
    setCheckIn("");
    setCheckOut("");
    setIsFiltered(false);
    setError("");
    setOpenRoomId(null);
    setIsLoading(true);
    setSearchedDates(null);

    try {
      const allRooms = await getRooms();
      setRooms(allRooms);
    } catch {
      setError("Could not load rooms from the backend");
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <main className="app-main" aria-busy={isLoading}>
      <header className="page-header">
        <p className="page-header__eyebrow">Find your stay</p>
        <h1>Hotel Rooms</h1>
        <p>Choose a comfortable room for your next stay.</p>
      </header>

      <form
        className="availability-filter"
        onSubmit={(e) => {
          e.preventDefault();
          handleSearch();
        }}
      >
        <label>
          Check-in
          <input
            type="date"
            value={checkIn}
            onChange={(e) => setCheckIn(e.target.value)}
            disabled={isLoading}
            required
          />
        </label>

        <label>
          Check-out
          <input
            type="date"
            value={checkOut}
            onChange={(e) => setCheckOut(e.target.value)}
            disabled={isLoading}
            required
          />
        </label>

        <button type="submit" disabled={isLoading}>
          Search
        </button>

        <button type="button" onClick={handleReset} disabled={isLoading}>
          Reset
        </button>
      </form>

      {isFiltered && searchedDates && !isLoading && !error && (
        <p className="availability-results" role="status">
          {rooms.length} available room(s) found for {searchedDates.checkIn} —{" "}
          {searchedDates.checkOut}
        </p>
      )}

      {isLoading && (
        <p className="loading-state" role="status">
          <span className="spinner" aria-hidden="true" />
          Loading rooms...
        </p>
      )}
      {error && <p role="alert">{error}</p>}
      {!isLoading && !error && rooms.length === 0 && <p>No rooms available.</p>}
      <section className="rooms-grid" aria-label="Available hotel rooms">
        {rooms.map((room) => (
          <RoomCard
            key={room.id}
            room={room}
            isBookingOpen={openRoomId === room.id}
            onToggleBooking={() =>
              setOpenRoomId((currentId) =>
                currentId === room.id ? null : room.id,
              )
            }
            searchedDates={searchedDates}
          />
        ))}
      </section>
    </main>
  );
}

export default App;
