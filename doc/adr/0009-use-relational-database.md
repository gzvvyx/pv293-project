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

# This decision defines the use of a relational database for the project.

## Context and Problem Statement

The project requires a reliable and efficient way to store, manage, and query structured data related to digital licenses, users, and transactions. The chosen database solution must support complex queries, ensure data integrity, and provide scalability as the application grows.

## Considered Options

- Document-oriented database (e.g., MongoDB, CouchDB)
- Relational database (e.g., PostgreSQL, MySQL)

## Decision

We choose a relational database, because it provides robust support for structured data and complex queries through SQL. Relational databases enforce data integrity through constraints and relationships, which is crucial for managing digital licenses and transactions. Additionally, relational databases are widely adopted and have a mature ecosystem, making it easier to find resources and support.

### Consequences

#### Positive
- Good, because it provides robust support for structured data and complex queries through SQL.
- Good, because it enforces data integrity through constraints and relationships, ensuring the accuracy and consistency of digital license and transaction data.
- Good, because it has a mature ecosystem with extensive tools, libraries, and community support, facilitating development and maintenance.

#### Negative
- Bad, because it may require more upfront schema design and planning compared to schema-less databases.
- Bad, because it may face scalability challenges with very large datasets or high write loads, although modern relational databases have made significant improvements in this area.
- Bad, because it may require additional effort to handle unstructured or semi-structured data compared to document-oriented databases.

### Compliance

- Database schema needs to be created and approved as part of the development process.
- Regular database backups and maintenance procedures will be established to ensure data integrity and availability.
- Performance monitoring and optimization practices will be implemented to maintain efficient database operations.

## Pros and Cons of the Options

### Document-oriented database (e.g., MongoDB, CouchDB)
https://www.mongodb.com/resources/basics/databases/document-databases

#### Positive
- Good, because it offers flexibility in handling unstructured or semi-structured data without a fixed schema.
- Good, because it can scale horizontally more easily for certain types of workloads.
- Good, because it allows for rapid development and iteration due to its schema-less nature.

#### Negative
- Bad, because it may lack robust support for complex queries and joins compared to relational databases.
- Bad, because it may not enforce data integrity as strictly as relational databases, potentially leading to inconsistencies.
- Bad, because it may have a less mature ecosystem and fewer tools for certain use cases compared to relational databases.
- Bad, because it may lead to challenges in maintaining relationships between different data entities, which is crucial for managing digital licenses and transactions.
- Bad, because it may introduce data duplication and redundancy, leading to increased storage requirements and potential inconsistencies.

### Relational database (e.g., PostgreSQL, MySQL)
https://www.ibm.com/think/topics/relational-databases

#### Positive
- Good, because it provides robust support for structured data and complex queries through SQL.
- Good, because it enforces data integrity through constraints and relationships, ensuring the accuracy and consistency of digital license and transaction data.
- Good, because it has a mature ecosystem with extensive tools, libraries, and community support, facilitating development and maintenance.

#### Negative
- Bad, because it may require more upfront schema design and planning compared to schema-less databases.
- Bad, because it may face scalability challenges with very large datasets or high write loads, although modern relational databases have made significant improvements in this area.
- Bad, because it may require additional effort to handle unstructured or semi-structured data compared to document-oriented databases.
- Bad, because it may lead to complex joins and queries that can impact performance if not optimized properly.
