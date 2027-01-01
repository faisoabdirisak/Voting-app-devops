
# Kubernetes Configuration and Secrets Management

## 1. Overview

The Voting App is a distributed microservices application
deployed on Kubernetes using Minikube.

This implementation separates application source code,
container images, runtime configuration, sensitive
credentials, networking, and persistent storage.

The objective is to eliminate hardcoded runtime
configuration and improve application portability,
maintainability, security, and deployment consistency.

## 2. Technology Stack

| Component | Technology |
|---|---|
| Vote | Python, Flask, Gunicorn |
| Result | Node.js, Express, Socket.IO |
| Worker | .NET, C# |
| Message queue | Redis 7 Alpine |
| Database | PostgreSQL 17 |
| Orchestration | Kubernetes |
| Local cluster | Minikube |
| Container registry | Docker Hub |
| Automation | Bash |
| Version control | Git and GitHub |

## 3. Architecture

The application consists of five Kubernetes Deployments:

- Vote
- Result
- Worker
- Redis
- PostgreSQL

The Vote application accepts user votes and publishes
messages to Redis.

The Worker consumes voting messages from Redis and
persists voting records in PostgreSQL.

The Result application queries PostgreSQL and publishes
updated voting results to browsers using Socket.IO.

PostgreSQL uses a PersistentVolumeClaim to preserve
database records across Pod replacements.

## 4. Configuration Management

Non-sensitive runtime configuration is stored in a
Kubernetes ConfigMap named voting-app-config.

The ConfigMap is located at:

kubernetes/configmaps/app-configmap.yaml

### Configuration Variables

| Variable | Value | Purpose |
|---|---|---|
| APP_ENV | development | Runtime environment |
| REDIS_HOST | redis | Redis Service hostname |
| REDIS_PORT | 6379 | Redis listening port |
| REDIS_DB | 0 | Redis database index |
| DB_HOST | db | PostgreSQL Service hostname |
| DB_PORT | 5432 | PostgreSQL listening port |
| DB_NAME | postgres | Database name |
| VOTE_PORT | 80 | Vote application port |
| RESULT_PORT | 4000 | Result application port |

Configuration is injected into containers using
configMapKeyRef.

Example:

```yaml
env:
  - name: REDIS_HOST
    valueFrom:
      configMapKeyRef:
        name: voting-app-config
        key: REDIS_HOST
```

This allows the application to consume configuration
without embedding environment-specific values inside
container images.

## 5. Secrets Management

Sensitive database credentials are stored in a
Kubernetes Secret named postgres-secret.

The Secret contains:

- DB_USER
- DB_PASSWORD

The repository contains only an example Secret manifest
with placeholder values.

Actual credentials are created separately and are not
committed to version control.

Example Secret reference:

```yaml
env:
  - name: DB_PASSWORD
    valueFrom:
      secretKeyRef:
        name: postgres-secret
        key: DB_PASSWORD
```

Kubernetes injects the credential when the container
starts.

Base64 encoding is not encryption. Kubernetes Secrets
require appropriate RBAC, encryption-at-rest controls,
and secure operational procedures.

## 6. Configuration Isolation

Each microservice receives only the environment
variables required for its responsibilities.

| Configuration | Vote | Worker | Result | Redis | PostgreSQL |
|---|---|---|---|---|---|
| Application environment | Yes | Yes | Yes | No | No |
| Redis configuration | Yes | Yes | No | No | No |
| Database configuration | No | Yes | Yes | No | Yes |
| Database credentials | No | Yes | Yes | No | Yes |
| Vote port | Yes | No | No | No | No |
| Result port | No | No | Yes | No | No |
| PGDATA | No | No | No | No | Yes |

PostgreSQL receives mapped POSTGRES_* environment
variables rather than the custom application DB_*
variable names.

This reduces unnecessary credential exposure.

It does not replace network isolation, restricted
ServiceAccounts, or least-privilege database roles.

## 7. Application Source Code Externalization

### Python Vote Application

The Vote application retrieves Redis configuration
through Python environment variables.

```python
REDIS_HOST = os.environ["REDIS_HOST"]
REDIS_PORT = int(os.getenv("REDIS_PORT", "6379"))
REDIS_DB = int(os.getenv("REDIS_DB", "0"))
```

The application validates voting options before
publishing messages to Redis.

### Node.js Result Application

The Result application retrieves database configuration
through process.env.

```javascript
const pool = new Pool({
  host: requiredEnv("DB_HOST"),
  port: Number(process.env.DB_PORT || 5432),
  database: requiredEnv("DB_NAME"),
  user: requiredEnv("DB_USER"),
  password: requiredEnv("DB_PASSWORD")
});
```

The application queries voting records and publishes
updated results through Socket.IO.

### .NET Worker Application

The Worker retrieves configuration through environment
variables and constructs its database and Redis
connections at runtime.

```csharp
var connectionString =
    new NpgsqlConnectionStringBuilder
    {
        Host = RequiredEnv("DB_HOST"),
        Database = RequiredEnv("DB_NAME"),
        Username = RequiredEnv("DB_USER"),
        Password = RequiredEnv("DB_PASSWORD")
    };
```

These examples illustrate configuration consumption.
The complete implementation is available in the
application source directories.

## 8. Container Image Versioning

The custom microservices were rebuilt and published
to Docker Hub as version 2 images.

| Application | Previous image | Updated image |
|---|---|---|
| Vote | faiso/voting-app-vote:v1 | faiso/voting-app-vote:v2 |
| Result | faiso/voting-app-result:v1 | faiso/voting-app-result:v2 |
| Worker | faiso/voting-app-worker:v1 | faiso/voting-app-worker:v2 |

Version 2 introduces externalized runtime configuration.

The same application images can be configured for
different environments without rebuilding the source
code for each environment.

Version tags improve release identification, but tags
are mutable unless registry immutability is enforced.

## 9. Kubernetes Service Discovery

Applications communicate using Kubernetes Service
names rather than hardcoded IP addresses.

| Service | Type | Service Port | Target Port |
|---|---|---|---|
| vote | NodePort | 80 | 80 |
| result | NodePort | 80 | 4000 |
| redis | ClusterIP | 6379 | 6379 |
| db | ClusterIP | 5432 | 5432 |

CoreDNS resolves Service names within the namespace.

PostgreSQL and Redis use internal ClusterIP Services
because they do not require direct external access.

## 10. PostgreSQL Persistent Storage

PostgreSQL uses a PersistentVolumeClaim named
postgres-pvc.

Storage configuration:

- Requested capacity: 2 GiB
- Access mode: ReadWriteOnce
- Volume mode: Filesystem
- Deployment replicas: 1
- Deployment strategy: Recreate
- Mount path: /var/lib/postgresql/data
- PGDATA: /var/lib/postgresql/data/pgdata

The database volume remains available across normal
PostgreSQL Pod replacements.

Database backups were created before configuration
changes to reduce the risk of data loss.

Local Minikube storage does not provide database
high availability or protection against node loss.

## 11. PostgreSQL Environment Variable Mapping

The PostgreSQL container receives the following
configuration:

| Source key | Container variable |
|---|---|
| DB_USER | POSTGRES_USER |
| DB_PASSWORD | POSTGRES_PASSWORD |
| DB_NAME | POSTGRES_DB |

The official PostgreSQL image uses these variables
during initial database initialization.

Changing the Kubernetes Secret does not automatically
rotate an existing PostgreSQL database password.

Database password rotation must be performed within
PostgreSQL and coordinated with application
configuration updates.

## 12. Deployment Strategies

Vote and Result use RollingUpdate deployment strategies.

Worker and PostgreSQL use Recreate strategies.

PostgreSQL remains a single-replica Deployment to
avoid multiple database processes accessing the same
database directory.

Production-grade database replication would require
additional architecture and operational controls.

## 13. Integration Testing

The integration testing procedure covers:

- Kubernetes Deployment availability.
- ConfigMap injection.
- Secret injection.
- Credential isolation.
- Kubernetes DNS resolution.
- Service endpoint discovery.
- Redis connectivity.
- PostgreSQL connectivity.
- Successful vote submission.
- Invalid voting input rejection.
- Worker message processing.
- Database record verification.
- Live voting result updates.
- Result Pod replacement and recovery.
- PostgreSQL persistent storage verification.

## 14. Automated Infrastructure Validation

A reusable Bash script is available at:

scripts/validate-k8s.sh

The script verifies:

- Kubernetes context.
- Application namespace.
- Deployment rollout status.
- Deployment replica availability.
- Required Kubernetes Services.
- ConfigMap and Secret existence.
- PostgreSQL PVC binding.
- Redis responsiveness.
- PostgreSQL query execution.

Execute the script using:

```bash
./scripts/validate-k8s.sh
```

The script returns a nonzero exit code when a required
validation check fails.

It is intended for future integration with Jenkins
and GitHub Actions.

## 15. Version Control Security

The repository excludes sensitive runtime files:

```gitignore
.env
.env.*
!.env.example
/backups/
*.dump
/kubernetes/secrets/*
!/kubernetes/secrets/*.example.yaml
```

Actual credentials, database backups, and private
environment files must not be committed.

Historical Git commits, previous container images,
and old Kubernetes ReplicaSets may still contain
previously hardcoded credentials.

Removing credentials from current source code does
not remove them from historical artifacts.

## 16. Operational Considerations

ConfigMap and Secret values injected as environment
variables are loaded when containers start.

Existing containers do not automatically receive
updated environment variable values.

Affected Deployments must be restarted or redeployed
after configuration changes.

Example:

```bash
kubectl rollout restart deployment/result \
  -n voting-app
```

Deployment availability should be verified after
each configuration update.

## 17. Security Limitations and Future Improvements

The current implementation is a local DevSecOps
learning environment rather than a production-ready
platform.

Remaining improvements include:

- Database credential rotation.
- Separate least-privilege database roles.
- Kubernetes NetworkPolicies.
- Dedicated ServiceAccounts.
- Restricted container security contexts.
- Secret encryption-at-rest verification.
- External secrets management.
- Startup, readiness, and liveness probes.
- CPU and memory resource management.
- Container vulnerability scanning.
- Reliable message acknowledgment and retries.
- Upgrade to supported application runtimes.
- Automated CI/CD pipelines.

## 18. Conclusion

The configuration management implementation
separates application code from environment-specific
configuration and sensitive credentials.

Kubernetes ConfigMaps, Secrets, Services, Deployments,
and persistent storage provide the foundation for
portable and maintainable microservices infrastructure.

The implementation prepares the application for
automated CI/CD, infrastructure provisioning,
security scanning, and future cloud deployment.
