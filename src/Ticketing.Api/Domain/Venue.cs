namespace Ticketing.Api.Domain;

public class Venue
{
	public Guid Id { get; set; }
	public required string Name { get; set; }
	public List<Seat> Seats { get; set; } = [];
}