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

# This decision defines the use of fluent syntaxfor tests for the project.

## Context and Problem Statement

The project must decide on a testing style that ensures tests are readable, maintainable, and expressive. The choice between fluent syntax and traditional assertion styles will impact how easily developers can understand and write tests, as well as how effectively tests communicate the intent of the code being tested.

## Considered Options

- Traditional assertion style
- Fluent syntax for tests

## Decision

We choose fluent syntax for tests, because it provides a more readable and expressive way to write tests. Fluent syntax allows developers to chain assertions in a way that closely resembles natural language, making it easier to understand the intent of the test at a glance. This approach enhances maintainability by reducing boilerplate code and improving the clarity of test cases.

### Consequences

#### Positive
- Good, because it improves the readability of tests.
- Good, because it enhances the expressiveness of test assertions.
- Good, because it reduces boilerplate code in test cases.

#### Negative
- Bad, because it may introduce a learning curve for developers unfamiliar with fluent syntax.
- Bad, because it may require additional libraries or frameworks to support fluent syntax.
- Bad, because it may lead to inconsistent test styles if not enforced across the team.

### Compliance

- Code reviews will ensure that tests adhere to the fluent syntax style.
- Testing frameworks that support fluent syntax (e.g., FluentAssertions for .NET) will be used throughout the project.
- Team members will be encouraged to follow best practices for writing fluent syntax tests.

## Pros and Cons of the Options

### Fluent syntax for tests
https://fluentassertions.com/

#### Positive
- Good, because it improves the readability of tests.
- Good, because it enhances the expressiveness of test assertions.
- Good, because it reduces boilerplate code in test cases.

#### Negative
- Bad, because it may introduce a learning curve for developers unfamiliar with fluent syntax.
- Bad, because it may require additional libraries or frameworks to support fluent syntax.
- Bad, because it may lead to inconsistent test styles if not enforced across the team.

### Traditional assertion style
https://learn.microsoft.com/en-us/visualstudio/test/walkthrough-creating-and-running-unit-tests-for-managed-code?view=visualstudio#to-create-a-test-method

#### Positive
- Good, because it is widely understood and used in many projects.
- Good, because it does not require additional libraries or frameworks.
- Good, because it provides a straightforward way to write assertions.

#### Negative
- Bad, because it may lead to less readable and less expressive tests.
- Bad, because it can result in more boilerplate code in test cases.
- Bad, because it may make it harder to understand the intent of the test at a glance.
