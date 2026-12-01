namespace MerchShop.Models.ForTest;

public class SystemClock : ISystemClock
{
    public DateTime GetCurrentDateTime => DateTime.Now;
}
