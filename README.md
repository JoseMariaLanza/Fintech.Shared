# Fintech.Shared

Shared NuGet library providing event contracts and messaging abstractions consumed across the Fintech microservices ecosystem.

## Architecture

```
Fintech.Shared/
├── Events/
│   ├── TransferCompleted.cs                   # Account transfer event
│   ├── OperationalTaskSubmitted.cs            # Tasker -> OpsFlow bridge event
│   ├── OperationalTaskStateChanged.cs         # OpsFlow state machine transition event
│   └── OperationalNotificationRequested.cs    # OpsFlow -> Notifications event
├── Messaging/
│   ├── IEventBus.cs                            # PublishAsync<T>, Subscribe<T>
│   ├── IIntegrationEventDispatcher.cs          # Dispatcher with routing key support
│   ├── InMemoryEventBus.cs                     # In-memory implementation for dev/test
│   └── IntegrationEventDispatcher.cs           # Logging-aware dispatcher wrapping IEventBus
└── Fintech.Shared.csproj                       # net8.0, GeneratePackageOnBuild=True
```

**This is a class library, not a runnable service.**

## Technology stack

| Component | Version |
|---|---|
| .NET | 8.0 |
| Logging.Abstractions | 10.0.0 |

## Current version

**1.1.0** — adds OpsFlow event contracts.

## Event contracts

| Event | Publisher | Consumer | Purpose |
|---|---|---|---|
| `TransferCompleted` | Fintech.Accounts | Fintech.Notifications | Account transfer audit |
| `OperationalTaskSubmitted` | Tasker | OpsFlow | Bridge user tasks to operational workflows |
| `OperationalTaskStateChanged` | OpsFlow | Any subscriber | State machine transition audit |
| `OperationalNotificationRequested` | OpsFlow | Fintech.Notifications | Trigger notifications |

All events are `sealed record` types in the `Fintech.Shared.Events` namespace.

## Messaging abstractions

| Interface | Purpose |
|---|---|
| `IEventBus` | Core publish/subscribe abstraction |
| `IIntegrationEventDispatcher` | Higher-level dispatcher with routing key support |
| `InMemoryEventBus` | Dev/test implementation with `Drain<T>()` and `ClearAll()` |

## Commands

```bash
# Build
dotnet build -c Release

# Pack
dotnet pack -c Release

# Push to GitHub Packages
dotnet nuget push "./Fintech.Shared/bin/Release/Fintech.Shared.1.1.0.nupkg" --source "github" --api-key "GITHUB_PAT"
```

## Conventions

- New events go in `Fintech.Shared/Events/`
- New messaging abstractions go in `Fintech.Shared/Messaging/`
- Events are always `sealed record` types
- Interfaces use `I` prefix; implementations are concrete sealed classes

## Consumers

| Repo | Version | What it uses |
|---|---|---|
| **Fintech.Accounts** | 1.0.3 | TransferCompleted, IEventBus |
| **Fintech.Notifications** | 1.0.3 | TransferCompleted |
| **OpsFlow** | 1.1.0 | All OpsFlow events, IEventBus |
| **Tasker** | 1.1.0 (planned) | OperationalTaskSubmitted |
