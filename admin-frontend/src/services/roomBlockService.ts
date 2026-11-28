import type { RoomBlock, CreateRoomBlockDto } from "../types/roomBlock";
import { getCsrfToken } from "./authService";

const API_URL = "/api/manager/room-blocks";

export async function getRoomBlocks(): Promise<RoomBlock[]> {
    const response = await fetch(API_URL, {
        credentials: "include",
    });

    if (!response.ok) {
        throw new Error("Failed to fetch room blocks");
    }

    return response.json();
}

export async function createRoomBlock(
    dto: CreateRoomBlockDto
): Promise<void> {
    const token = await getCsrfToken();

    const response = await fetch(API_URL, {
        method: "POST",
        credentials: "include",
        headers: {
            "Content-Type": "application/json",
            "X-CSRF-TOKEN": token,
        },
        body: JSON.stringify(dto),
    });

    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Failed to block room");
    }
}

export async function deleteRoomBlock(id: number): Promise<void> {
    const token = await getCsrfToken();

    const response = await fetch(`${API_URL}/${id}`, {
        method: "DELETE",
        credentials: "include",
        headers: {
            "X-CSRF-TOKEN": token,
        },
    });

    if (!response.ok) {
        throw new Error("Failed to remove room block");
    }
}