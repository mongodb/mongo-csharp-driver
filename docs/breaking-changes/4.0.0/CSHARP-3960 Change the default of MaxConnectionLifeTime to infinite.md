# The default `MaxConnectionLifeTime` is infinite

- **Ticket:** [CSHARP-3960](https://jira.mongodb.org/browse/CSHARP-3960)
- **Ships in:** 4.0.0

`MaxConnectionLifeTime` defaults to `Timeout.InfiniteTimeSpan` (no limit) instead of 30 minutes in connection string parsing, `MongoDefaults`, `MongoClientSettings`, `MongoUrl` and `MongoUrlBuilder`. The `maxLifeTime` and `maxLifeTimeMS` connection string options accept `0` to mean infinite. `MongoClientSettings.MaxConnectionLifeTime` and `MongoUrlBuilder.MaxConnectionLifeTime` accept `Timeout.InfiniteTimeSpan` or a positive value, and reject `TimeSpan.Zero` and other non-positive values. An unlimited lifetime suits most applications; set a limit only if you have a known problem that replacing connections periodically mitigates.

## Connection lifetime before 4.0.0

The connection pool closed a connection 30 minutes after it was opened, however recently it had been used. `MongoUrlBuilder.MaxConnectionLifeTime` accepted `TimeSpan.Zero` and `MongoClientSettings.MaxConnectionLifeTime` accepted any value; a `MongoClient` created from such a value failed.

Running example: `MyApp` connects to `mongodb://localhost`.

```csharp
MongoDefaults.MaxConnectionLifeTime;                                          // 00:30:00
new MongoClientSettings().MaxConnectionLifeTime;                              // 00:30:00
new MongoUrl("mongodb://localhost").MaxConnectionLifeTime;                    // 00:30:00
new MongoUrl("mongodb://localhost/?maxLifeTime=30m").ToString();              // "mongodb://localhost"
new MongoUrlBuilder { MaxConnectionLifeTime = TimeSpan.Zero };                // accepted
new MongoUrlBuilder { MaxConnectionLifeTime = Timeout.InfiniteTimeSpan };     // ArgumentOutOfRangeException: MaxConnectionLifeTime must be greater than or equal to zero. (Parameter 'value')
new MongoClientSettings { MaxConnectionLifeTime = TimeSpan.Zero };            // accepted
new MongoClient("mongodb://localhost/?maxLifeTime=0");                        // ArgumentOutOfRangeException: Value is not greater than 00:00:00: 00:00:00. (Parameter 'maxLifeTime')
```

## Connection lifetime since 4.0.0

Since 4.0.0:

- A connection has no maximum age unless you set `MaxConnectionLifeTime`.
- `maxLifeTime=0` and `maxLifeTimeMS=0` in a connection string mean infinite.
- `MongoClientSettings.MaxConnectionLifeTime` and `MongoUrlBuilder.MaxConnectionLifeTime` throw `ArgumentOutOfRangeException` for `TimeSpan.Zero` and other non-positive values, except `Timeout.InfiniteTimeSpan`.
- `MongoUrl.ToString()` and `MongoUrlBuilder.ToString()` write `maxLifeTime` when it differs from `MongoDefaults.MaxConnectionLifeTime`, so `maxLifeTime=30m` is written and an infinite value is omitted.

```csharp
MongoDefaults.MaxConnectionLifeTime;                                          // Timeout.InfiniteTimeSpan
new MongoClientSettings().MaxConnectionLifeTime;                              // Timeout.InfiniteTimeSpan
new MongoUrl("mongodb://localhost").MaxConnectionLifeTime;                    // Timeout.InfiniteTimeSpan
new MongoUrl("mongodb://localhost/?maxLifeTime=30m").ToString();              // "mongodb://localhost/?maxLifeTime=30m"
new MongoUrlBuilder { MaxConnectionLifeTime = TimeSpan.Zero };                // ArgumentOutOfRangeException: Value is not infinite or greater than zero: 0h. (Parameter 'MaxConnectionLifeTime')
new MongoUrlBuilder { MaxConnectionLifeTime = Timeout.InfiniteTimeSpan };     // accepted
new MongoClientSettings { MaxConnectionLifeTime = TimeSpan.Zero };            // ArgumentOutOfRangeException: Value is not infinite or greater than zero: 0h. (Parameter 'MaxConnectionLifeTime')
new MongoClient("mongodb://localhost/?maxLifeTime=0");                        // created, MaxConnectionLifeTime is Timeout.InfiniteTimeSpan
```

## Does this affect my application?

Your application is affected if any of these are true:

- It does not set `MaxConnectionLifeTime` and has a known problem that closing connections every 30 minutes mitigated ([Scenario 1](#1-a-known-problem-needs-connections-to-be-replaced-periodically)).
- It sets `MongoClientSettings.MaxConnectionLifeTime` or `MongoUrlBuilder.MaxConnectionLifeTime` to `TimeSpan.Zero` or a negative value other than `Timeout.InfiniteTimeSpan` ([Scenario 2](#2-the-lifetime-is-set-to-timespanzero)).
- It compares or stores the text returned by `MongoUrl.ToString()` or `MongoUrlBuilder.ToString()` ([Scenario 3](#3-the-connection-string-text-differs)).

Your application is **not** affected if it sets an explicit positive `MaxConnectionLifeTime` or `maxLifeTime` on every client, does not use `TimeSpan.Zero`, and does not depend on the `ToString()` text.

More detailed examples with code and data are in [Scenarios](#scenarios).

The following cases were rejected before 4.0.0, and work since 4.0.0:

- `maxLifeTime=0` and `maxLifeTimeMS=0` in a connection string.
- `MongoUrlBuilder.MaxConnectionLifeTime = Timeout.InfiniteTimeSpan`.

## What do I need to do?

### How to detect

These searches run before the upgrade. They find code and configuration that sets the lifetime or depends on its text. They cannot find an application that relies on the 30-minute default; review known connection problems for that. They do not see other repositories, binaries or environment variables.

1. Find every place that sets the lifetime. A match means the value is set; check it is not zero:

   ```text
   grep -rniE 'MaxConnectionLifeTime|maxLifeTime' --include=*.cs --include=*.json --include=*.config --include=*.yml --include=*.yaml --include=*.env .
   ```

2. Find values that fail or change meaning since 4.0.0. A match is `TimeSpan.Zero` or `default` assigned to the lifetime (Scenario 2), or `maxLifeTime=0` in a connection string (an error before 4.0.0, infinite since):

   ```text
   grep -rniE 'MaxConnectionLifeTime[^=]*=[^=]*(TimeSpan\.Zero|default)|maxLifeTime(ms)?=0\b' --include=*.cs --include=*.json --include=*.config --include=*.yml --include=*.yaml --include=*.env .
   ```

3. Find code and tests that compare `MongoUrl.ToString()` or `MongoUrlBuilder.ToString()` with a connection string text containing `maxLifeTime`. Use the first search for the text in tests.

### How to fix

- Set the lifetime on the clients with a known problem ([Scenario 1](#1-a-known-problem-needs-connections-to-be-replaced-periodically)).
- Replace `TimeSpan.Zero` with `Timeout.InfiniteTimeSpan` ([Scenario 2](#2-the-lifetime-is-set-to-timespanzero)).
- Update expected connection string text ([Scenario 3](#3-the-connection-string-text-differs)).

### Temporary workaround

To keep the 30-minute limit for every client in the process, set the default once at startup, before any client, `MongoClientSettings`, `MongoUrl` or `MongoUrlBuilder` is created:

```csharp
// ⚠️ Restores the 30-minute limit for every client in the process
MongoDefaults.MaxConnectionLifeTime = TimeSpan.FromMinutes(30);
```

Prefer setting `MaxConnectionLifeTime` on the clients that need it.

## Scenarios

These cases show the code and the fix for specific situations.

### 1. A known problem needs connections to be replaced periodically

**Code**

```csharp
// ❌ No limit on connection age after the change
var client = new MongoClient("mongodb://localhost");
```

**What changed.** Before the change, a connection was closed 30 minutes after it was opened. After the change, its age is not limited.

**Fix.** Set the lifetime on the affected client only. Choose a value that fits the problem.

```csharp
// ✅ Fix, option 1: connection string
var client = new MongoClient("mongodb://localhost/?maxLifeTime=30m");
```

```csharp
// ✅ Fix, option 2: settings
var settings = MongoClientSettings.FromConnectionString("mongodb://localhost");
settings.MaxConnectionLifeTime = TimeSpan.FromMinutes(30);
var client = new MongoClient(settings);
```

### 2. The lifetime is set to `TimeSpan.Zero`

**Code**

```csharp
// ❌ TimeSpan.Zero throws after the change
var settings = new MongoClientSettings { MaxConnectionLifeTime = TimeSpan.Zero };
var builder = new MongoUrlBuilder("mongodb://localhost") { MaxConnectionLifeTime = TimeSpan.Zero };
```

**What changed.** Before the change, the setters accepted the value and a `MongoClient` created from it failed. After the change, the setters throw `ArgumentOutOfRangeException`:

```text
Value is not infinite or greater than zero: 0h. (Parameter 'MaxConnectionLifeTime')
```

**Fix.** Use `Timeout.InfiniteTimeSpan` for no limit, or a positive value.

```diff
- var settings = new MongoClientSettings { MaxConnectionLifeTime = TimeSpan.Zero };
+ var settings = new MongoClientSettings { MaxConnectionLifeTime = Timeout.InfiniteTimeSpan };
```
