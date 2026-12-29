---
name: write-endpoints
description: Write or fix REST API endpoints correctly in this ASP.NET Core project - routes, HTTP verbs, status codes, DTOs, validation and wiring through the layers. Use when adding, changing or reviewing a controller action or endpoint, or adding a new resource to the API.
---

# Write endpoints

## Routes and verbs

Controllers use `[Route("api/[controller]")]` and `[ApiController]`. URLs contain plural nouns, not verbs: `GET api/products/5`, not `api/products/getProduct/5`.

| Action | Attribute | Success | Failure |
|---|---|---|---|
| List / search | `[HttpGet]` | 200 + list (empty list if no results) | 400 |
| Get one | `[HttpGet("{id}")]` | 200 + DTO | 404 |
| Create | `[HttpPost]` | 201 + DTO, using `CreatedAtAction` | 400 |
| Update | `[HttpPut("{id}")]` | 204 | 400, 404 |
| Delete | `[HttpDelete("{id}")]` | 204 | 404 |

- GET never changes data.
- Existing clients depend on current URLs and status codes. Ask the user before changing those of an existing endpoint, and check `MyProject/wwwroot/*.js` for uses.

## Parameters

- The id comes from the route, filters and paging from the query string, and objects from the body.
- Mark list filters explicitly: `[FromQuery] int?[] categoryIds`. A GET must not need a body.
- A list that can grow needs paging that is really applied, with `Skip` and `Take` after an `OrderBy`.

## Input and output

- Accept and return DTOs, never entities. Never return a password.
- Use a separate DTO for input when its fields differ from the output. A create DTO has no `Id`.
- Put validation attributes (`[Required]`, `[EmailAddress]`, `[Range]`) on the input DTO. `[ApiController]` then returns 400 automatically, so don't check `ModelState` by hand.
- Return `Task<ActionResult<T>>`, or `Task<IActionResult>` when there is no response body.

## Template

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<ProductDTOs>> Get(int id)
{
    Product product = await _productsService.Get(id);
    if (product == null)
        return NotFound();
    return Ok(_mapper.Map<ProductDTOs>(product));
}

[HttpPost]
public async Task<ActionResult<ProductDTOs>> Post([FromBody] ProductCreateDTO newProduct)
{
    Product product = await _productsService.Post(_mapper.Map<Product>(newProduct));
    return CreatedAtAction(nameof(Get), new { id = product.Id }, _mapper.Map<ProductDTOs>(product));
}
```

The names are examples: `ProductCreateDTO` and the service's `Post` don't exist yet.

## Wiring

1. Add the method to the repository and service, and to both interfaces. The controller calls only the service.
2. Add a `CreateMap` in `MyProject/Mapper.cs` for every new DTO, including nested types.
3. For a new resource, also register the service and repository with `AddScoped` in `MyProject/Program.cs`, and create the controller. If the entity is missing, the user must create the table in SQL Server and regenerate with EF Core Power Tools; don't hand-write it.

## Verify

1. Run `dotnet build MyProject.slnx` (needs the .NET 10 SDK). If it can't run, say the code wasn't built.
2. Check the `CreateMap` and `AddScoped` lines: when they are missing, the build passes but the request fails.
3. Add a sample request to `MyProject/MyProject.http`.
4. Tell the user each endpoint's verb, URL and possible status codes.
