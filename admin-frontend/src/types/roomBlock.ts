// 	Represents an existing room block returned by the backend.
export interface RoomBlock {
    id: number;
    roomId: number;
    roomName: string;
    startDate: string;
    endDate: string;
    reason: string;
    createdAt: string;
}

// Represents the data required to create a room block.
export interface CreateRoomBlockDto {
    roomId: number;
    startDate: string;
    endDate: string;
    reason: string;
}