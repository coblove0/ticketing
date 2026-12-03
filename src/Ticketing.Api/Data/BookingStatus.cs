namespace Ticketing.Api.Data
{
    public enum BookingStatus
    {
        Held,       // 0: место временно удержано
        Confirmed,  // 1: бронь подтверждена
        Expired,    // 2: время удержания вышло
        Cancelled   // 3: бронь отменена
    }
}
