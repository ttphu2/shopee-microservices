using System.Globalization;
using Infrastructure.Errors;
using Ordering.Application.Resources;

namespace Ordering.Application.Errors
{
    public static class ProductErrors
    {
        public const string ProductNotFoundCode = "Ordering.ProductNotFound";

        public static Error ProductNotFound(string productId, string skuCode) =>
            new(ProductNotFoundCode, string.Format(CultureInfo.CurrentCulture, ServerMessages.ProductNotFound, productId, skuCode));
    }
}
