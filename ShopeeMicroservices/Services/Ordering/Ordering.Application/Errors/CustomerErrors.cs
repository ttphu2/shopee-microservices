using Infrastructure.Errors;
using Ordering.Application.Resources;

namespace Ordering.Application.Errors
{
    public static class CustomerErrors
    {
        public const string CustomerNotFoundCode = "Ordering.CustomerNotFound";

        public static readonly Error CustomerNotFound = new(CustomerNotFoundCode, ServerMessages.CustomerNotFound);
    }
}
