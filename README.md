## Prereqs
- minikube
- kubectl
- helm
- docker (used by minikube driver)
- dotnet 8 SDK


## Quick start (Minikube, WSL or Linux)
1. Start Minikube (docker driver):
minikube start --driver=docker


2. Enable ingress addon:
minikube addons enable ingress


<!-- 3. Install cert-manager (for local self-signed TLS):
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/latest/download/cert-manager.yaml -->


4. Build image inside Minikube (so we do not push to external registry):
eval $(minikube docker-env)
docker build -t dotnet-api:v1 -f docker/Dockerfile .


5. Deploy Helm chart (uses nip.io host automatically):
helm install api-prods . -f values-prod.yaml -n dotnet-api-prod


6. Get Minikube IP and sample URL:
MINIKUBE_IP=$(minikube ip)
echo "https://api.$MINIKUBE_IP.nip.io"


7. Test:
curl -k https://api.$MINIKUBE_IP.nip.io/health


8. Cleanup:
helm uninstall myapi
kubectl delete -f https://github.com/cert-manager/cert-manager/releases/latest/download/cert-manager.yaml
minikube stop