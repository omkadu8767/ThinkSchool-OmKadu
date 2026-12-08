## 1. What is an Aggregate?

An aggregate is a group of related objects managed together.

Here, `Collection` is the main object (aggregate root). It controls its items and makes sure that business rules are followed.

For example, items cannot be added beyond the maximum limit, and duplicate quote IDs are not allowed.

## 2. Business Rules Tested

| Test | Expected Result |
|---|---|
| Empty collection name | Throws `ArgumentException` |
| Name longer than 80 characters | Throws `ArgumentException` |
| Adding the 51st item | Throws `InvalidOperationException` |
| Adding a duplicate quote ID | Throws `InvalidOperationException` |
| Removing a non-existent item | Throws `InvalidOperationException` |
| Adding and then removing an item | Collection contains zero items |

## 3. Understanding the Test Structure

Most tests follow three simple steps:

**Arrange:** Create the object and prepare the required data.

**Act:** Perform the operation being tested.

**Assert:** Check whether the expected result occurred.

Example:

```csharp
var collection = new Collection("Favorites", 1);
collection.AddItem(1);

var action = () => collection.AddItem(1);

action.Should().Throw<InvalidOperationException>();
```

This test checks that adding the same quote ID twice throws an exception.

## 4. Important Concepts

- `[Fact]`: Marks a method as a test case in xUnit.
- `Should()`: Starts a Fluent Assertions check.
- `Throw<T>()`: Checks whether an operation throws a particular exception.
- `BeEmpty()`: Checks whether a collection has no items.
- `InvalidOperationException`: Used when an operation violates a business rule.
- `ArgumentException`: Used when an invalid argument is provided.
