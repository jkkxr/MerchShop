namespace MerchShop.Models.ForTest;

public interface ISystemClock
{
    DateTime GetCurrentDateTime { get; }
}
