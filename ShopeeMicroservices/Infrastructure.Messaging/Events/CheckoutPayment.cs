namespace Infrastructure.Messaging.Events;

public record CheckoutPayment(string CardName, string CardNumber, string Expiration, string Cvv);
