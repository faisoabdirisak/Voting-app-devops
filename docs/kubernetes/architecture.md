
## Configuration Architecture Diagram

```mermaid
flowchart TD
    User[User Browser]

    subgraph K8S[Kubernetes - voting-app namespace]
        CM[ConfigMap: voting-app-config]
        SEC[Secret: postgres-secret]

        VS[Vote NodePort Service]
        RS[Result NodePort Service]

        V[Python Vote v2]
        W[.NET Worker v2]
        R[Node.js Result v2]

        REDISSVC[Redis ClusterIP Service]
        REDIS[Redis 7 Alpine]

        DBSVC[Database ClusterIP Service]
        PG[PostgreSQL 17]

        PVC[PersistentVolumeClaim - 2 GiB]
        PV[PersistentVolume]

        CM -. Configuration .-> V
        CM -. Configuration .-> W
        CM -. Configuration .-> R
        CM -. Database name .-> PG

        SEC -. Credentials .-> W
        SEC -. Credentials .-> R
        SEC -. Credentials .-> PG

        VS --> V
        RS --> R

        V --> REDISSVC
        W --> REDISSVC
        REDISSVC --> REDIS

        W --> DBSVC
        R --> DBSVC
        DBSVC --> PG

        PG --> PVC
        PVC --> PV
    end

    User --> VS
    User --> RS
```
