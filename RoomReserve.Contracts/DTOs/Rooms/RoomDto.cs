namespace RoomReserve.Contracts.DTOs.Rooms
{
    public class RoomDto
    {
        public int RoomId { get; set; }
        public string Name { get; set; }
        public string? Location { get; set; }
        public int Capacity { get; set; }
        public string? Equipment { get; set; }
    }
}
