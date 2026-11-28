import type { Booking, UpdateBookingDto } from "../types/booking";
import type { Room } from "../types/room";
import { getCsrfToken } from "./authService";

const API_URL = "/api/manager/bookings";

export async function getBookings(): Promise<Booking[]> {
    const response = await fetch(API_URL, {
        credentials: "include", // includes authentication cookie with the request.
    });

    if (!response.ok) {
        throw new Error("Failed to fetch bookings");
    }

    return response.json();
}

export async function cancelBooking(id: number): Promise<void> {
    const token = await getCsrfToken(); // retrieves a CSRF token using existing authentication service

    const response = await fetch(`${API_URL}/${id}/cancel`, {
        // constructs the endpoint URL for a specific booking.
        method: "PUT", // updates the booking status
        credentials: "include",
        headers: {
            "X-CSRF-TOKEN": token,
        },
    });

    if (!response.ok) {
        throw new Error("Failed to cancel booking");
    }
}

export async function updateBooking(
    id: number,
    dto: UpdateBookingDto
): Promise<void> {
    const token = await getCsrfToken();

    const response = await fetch(`${API_URL}/${id}`, {
        method: "PUT",
        credentials: "include",
        headers: {
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": token,
        },
        body: JSON.stringify(dto),
    });

    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Failed to update booking");
    }
}

export async function getAvailableRoomOptions(): Promise<Room[]> {
    const response = await fetch("/api/rooms");

    if (!response.ok) {
        throw new Error("Failed to fetch rooms");
    }

    return response.json();
}

export async function updateBookingStatus(
    id: number,
    status: "Pending" | "Confirmed"
): Promise<void> {
    const token = await getCsrfToken();

    const response = await fetch(`${API_URL}/${id}/status`, {
        method: "PUT",
        credentials: "include",
        headers: {
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": token,
        },
        body: JSON.stringify({ status }),
    });

    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Failed to update booking status");
    }
}