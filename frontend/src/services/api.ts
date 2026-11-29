import type {
  BookingDetails,
  GuestUpdateBookingDto,
} from "../types/booking";

export type Room = {
  id: number;
  name: string;
  price: number;
  capacity: number;
};

type RoomApiResponse = {
  id: number;
  name: string;
  price: number;
  capacity: number;
};

export type CreateBookingRequest = {
  roomId: number;
  guestName: string;
  guestEmail: string;
  checkIn: string;
  checkOut: string;
};

export type Booking = CreateBookingRequest & {
  id: number;
  status: string;
  createdAt: string;
};

export type BookingResponse = Omit<Booking, "createdAt"> & {
  managementToken: string;
};

export class ApiError extends Error {
  public readonly status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
    this.name = "ApiError";
  }
}

const apiBaseUrl = (
  import.meta.env.VITE_API_BASE_URL ?? "/api"
).replace(/\/$/, "");

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    headers: {
      "Content-Type": "application/json",
      ...options?.headers,
    },
    ...options,
  });

  if (!response.ok) {
    const responseText = await response.text();
    let message = responseText;

    try {
      const body = JSON.parse(responseText) as {
  message?: string;
  errors?: Record<string, string[]>;
} | string;

if (typeof body === "string") {
  message = body;
} else if (body.errors) {
  message = Object.values(body.errors).flat().join(" ");
} else {
  message = body.message ?? responseText;
}
    } catch {
      // Keep the plain-text response when it is not JSON.
    }

    throw new ApiError(
      response.status,
      message || `API request failed with status ${response.status}`,
    );
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

function mapRoom(response: RoomApiResponse): Room {
  return {
    id: response.id,
    name: response.name,
    price: Number(response.price),
    capacity: response.capacity,
  };
}

export async function getRooms(): Promise<Room[]> {
  const rooms = await request<RoomApiResponse[]>("/rooms");
  return rooms.map(mapRoom);
}

export async function createBooking(
  booking: CreateBookingRequest,
): Promise<BookingResponse> {
  return request<BookingResponse>("/bookings", {
    method: "POST",
    body: JSON.stringify(booking),
  });
}

// Retrieve booking details
export async function getBookingDetails(
  managementToken: string,
): Promise<BookingDetails> {
  return request<BookingDetails>("/bookings/details", {
    method: "POST",
    body: JSON.stringify({ managementToken }),
  });
}

// Update booking
export async function updateBooking(
  booking: GuestUpdateBookingDto,
): Promise<void> {
  return request<void>("/bookings/update", {
    method: "PUT",
    body: JSON.stringify(booking),
  });
}

// Cancel booking
export async function cancelBooking(
  managementToken: string,
): Promise<{ message: string }> {
  return request<{ message: string }>("/bookings/cancel", {
    method: "POST",
    body: JSON.stringify({ managementToken }),
  });
}

export async function getAvailableRooms(
  checkIn: string,
  checkOut: string
): Promise<Room[]> {
  const params = new URLSearchParams({
    checkIn,
    checkOut,
  });

  const rooms = await request<RoomApiResponse[]>(
    `/rooms/available?${params.toString()}`
  );

  return rooms.map((room) => ({
    ...room,
    price: Number(room.price),
  }));
}