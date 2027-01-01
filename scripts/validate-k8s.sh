
#!/usr/bin/env bash

set -euo pipefail

NAMESPACE="${NAMESPACE:-voting-app}"
EXPECTED_CONTEXT="${EXPECTED_CONTEXT:-minikube}"

echo "========================================"
echo "Voting App Kubernetes Validation"
echo "========================================"

CURRENT_CONTEXT=$(kubectl config current-context)

if [[ "$CURRENT_CONTEXT" != "$EXPECTED_CONTEXT" ]]; then
    echo "ERROR: Unexpected Kubernetes context"
    echo "Current: $CURRENT_CONTEXT"
    echo "Expected: $EXPECTED_CONTEXT"
    exit 1
fi

echo "[PASS] Kubernetes context verified"

kubectl get namespace "$NAMESPACE" >/dev/null

echo "[PASS] Namespace exists"

DEPLOYMENTS=(postgres redis vote worker result)

for deployment in "${DEPLOYMENTS[@]}"; do
    echo "Checking deployment: $deployment"

    kubectl rollout status deployment/"$deployment" \
        -n "$NAMESPACE" \
        --timeout=120s

    READY=$(kubectl get deployment "$deployment" \
        -n "$NAMESPACE" \
        -o jsonpath='{.status.readyReplicas}')

    DESIRED=$(kubectl get deployment "$deployment" \
        -n "$NAMESPACE" \
        -o jsonpath='{.spec.replicas}')

    if [[ "${READY:-0}" -lt 1 || "$READY" != "$DESIRED" ]]; then
        echo "ERROR: Deployment $deployment is not ready"
        exit 1
    fi
done

echo "[PASS] All deployments available"

for service in vote result redis db; do
    kubectl get service "$service" \
        -n "$NAMESPACE" >/dev/null
done

echo "[PASS] All required services exist"

kubectl get configmap voting-app-config \
    -n "$NAMESPACE" >/dev/null

kubectl get secret postgres-secret \
    -n "$NAMESPACE" >/dev/null

echo "[PASS] Configuration resources exist"

PVC_STATUS=$(kubectl get pvc postgres-pvc \
    -n "$NAMESPACE" \
    -o jsonpath='{.status.phase}')

if [[ "$PVC_STATUS" != "Bound" ]]; then
    echo "ERROR: PostgreSQL PVC is not bound"
    exit 1
fi

echo "[PASS] PostgreSQL PVC is bound"

REDIS_STATUS=$(kubectl exec deployment/redis \
    -n "$NAMESPACE" -- redis-cli ping)

if [[ "$REDIS_STATUS" != "PONG" ]]; then
    echo "ERROR: Redis connectivity check failed"
    exit 1
fi

echo "[PASS] Redis is responding"

kubectl exec deployment/postgres \
    -n "$NAMESPACE" -- \
    sh -c '
        PGPASSWORD="$POSTGRES_PASSWORD" \
        psql -h 127.0.0.1 \
            -U "$POSTGRES_USER" \
            -d "$POSTGRES_DB" \
            -w -v ON_ERROR_STOP=1 \
            -c "SELECT 1;" >/dev/null
    '

echo "[PASS] PostgreSQL query successful"


# ------------------------------------------
# Validate Kubernetes health probe configuration
# ------------------------------------------

for service in postgres redis vote result worker; do

    for probe in startupProbe readinessProbe livenessProbe; do

        probe_config=$(
            kubectl get deployment "$service" \
              -n voting-app \
              -o "jsonpath={.spec.template.spec.containers[0].${probe}}"
        ) || exit 1

        if [[ -z "$probe_config" ]]; then
            echo "[FAIL] $service missing $probe"
            exit 1
        fi

        echo "[PASS] $service has $probe"

    done

done

echo "[PASS] All required health probes configured"


echo "========================================"
echo "Infrastructure validation successful"
echo "========================================"
