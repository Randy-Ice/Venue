namespace Venue.Features.V1.Events.DTO
{
    public class GetEventSimpleDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }//prob best to make into 1->many location table in future
        public DateOnly Date { get; set; }

        public Decimal Price { get; set; }

        public int AvailableSlots { get; set; }
        public byte MinAge { get; set; }

    }
}
