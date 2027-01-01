
# Cloud-Native Voting Application

![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Kubernetes](https://img.shields.io/badge/Kubernetes-326CE5?style=for-the-badge&logo=kubernetes&logoColor=white)
![Python](https://img.shields.io/badge/Python-3776AB?style=for-the-badge&logo=python&logoColor=white)
![Node.js](https://img.shields.io/badge/Node.js-339933?style=for-the-badge&logo=nodedotjs&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-DC382D?style=for-the-badge&logo=redis&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![Linux](https://img.shields.io/badge/Linux-FCC624?style=for-the-badge&logo=linux&logoColor=black)

## Project Overview

The Cloud-Native Voting Application demonstrates an end-to-end
DevOps implementation using an existing distributed,
microservices-based voting application.

The project focuses on application containerization, container
orchestration, infrastructure automation, configuration
management, security, and continuous integration and continuous
delivery (CI/CD).

The application allows users to submit votes through a web
interface and view voting results through a separate results
dashboard.

The primary objective is to transform an existing microservices
application into a portable, scalable, automated, and
production-oriented cloud-native application.

---

## Table of Contents

- [Application Architecture](#application-architecture)
- [Microservices](#microservices)
- [Technology Stack](#technology-stack)
- [Project Objectives](#project-objectives)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Docker Implementation](#docker-implementation)
- [Docker Compose Deployment](#docker-compose-deployment)
- [Kubernetes Deployment](#kubernetes-deployment)
- [Configuration Management](#configuration-management)
- [Security Implementation](#security-implementation)
- [Infrastructure Automation](#infrastructure-automation)
- [CI/CD Implementation](#cicd-implementation)
- [Testing and Validation](#testing-and-validation)
- [Project Documentation](#project-documentation)
- [Project Roadmap](#project-roadmap)
- [Current Status](#current-status)
- [Author](#author)
- [Acknowledgments](#acknowledgments)

---

## Application Architecture

The application follows a distributed microservices architecture
consisting of three application services and two supporting
data services.

```mermaid
flowchart LR
    User([Voting User])
    Viewer([Results Viewer])

    subgraph Application["Microservices Application"]
        Vote["Vote Service<br/>Python / Flask"]
        Redis[("Redis<br/>Vote Queue")]
        Worker["Worker Service<br/>.NET"]
        DB[("PostgreSQL<br/>Persistent Database")]
        Result["Result Service<br/>Node.js / Express"]

        Vote -->|Submit Vote| Redis
        Redis -->|Consume Vote| Worker
        Worker -->|Store Vote| DB
        Result -->|Query Results| DB
    end

    User --> Vote
    Viewer --> Result
```

### Application Workflow

1. A user submits a vote through the Vote web interface.
2. The Vote service sends the vote to Redis.
3. Redis temporarily stores incoming votes.
4. The Worker service retrieves and processes votes from Redis.
5. The Worker stores processed votes in PostgreSQL.
6. The Result service retrieves voting results from PostgreSQL.
7. Users view the results through the results dashboard.

---

## Microservices

| Service | Technology | Responsibility |
|---|---|---|
| Vote | Python, Flask, Gunicorn | Provides the voting interface and submits votes to Redis |
| Redis | Redis 7 Alpine | Temporarily stores incoming votes |
| Worker | .NET | Processes votes and writes them to PostgreSQL |
| PostgreSQL | PostgreSQL 17 | Provides persistent vote storage |
| Result | Node.js, Express | Retrieves and displays voting results |

Each application microservice is independently containerized
and can be built, deployed, updated, and maintained separately.

---

## Technology Stack

### Application Technologies

| Technology | Purpose |
|---|---|
| Python | Vote application |
| Flask | Python web framework |
| Gunicorn | Python application server |
| Node.js | Result application runtime |
| Express | Result application web framework |
| .NET | Background vote processing |
| Redis | In-memory data storage and vote queue |
| PostgreSQL | Relational database |

### DevOps Technologies

| Technology | Purpose | Status |
|---|---|---|
| Git | Version control | Implemented |
| GitHub | Source code management | Implemented |
| Docker | Application containerization | Implemented |
| Docker Compose | Multi-container orchestration | Implemented |
| Docker Hub | Container image registry | Implemented |
| Kubernetes | Container orchestration | Implemented |
| Minikube | Local Kubernetes environment | Implemented |
| Bash | Infrastructure validation and automation | In Progress |
| Jenkins | CI/CD automation | Planned |
| GitHub Actions | Pull-request validation | Planned |
| Ansible | Configuration management | Planned |
| Terraform | Infrastructure provisioning | Planned |

---

## Project Objectives

- Containerize individual microservices using custom Dockerfiles.
- Deploy the complete application using Docker Compose.
- Build and publish versioned container images to Docker Hub.
- Separate development and deployment environments.
- Externalize application runtime configuration.
- Deploy microservices using Kubernetes declarative manifests.
- Implement Kubernetes networking and service discovery.
- Configure persistent database storage.
- Manage application configuration using ConfigMaps.
- Manage sensitive configuration using Kubernetes Secrets.
- Implement automated infrastructure validation.
- Implement Jenkins-based CI/CD pipelines.
- Implement GitHub Actions for pull-request validation.
- Automate configuration management using Ansible.
- Provision infrastructure using Terraform.
- Apply DevSecOps and infrastructure security practices.

---

## Project Structure

The repository is organized to separate application source code,
containerization, orchestration, automation, and documentation.

```text
Voting-app-deveops/
├── app/
│   ├── vote/
│   ├── result/
│   └── worker/
│
├── docker/
│
├── kubernetes/
│   ├── deployments/
│   ├── services/
│   ├── configmaps/
│   ├── secrets/
│   └── storage/
│
├── scripts/
│
├── docs/
│   ├── docker/
│   └── kubernetes/
│
├── jenkins/                 # Planned CI/CD implementation
├── ansible/                 # Planned configuration automation
├── terraform/               # Planned infrastructure provisioning
│
├── .github/
│   └── workflows/           # Planned GitHub Actions workflows
│
├── compose.yaml
├── compose.deploy.yaml
├── .gitignore
└── README.md
```

| Directory | Description |
|---|---|
| `app/` | Microservices application source code |
| `docker/` | Dockerfiles and container configurations |
| `kubernetes/` | Kubernetes infrastructure manifests |
| `scripts/` | Infrastructure automation and validation scripts |
| `docs/` | Technical documentation |
| `jenkins/` | Jenkins pipeline configurations |
| `ansible/` | Ansible inventories, roles, and playbooks |
| `terraform/` | Infrastructure as Code configurations |
| `.github/workflows/` | GitHub Actions workflows |

---

## Prerequisites

The following tools are required for the current local
development and Kubernetes deployment environments:

- Linux or another supported operating system
- Git
- Docker Engine
- Docker Compose V2
- Kubernetes CLI (`kubectl`)
- Minikube
- Bash

Verify the installed tools:

```bash
git --version
docker --version
docker compose version
kubectl version --client
minikube version
```

Clone the repository:

```bash
git clone https://github.com/faisoabdirisak/Voting-app-deveops.git

cd Voting-app-deveops
```

---

## Docker Implementation

Docker is used to containerize the application microservices,
providing consistent, isolated, portable, and reproducible
runtime environments.

Each application microservice has a dedicated Dockerfile
that defines its runtime environment, dependencies, and
application startup process.

### Implemented Docker Features

- Independent microservice containerization.
- Custom Dockerfiles.
- Service-specific runtime environments.
- Application dependency management.
- Versioned container images.
- Docker Hub image distribution.
- Environment-based runtime configuration.
- Separation of development and deployment environments.
- Container networking and service communication.

### Container Images

| Service | Container Image |
|---|---|
| Vote | `faiso/voting-app-vote:v2` |
| Result | `faiso/voting-app-result:v2` |
| Worker | `faiso/voting-app-worker:v2` |
| Redis | `redis:7-alpine` |
| PostgreSQL | `postgres:17` |

### Build Application Images

Build the application images using Docker Compose:

```bash
docker compose build
```

List available container images:

```bash
docker images
```

### Docker Hub Image Management

The application uses versioned Docker Hub images to support
consistent deployments across different environments.

Docker Hub repositories:

- [Vote Service](https://hub.docker.com/r/faiso/voting-app-vote)
- [Result Service](https://hub.docker.com/r/faiso/voting-app-result)
- [Worker Service](https://hub.docker.com/r/faiso/voting-app-worker)

Pull the application images:

```bash
docker pull faiso/voting-app-vote:v2
docker pull faiso/voting-app-result:v2
docker pull faiso/voting-app-worker:v2
```

### Image Versioning

Versioned container images provide:

- Traceable application releases.
- Reproducible deployments.
- Controlled application updates.
- Support for deployment rollbacks.
- Consistency between development and deployment environments.

---

## Docker Compose Deployment

Docker Compose manages the complete multi-container application
stack, including application services, Redis, PostgreSQL,
container networking, and persistent storage.

### Compose Configuration Files

| File | Purpose |
|---|---|
| `compose.yaml` | Local development and application image builds |
| `compose.deploy.yaml` | Deployment using published container images |

### Docker Compose Architecture

```mermaid
flowchart TB
    User([User])

    subgraph Docker["Docker Compose Environment"]
        Vote["Vote Container<br/>Port 80"]
        Result["Result Container<br/>Port 4000"]
        Redis[("Redis<br/>Port 6379")]
        Worker["Worker Container"]
        DB[("PostgreSQL<br/>Port 5432")]
        Volume[("Persistent Volume")]

        Vote --> Redis
        Redis --> Worker
        Worker --> DB
        Result --> DB
        DB --- Volume
    end

    User -->|8082| Vote
    User -->|8083| Result
```

### Development Environment

Build and start all application services:

```bash
docker compose up -d --build
```

Verify running containers:

```bash
docker compose ps
```

### Image-Based Deployment

Validate the deployment configuration:

```bash
docker compose -f compose.deploy.yaml config
```

List deployment images:

```bash
docker compose -f compose.deploy.yaml config --images
```

Pull published container images:

```bash
docker compose -f compose.deploy.yaml pull
```

Start the application:

```bash
docker compose -f compose.deploy.yaml up -d
```

Verify the deployment:

```bash
docker compose -f compose.deploy.yaml ps
```

### Application Access

| Application | URL |
|---|---|
| Voting Interface | http://localhost:8082 |
| Results Dashboard | http://localhost:8083 |

### Container Networking

Docker Compose provides internal networking and DNS-based
service discovery.

Application services communicate using service names rather
than hardcoded container IP addresses.

| Service | Internal Hostname | Container Port |
|---|---|---|
| Vote | `vote` | 80 |
| Result | `result` | 4000 |
| Redis | `redis` | 6379 |
| PostgreSQL | `db` | 5432 |
| Worker | `worker` | N/A |

Redis and PostgreSQL are used internally by the application
and do not require publicly exposed host ports.

### Persistent Storage

PostgreSQL uses persistent Docker volume storage to preserve
voting records independently of the database container lifecycle.

List Docker volumes:

```bash
docker volume ls
```

### Container Monitoring and Troubleshooting

View logs for all services:

```bash
docker compose logs -f
```

View individual service logs:

```bash
docker compose logs -f vote
docker compose logs -f result
docker compose logs -f worker
docker compose logs -f redis
docker compose logs -f db
```

Monitor container resource utilization:

```bash
docker stats
```

Verify stored voting records:

```bash
docker compose exec db \
  psql -U postgres -d postgres \
  -c "SELECT * FROM votes ORDER BY id;"
```

### Stop the Application

Stop the development environment:

```bash
docker compose down
```

Stop the image-based deployment:

```bash
docker compose -f compose.deploy.yaml down
```

The commands stop the containers without explicitly removing
persistent named volumes.

### Implemented Docker Compose Features

- Multi-container application orchestration.
- Independent application image builds.
- Internal container networking.
- DNS-based service discovery.
- Persistent PostgreSQL storage.
- Environment variable management.
- Image-based application deployment.
- Application integration testing.
- Container logging and troubleshooting.

---

## Kubernetes Deployment

The Voting App is deployed on Kubernetes using Minikube
and declarative infrastructure manifests.

Kubernetes provides container orchestration, application
lifecycle management, service discovery, configuration
management, persistent storage, and application recovery.

### Kubernetes Architecture

```mermaid
flowchart TB
    User([User])

    subgraph Cluster["Minikube Kubernetes Cluster"]
        subgraph Namespace["Namespace: voting-app"]

            VoteSvc["Vote Service<br/>NodePort"]
            ResultSvc["Result Service<br/>NodePort"]

            Vote["Vote Deployment"]
            Result["Result Deployment"]
            Worker["Worker Deployment"]

            RedisSvc["Redis Service<br/>ClusterIP"]
            DBSvc["PostgreSQL Service<br/>ClusterIP"]

            Redis["Redis Deployment"]
            DB["PostgreSQL Deployment"]

            PVC[("Persistent Volume Claim")]
            Config["ConfigMap"]
            Secret["Kubernetes Secret"]

            VoteSvc --> Vote
            ResultSvc --> Result

            Vote --> RedisSvc
            Worker --> RedisSvc
            Worker --> DBSvc
            Result --> DBSvc

            RedisSvc --> Redis
            DBSvc --> DB
            DB --- PVC

            Config -.-> Vote
            Config -.-> Result
            Config -.-> Worker

            Secret -.-> DB
            Secret -.-> Worker
            Secret -.-> Result
        end
    end

    User --> VoteSvc
    User --> ResultSvc
```

### Implemented Kubernetes Features

- Dedicated application namespace.
- Five managed Deployments.
- NodePort and ClusterIP Services.
- Kubernetes DNS-based service discovery.
- PostgreSQL persistent storage.
- ConfigMap-based runtime configuration.
- Kubernetes Secret-based credential injection.
- Externalized microservice configuration.
- Versioned Docker Hub images.
- RollingUpdate and Recreate deployment strategies.
- Pod self-healing and recovery testing.
- Application integration testing.

### Kubernetes Resources

| Resource | Purpose |
|---|---|
| Namespace | Logical application isolation |
| Deployment | Application lifecycle and replica management |
| Pod | Application container execution |
| Service | Stable networking and service discovery |
| ConfigMap | Non-sensitive application configuration |
| Secret | Sensitive application configuration |
| PersistentVolumeClaim | Persistent database storage |
| PersistentVolume | Storage resource |

### Start the Kubernetes Cluster

```bash
minikube start --driver=docker
```

Verify the cluster:

```bash
minikube status
kubectl cluster-info
kubectl get nodes
```

### Application Namespace

The application resources are deployed into a dedicated
namespace named `voting-app`.

Create the namespace if it does not already exist:

```bash
kubectl create namespace voting-app \
  --dry-run=client -o yaml | kubectl apply -f -
```

Verify the namespace:

```bash
kubectl get namespace voting-app
```

### Deploy Kubernetes Resources

Validate the Kubernetes manifests:

```bash
kubectl apply \
  -f kubernetes/ \
  --recursive \
  -n voting-app \
  --dry-run=client
```

Deploy the application infrastructure:

```bash
kubectl apply \
  -f kubernetes/ \
  --recursive \
  -n voting-app
```

Any required Secret must be created before the dependent
application containers can start successfully.

### Verify Kubernetes Resources

```bash
kubectl get all -n voting-app
```

View Deployments:

```bash
kubectl get deployments -n voting-app
```

View Pods:

```bash
kubectl get pods -n voting-app -o wide
```

View Services:

```bash
kubectl get services -n voting-app
```

View persistent storage:

```bash
kubectl get pvc -n voting-app
kubectl get pv
```

### Application Access

Retrieve the Vote application URL:

```bash
minikube service vote -n voting-app --url
```

Retrieve the Result application URL:

```bash
minikube service result -n voting-app --url
```

Open the generated URLs in a web browser.

### Kubernetes Networking

The application uses two Kubernetes Service types.

| Service | Type | Purpose |
|---|---|---|
| Vote | NodePort | External access to the voting interface |
| Result | NodePort | External access to the results dashboard |
| Redis | ClusterIP | Internal Redis communication |
| PostgreSQL | ClusterIP | Internal database communication |

Kubernetes DNS provides stable service discovery without
requiring hardcoded Pod IP addresses.

### Kubernetes Deployment Strategies

#### RollingUpdate

RollingUpdate supports controlled application updates by
gradually replacing existing Pods with updated Pods.

Monitor a deployment rollout:

```bash
kubectl rollout status deployment/vote -n voting-app
```

View deployment revision history:

```bash
kubectl rollout history deployment/vote -n voting-app
```

Roll back a deployment:

```bash
kubectl rollout undo deployment/vote -n voting-app
```

#### Recreate

The Recreate strategy terminates existing Pods before
creating replacement Pods.

This strategy can be appropriate for a single-instance
PostgreSQL deployment where concurrent database instances
must not access the same persistent data directory.

### Pod Self-Healing

Kubernetes Deployments automatically maintain the desired
number of application replicas.

View the current Pods:

```bash
kubectl get pods -n voting-app
```

Delete a Vote Pod to test recovery:

```bash
kubectl delete pod -l app=vote -n voting-app
```

Monitor automatic Pod replacement:

```bash
kubectl get pods -n voting-app -w
```

The Deployment controller creates a replacement Pod to
restore the desired replica count.

### Kubernetes Troubleshooting

Inspect the Vote Deployment:

```bash
kubectl describe deployment vote -n voting-app
```

View application logs:

```bash
kubectl logs deployment/vote -n voting-app
kubectl logs deployment/result -n voting-app
kubectl logs deployment/worker -n voting-app
```

Inspect namespace events:

```bash
kubectl get events \
  -n voting-app \
  --sort-by=.metadata.creationTimestamp
```

### Stop the Kubernetes Environment

```bash
minikube stop
```

Stopping Minikube preserves the local cluster for future use.

---

## Configuration Management

Application configuration is externalized from the
application source code and container images.

This approach allows the same application image to be
deployed across multiple environments with different
runtime configurations.

### Environment-Based Configuration

The application uses environment variables to configure
service connectivity, runtime behavior, and application ports.

| Variable | Purpose |
|---|---|
| `APP_ENV` | Application runtime environment |
| `REDIS_HOST` | Redis service hostname |
| `REDIS_PORT` | Redis service port |
| `REDIS_DB` | Redis database index |
| `VOTE_PORT` | Vote application port |

Additional database and application settings are managed
through the corresponding service configurations.

### Kubernetes ConfigMaps

Non-sensitive configuration is managed through the
`voting-app-config` ConfigMap.

Inspect the ConfigMap:

```bash
kubectl get configmap voting-app-config -n voting-app
```

View its configuration:

```bash
kubectl describe configmap voting-app-config -n voting-app
```

Example configuration injection:

```yaml
env:
  - name: APP_ENV
    valueFrom:
      configMapKeyRef:
        name: voting-app-config
        key: APP_ENV

  - name: REDIS_HOST
    valueFrom:
      configMapKeyRef:
        name: voting-app-config
        key: REDIS_HOST
```

Verify configuration inside the Vote container:

```bash
kubectl exec -n voting-app deployment/vote -- \
  printenv | grep -E 'APP_ENV|REDIS_HOST|REDIS_PORT|REDIS_DB|VOTE_PORT'
```

### Kubernetes Secrets

Sensitive application configuration, including database
credentials, is managed using Kubernetes Secrets.

List available Secrets without displaying their values:

```bash
kubectl get secrets -n voting-app
```

Sensitive credentials must not be committed to GitHub,
embedded in container images, or exposed in application logs.

Kubernetes Secrets are not encrypted simply because their
values are Base64-encoded. Production environments should
implement encryption at rest and appropriate access controls.

### Configuration Documentation

- [Configuration and Secrets Management](docs/kubernetes/configuration-management.md)
- [PostgreSQL Credential Rotation](docs/kubernetes/credential-rotation.md)

---

## Security Implementation

The project incorporates security considerations throughout
application containerization, configuration management,
and infrastructure deployment.

### Current Security Practices

- Separation of sensitive and non-sensitive configuration.
- Kubernetes Secret-based credential injection.
- Externalized application runtime configuration.
- Internal Redis and PostgreSQL networking.
- Versioned application container images.
- Dedicated Kubernetes application namespace.
- Avoidance of hardcoded infrastructure IP addresses.
- Declarative infrastructure configuration.

### Planned DevSecOps Enhancements

- Container vulnerability scanning using Trivy.
- Static application security testing.
- Software dependency vulnerability scanning.
- Secret detection in source code repositories.
- Software Bill of Materials generation.
- Non-root container execution where supported.
- Kubernetes security contexts.
- Resource requests and limits.
- Kubernetes NetworkPolicies.
- Role-Based Access Control.
- Infrastructure as Code security scanning.
- Automated CI/CD security quality gates.

---

## Infrastructure Automation

Infrastructure automation will extend the application beyond
local containerization and Kubernetes deployment.

### Bash Automation

Bash scripts are used to support repeatable infrastructure
operations and application validation.

The infrastructure validation script is intended to verify:

- Kubernetes cluster connectivity.
- Application namespace availability.
- Deployment readiness.
- Pod health.
- Service availability.
- Persistent storage availability.
- ConfigMap and Secret availability.
- Application connectivity.

Run the validation script when available:

```bash
chmod +x scripts/validate-k8s.sh
./scripts/validate-k8s.sh
```

### Ansible Configuration Management

**Status: Planned**

![Ansible](https://img.shields.io/badge/Ansible-EE0000?style=for-the-badge&logo=ansible&logoColor=white)

Ansible will automate server configuration and environment
preparation.

Planned implementation:

- Automated server configuration.
- Package installation.
- Docker installation and configuration.
- Kubernetes tooling installation.
- Application environment preparation.
- Application deployment automation.
- Reusable Ansible roles and playbooks.
- Idempotent configuration management.

### Terraform Infrastructure Provisioning

**Status: Planned**

![Terraform](https://img.shields.io/badge/Terraform-844FBA?style=for-the-badge&logo=terraform&logoColor=white)

Terraform will provide declarative Infrastructure as Code
for provisioning application infrastructure.

Planned implementation:

- Infrastructure provisioning.
- Virtual networking.
- Compute infrastructure.
- Security configurations.
- Infrastructure variables and outputs.
- Reusable Terraform modules.
- Infrastructure lifecycle management.
- Remote state management.

---

## CI/CD Implementation

The project will implement separate but complementary
CI/CD workflows using Jenkins and GitHub Actions.

### Planned CI/CD Architecture

```mermaid
flowchart TD
    Developer([Developer])
    GitHub["GitHub Repository"]
    PR["Pull Request"]
    Actions["GitHub Actions"]
    Validation["Code and Configuration Validation"]
    Main["Main Branch"]
    Jenkins["Jenkins Pipeline"]
    Test["Application Testing"]
    Build["Docker Image Build"]
    Scan["Security Scanning"]
    Registry["Docker Hub"]
    Deploy["Kubernetes Deployment"]
    Verify["Deployment Validation"]

    Developer --> GitHub
    GitHub --> PR
    PR --> Actions
    Actions --> Validation
    Validation -->|Checks Passed and PR Approved| Main
    Main --> Jenkins
    Jenkins --> Test
    Test --> Build
    Build --> Scan
    Scan -->|Security Checks Passed| Registry
    Registry --> Deploy
    Deploy --> Verify
```

### Jenkins CI/CD Pipeline

**Status: Planned**

![Jenkins](https://img.shields.io/badge/Jenkins-D24939?style=for-the-badge&logo=jenkins&logoColor=white)

Jenkins will automate the application build, testing,
container image publishing, and deployment lifecycle.

Planned pipeline stages:

1. Source code checkout.
2. Application dependency installation.
3. Application testing.
4. Docker image builds.
5. Container vulnerability scanning.
6. Docker Hub authentication.
7. Versioned image publishing.
8. Kubernetes deployment.
9. Deployment rollout verification.
10. Post-deployment integration testing.

### GitHub Actions

**Status: Planned**

![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-2088FF?style=for-the-badge&logo=githubactions&logoColor=white)

GitHub Actions will provide automated pull-request validation
before application and infrastructure changes are merged
into the main branch.

Planned workflow checks:

- Application code validation.
- Application unit testing.
- Dockerfile validation.
- Docker Compose configuration validation.
- Kubernetes manifest validation.
- YAML linting.
- Dependency security scanning.
- Secret detection.
- Infrastructure as Code validation.

### Git Branching Strategy

The project uses a feature-based Git workflow.

```mermaid
flowchart LR
    Main["main"]
    Docker["feature/docker"]
    K8s["feature/kubernetes"]
    Jenkins["feature/jenkins"]
    Actions["feature/github-actions"]
    Ansible["feature/ansible"]
    Terraform["feature/terraform"]

    Main --> Docker
    Main --> K8s
    Main --> Jenkins
    Main --> Actions
    Main --> Ansible
    Main --> Terraform
```

Feature branches isolate implementation changes before
review, validation, and integration into the main branch.

---

## Testing and Validation

Testing verifies application functionality, infrastructure
configuration, service communication, and deployment behavior.

### Application Integration Testing

The application workflow is validated by:

1. Accessing the Vote web interface.
2. Submitting a vote.
3. Verifying Redis receives the vote.
4. Verifying the Worker processes the vote.
5. Verifying PostgreSQL stores the vote.
6. Confirming the Result dashboard displays the updated result.

### Docker Compose Validation

```bash
docker compose config --quiet
```

```bash
docker compose -f compose.deploy.yaml config --quiet
```

Verify container status:

```bash
docker compose ps
```

### Kubernetes Manifest Validation

```bash
kubectl apply \
  -f kubernetes/ \
  --recursive \
  -n voting-app \
  --dry-run=client
```

### Kubernetes Rollout Validation

```bash
kubectl rollout status deployment/vote -n voting-app
kubectl rollout status deployment/result -n voting-app
kubectl rollout status deployment/worker -n voting-app
```

### Infrastructure Validation

```bash
./scripts/validate-k8s.sh
```

The validation script supports repeatable infrastructure
checks and reduces the need for manual verification.

---

## Project Documentation

Technical documentation is maintained separately from the
main project overview to provide detailed implementation
instructions, architecture decisions, and validation procedures.

### Docker Documentation

Planned documentation:

- Application containerization
- Docker image management
- Docker Compose deployment
- Container networking and storage

### Kubernetes Documentation

- [Configuration and Secrets Management](docs/kubernetes/configuration-management.md)

Additional documentation will cover:

- Kubernetes deployment architecture
- Networking and service discovery
- Persistent storage
- Deployment strategies
- Pod recovery and self-healing
- Infrastructure validation
- Kubernetes troubleshooting


### Kubernetes Health Monitoring

- Startup, readiness, and liveness probes.
- HTTP health endpoints for Python and Node.js.
- Background processing heartbeat for .NET.
- Redis and PostgreSQL native health checks.
- Dependency-aware application readiness.
- Automated container recovery.
- Controlled failure simulation.
- Automated infrastructure validation.
- Versioned v3 container images.

### Documentation

- [Kubernetes Health Monitoring](docs/kubernetes/health-probes.md)


### Automation and CI/CD Documentation

Documentation will be expanded as Jenkins, GitHub Actions,
Ansible, and Terraform implementations are completed.

---

## Project Roadmap

### Stage 0 — Project Initialization

- [x] Initialize Git repository.
- [x] Organize project structure.
- [x] Review existing application architecture.
- [x] Create initial project documentation.

### Stage 1 — Docker Containerization

- [x] Create service-specific Dockerfiles.
- [x] Containerize the Vote application.
- [x] Containerize the Result application.
- [x] Containerize the Worker application.
- [x] Build application container images.

### Stage 2 — Docker Compose

- [x] Configure multi-container deployment.
- [x] Configure Redis and PostgreSQL.
- [x] Implement internal container networking.
- [x] Configure persistent database storage.
- [x] Validate application service communication.
- [x] Perform application integration testing.

### Stage 3 — Docker Hub and Image Management

- [x] Create Docker Hub application repositories.
- [x] Publish versioned application images.
- [x] Configure image-based deployment.
- [x] Separate development and deployment configurations.

### Stage 4 — Kubernetes Deployment

- [x] Configure the Minikube environment.
- [x] Create a dedicated application namespace.
- [x] Implement Kubernetes Deployments.
- [x] Implement Kubernetes Services.
- [x] Configure persistent storage.
- [x] Configure application service discovery.
- [x] Validate application deployment.

### Stage 5 — Kubernetes Configuration and Security

- [x] Externalize application configuration.
- [x] Implement Kubernetes ConfigMaps.
- [x] Implement Kubernetes Secrets.
- [x] Configure versioned application images.
- [x] Implement deployment strategies.
- [x] Test Pod self-healing.
- [ ] Complete automated infrastructure validation.
- [ ] Finalize Kubernetes documentation.

### Stage 6 — Jenkins CI/CD

- [ ] Configure Jenkins.
- [ ] Implement declarative Jenkins pipeline.
- [ ] Automate application testing.
- [ ] Automate Docker image builds.
- [ ] Automate Docker Hub publishing.
- [ ] Automate Kubernetes deployment.
- [ ] Implement deployment validation.

### Stage 7 — GitHub Actions

- [ ] Configure GitHub Actions workflows.
- [ ] Implement pull-request validation.
- [ ] Implement application testing.
- [ ] Implement infrastructure configuration validation.
- [ ] Configure automated security checks.

### Stage 8 — Ansible Automation

- [ ] Configure Ansible inventory.
- [ ] Implement server configuration playbooks.
- [ ] Automate Docker installation.
- [ ] Automate Kubernetes environment preparation.
- [ ] Implement reusable Ansible roles.
- [ ] Validate automated configuration management.

### Stage 9 — Terraform Infrastructure

- [ ] Define infrastructure requirements.
- [ ] Implement Terraform configurations.
- [ ] Configure networking infrastructure.
- [ ] Provision compute infrastructure.
- [ ] Configure infrastructure security.
- [ ] Implement reusable Terraform modules.
- [ ] Configure infrastructure state management.

### Stage 10 — DevSecOps and Production Readiness

- [ ] Implement container vulnerability scanning.
- [ ] Implement static application security testing.
- [ ] Implement dependency scanning.
- [ ] Implement secret detection.
- [ ] Implement Infrastructure as Code scanning.
- [ ] Configure application health probes.
- [ ] Configure resource requests and limits.
- [ ] Implement monitoring and observability.
- [ ] Implement automated security quality gates.
- [ ] Complete final architecture documentation.

---

## Current Status

**Project Status: Active Development**

**Current Stage: Kubernetes Configuration, Security, and
Infrastructure Validation**

| Stage | Implementation | Status |
|---|---|---|
| Stage 0 | Project Initialization | Completed |
| Stage 1 | Docker Containerization | Completed |
| Stage 2 | Docker Compose | Completed |
| Stage 3 | Docker Hub and Image Management | Completed |
| Stage 4 | Kubernetes Deployment | Completed |
| Stage 5 | Kubernetes Configuration and Security | In Progress |
| Stage 6 | Jenkins CI/CD | Planned |
| Stage 7 | GitHub Actions | Planned |
| Stage 8 | Ansible Automation | Planned |
| Stage 9 | Terraform Infrastructure | Planned |
| Stage 10 | DevSecOps and Production Readiness | Planned |

The application has progressed from individual containerized
microservices to a Kubernetes-orchestrated environment with
persistent storage, service discovery, and externalized
configuration.

The next phase focuses on completing infrastructure validation
and implementing automated CI/CD pipelines.

---

## Engineering Principles

This project emphasizes the following DevOps and cloud-native
engineering principles:

- Infrastructure as Code
- Configuration as Code
- Immutable container images
- Separation of concerns
- Environment consistency
- Declarative infrastructure management
- Repeatable deployments
- Automated testing and validation
- Application portability
- Infrastructure resilience
- Security by design
- Continuous improvement

---

## Skills Demonstrated

- Microservices architecture
- Docker containerization
- Multi-container application orchestration
- Container image lifecycle management
- Docker Hub registry management
- Kubernetes application deployment
- Kubernetes networking and service discovery
- Persistent storage management
- ConfigMap and Secret management
- Application configuration externalization
- Deployment lifecycle management
- Infrastructure troubleshooting
- Application integration testing
- Git feature-based development
- Technical documentation

Additional CI/CD, infrastructure automation, and DevSecOps
skills will be incorporated as the project progresses.

---

## Author

**Faiso Abdirisak Hussein**

Software Engineer | Cloud & DevSecOps Enthusiast

Bachelor of Applied Science in Information Technology
Infrastructure — University of Minnesota Twin Cities

- GitHub: [faisoabdirisak](https://github.com/faisoabdirisak)

---

## Acknowledgments

This project builds upon an existing microservices-based
voting application.

The primary contribution of this repository is the DevOps
engineering implementation, including containerization,
container orchestration, infrastructure configuration,
deployment automation, security integration, and technical
documentation.

Credit belongs to the original application contributors
for the underlying voting application source code.

---

**Cloud-Native Voting Application | DevOps Engineering Portfolio**
