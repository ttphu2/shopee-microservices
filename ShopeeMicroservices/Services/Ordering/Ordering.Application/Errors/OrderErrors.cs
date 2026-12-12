using System.Globalization;
using Infrastructure.Errors;
using Ordering.Application.Resources;
using Ordering.Domain.Enums;

namespace Ordering.Application.Errors
{
    public static class OrderErrors
    {
        public const string OrderNotFoundCode = "Ordering.OrderNotFound";
        public const string OrderClosedCode = "Ordering.OrderClosed";

        public static readonly Error OrderNotFound = new(OrderNotFoundCode, ServerMessages.OrderNotFound);

        public static Error OrderClosed(OrderStatus status) =>
            new(OrderClosedCode, string.Format(CultureInfo.CurrentCulture, ServerMessages.OrderClosed, status));
    }
}
