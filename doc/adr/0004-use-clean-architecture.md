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

# This decision defines the use of CLEAN architecture for the project.

## Context and Problem Statement

The project requires a scalable and maintainable architecture that allows for clear separation of concerns, testability, and flexibility to adapt to changing requirements. CLEAN architecture provides a structured approach to organizing code into layers, promoting independence between components and facilitating easier maintenance and evolution of the system over time.

## Considered Options

- N-Layer architecture (e.g., presentation, business logic, data access)
- Vertical slice architecture
- CLEAN architecture

## Decision
We choose the CLEAN architecture, because it provides a clear separation of concerns through well-defined layers, promoting independence between components and inversion of control. This architecture enhances testability by allowing for isolated testing of individual layers and components. Additionally, CLEAN architecture supports flexibility and adaptability to changing requirements, as changes in one layer have minimal impact on others. This makes it easier to maintain and evolve the system over time. If we would want to change the implementation details (e.g., switch database, change UI framework), we can do so with minimal impact on the core business logic.

### Consequences

#### Positive
- Good, because it improves maintainability and scalability by allowing developers to work on individual layers without affecting the entire system.
- Good, because it enhances testability by enabling isolated testing of individual layers and components.
- Good, because it supports flexibility and adaptability to changing requirements, making it easier to maintain and evolve the system over time.
- Good, because it promotes separation of concerns and inversion of control, leading to a more modular and decoupled codebase.

#### Negative
- Bad, because it may require careful design and planning to ensure that layers are well-defined and do not become tightly coupled.
- Bad, because it may require additional effort to set up proper dependency management and inversion of control mechanisms.
- Bad, because it may introduce more complexity compared to simpler architectures, especially for smaller projects.

### Compliance

- Code reviews will include checks for adherence to the CLEAN architecture principles.
- Architecture tests can be written and integrated into the CI/CD pipeline to enforce compliance with the architectural decisions.

## Pros and Cons of the Options

### N-Layer architecture
https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures#traditional-n-layer-architecture-applications

#### Positive
- Good, because it provides a straightforward separation of concerns into distinct layers.
- Good, because it is widely understood and adopted in the industry.
- Good, because less abstraction and less overhead.
- Good, because it is easier to implement for smaller projects.

#### Negative
- Bad, because it can lead to tight coupling between layers, making it harder to change or replace components.
- Bad, because it may not provide sufficient flexibility to adapt to changing requirements.
- Bad, because it can lead to challenges in testability, as layers may depend on each other.

### Vertical slice architecture
https://www.milanjovanovic.tech/blog/vertical-slice-architecture

#### Positive
- Good, because it organizes code around features or use cases, promoting better alignment with business requirements.
- Good, because it can improve maintainability by isolating changes to specific features.
- Good, because it is easier to understand the flow of a specific feature from end to end.

#### Negative
- Bad, because it may lead to duplication of code across different slices.
- Bad, because it can be challenging to manage cross-cutting concerns that span multiple slices.
- Bad, because it may require more effort to set up and maintain compared to traditional architectures.

### CLEAN architecture
https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures#clean-architecture

#### Positive
- Good, because it improves maintainability and scalability by allowing developers to work on individual layers without affecting the entire system.
- Good, because it enhances testability by enabling isolated testing of individual layers and components.
- Good, because it supports flexibility and adaptability to changing requirements, making it easier to maintain and evolve the system over time.
- Good, because it promotes separation of concerns and inversion of control, leading to a more modular and decoupled codebase.

#### Negative
- Bad, because it may require careful design and planning to ensure that layers are well-defined and do not become tightly coupled.
- Bad, because it may require additional effort to set up proper dependency management and inversion of control mechanisms.
- Bad, because it may introduce more complexity compared to simpler architectures, especially for smaller projects.
