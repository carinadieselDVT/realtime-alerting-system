# Realtime Alerting System – Domain Layer

## 1. Overview

The Domain layer is the business logic centre of the Realtime Alerting System.

It is responsible for:

- Defining alert rules.
- Evaluating incoming metric readings.
- Determining whether a reading breaches a rule.
- Creating alerts when a breach occurs.
- Managing the alert lifecycle.
- Raising domain events when important business events occur.

The Domain layer should not depend on EF Core, ASP.NET Core, SignalR, or Infrastructure.

---

## 2. How the Domain Layer Works

The following diagram illustrates how an incoming metric reading moves through the Domain layer.

```mermaid
flowchart TD
    A["MetricReading<br/>SourceId, MetricType,<br/>MetricValue, Timestamp"] --> B["AlertRule"]

    B --> C{"Evaluate reading<br/>against rule"}

    C -->|Does not breach| D["No alert created"]
    C -->|Breaches rule| E["Create Alert"]

    E --> F["Alert starts as Open"]
    E --> G["Raise AlertRaised"]

    F --> H["Acknowledge alert"]
    H --> I["Status: Acknowledged"]
    I --> J["Resolve alert"]
    J --> K["Status: Resolved"]

    H --> L["Raise AlertStatusChanged"]
    J --> L

    G --> M["Entity stores domain events"]
    L --> M
```

### Flow explanation

1. A metric reading arrives containing a source, metric type, value, and timestamp.
2. An AlertRule evaluates the reading against its configured conditions.
3. If the reading does not breach the rule, no alert is created.
4. If the reading breaches the rule, a new Alert is created.
5. The Alert starts with an Open status.
6. An `AlertRaised` domain event is generated.
7. An operator can acknowledge the alert.
8. The alert status changes to Acknowledged, raising an `AlertStatusChanged` event.
9. The operator can resolve the alert.
10. The alert status changes to Resolved, raising another `AlertStatusChanged` event.

---

## 3. Domain Folder Structure

```text
Alerting.Domain/
│
├── Common/
│   └── Entity.cs
│
├── Entities/
│   ├── Alert.cs
│   └── AlertRule.cs
│
├── Enums/
│   ├── AlertStatus.cs
│   ├── ComparisonOperator.cs
│   └── MetricType.cs
│
├── Events/
│   ├── IDomainEvent.cs
│   ├── AlertRaised.cs
│   └── AlertStatusChanged.cs
│
└── ValueObjects/
    ├── MetricReading.cs
    ├── MetricValue.cs
    ├── Severity.cs
    ├── SourceId.cs
    └── Threshold.cs
```

---

## 4. Folder Responsibilities

### 4.1 Entities

Entities represent the main business objects in the system. They contain business behaviour and control changes to their own state.

**Alert.cs**

Represents an alert generated when a metric reading breaches a rule.

Responsibilities:

- Store alert information.
- Start with an Open status.
- Allow an alert to be acknowledged.
- Allow an acknowledged alert to be resolved.
- Prevent invalid status transitions.
- Raise domain events when important changes occur.

Alert lifecycle:

```mermaid
stateDiagram-v2
    [*] --> Open
    Open --> Acknowledged
    Acknowledged --> Resolved
    Resolved --> [*]
```

**AlertRule.cs**

Defines the conditions that determine when an alert should be generated.

Responsibilities:

- Store the metric type.
- Store the comparison operator.
- Store the threshold.
- Store the severity.
- Optionally filter by source.
- Determine whether a metric reading breaches the rule.
- Allow rules to be activated and deactivated.

### 4.2 ValueObjects

Value objects represent concepts within the domain that are defined by their values rather than their identity.

| Value object    | Responsibility                                  |
| --------------- | ----------------------------------------------- |
| `MetricReading` | Represents an incoming metric measurement.      |
| `MetricValue`   | Stores the actual measured value.               |
| `Threshold`     | Stores the configured limit for an alert rule.  |
| `Severity`      | Represents the seriousness of an alert.         |
| `SourceId`      | Identifies the source that generated a reading. |

### 4.3 Enums

Enums define a fixed set of possible values.

| Enum                 | Values                       |
| -------------------- | ---------------------------- |
| `MetricType`         | CPU, Memory, Latency         |
| `ComparisonOperator` | GreaterThan, LessThan        |
| `AlertStatus`        | Open, Acknowledged, Resolved |

### 4.4 Events

Domain events represent important things that have happened within the domain.

| Event                | When it occurs                             |
| -------------------- | ------------------------------------------ |
| `IDomainEvent`       | Interface implemented by domain events.    |
| `AlertRaised`        | When a new alert is created.               |
| `AlertStatusChanged` | When an alert is acknowledged or resolved. |

### 4.5 Common

**Entity.cs**

A shared base class inherited by `Alert` and `AlertRule`.

Responsibilities:

- Maintain a collection of domain events.
- Provide a method to raise domain events.
- Provide a method to clear events after they have been dispatched.

---

## 5. How Entity and IDomainEvent Work Together

`IDomainEvent` and `Entity` have separate responsibilities.

- `IDomainEvent` defines the contract that domain events must follow.
- `Entity` manages and stores domain events raised by entities.

```mermaid
classDiagram
    class IDomainEvent {
        <<interface>>
        +DateTime OccurredAt
    }

    class Entity {
        <<abstract>>
        -List~IDomainEvent~ _domainEvents
        +IReadOnlyCollection~IDomainEvent~ DomainEvents
        #RaiseDomainEvent(IDomainEvent)
        +ClearDomainEvents()
    }

    class Alert {
        +Create()
        +Acknowledge()
        +Resolve()
    }

    class AlertRule {
        +Create()
        +Evaluate()
        +Activate()
        +Deactivate()
    }

    class AlertRaised {
        +Guid AlertId
        +DateTime OccurredAt
    }

    class AlertStatusChanged {
        +Guid AlertId
        +AlertStatus PreviousStatus
        +AlertStatus NewStatus
        +DateTime OccurredAt
    }

    Entity <|-- Alert
    Entity <|-- AlertRule
    IDomainEvent <|.. AlertRaised
    IDomainEvent <|.. AlertStatusChanged
    Entity o-- IDomainEvent : stores
```

Both `Alert` and `AlertRule` inherit from `Entity`, allowing them to raise domain events without duplicating event-management functionality.

---

## 6. Practical Example: CPU Alert

Imagine the system receives this metric reading:

**Incoming MetricReading**

| Property   | Value             |
| ---------- | ----------------- |
| SourceId   | Server-01         |
| MetricType | CPU               |
| Value      | 95                |
| Timestamp  | Current timestamp |

An active alert rule has the following configuration:

**AlertRule**

| Property   | Value       |
| ---------- | ----------- |
| MetricType | CPU         |
| Operator   | GreaterThan |
| Threshold  | 80          |
| Severity   | High        |
| IsActive   | true        |

### Evaluation

The rule evaluates:

```csharp
95 > 80
```

The result is `true`, meaning the reading breaches the rule.

### What happens next?

1. `AlertRule.Evaluate()` determines that the condition is met.
2. The Application layer coordinates the creation of a new Alert.
3. The Alert is created with an Open status.
4. `AlertRaised` is added to the entity's domain events.
5. The event is eventually dispatched after persistence.
6. An operator receives the alert through the dashboard.
7. When acknowledged or resolved, the Alert raises `AlertStatusChanged`.

---

## 7. How the Domain Layer Fits into Clean Architecture

The Domain layer is only one part of the application.

| Layer          | Responsibility                                                                                |
| -------------- | --------------------------------------------------------------------------------------------- |
| Domain         | Contains business rules, entities, value objects, and domain events.                          |
| Application    | Coordinates use cases, evaluates rules, creates alerts, and dispatches application workflows. |
| Infrastructure | Implements persistence, repositories, event dispatching, and SignalR notification.            |
| API            | Exposes HTTP endpoints, SignalR hubs, and configures dependency injection.                    |
| Angular        | Displays alerts, manages rules, and receives real-time updates.                               |

### Overall architecture flow

```mermaid
flowchart TD
    A["Metric Sources / Simulator"] --> B["API"]
    B --> C["Application Layer"]
    C --> D["Domain Layer"]

    D --> E["AlertRule Evaluation"]
    E --> F["Alert Creation"]
    F --> G["Domain Events"]

    G --> H["Application Event Dispatch"]
    H --> I["Infrastructure"]

    I --> J["SQL Server"]
    I --> K["SignalR"]

    K --> L["Angular Dashboard"]
```

**Important:** The Domain layer does not know about SQL Server, SignalR, or Angular. It only knows about the business rules of the alerting system.

---

## 8. Key Takeaways

- Entities represent the main business objects and control their behaviour.
- Value objects represent validated domain concepts.
- Enums define fixed sets of possible values.
- Domain events communicate that something important has happened.
- `IDomainEvent` provides a common contract for events.
- `Entity` provides shared domain event management.
- `AlertRule` determines whether a metric reading breaches a condition.
- `Alert` manages the alert lifecycle.
- The Application and Infrastructure layers handle the workflows and external technologies around the Domain layer.

**The main principle:** The Domain layer decides what should happen according to the business rules, not how the system communicates with databases or external services.
