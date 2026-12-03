namespace Ticketing.Api.Domain
{
    public class Event
    {
        public Guid Id { get; set; }
        public Guid VenueId { get; set; }
        public required string Title { get; set; }
        public DateTimeOffset StartsAt { get; set; }
    }
}
