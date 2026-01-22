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
- It improves maintainability and scalability by allowing developers to work on individual modules without affecting the entire system.
- It reduces operational complexity compared to microservices, as there is no need for managing multiple services, inter-service communication, or distributed data management.
- It facilitates easier refactoring and future extraction of modules into microservices if needed.

#### Negative
- It may require careful design and planning to ensure that modules are well-defined and do not become tightly coupled.
- It may not provide the same level of scalability and fault isolation as a microservices architecture.

### Compliance

- Code reviews will include checks for adherence to the Conventional Commits format.
- Automated tools can be integrated into the CI/CD pipeline to enforce compliance with the commit message conventions.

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

### Modular monolith architecture

- https://github.com/kgrzybek/modular-monolith-with-ddd

#### Positive
- Good, because it improves maintainability and scalability by allowing developers to work on individual modules without affecting the entire system.
- Good, because it reduces operational complexity compared to microservices, as there is no need for managing multiple services, inter-service communication, or distributed data management.
- Good, because it facilitates easier refactoring and future extraction of modules into microservices if needed.

#### Negative
- Bad, because it may require careful design and planning to ensure that modules are well-defined and do not become tightly coupled.
- Bad, because it may not provide the same level of scalability and fault isolation as a microservices architecture.

### Traditional monolith architecture

- https://www.ibm.com/think/topics/monolithic-architecture

#### Positive
- ...

#### Negative
- ...
