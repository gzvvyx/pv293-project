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

# This decision defines the use of Vertical Slice Architecture for the project.

## Context and Problem Statement

The project requires an architecture that allows for rapid feature development, clear alignment with business requirements, and the ability to work on features independently without affecting other parts of the system. Vertical Slice Architecture provides a structured approach to organizing code around features or use cases rather than technical layers, promoting better alignment with business requirements and facilitating easier maintenance and evolution of individual features over time.

## Considered Options

- N-Layer architecture (e.g., presentation, business logic, data access)
- CLEAN architecture
- Vertical Slice Architecture

## Decision

We choose the Vertical Slice Architecture, because it organizes code around features or use cases, promoting better alignment with business requirements and enabling teams to work on individual features independently. This architecture minimizes coupling between features, allowing for faster development cycles and easier maintenance of specific functionality. Each vertical slice contains all the layers needed for that feature (UI, business logic, data access), which makes it easier to understand the complete flow of a feature from end to end. This approach also allows different features to evolve independently and use different technical approaches when appropriate, providing flexibility without forcing architectural consistency across unrelated features.

### Consequences

#### Positive
- Good, because it improves feature development speed by allowing developers to work on complete features independently without coordinating changes across multiple layers.
- Good, because it enhances alignment with business requirements by organizing code around business capabilities rather than technical concerns.
- Good, because it makes it easier to understand the complete flow of a feature from end to end, as all related code is co-located.
- Good, because it reduces coupling between features, making it easier to modify or remove features without impacting others.
- Good, because it allows different features to use different technical approaches when appropriate, providing flexibility without forcing unnecessary consistency.

#### Negative
- Bad, because it may lead to code duplication across different slices when similar functionality is needed.
- Bad, because it can be challenging to manage cross-cutting concerns that span multiple slices (e.g., authentication, logging, error handling).
- Bad, because it requires discipline to avoid creating dependencies between slices that undermine the architecture's benefits.
- Bad, because shared abstractions and utilities need careful management to avoid becoming a dumping ground for miscellaneous code.

### Compliance

- Code reviews will include checks for adherence to the Vertical Slice Architecture principles, ensuring features remain independent.
- Architecture tests can be written and integrated into the CI/CD pipeline to enforce that slices don't have inappropriate dependencies on each other.
- Regular architecture reviews to ensure cross-cutting concerns are handled consistently without creating tight coupling between slices.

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
- Bad, because changes to a feature often require modifications across multiple layers, increasing coordination overhead.

### CLEAN architecture
https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures#clean-architecture

#### Positive
- Good, because it improves maintainability and scalability by allowing developers to work on individual layers without affecting the entire system.
- Good, because it enhances testability by enabling isolated testing of individual layers and components.
- Good, because it supports flexibility and adaptability to changing requirements through well-defined boundaries.
- Good, because it promotes separation of concerns and inversion of control, leading to a more modular and decoupled codebase.

#### Negative
- Bad, because it may require careful design and planning to ensure that layers are well-defined and do not become tightly coupled.
- Bad, because it may require additional effort to set up proper dependency management and inversion of control mechanisms.
- Bad, because it may introduce more complexity compared to simpler architectures, especially for smaller projects.
- Bad, because changes to a feature require navigating through multiple layers, which can slow down development.

### Vertical Slice Architecture
https://www.milanjovanovic.tech/blog/vertical-slice-architecture

#### Positive
- Good, because it organizes code around features or use cases, promoting better alignment with business requirements.
- Good, because it improves maintainability by isolating changes to specific features without affecting others.
- Good, because it makes it easier to understand the complete flow of a feature from end to end, as all related code is co-located.
- Good, because it enables faster feature development by allowing teams to work independently on different features.
- Good, because it reduces coupling between features, making the system more flexible and easier to modify.
- Good, because it allows different features to use different technical approaches when appropriate.

#### Negative
- Bad, because it may lead to code duplication across different slices when similar functionality is needed.
- Bad, because it can be challenging to manage cross-cutting concerns that span multiple slices.
- Bad, because it requires discipline to maintain proper boundaries between slices and avoid creating dependencies.
- Bad, because shared abstractions need careful management to avoid becoming overly complex or creating hidden coupling.