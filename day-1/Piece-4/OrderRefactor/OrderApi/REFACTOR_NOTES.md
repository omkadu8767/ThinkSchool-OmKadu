# Refactoring Notes — Order API

## Overview

The old `OrderController.cs` contains a single large POST endpoint responsible for request validation, database initialization, customer and product retrieval, business calculations, inventory management, order creation, and HTTP response generation.

The implementation has several maintainability, reliability, performance, and testability issues. The following notes document the identified code smells(bugs/errors), their consequences, and the planned improvements.

> Refactoring is complete. The original implementation remains in `Old/OldOrderController.txt`; the issue descriptions below are retained as the review record.

## Identified Code Smells

### 1. Single Point of Failure

**Location:** `HandleOrder()`

**Problem:** The method handles all functioning together like validation, database operations, discount calculations, tax calculations, inventory updates, and response construction.

**Consequence:** Changes to one responsibility can affect unrelated functionality. The method is difficult to understand, maintain, and test.

**Planned Fix:** Split responsibilities into Controller, Service, and Repository(CSR) layers.

### 2. Manual DbContext Instantiation

**Location:** `HandleOrder()`, database initialization section.

**Problem:** `OrderDbContext` is manually instantiated using `DbContextOptionsBuilder`.

**Consequence:** Bypasses dependency injection and makes database configuration, lifetime management, and unit testing difficult.

**Planned Fix:** Register `OrderDbContext` through `AddDbContext()` and inject it through the repository.

### 3. Empty Catch Blocks

**Location:** Database initialization, discount processing, tax processing, and order saving.

**Problem:** Four empty catch blocks silently swallow all exceptions.

**Consequence:** Database failures and unexpected errors remain hidden. The application may continue with incomplete or incorrect data.

**Planned Fix:** Remove unnecessary try-catch blocks. Where recovery is necessary, catch specific exceptions, log them, and rethrow or handle them explicitly.

### 4. Synchronous EF Core Operations

**Location:** Customer retrieval, product retrieval, database initialization, and order saving.

**Problem:** Uses synchronous methods such as `FirstOrDefault()`, `ToList()`, and `SaveChanges()` inside an asynchronous endpoint.

**Consequence:** Blocks request-processing threads during database operations and reduces scalability under concurrent requests.

**Planned Fix:** Use asynchronous EF Core methods such as `FirstOrDefaultAsync()`, `AnyAsync()`, and `SaveChangesAsync()`.

### 5. Missing Cancellation Token Support

**Location:** Entire order-processing workflow.

**Problem:** Database operations do not accept cancellation tokens.

**Consequence:** Database work may continue unnecessarily after a client disconnects or cancels a request.

**Planned Fix:** Accept `CancellationToken` in the endpoint and propagate it through Controller, Service, and Repository methods into EF Core operations.

### 6. Untyped API Response

**Location:** `HandleOrder()` return type.

**Problem:** The method returns `Task<object>` instead of a clearly defined response contract.

**Consequence:** Makes API behavior less explicit and reduces type safety and maintainability.

**Planned Fix:** Introduce a dedicated `OrderResponse` DTO and use explicit typed HTTP response contracts.

### 7. Missing Null Checks

**Location:** Product retrieval and product availability check.

**Problem:** The code accesses `product.IsActive` without checking whether the product exists.

**Consequence:** A request containing a non-existent ProductId can cause a `NullReferenceException` and return an unexpected server error.

**Planned Fix:** Check whether the product exists and return an appropriate NotFound response.

### 8. Off-by-One Inventory Validation Bug

**Location:** Stock availability validation.

**Problem:** Uses `request.Quantity > product.Stock + 1`.

**Consequence:** Allows an order quantity that exceeds available stock by one unit.

**Planned Fix:** Compare the requested quantity directly with available stock and reject orders exceeding inventory.

### 9. Duplicate Database Queries

**Location:** Product retrieval and `foundProduct` assignment.

**Problem:** Retrieves the same product multiple times during a single request.

**Consequence:** Creates unnecessary database calls and makes the implementation inefficient.

**Planned Fix:** Retrieve the product once and reuse the retrieved entity throughout the workflow.

### 10. Duplicate Business Calculations

**Location:** Subtotal and tax calculations.

**Problem:** Calculates subtotal and tax multiple times using redundant variables and loops.

**Consequence:** Adds unnecessary complexity and makes calculation logic harder to verify.

**Planned Fix:** Move calculations into dedicated service methods and calculate each value once.

### 11. Hardcoded Business Rules and Magic Numbers

**Location:** Discount, tax, shipping, and customer validation logic.

**Problem:** Uses hardcoded discount percentages, tax rates, shipping fees, and customer-specific conditions.

**Consequence:** Business-rule changes require modifying application code and can introduce inconsistencies.

**Planned Fix:** Centralize business rules into clearly named constants or dedicated business-rule components.

### 12. Deeply Nested Conditional Statements

**Location:** Discount and tax calculation sections.

**Problem:** Contains multiple nested if-else blocks.

**Consequence:** Reduces readability and makes different business scenarios difficult to test.

**Planned Fix:** Extract discount and tax calculations into separate methods with clear conditions and early returns where appropriate.

### 13. No Separation Between Data Access and Business Logic

**Location:** Entire `HandleOrder()` method.

**Problem:** Business rules directly access and modify EF Core entities.

**Consequence:** Business logic becomes tightly coupled to database implementation, making it difficult to reuse and test independently.

**Planned Fix:** Introduce an `IOrderRepository` for data access and an `IOrderService` for order-processing logic.

### 14. Missing Structured Logging

**Location:** Entire application.

**Problem:** There is no meaningful logging for order creation, database failures, or unexpected errors.

**Consequence:** Production issues become difficult to investigate and diagnose.

**Planned Fix:** Use `ILogger<T>` with structured logging for important operations and exceptions.

### 15. Repeated and Unnecessary Object Initialization

**Location:** Customer and product seed-data initialization.

**Problem:** The endpoint initializes database seed data on every request by checking whether tables are empty.

**Consequence:** Mixes application initialization with request processing and creates unnecessary database queries.

**Planned Fix:** Move database initialization outside the endpoint and keep request handling focused on order processing.

### 16. Poor Date and Time Handling

**Location:** Customer creation and order creation timestamps.

**Problem:** Uses `DateTime.Now` for timestamps.

**Consequence:** Local server time can vary across deployment environments and create inconsistencies.

**Planned Fix:** Use `DateTime.UtcNow` consistently for stored timestamps.

### 17. No Automated Tests

**Location:** Entire project.

**Problem:** The original implementation contains no unit or integration tests.

**Consequence:** Business-rule regressions and unexpected API behavior can go unnoticed during future changes.

**Planned Fix:** Add three unit tests for service-level business logic and one integration test using `WebApplicationFactory`.

### 18. Lack of Dependency Injection for Business Logic

**Location:** Endpoint implementation.

**Problem:** The endpoint directly constructs and manages its dependencies rather than relying on registered services.

**Consequence:** Makes the application tightly coupled and difficult to extend or test.

**Planned Fix:** Register the service and repository interfaces with the dependency injection container and inject them where required.

## Implemented Target Architecture

The application now uses the following structure:

- `Controllers/OrderController.cs` maps the Minimal API endpoint to typed HTTP results.
- `Services/` contains order validation, pricing, discount, tax, shipping, and inventory rules.
- `Repositories/` performs asynchronous EF Core access and handles optimistic inventory concurrency.
- `Models/`, `DTOs/`, and `Data/` keep persistence entities, API contracts, and the database context separate.
- `Program.cs` configures SQLite, dependency injection, startup initialization, OpenAPI, and exception handling.

## Automated Test Coverage

`OrderApi.Tests` contains unit tests for:

- SAVE10 subtotal/discount/total calculations and inventory updates.
- VIP25 discount behavior for Gold customers.
- Invalid quantity, insufficient stock, and missing product behavior.

Its `WebApplicationFactory` integration tests cover:

- Successful creation with a 201 response.
- Invalid and over-stock quantities.
- Missing customer and missing product responses.

## Verification

The application builds successfully and all unit and integration tests pass. The original discount, tax, shipping, price, customer restriction, and seed-data rules are retained; missing entities now return 404, and stock validation rejects quantities greater than current inventory.