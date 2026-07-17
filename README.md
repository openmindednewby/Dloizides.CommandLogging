# Dloizides.CommandLogging

Shared [FastEndpoints](https://fast-endpoints.com/) command-pipeline logger with
**secret redaction**. Logs each command's name and property values and times its
execution — but redacts values of sensitive-looking properties
(`password`/`secret`/`token`/`apikey`/`pin`/…) so they never reach stdout.

Extracted from three services (Questioner, OnlineMenu, Kefi) that had each
hand-copied the middleware. Two of the copies still logged secrets in **plaintext**;
this package canonicalises on the redacting version so the fix lives in one place.

## Install

```xml
<PackageReference Include="Dloizides.CommandLogging" />
```

## Use

Register it in the FastEndpoints command-middleware pipeline:

```csharp
using Dloizides.CommandLogging;

builder.Services
    .AddFastEndpoints()
    .AddCommandMiddleware(c => c.AddCommandLogging());
```

That registers the open-generic `CommandLogger<TCommand, TResult>` for every command.

## Extending the redaction list

The redaction list is the central choke point. Add fragments at startup:

```csharp
using Dloizides.CommandLogging;

// e.g. before building the app
SensitivePropertyNames.AddFragment("ssn");
SensitivePropertyNames.AddFragment("iban");
```

Matching is case-insensitive substring, so `AddFragment("ssn")` also redacts
`SocialSecurityNumber` if that contains `ssn` — pick fragments accordingly.

## API

| Member | Purpose |
|---|---|
| `CommandLogger<TCommand, TResult>` | The `ICommandMiddleware` implementation. |
| `CommandMiddlewareConfig.AddCommandLogging()` | Registers the middleware. |
| `SensitivePropertyNames.IsSensitive(name)` | The redaction predicate. |
| `SensitivePropertyNames.AddFragment(fragment)` | Extends the redaction list at startup. |
| `SensitivePropertyNames.DefaultFragments` | The built-in fragment list. |
| `SensitivePropertyNames.RedactedPlaceholder` | The `***` substitute token. |

## License

MIT
