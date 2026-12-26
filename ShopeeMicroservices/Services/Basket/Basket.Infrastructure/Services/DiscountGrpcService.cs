using Basket.Application.Abstractions.Discount;
using Basket.Application.Errors;
using Discount.Grpc;
using Grpc.Core;
using Infrastructure.Errors;
using Microsoft.Extensions.Logging;

namespace Basket.Infrastructure.Services
{
    public class DiscountGrpcService(
        DiscountProtoService.DiscountProtoServiceClient client,
        ILogger<DiscountGrpcService> logger) : IDiscountService
    {
        private const decimal NanoFactor = 1_000_000_000m;

        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

        public async Task<Validation<Dictionary<string, decimal>>> GetDiscountAmountsAsync(
            IEnumerable<string> skuCodes,
            CancellationToken cancellationToken = default)
        {
            var request = new GetDiscountsRequest();
            request.SkuCodes.AddRange(skuCodes);

            try
            {
                var response = await client.GetDiscountsAsync(
                    request,
                    deadline: DateTime.UtcNow.Add(Timeout),
                    cancellationToken: cancellationToken);

                return response.Coupons.ToDictionary(
                    coupon => coupon.SkuCode,
                    coupon => ToDecimal(coupon.Amount));
            }
            catch (RpcException exception) when (exception.StatusCode != StatusCode.Cancelled)
            {
                logger.LogWarning(exception, "Discount service failed ({StatusCode})", exception.StatusCode);

                return BasketErrors.DiscountUnavailable;
            }
        }

        private static decimal ToDecimal(DecimalValue? value)
        {
            return value is null ? 0m : value.Units + value.Nanos / NanoFactor;
        }
    }
}
