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

# This decision defines the convention for commit messages used in this project.

## Context and Problem Statement

As project grows, having a consistent and clear commit message format becomes essential for maintaining code quality and facilitating collaboration.

## Decision

We choose the "Conventional Commits" format, because it provides a standardized way to structure commit messages, making it easier to understand the history and purpose of changes. Also it is widely adopted in the industry, which means that many developers are already familiar with it.

### Consequences

#### Positive
- It improves clarity and consistency in commit messages, making it easier for team members to understand the purpose of changes and facilitating automated tooling (e.g., changelog generation, semantic versioning).

#### Negative
- It may require some initial learning and adjustment for team members who are not familiar with the Conventional Commits format.

### Compliance

- Code reviews will include checks for adherence to the Conventional Commits format.
- Automated tools can be integrated into the CI/CD pipeline to enforce compliance with the commit message conventions.
