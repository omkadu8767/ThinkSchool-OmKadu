using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using OrderApi.DTOs;
using OrderApi.Services;

namespace OrderApi.Controllers;

public static class OrderController
{
    public static void MapOrderEndpoints(this WebApplication app)
    {
        app.MapPost("/api/orders", CreateOrder)
            .WithName("CreateOrder")
            .WithSummary("Create an order")
            .WithDescription("Validates and places an order for an existing customer and active product.")
            .Produces<OrderResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<Created<OrderResponse>, ProblemHttpResult>> CreateOrder(
        CreateOrderRequest request,
        IOrderService orderService,
        CancellationToken cancellationToken)
    {
        var result = await orderService.CreateAsync(request, cancellationToken);
        if (result.Response is not null)
        {
            return TypedResults.Created($"/api/orders/{result.Response.OrderId}", result.Response);
        }

        var notFound = result.Failure is OrderFailure.CustomerNotFound or OrderFailure.ProductNotFound;
        var statusCode = notFound ? StatusCodes.Status404NotFound : StatusCodes.Status400BadRequest;
        var title = notFound ? "Order resource not found" : "Order could not be created";

        return TypedResults.Problem(
            statusCode: statusCode,
            title: title,
            detail: result.Message);
    }
}
