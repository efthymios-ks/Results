# Results

An operation either worked or it failed with one reason. Three types, no lists of warnings, no
partial states.

```
Error.cs                   Code + Message
Result.cs                  worked, or failed with one Error
Result`1.cs                produced a value, or failed with one Error
ResultFailedException.cs   what EnsureSuccess throws
```

## Returning one

```csharp
public Result<Order> Find(int id)
{
    var order = _orders.SingleOrDefault(order => order.Id == id);

    if (order is null)
    {
        var error = new Error("order.missing", $"No order {id}.");

        return Result<Order>.Fail(error);
    }

    return Result<Order>.Ok(order);
}
```

```csharp
public Result Cancel(Order order)
{
    if (order.IsShipped)
    {
        return Result.Fail("order.shipped", "A shipped order cannot be cancelled.");
    }

    order.Cancel();

    return Result.Ok();
}
```

A value and an error both convert on their own, so a short method can skip the ceremony:

```csharp
Result<Order> found = order;                                    // Ok
Result<Order> missing = new Error("order.missing", "No order."); // Fail
Result<Order> tupled = ("order.missing", "No order.");           // Fail
```

## Reading one

```csharp
var result = Find(id);

if (result.TryGetValue(out var order))
{
    Ship(order);
}

var status = result.Match(
    onSuccess: order => $"Found {order.Reference}",
    onFailure: error => error.Code
);

var reference = result.Map(order => order.Reference);   // Result<string>, failure carried through

var order = result.EnsureSuccess();                      // or throws ResultFailedException
```

| Member | On success | On failure |
| --- | --- | --- |
| `IsSuccess` / `IsFailure` | true / false | false / true |
| `Error` | null | the one error |
| `Value` (`Result<TValue>`) | the value | `default` |
| `TryGetValue(out value)` | true, value set | false |
| `EnsureSuccess()` | the value | throws `ResultFailedException` |
| `Match(onSuccess, onFailure)` | success branch | failure branch, given the error |
| `Map(map)` | mapped result | the same error, mapping not run |

`Result<TValue>` converts to `Result` on its own, for handing a typed result to something that only
cares whether it worked.

## Do not serialize it

A result is control flow inside a process, not a payload. Read it where it is returned and send on
what it carried — the value, or an error mapped to whatever the caller speaks:

```csharp
var result = Find(id);

return result.TryGetValue(out var order)
    ? Results.Ok(order)
    : Results.Problem(title: result.Error!.Message, extensions: new() { ["code"] = result.Error.Code });
```

Nothing here has a JSON converter, so serializing one gives you noise — `{"Error":null,
"IsSuccess":true,"IsFailure":false}` — and reading one back throws `NotSupportedException`, since the
constructors are private. `Error` on its own does round-trip, which is enough for the wire.

## Why one error

A failure has one reason to report, and code that branches on `Errors[0]` is code that pretends
otherwise. Validation that collects many messages belongs in a validator, which can hand back its
own report — this is what stops at the first thing that went wrong.

Both results are records, so two results carrying the same error are equal, and both are immutable.
`Ok()` hands back the same instance every time. Building an `Error` with a missing code or message
throws, since an error nobody can read is worse than no error.

## License

MIT.
