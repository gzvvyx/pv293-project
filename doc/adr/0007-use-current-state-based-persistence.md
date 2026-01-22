---
status: accepted
date: 2026-01-22
decision-makers:
  - Lukáš Podvojský
  - Timotej Kopáč
  - Andrej Nešpor
consulted:
informed:
---

# This decision defines the use of Current State-Based Persistance for the project.

## Context and Problem Statement

The project must decide how to persist and manage the lifecycle of digital licenses in a way that guarantees correctness of state transitions, prevents invalid or conflicting updates, and allows reliable auditing and recovery.


## Considered Options

- Event Sourcing (eventual consistency)
- Current State-Based Persistence (strong consistency)

## Decision

We choose Current State-Based Persistence, because it provides strong consistency guarantees, ensuring that the current state is always accurate and up-to-date. This approach simplifies the implementation of business logic related to state transitions, as each operation can directly modify the current state without needing to reconstruct it from a series of events. Additionally, Current State-Based Persistence can be easier to understand and maintain for developers who are not familiar with event sourcing patterns.

### Consequences

#### Positive
- Good, because it provides strong consistency guarantees, ensuring that the current state is always accurate and up-to-date.
- Good, because it simplifies the implementation of business logic related to state transitions, as each operation can directly modify the current state without needing to reconstruct it from a series of events.
- Good, because it reduces storage requirements compared to event sourcing, as only the current state needs to be stored rather than a complete history of events.

#### Negative
- Bad, because it may make it more challenging to implement features that require a complete history of changes, such as auditing or temporal queries.
- Bad, because it may require additional mechanisms to handle concurrency and ensure data integrity during state transitions.

### Compliance

- Code reviews will include checks for adherence to Current State-Based Persistence principles.

## Pros and Cons of the Options

### Event Sourcing (eventual consistency)
https://martinfowler.com/eaaDev/EventSourcing.html

#### Positive
- Good, because it provides a complete history of changes, enabling features such as auditing, temporal queries, and the ability to reconstruct past states.
- Good, because it allows for easier implementation of complex business processes that require tracking of state changes over time.
- Good, because it can facilitate scalability and performance optimizations through event replay and projections.

#### Neutral
- Neutral, because it introduces eventual consistency, which may not be suitable for all use cases.

#### Negative
- Bad, because it introduces complexity in managing event flows and ensuring eventual consistency across components.
- Bad, because debugging and tracing issues can be more challenging due to the asynchronous nature of event processing.
- Bad, because it may require additional storage and infrastructure to manage the event store and projections.

### Current State-Based Persistence (strong consistency)

#### Positive
- Good, because it provides strong consistency guarantees, ensuring that the current state is always accurate and up-to-date.
- Good, because it simplifies the implementation of business logic related to state transitions, as each operation can directly modify the current state without needing to reconstruct it from a series of events.
- Good, because it reduces storage requirements compared to event sourcing, as only the current state needs to be stored rather than a complete history of events.

#### Negative
- Bad, because it may make it more challenging to implement features that require a complete history of changes, such as auditing or temporal queries.
- Bad, because it may require additional mechanisms to handle concurrency and ensure data integrity during state transitions.
- Bad, because it may limit the ability to analyze historical data and trends over time.
