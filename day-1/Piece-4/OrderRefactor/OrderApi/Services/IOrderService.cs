using OrderApi.DTOs;

namespace OrderApi.Services;

public interface IOrderService
{
    Task<OrderServiceResult> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken);
}

public enum OrderFailure
{
    InvalidRequest,
    CustomerNotFound,
    ProductNotFound,
    CustomerInactive,
    ProductInactive,
    InvalidPrice,
    InsufficientStock
}

public sealed record OrderServiceResult(
    OrderResponse? Response,
    OrderFailure? Failure,
    string? Message)
{
    public static OrderServiceResult Success(OrderResponse response) =>
        new(response, null, null);

    public static OrderServiceResult Fail(OrderFailure failure, string message) =>
        new(null, failure, message);
}
