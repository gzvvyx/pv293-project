---
status: accepted
date: 2026-01-23
decision-makers:
  - Lukáš Podvojský
  - Timotej Kopáč
  - Andrej Nešpor
consulted:
informed:
---

# This decision defines the use of MediatR as the in-process messaging system for the project.

## Context and Problem Statement

The project requires an in-process messaging system to implement the mediator pattern for handling commands, queries, and events within the application. This helps decouple application logic, enables clean separation between different parts of the system, and provides a consistent way to handle cross-cutting concerns. We need to choose between different messaging libraries that support this pattern in .NET applications.

## Considered Options

- MediatR
- Wolverine
- Brighter
- No messaging library (manual implementation)

## Decision

We choose MediatR, because it is a lightweight, well-established library with a simple API that provides exactly what we need for implementing the mediator pattern without unnecessary complexity. MediatR has excellent community support, extensive documentation, and integrates seamlessly with ASP.NET Core dependency injection. Its pipeline behavior feature allows us to implement cross-cutting concerns (validation, logging, transaction management) in a clean and maintainable way. The library is mature, stable, and widely adopted in the .NET community, which means our team can easily find examples, resources, and experienced developers familiar with it.

### Consequences

#### Positive
- Good, because it provides a simple and consistent way to handle commands, queries, and events throughout the application.
- Good, because it enables clean separation of concerns through the mediator pattern, reducing coupling between components.
- Good, because pipeline behaviors allow for elegant implementation of cross-cutting concerns like validation, logging, and transaction management.
- Good, because it has excellent integration with ASP.NET Core dependency injection and minimal configuration requirements.
- Good, because it is widely adopted with extensive documentation, examples, and community support.
- Good, because it is lightweight and focused, adding minimal overhead to the application.

#### Negative
- Bad, because it introduces an additional abstraction layer that may seem unnecessary for simple operations.
- Bad, because it requires developers to understand the mediator pattern and how to use it effectively.
- Bad, because overuse can lead to indirection that makes code harder to follow and debug.
- Bad, because it lacks advanced features like message routing, retries, and dead letter queues that some other libraries provide.

### Compliance

- Code reviews will include checks that commands, queries, and events are properly implemented using MediatR handlers.
- Architecture tests can verify that controllers and services use MediatR instead of directly calling business logic.
- Code guidelines will be established for when to use MediatR versus direct method calls to avoid overuse.

## Pros and Cons of the Options

### MediatR
- https://github.com/jbogard/MediatR

#### Positive
- Good, because it is simple, lightweight, and focused on doing one thing well.
- Good, because it has excellent documentation and widespread community adoption.
- Good, because pipeline behaviors provide a clean way to implement cross-cutting concerns.
- Good, because it integrates seamlessly with ASP.NET Core dependency injection.
- Good, because it is mature and stable with a proven track record in production applications.
- Good, because it has minimal learning curve for developers familiar with the mediator pattern.

#### Negative
- Bad, because it is limited to in-process messaging and doesn't support distributed scenarios out of the box.
- Bad, because it lacks advanced features like message routing, retries, and scheduling.
- Bad, because it can be overused, leading to unnecessary indirection for simple operations.

### Wolverine
- https://wolverine.netlify.app/

#### Positive
- Good, because it provides advanced features like message routing, retries, scheduled messages, and saga support.
- Good, because it supports both in-process and distributed messaging scenarios.
- Good, because it has built-in support for transactional outbox pattern and message persistence.
- Good, because it offers better performance through compiled message handlers.
- Good, because it provides more sophisticated error handling and compensation mechanisms.

#### Negative
- Bad, because it is more complex and has a steeper learning curve compared to MediatR.
- Bad, because it is a newer library with a smaller community and less extensive documentation.
- Bad, because it may be overkill for our current needs, providing features we don't require.
- Bad, because fewer developers are familiar with it, making it harder to onboard new team members.
- Bad, because it requires more configuration and setup compared to MediatR.

### Brighter
- https://www.goparamore.io/

#### Positive
- Good, because it supports both in-process and external message brokers (RabbitMQ, Kafka, etc.).
- Good, because it implements the command processor pattern with support for policies like retry, circuit breaker, and timeout.
- Good, because it provides good separation between in-process and out-of-process messaging.
- Good, because it has built-in support for the outbox pattern and distributed transactions.

#### Negative
- Bad, because it has a steeper learning curve and requires understanding of multiple patterns.
- Bad, because it has less community adoption and documentation compared to MediatR.
- Bad, because it may introduce unnecessary complexity for an in-process only messaging scenario.
- Bad, because it requires more configuration and infrastructure setup.

### No messaging library (manual implementation)
#### Positive
- Good, because it avoids introducing external dependencies.
- Good, because it provides complete control over the implementation.
- Good, because it may be simpler for very small projects with minimal messaging needs.
- Good, because there is no learning curve for external libraries.

#### Negative
- Bad, because it requires writing and maintaining boilerplate code for handler registration and dispatch.
- Bad, because implementing cross-cutting concerns consistently becomes more difficult.
- Bad, because it lacks standardization, making the codebase harder to understand for new developers.
- Bad, because it may lead to inconsistent patterns across different parts of the application.
- Bad, because we would need to reinvent solutions for problems that messaging libraries have already solved.