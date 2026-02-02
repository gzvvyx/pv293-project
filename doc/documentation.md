# Architecture Documentation

## System Overview

LicenseHub is an e-commerce platform that enables users to purchase and download digital licenses while supporting integrations with external systems. The system manages the complete lifecycle of digital licenses, from purchase through activation to expiration management, while maintaining secure user authentication and order processing capabilities.

## Bounded Contexts

Through event storming sessions, we identified three distinct bounded contexts within the LicenseHub domain:

### 1. Customers Context
Responsible for managing user profiles, authentication, and authorization. This context handles user registration, login, password management, and user-related permissions.

### 2. Order Context
Manages the shopping experience including adding products to basket, creating orders, processing payments, and order fulfillment. This context handles the complete purchase workflow from product selection to payment completion.

### 3. License Context
Handles the creation, activation, and lifecycle management of digital licenses. This context manages license generation, activation codes, expiration tracking, and license revocation.

## Architectural Approach

### Modular Monolith with Vertical Slices

We have chosen a **Modular Monolith architecture** organized using **Vertical Slices** within each module, running over a shared relational database. Each module (Customer, Prder, License) represents a bounded context and is organized internally using vertical slices where each feature contains all layers needed for that specific functionality.

The database tables are designed to align with the bounded context boundaries while maintaining referential integrity across contexts where necessary. Each module has clear ownership of its data and exposes well-defined interfaces for inter-module communication through domain events.

#### Why This Approach?

**Modular Monolith** provides the following benefits for our team and project:
- **Simplified Operations**: Single deployment unit reduces operational complexity compared to microservices
- **Team Size**: Our small development team can work effectively within a single codebase
- **Clear Boundaries**: Modules provide separation of concerns without the overhead of distributed systems
- **Future Flexibility**: Easy migration path to microservices if individual modules need independent scaling

**Vertical Slices** complement the modular structure by:
- **Feature Alignment**: Code organization matches business capabilities rather than technical layers
- **Development Speed**: Teams can work on complete features independently
- **Reduced Coupling**: Features are isolated, minimizing impact of changes across the system
- **Easier Understanding**: Complete feature flow is visible in one place

This combination allows us to maintain clean architectural boundaries while avoiding premature distribution complexity.

## Key Architectural Decisions

### 1. Trunk-Based Development

We use trunk-based development to promote frequent integration of code changes into the main branch, reducing integration issues and enabling faster delivery.

**Key Benefits**:
- Avoids complexity of long-lived feature branches and merge conflicts
- Encourages collaboration and communication among team members
- Supports faster feedback loops through continuous integration

**Trade-offs**:
- Requires discipline to commit working code frequently
- May need feature toggles for incomplete features
- Issues in trunk can temporarily affect all developers

**Related ADR**: [0001-use-trunk-based-development.md](./adr/0001-use-trunk-based-development.md)

---

### 2. Conventional Commits

All commit messages follow the Conventional Commits format to provide consistency and enable automated tooling for changelog generation and semantic versioning.

**Key Benefits**:
- Improves clarity and consistency in commit history
- Enables automated changelog generation
- Facilitates semantic versioning

**Trade-offs**:
- Requires initial learning for team members unfamiliar with the format

**Related ADR**: [0002-use-conventional-commits.md](./adr/0002-use-conventional-commits.md)

---

### 3. Modular Monolith Architecture

The system is architected as a modular monolith with clear module boundaries corresponding to bounded contexts, deployed as a single unit.

**Key Benefits**:
- Reduces operational complexity compared to microservices
- Allows developers to work on individual modules independently
- Provides clear migration path to microservices if needed
- Suitable for small development teams

**Trade-offs**:
- Requires careful design to maintain module boundaries
- May not provide same scalability as microservices
- Requires discipline to avoid tight coupling over time

**Related ADR**: [0003-use-modular-monolith-architecture.md](./adr/0003-use-modular-monolith-architecture.md)

---

### 4. Vertical Slice Architecture

Within each module, code is organized around features (vertical slices) rather than technical layers, with each slice containing all layers needed for that feature.

**Key Benefits**:
- Improves feature development speed through independent work
- Enhances alignment with business requirements
- Makes feature flow easier to understand end-to-end
- Reduces coupling between features

**Trade-offs**:
- May lead to code duplication across slices
- Requires discipline to manage cross-cutting concerns
- Shared abstractions need careful management

**Related ADR**: [0004-use-vertical-slices-architecture.md](./adr/0004-use-vertical-slices-architecture.md)

---

### 5. Event-Driven Architecture

The system uses event-driven architecture with CQRS pattern for asynchronous communication between components and separation of read/write operations.

**Key Benefits**:
- Improves responsiveness and resilience through asynchronous communication
- Enhances extensibility by adding event handlers without modifying existing components
- Supports auditing through event capture
- Aligns with Domain-Driven Design principles

**Trade-offs**:
- Introduces complexity in managing event flows
- Debugging can be more challenging with asynchronous processing
- Requires managing eventual consistency

**Related ADR**: [0005-use-event-driven-architecture.md](./adr/0005-use-event-driven-architecture.md)

---

### 6. Domain-Driven Design

The system is designed using Domain-Driven Design principles, focusing on the core domain and fostering collaboration between developers and domain experts.

**Key Benefits**:
- Improves alignment between software and business requirements
- Promotes collaboration through ubiquitous language
- Provides structured approach to modeling complex domains
- Self-documenting through event storming

**Trade-offs**:
- Requires effort to learn and implement DDD effectively
- Needs close collaboration with domain experts

**Related ADR**: [0006-use-domain-driven-design.md](./adr/0006-use-domain-driven-design.md)

---

### 7. Current State-Based Persistence

The system uses current state-based persistence with strong consistency rather than event sourcing, storing only the current state of entities.

**Key Benefits**:
- Provides strong consistency guarantees
- Simplifies business logic implementation for state transitions
- Reduces storage requirements compared to event sourcing

**Trade-offs**:
- More challenging to implement complete audit history
- Requires additional mechanisms for concurrency control
- Limited ability to analyze historical trends

**Related ADR**: [0007-use-current-state-based-persistence.md](./adr/0007-use-current-state-based-persistence.md)

---

### 8. Containerization for Deployment

The application is containerized using Docker, providing consistent deployment environments across development, testing, and production stages.

**Key Benefits**:
- Provides consistent and isolated environment
- Facilitates scalability through container orchestration
- Simplifies deployment process
- Enables deployment anywhere (on-premises or cloud)

**Trade-offs**:
- Introduces container management complexity
- Requires additional resources and infrastructure
- Harder to debug issues within containers
- Higher resource consumption compared to native deployment

**Related ADR**: [0008-use-containerization-for-deployment.md](./adr/0008-use-containerization-for-deployment.md)

---

### 9. Relational Database

A relational database (PostgreSQL or MySQL) is used for data persistence, providing robust support for structured data and complex queries.

**Key Benefits**:
- Robust support for complex SQL queries
- Enforces data integrity through constraints and relationships
- Mature ecosystem with extensive tools and support
- Critical for managing digital licenses and transactions

**Trade-offs**:
- Requires upfront schema design
- May face scalability challenges with very large datasets
- Additional effort needed for unstructured data

**Related ADR**: [0009-use-relational-database.md](./adr/0009-use-relational-database.md)

---

### 10. Object-Relational Mapping (ORM)

Entity Framework Core is used as the ORM to provide high-level abstraction over database interactions and manage schema migrations.

**Key Benefits**:
- Speeds up development by reducing boilerplate code
- Provides schema migration management
- Includes features like caching, lazy loading, and unit of work pattern

**Trade-offs**:
- May introduce performance overhead
- Can generate less optimized queries if not used carefully
- Learning curve for developers unfamiliar with the framework

**Related ADR**: [0010-use-orm.md](./adr/0010-use-orm.md)

---

### 11. Structured Logging

Structured logging (using Serilog) is implemented to format log entries in a machine-readable way (JSON), enabling better searchability and analysis.

**Key Benefits**:
- Improves log searchability and filtering
- Enhances event correlation across distributed systems
- Facilitates integration with log management tools

**Trade-offs**:
- Introduces additional complexity in log formatting

**Related ADR**: [0011-use-structured-logging.md](./adr/0011-use-structured-logging.md)

---

### 12. Fluent Syntax for Tests

Tests are written using fluent syntax (FluentAssertions) to improve readability and expressiveness of test assertions.

**Key Benefits**:
- Improves test readability
- Enhances expressiveness of assertions
- Reduces boilerplate code in tests

**Trade-offs**:
- Learning curve for developers unfamiliar with fluent syntax
- Requires additional library
- May lead to inconsistent styles if not enforced

**Related ADR**: [0012-use-fluent-syntax-for-tests.md](./adr/0012-use-fluent-syntax-for-tests.md)

---

### 13. MediatR for In-Process Messaging

MediatR is used as the in-process messaging system to implement the mediator pattern for handling commands, queries, and events.

**Key Benefits**:
- Provides consistent way to handle commands, queries, and events
- Enables clean separation of concerns through mediator pattern
- Pipeline behaviors support cross-cutting concerns elegantly
- Excellent ASP.NET Core integration
- Widely adopted with extensive documentation

**Trade-offs**:
- Introduces additional abstraction layer
- Requires understanding of mediator pattern
- Can lead to unnecessary indirection if overused
- Lacks advanced features like retries and message routing

**Related ADR**: [0013-use-messaging-system.md](./adr/0013-use-messaging-system.md)

---

## Architecture Principles

The following principles guide architectural decisions and implementation across the LicenseHub system:

### 1. **Separation of Concerns**
Each module and vertical slice should have a single, well-defined responsibility. Cross-cutting concerns are handled through established patterns (pipeline behaviors, middleware) rather than mixed into business logic.

### 2. **Explicit Dependencies**
All dependencies between modules must be explicit and managed through well-defined interfaces. Modules communicate through domain events rather than direct method calls to maintain loose coupling.

### 3. **Domain-Centric Design**
Business logic and domain rules are central to the architecture. Technical concerns (persistence, infrastructure) are secondary and organized around the domain model.

### 4. **Specification Patters**
Specification pattern is a pattern that allows us to encapsulate some piece of domain knowledge into a single unit - specification - and reuse it in different parts of the code base.

### 5. **Consistency Within Boundaries**
Strong consistency is maintained within bounded contexts, while eventual consistency is acceptable across bounded contexts through domain events.

### 6. **Test-Driven Quality**
All business logic must be testable in isolation. Architecture supports testing at multiple levels (unit, integration, end-to-end) using fluent assertion syntax.

### 7. **Observable Systems**
Structured logging and monitoring are first-class concerns. All significant operations emit structured logs that enable effective debugging and system health monitoring.

### 7. **Evolutionary Architecture**
The modular monolith provides a clear migration path to microservices if needed. Architectural decisions support refactoring and evolution without major rewrites.

### 9. **Simplicity First**
Choose the simplest solution that meets current requirements. Avoid premature optimization and over-engineering. The architecture should support the team's size and capabilities.

### 10. **Convention Over Configuration**
Establish clear conventions (commit messages, code organization, naming) and enforce them through automation where possible to reduce cognitive load.

### 11. **Fail Fast, Recover Gracefully**
Detect errors as early as possible in the development cycle. Use validation, automated testing, and CI/CD to catch issues before production. In production, implement proper error handling and logging for quick recovery.

---

## Inter-Module Communication

Modules communicate through:

1. **Domain Events** (asynchronous): Published through MediatR when state changes need to propagate
2. **Shared Database** (with clear ownership): Each module owns its tables, foreign keys used only where necessary

---

## Security Considerations

- **Authentication**: JWT-based authentication managed by Users module
- **Authorization**: Role-based access control (RBAC) enforced at API endpoints
- **Data Protection**: Sensitive data encrypted at rest and in transit
- **SQL Injection**: Prevented through ORM parameterized queries
- **Input Validation**: All input validated using FluentValidation

---

## Performance Considerations

- **Caching**: Application-level caching for frequently accessed data
- **Database Indexing**: Strategic indexes on frequently queried columns
- **Asynchronous Processing**: Long-running operations handled via domain events
- **Query Optimization**: EF Core query optimization and monitoring
