---
paths:
  - "**/*.cs"
---

# Correct and clear C# code

Apply these rules to new and changed code. Some existing code doesn't follow them yet; don't refactor unrelated code without being asked.

## Clear names
- Names say what the thing is: `product`, `categoryIds`, `_ordersService`. Not `p`, `odd`, `res` or `Class1`. Short lambda parameters (`u => u.Id`) are fine.
- Classes, methods and properties use `PascalCase`; parameters and local variables use `camelCase`; private fields use `_camelCase`.
- Methods start with a verb: `GetProducts`, `CreateOrder`. Collections are plural.
- An interface is `I` + the class name: `ProductsService`, `IProductsService`.
- Check spelling. Exception: `Descraption` matches the database column, so leave it.
- Get the user's confirmation of the new names before renaming existing types. Don't move or rename files unless asked.

## Clear structure
- A method does one thing. If it needs comments to separate its parts, split it.
- Handle errors and special cases first and return early, instead of nesting `if`/`else`.
- One class or interface per new file, with the same name as the file.
- Don't repeat logic; extract a method when the same code appears again.
- Prefer the simple solution. Don't add layers, options or parameters nobody asked for.
- Replace unexplained numbers and strings with a named constant or a setting in `appsettings.json`.

## Correct behavior
- `await` every async call, including `SaveChangesAsync`. Never use `.Result` or `.Wait()`.
- Handle `null` whenever an item may not exist.
- Every parameter a method accepts must affect the result.
- Don't catch an exception only to hide it. Catch it when you can handle it; otherwise let it continue.
- Log success only after the action succeeded.
- Private fields set in the constructor are `private readonly`. Don't keep services in `static` fields.

## Layers
- Controllers call services, services call repositories, and only repositories use `AdoHomeworkContext`.
- Receive dependencies through the constructor as interfaces; don't create services with `new`.

## Clean files
- No commented-out code, unused `using` lines, unused variables or leftover template code in what you write.
- Comments explain why, not what the code already says.
- Keep consistent indentation and one blank line between methods.

## Security
- Never return a password in a response or write one to a log.
- Never put passwords or keys in files tracked by git.

## Example

```csharp
// Unclear
public async Task<Order> f(int x)
{
    var o = await dbc.Orders.FindAsync(x);
    if (o != null) { return o; } else { return null; }
}

// Clear
public async Task<Order?> GetOrder(int id)
{
    return await _context.Orders.FindAsync(id);
}
```
