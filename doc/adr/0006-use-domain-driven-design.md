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

# This decision defines the use of Domain-Driven Design for the project.

## Context and Problem Statement

The project involves complex business logic and requirements that are subject to change. To effectively manage this complexity and ensure that the software aligns with business needs, a design approach that emphasizes collaboration between technical and domain experts is necessary. Project documentation needs to be clear and reflect the domain accurately to facilitate understanding and communication among stakeholders.

## Considered Options

- Domain-Driven Design (DDD)
- CRUD-driven design (Database-first approach)

## Decision

We choose Domain-Driven Design (DDD), because it provides a structured approach to modeling complex domains, allowing for better alignment between the software and business requirements. DDD emphasizes collaboration between developers and domain experts, fostering a shared understanding of the domain and facilitating communication.

### Consequences

#### Positive
- Good, because it improves the alignment between the software and business requirements by focusing on the core domain and its complexities.
- Good, because it promotes collaboration and communication between developers and domain experts, leading to a shared understanding of the domain.
- Good, because it provides a structured approach to modeling complex domains, making it easier to manage and evolve the software over time.
- Good, because it encourages the use of ubiquitous language, reducing misunderstandings and improving clarity in communication.
- Good, because it is self documenting with event storming.

#### Negative
- Bad, because it may require additional effort and time to learn and implement DDD principles effectively.
- Bad, because it may require close collaboration with domain experts, which can be challenging to coordinate.

### Compliance

- Code reviews will include checks for adherence to DDD principles.
- Meetings with domain experts will be scheduled regularly to ensure alignment with business requirements.
- Event storming sessions will be conducted to facilitate domain modeling and understanding.

## Pros and Cons of the Options

### CRUD-driven design (Database-first approach)

#### Positive
- Good, because it is simpler to implement and understand, as it focuses on basic Create, Read, Update, and Delete operations.
- Good, because it can be faster to develop for simple applications with straightforward data requirements.

#### Negative
- Bad, because it may lead to a lack of alignment between the software and business requirements, as it focuses primarily on data storage rather than domain complexities.
- Bad, because it may result in poor maintainability and scalability as the application grows and business requirements evolve.
- Bad, because it can lead to misunderstandings and miscommunication between developers and domain experts due to the lack of a shared understanding of the domain.

### Domain-Driven Design (DDD)

#### Positive
- Good, because it improves the alignment between the software and business requirements by focusing on the core domain and its complexities.
- Good, because it promotes collaboration and communication between developers and domain experts, leading to a shared understanding of the domain.
- Good, because it provides a structured approach to modeling complex domains, making it easier to manage and evolve the software over time.
- Good, because it encourages the use of ubiquitous language, reducing misunderstandings and improving clarity in communication.
- Good, because it is self documenting with event storming.

#### Negative
- Bad, because it may require additional effort and time to learn and implement DDD principles effectively.
- Bad, because it may require close collaboration with domain experts, which can be challenging to coordinate.
- Bad, because it may introduce additional complexity compared to simpler design approaches, especially for smaller projects.

