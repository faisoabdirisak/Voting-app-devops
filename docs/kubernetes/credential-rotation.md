
# PostgreSQL Credential Rotation

## Overview

Database credential rotation was implemented to
invalidate previously hardcoded PostgreSQL credentials
and synchronize database authentication with Kubernetes
Secret management.

## Objectives

- Replace previously hardcoded database credentials.
- Generate a cryptographically secure password.
- Preserve existing PostgreSQL database records.
- Maintain the existing PersistentVolumeClaim.
- Synchronize Kubernetes Secrets with PostgreSQL.
- Verify application connectivity after rotation.

## Rotation Procedure

1. Validate the Kubernetes infrastructure.
2. Pause incoming voting requests.
3. Drain the Redis voting queue.
4. Stop database-dependent microservices.
5. Create and inspect a PostgreSQL database backup.
6. Generate a 256-bit random password using OpenSSL.
7. Update the existing PostgreSQL role password.
8. Verify the new password succeeds.
9. Verify the previous password is rejected.
10. Update the Kubernetes Secret.
11. Restart the PostgreSQL Deployment.
12. Restore Worker, Result, and Vote Deployments.
13. Execute automated infrastructure validation.
14. Perform end-to-end application testing.
15. Remove temporary credential files.

## Security Controls

- Cryptographically secure password generation.
- Restricted temporary file permissions.
- Password transmission through standard input.
- Kubernetes Secret references.
- Credential isolation between microservices.
- PostgreSQL authentication verification.
- Database backup and persistent storage protection.
- Git exclusion of sensitive runtime files.

## Operational Considerations

Changing a Kubernetes Secret does not automatically
change an existing PostgreSQL database password.

Secret values injected as environment variables
require container replacement to refresh.

Database credential rotation must coordinate changes
to both PostgreSQL authentication and application
configuration.

## Validation

Record the actual results after executing the tests:

| Test | Result |
|---|---|
| New password authentication | Pending verification |
| Previous password rejection | Pending verification |
| Worker connectivity | Pending verification |
| Result connectivity | Pending verification |
| Database persistence | Pending verification |
| End-to-end voting | Pending verification |
| Automated infrastructure validation | Pending verification |

## Remaining Improvements

- Separate database roles for Worker and Result.
- Removal of application superuser access.
- Automated credential rotation.
- External secrets management.
- Kubernetes Secret encryption at rest.
- PostgreSQL TLS configuration.
- NetworkPolicies.
- Production-grade database availability.

## Conclusion

Credential rotation demonstrates secure database
administration, coordinated configuration management,
and operational security within a Kubernetes-based
microservices architecture.
