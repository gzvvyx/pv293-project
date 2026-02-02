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
# This decision defines the use of modular monolith architecture for the project.
## Context and Problem Statement
The project requires a scalable and maintainable architecture that allows for clear separation of concerns while avoiding the complexity of microservices. A modular monolith architecture can provide the benefits of modularity and separation of concerns within a single codebase, making it easier to manage and deploy.
## Considered Options
- Microservices architecture
- Modular monolith architecture
- Traditional monolith architecture
## Decision
We choose the modular monolith architecture, because it allows for clear separation of concerns through well-defined modules while keeping the deployment and operational complexity low. This architecture enables easier refactoring and maintenance compared to a traditional monolith, while avoiding the overhead associated with microservices, such as inter-service communication and distributed data management. Our development team consists of a small number of developers, making the modular monolith a suitable choice.
### Consequences
#### Positive
- Good, because it improves maintainability and scalability by allowing developers to work on individual modules without affecting the entire system.
- Good, because it reduces operational complexity compared to microservices, as there is no need for managing multiple services, inter-service communication, or distributed data management.
- Good, because it facilitates easier refactoring and future extraction of modules into microservices if needed.
#### Negative
- Bad, because it may require careful design and planning to ensure that modules are well-defined and do not become tightly coupled.
- Bad, because it may not provide the same level of scalability and fault isolation as a microservices architecture.
### Compliance
- Code reviews will include checks for adherence to module boundaries and proper separation of concerns.
- Architecture tests can be integrated into the CI/CD pipeline to enforce that modules do not have inappropriate dependencies on each other's internal implementations.
- Regular architecture reviews to ensure modules remain loosely coupled and maintainable.
## Pros and Cons of the Options
### Microservices architecture
- https://microservices.io/
#### Positive
- Good, because it allows for independent deployment and scaling of services.
- Good, because it provides fault isolation between services.
- Good, because it enables the use of different technologies for different services.
- Good, because it can handle a large development team by allowing parallel work on different services.
#### Negative
- Bad, because it introduces significant operational complexity, including service discovery, load balancing, and inter-service communication.
- Bad, because it requires managing distributed data, which can lead to consistency issues.
- Bad, because it may lead to increased latency due to network calls between services.
- Bad, because it requires more infrastructure and DevOps expertise to manage effectively.
- Bad, because debugging and troubleshooting across multiple services can be challenging.
### Modular monolith architecture
- https://github.com/kgrzybek/modular-monolith-with-ddd
#### Positive
- Good, because it improves maintainability and scalability by allowing developers to work on individual modules without affecting the entire system.
- Good, because it reduces operational complexity compared to microservices, as there is no need for managing multiple services, inter-service communication, or distributed data management.
- Good, because it facilitates easier refactoring and future extraction of modules into microservices if needed.
- Good, because it provides a clear migration path if the system needs to scale beyond a monolith in the future.
- Good, because it enables faster development compared to microservices, as developers can work within a single codebase.
#### Negative
- Bad, because it may require careful design and planning to ensure that modules are well-defined and do not become tightly coupled.
- Bad, because it may not provide the same level of scalability and fault isolation as a microservices architecture.
- Bad, because it requires discipline to maintain module boundaries and avoid creating a tightly coupled traditional monolith over time.
### Traditional monolith architecture
- https://www.ibm.com/think/topics/monolithic-architecture
#### Positive
- Good, because it is simple to develop, test, and deploy as a single unit.
- Good, because it has low operational complexity with only one application to manage.
- Good, because it provides better performance for internal operations as there are no network calls between components.
- Good, because it is easier to implement transactions and maintain data consistency.
- Good, because it requires fewer infrastructure resources and is cheaper to host and operate.
- Good, because it is suitable for small teams and projects with limited complexity.
#### Negative
- Bad, because it lacks clear boundaries between different parts of the application, leading to tight coupling.
- Bad, because it becomes increasingly difficult to maintain and understand as the codebase grows.
- Bad, because it makes it harder to scale specific parts of the application independently.
- Bad, because the entire application must be redeployed even for small changes.
- Bad, because it can lead to longer build and deployment times as the application grows.
- Bad, because it makes it difficult to adopt new technologies, as the entire application is typically built with a single technology stack.
- Bad, because different teams cannot work independently on different parts of the system without conflicts.