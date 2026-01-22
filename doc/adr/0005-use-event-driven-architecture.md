---
status: accepted
date: 2026-01-21
decision-makers:
  - Lukáš Podvojský
  - Timotej Kopáč
  - Andrej Nešpor
consulted:
informed:
---

# This decision defines the use of event driven architecture and CQRS pattern for the project.

## Context and Problem Statement

An event-driven architecture can facilitate asynchronous communication between components, improving responsiveness and resilience to failures. It allows for better extensibility without the need to modify other modules. Additionally, it can enhance maintainability by decoupling components. CQRS pattern complements event-driven architecture by separating read and write operations, allowing for optimized data models for each operation type. This separation can lead to improved performance, scalability, and maintainability of the system.

## Considered Options

- Synchronous architecture
- Event-Driven architecture

## Decision

We choose the event-driven architecture, because it allows for asynchronous communication between components, improving responsiveness and resilience to failures. This architecture also adheres to principles of DDD.

### Consequences

#### Positive
- Good, because it improves responsiveness and resilience to failures by allowing components to operate independently and handle events asynchronously.
- Good, because it enhances extensibility by enabling the addition of new event handlers without modifying existing components.
- Good, because CQRS pattern allows for optimized data models for read and write operations, leading to improved performance and scalability.
- Good, because if there is a need for logging user interactions or actions for auditing purposes, an event-driven architecture can facilitate this by capturing events related to user actions and storing them in a separate logging or auditing system.

#### Negative
- Bad, because it introduces complexity in managing event flows and ensuring eventual consistency across components.
- Bad, because debugging and tracing issues can be more challenging due to the asynchronous nature of event processing.
- Bad, because CQRS pattern may lead to increased complexity in data management and synchronization between read and write models.

### Compliance

- Code reviews will include checks for adherence to the event-driven architecture principles.
- Architecture tests can be written and integrated into the CI/CD pipeline to enforce compliance with the architectural decisions.
- Mediatr or similar libraries can be used to facilitate the implementation of the event-driven architecture and CQRS pattern.

## Pros and Cons of the Options

### Synchronous architecture
https://learn.microsoft.com/en-us/azure/architecture/antipatterns/synchronous-io/

#### Positive
- Good, because it is simpler to implement and understand, as components communicate directly with each other.
- Good, because it provides immediate feedback and results from operations, making it easier to handle errors and exceptions.
- Good, because it can be easier to debug and trace issues due to the direct communication between components.

#### Negative
- Bad, because it can lead to tight coupling between components, making it harder to change or replace components.
- Bad, because it may result in reduced responsiveness and resilience to failures, as components are dependent on each other for communication.
- Bad, because it is slower and less scalable, as synchronous calls can create bottlenecks in the system.

### Event-Driven architecture
https://martinfowler.com/articles/201701-event-driven.html

#### Positive
- Good, because it allows for asynchronous communication between components, improving responsiveness and resilience to failures.
- Good, because it enhances extensibility by enabling the addition of new event handlers without modifying existing components.
- Good, because CQRS pattern allows for optimized data models for read and write operations, leading to improved performance and scalability.

#### Negative
- Bad, because it introduces complexity in managing event flows and ensuring eventual consistency across components.
- Bad, because debugging and tracing issues can be more challenging due to the asynchronous nature of event processing.
- Bad, because CQRS pattern may lead to increased complexity in data management and synchronization between read and write models.
