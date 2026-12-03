namespace Ticketing.Api.Domain;

public class Seat
{
    public Guid Id { get; set; }
    public Guid VenueId { get; set; }
    public int Row { get; set; }
    public int Number { get; set; }
}