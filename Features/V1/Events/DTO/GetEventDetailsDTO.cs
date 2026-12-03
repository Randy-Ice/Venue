namespace Venue.Features.V1.Events.DTO
{
    public class GetEventDetailsDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }//prob best to make into 1->many location table in future
        public DateOnly Date { get; set; }

        public Decimal Price { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }
        public byte MinAge { get; set; }

        //associations
        //public List<EventArtists> Artists { get; set; } = new();
        //public List<EventAtendees> Atendees { get; set; } = new();
    }
}
