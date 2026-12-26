using Basket.Application.Resources;
using Infrastructure.Errors;

namespace Basket.Application.Errors
{
    public static class BasketErrors
    {
        public static readonly Error BasketEmpty = new("Basket.BasketEmpty", ServerMessages.BasketEmpty);

        public static readonly Error DiscountUnavailable = new("Basket.DiscountUnavailable", ServerMessages.DiscountUnavailable);

        public static readonly Error PricesChanged = new("Basket.PricesChanged", ServerMessages.PricesChanged);
    }
}
