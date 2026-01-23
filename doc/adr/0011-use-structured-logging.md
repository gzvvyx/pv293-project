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

# This decision defines the use of structured logging for the project.

## Context and Problem Statement

The project must decide on a logging strategy that ensures effective monitoring, debugging, and analysis of application behavior. The choice between structured and unstructured logging will impact how easily log data can be searched, filtered, and analyzed, especially in complex systems or when using log management tools.

## Considered Options

- Unstructured logging
- Structured logging

## Decision

We choose structured logging, because it allows log entries to be formatted in a consistent and machine-readable way (e.g., JSON). This makes it easier to search, filter, and analyze logs using log management tools. Structured logging enhances the ability to correlate events across distributed systems, improving debugging and monitoring capabilities.

### Consequences

#### Positive
- Good, because it improves log searchability and filtering.
- Good, because it enhances the ability to correlate events across distributed systems.
- Good, because it facilitates integration with log management and analysis tools.

#### Negative
- Bad, because it may introduce additional complexity in log formatting and management.

### Compliance

- Code reviews will ensure that logging practices adhere to structured logging standards.
- Serilog (or another structured logging library) will be used to implement structured logging throughout the application.

## Pros and Cons of the Options

### Structured logging
https://www.milanjovanovic.tech/blog/structured-logging-in-asp-net-core-with-serilog

#### Positive
- Good, because it improves log searchability and filtering.
- Good, because it enhances the ability to correlate events across distributed systems.
- Good, because it facilitates integration with log management and analysis tools.

#### Negative
- Bad, because it may introduce additional complexity in log formatting and management.

### Unstructured logging
https://blog.longbui.net/unstructured-and-structured-logging#what-is-unstructured-logging

#### Positive
- Good, because it is simple to implement and requires minimal setup.
- Good, because it allows for quick logging without worrying about format.
- Good, because it is easy to read for humans in simple scenarios.

#### Negative
- Bad, because it makes log searchability and filtering more difficult.
- Bad, because it complicates correlating events across distributed systems.
- Bad, because it hinders integration with log management and analysis tools.

