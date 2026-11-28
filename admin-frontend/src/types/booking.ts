export interface Booking {
    id: number;
    roomId: number;
    roomName: string;
    guestName: string;
    guestEmail: string;
    checkIn: string;
    checkOut: string;
    status: string;
    createdAt: string;
}

export interface UpdateBookingDto {
    guestName: string;
    roomId: number;
    checkIn: string;
    checkOut: string;
}