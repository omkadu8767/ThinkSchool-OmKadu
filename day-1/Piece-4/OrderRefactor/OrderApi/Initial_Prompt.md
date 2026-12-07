# Prompt: Generate Deliberately Bad Legacy Order API

Act as a developer who wrote an ASP.NET Core 10 Web API approximately two years ago.

Generate a deliberately poorly designed, legacy-style C# source file named `OrderController.cs`.

## Requirements

Create approximately 300 lines of code implementing a single `POST /api/orders` endpoint using ASP.NET Core 10 Minimal APIs.

The endpoint should simulate an order-processing system. It should accept an order request containing:
- CustomerId
- ProductId
- Quantity
- UnitPrice
- DiscountCode
- ShippingAddress

The endpoint should perform realistic order processing:
- Validate incoming request data.
- Retrieve customer and product information.
- Check product availability.
- Calculate subtotal, discount, tax and final amount.
- Update inventory.
- Create and save the order.
- Return an appropriate HTTP response.

## Deliberate code smells (mandatory)

1. Put all business logic, validation, EF Core database access and HTTP response construction inside one giant POST endpoint handler.
2. Include exactly four empty `catch { }` blocks that silently swallow exceptions.
3. Use synchronous EF Core methods such as `FirstOrDefault()`, `ToList()` and `SaveChanges()` inside an `async` endpoint.
4. Return `object` instead of strongly typed response types.
5. Use poor variable names and inconsistent naming conventions.
6. Repeat code and business logic unnecessarily.
7. Mix database entities, request models and response objects.
8. Include hardcoded business rules and magic numbers.
9. Use deeply nested conditional statements.
10. Avoid separation of concerns and dependency injection for business logic.
11. Avoid structured logging and meaningful exception handling.
12. Include no unit tests or integration tests.

## Include subtle bugs

Include at least two realistic, non-obvious bugs:
- One off-by-one error in inventory or quantity validation.
- One possible null-reference exception caused by accessing an entity without checking whether it exists.

Make these bugs plausible rather than obviously intentional.

## Technical constraints

- Target ASP.NET Core 10.
- Use Entity Framework Core with SQLite.
- Use C#.
- Keep the entire offending implementation in `OrderController.cs`.
- Use a minimal API mapping approach (`MapPost`) rather than MVC controller attributes.
- Make the code sufficiently realistic to look like code inherited from an old production project.
- Include the necessary model classes in the same file if needed to keep the implementation self-contained.

## Important instructions

- Generate only the deliberately bad original implementation.
- Do not refactor or improve the code.
- Do not explain the code smells.
- Do not create tests.
- Do not create additional source files.
- Preserve all the requested bad practices in the generated code.

The goal is to create a realistic legacy-code refactoring exercise, not production-ready software.