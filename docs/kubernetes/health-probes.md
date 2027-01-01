
# Kubernetes Health Monitoring

## Overview

The Voting App implements Kubernetes startup,
readiness, and liveness probes across all five
microservices and infrastructure workloads.

The objective is to improve application reliability,
dependency monitoring, automated failure detection,
and container recovery.

## Technology Stack

- Kubernetes and Minikube
- Python and Flask
- Node.js and Express
- .NET and C#
- Redis
- PostgreSQL
- Docker and Docker Hub
- Bash automation

## Health Probe Types

### Startup Probe

Determines whether a container has completed
initialization before enabling readiness and
liveness monitoring.

### Readiness Probe

Determines whether a Pod is eligible to receive
normal Kubernetes Service traffic.

### Liveness Probe

Detects unhealthy containers and triggers
container restarts after repeated failures.

## Health Monitoring Implementation

| Component | Startup | Readiness | Liveness |
|---|---|---|---|
| Redis | PING | PING | PING |
| PostgreSQL | pg_isready | pg_isready | TCP |
| Vote | HTTP | Redis PING | HTTP |
| Result | HTTP | SQL query | HTTP |
| Worker | Initialization | Dependencies | Heartbeat |

## Application Health Endpoints

All three custom microservices expose:

- GET /health/startup
- GET /health/live
- GET /health/ready

Healthy endpoints return HTTP 200.

Unhealthy readiness endpoints return HTTP 503.

## Python Vote

The Vote application checks Redis availability
through its readiness endpoint.

Its liveness endpoint is independent of Redis
connectivity to prevent unnecessary restarts.

## Node.js Result

The Result application checks PostgreSQL
connectivity and voting table access using a
lightweight SQL query.

Database failures affect readiness without
directly affecting HTTP liveness.

## .NET Worker

The Worker implements a lightweight HTTP health
server on port 8080.

Health state includes:

- Initialization status.
- Redis and PostgreSQL connectivity.
- Processing-loop heartbeat.
- Dependency availability.

The Worker does not require an externally
accessible Kubernetes Service.

## Container Image Versioning

| Application | Image |
|---|---|
| Vote | faiso/voting-app-vote:v3 |
| Result | faiso/voting-app-result:v3 |
| Worker | faiso/voting-app-worker:v3 |

Version 3 introduces application-level health
monitoring.

## Testing Strategy

The testing procedure includes:

- Application health endpoint validation.
- Redis dependency failure simulation.
- PostgreSQL dependency failure simulation.
- Kubernetes Service endpoint readiness.
- Isolated liveness probe failure simulation.
- Container restart verification.
- Database persistence verification.
- End-to-end voting validation.

## Test Results

| Test | Result |
|---|---|
| All startup probes | Pending verification |
| All readiness probes | Pending verification |
| All liveness probes | Pending verification |
| Redis failure detection | Pending verification |
| PostgreSQL failure detection | Pending verification |
| Automatic readiness recovery | Pending verification |
| Liveness container restart | Pending verification |
| Database persistence | Pending verification |
| End-to-end voting | Pending verification |

Update these results after completing the tests.

## Automated Validation

Execute:

    ./scripts/validate-k8s.sh

The validation script checks infrastructure
availability and required health probe configuration.

## Limitations

The current implementation uses single-replica
workloads in a local Minikube environment.

Health probes do not provide high availability
or guarantee message delivery.

Redis uses ephemeral storage, and the Worker
does not yet implement reliable message
acknowledgment and retry semantics.

Probe thresholds require performance testing
before production deployment.

## Future Improvements

- CPU and memory resource management.
- Horizontal Pod Autoscaling.
- Reliable message processing.
- Prometheus metrics.
- Grafana dashboards.
- Centralized logging.
- Alerting and monitoring.
- Distributed tracing.
- Production-grade database availability.

## Conclusion

Kubernetes health probes provide the foundation
for automated failure detection, application
readiness management, and container recovery.

This implementation prepares the Voting App
for resource management, scaling, automated
CI/CD, and future cloud infrastructure.



## Health Monitoring Architecture

```mermaid
flowchart TD
    K[Kubernetes Kubelet]

    K --> S[Startup Probes]
    K --> R[Readiness Probes]
    K --> L[Liveness Probes]

    S --> A[Application Initialization]
    R --> B[Dependency Availability]
    L --> C[Process Health]

    B --> V[Vote Redis Check]
    B --> N[Result Database Check]
    B --> W[Worker Dependency Check]

    C --> H[HTTP Health Endpoints]
    C --> HB[Worker Heartbeat]
    C --> RP[Redis PING]
    C --> PG[PostgreSQL TCP Check]

    R --> T[Service Traffic Management]
    L --> CR[Container Recovery]
```
