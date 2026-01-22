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

# This decision defines the software development lifecycle approach for LicenseHub application development.

## Context and Problem Statement

The project requires fast, modern and reliable software delivery. To achieve this, a suitable software development lifecycle approach must be chosen that supports continuous integration and continuous delivery (CI/CD), encourages collaboration among team members, and allows for quick feedback and adaptation to changes.

## Decision

We choose the trunk-based development approach, because it promotes frequent integration of code changes into a shared main branch (trunk), reducing integration issues and enabling faster delivery of features and fixes. This approach also supports CI/CD practices, allowing for automated testing and deployment. The project is expected to be on the smaller scale, therefore it's better to keep things simple and avoid the overhead of managing multiple long-lived branches.

### Consequences

#### Positive
- Unnecessary complexity of long-lived feature branches is avoided, leading to fewer merge conflicts and easier code integration.
- Encourages collaboration and communication among team members, as everyone works on the same branch.
- Supports faster feedback loops through continuous integration and automated testing.

#### Negative
- Requires discipline from developers to frequently commit and integrate their changes into the trunk without errors.
- May require additional tooling and processes to manage feature toggles or flags for incomplete features.
- If something breaks in the trunk, it can affect all team members until the issue is resolved.

### Compliance
- Code reviews will ensure that changes are integrated into the trunk in a timely manner.
- CI/CD pipelines will be set up to automate testing and deployment from the trunk branch.
