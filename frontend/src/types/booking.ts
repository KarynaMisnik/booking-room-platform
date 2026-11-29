export interface BookingDetails {
    id: number;
    roomId: number;
    roomName: string;
    guestName: string;
    guestEmail: string;
    checkIn: string;
    checkOut: string;
    status: string;
}

export interface GuestUpdateBookingDto {
    managementToken: string;
    roomId: number;
    guestName: string;
    checkIn: string;
    checkOut: string;
}