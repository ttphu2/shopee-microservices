using Infrastructure.Abstractions.Messaging;
using Infrastructure.Errors;
using Ordering.Application.DTOs;
using Ordering.Application.Errors;
using Ordering.Application.Mappers;
using Ordering.Domain.Abstractions;
using Ordering.Domain.Entities;
using Ordering.Domain.Repositories;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Handlers.CreateOrderCommandHandler
{
    public class CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
        : ICommandHandler<CreateOrderCommand, OrderDto>
    {
        public async Task<Validation<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var customerId = CustomerId.Of(request.CustomerId);

            if (await customerRepository.GetByIdAsync(customerId, cancellationToken) is null)
            {
                return CustomerErrors.CustomerNotFound;
            }

            var products = (await productRepository.GetBySkuCodesAsync(request.Items.Select(item => item.SkuCode), cancellationToken))
                .ToDictionary(product => (product.ProductId, product.SkuCode));

            var order = Order.Create(
                customerId,
                request.ShippingAddress.ToAddress(),
                request.BillingAddress.ToAddress(),
                request.Payment.ToPayment());

            foreach (var item in request.Items)
            {
                if (!products.TryGetValue((item.ProductId, item.SkuCode), out var product))
                {
                    return ProductErrors.ProductNotFound(item.ProductId, item.SkuCode);
                }

                order.AddItem(product, item.Quantity, item.Discount);
            }

            orderRepository.Add(order);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return order.ToDto();
        }
    }
}
