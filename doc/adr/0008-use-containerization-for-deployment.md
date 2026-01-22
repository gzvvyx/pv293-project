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

# This decision defines the use of containerization for the project.

## Context and Problem Statement

The project requires a consistent and portable deployment environment to ensure that the application runs reliably across different stages of development, testing, and production. Final application should be easy to deploy anywhere, whether on-premises or in the cloud, and should support scalability and maintainability.

## Considered Options

- Containerization (e.g., Docker / Kubernetes)
- Deployment as executable on specific VM/OS
- Library-based deployment (e.g., DLL)

## Decision

We choose containerization, because it provides a consistent and isolated environment for the application, ensuring that it runs the same way regardless of where it is deployed. Containerization also facilitates scalability, as containers can be easily replicated and managed using orchestration tools like Kubernetes. Additionally, containers simplify the deployment process, allowing for faster and more reliable releases.

### Consequences

#### Positive
- Good, because it provides a consistent and isolated environment for the application, ensuring that it runs the same way regardless of where it is deployed.
- Good, because it facilitates scalability, as containers can be easily replicated and managed using orchestration tools like Kubernetes.
- Good, because it simplifies the deployment process, allowing for faster and more reliable releases.

#### Negative
- Bad, because it introduces additional complexity in terms of container management and orchestration.
- Bad, because it may require additional resources and infrastructure to support containerization and orchestration tools.
- Bad, because it's harder to debug issues that arise within containers compared to traditional deployments.
- Bad, because it consumes more system resources and therefore costs more to operate compared to running applications directly on the host OS.

### Compliance

- Code reviews will include checks for proper containerization practices and adherence to best practices for building and managing containers.
- Automated tools can be integrated into the CI/CD pipeline to enforce compliance with containerization standards and practices.
- Configuration files for container orchestration (e.g., Dockerfile or Kubernetes manifests) will be version-controlled and reviewed as part of the deployment process.

## Pros and Cons of the Options

### Containerization (e.g., Docker / Kubernetes)
https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/

#### Positive
- Good, because it provides a consistent and isolated environment for the application, ensuring that it runs the same way regardless of where it is deployed.
- Good, because it facilitates scalability, as containers can be easily replicated and managed using orchestration tools like Kubernetes.
- Good, because it simplifies the deployment process, allowing for faster and more reliable releases.

#### Negative
- Bad, because it introduces additional complexity in terms of container management and orchestration.
- Bad, because it may require additional resources and infrastructure to support containerization and orchestration tools.
- Bad, because it's harder to debug issues that arise within containers compared to traditional deployments.
- Bad, because it consumes more system resources and therefore costs more to operate compared to running applications directly on the host OS.

### Deployment as executable on specific VM/OS
https://learn.microsoft.com/en-us/dotnet/core/deploying/

#### Positive
- Good, because it is straightforward to implement and understand, as the application runs directly on the host OS.
- Good, because it may have lower resource overhead compared to containerized deployments.
- Good, because it can be easier to debug issues that arise, as the application runs directly on the host OS.

#### Negative
- Bad, because it may lead to inconsistencies between different deployment environments, making it harder to ensure that the application runs reliably across different stages of development, testing, and production.
- Bad, because it may be more challenging to scale the application, as it requires manual management of instances on the host OS.
- Bad, because custom deployment scripts need to be created and maintained (usually not a part of project versioning system, which makes them harder to maintain).

### Library-based deployment (e.g., DLL)

#### Positive
- Good, because it allows for easy integration with other applications or services that can consume the library.

#### Negative
- Bad, because it may lead to compatibility issues with different host applications or services.
- Bad, because it needs to have a compatible runtime environment with correct versions of dependencies.
