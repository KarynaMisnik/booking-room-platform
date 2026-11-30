## Table of Contents

[Verify running containers](#verify-running-containers)

# Jenkins CI/CD — Live Demonstration

## 1. Verify running containers

```bash
docker ps
docker exec jenkins docker ps
```

Explain: Jenkins runs independently from the application and communicates with the host Docker Engine through the Docker socket (DooD).

## 2. Show the pipeline configuration

Open `Jenkinsfile` in the project root.

Show:

- `pollSCM('H/5 * * * *')` — automatic repository polling.
- Temporary .NET and Node.js build containers.
- Backend tests and frontend builds.
- Docker image builds and publishing using Jenkins credentials.

## 3. Demonstrate automatic triggering

Prepare a small documentation change before the demonstration:

```bash
git switch main
git pull origin main
git switch -c demo/jenkins-trigger
```

Make a harmless change to `README.md`, then:

```bash
git add README.md
git commit -m "Update documentation for Jenkins demonstration"
git push -u origin demo/jenkins-trigger
```

Create a GitHub pull request, wait for required checks, and merge it into `main`.

Open Jenkins at http://localhost:9090 and select `hotel-booking-platform`.

- Show Git Polling Log.
- Wait for Jenkins to detect the merge (approximately five minutes).
- Open the automatically triggered build.
- Show `Started by an SCM change` in Console Output.

Do not click **Build Now** when demonstrating automatic triggering.

## 4. Show pipeline execution

Open the graphical pipeline overview:

1. Checkout SCM (automatic)
2. Verify Workspace
3. Build Backend
4. Test Backend
5. Build Guest Frontend
6. Build Admin Frontend
7. Build Docker Images
8. Publish Docker Images

Open Console Output and search for `Passed: 69` (or the current test count).

Expected: all tests pass and all stages succeed.

Optional: show the previously failed build from Build History to demonstrate that failed tests prevent image publishing. Do not introduce another failing test.

## 5. Verify published images

```bash
docker images | grep jenkins
```

Open Docker Hub and show the `jenkins-N` tag matching the successful build number in each application repository:

- `karynamisnik/hotel-backend`
- `karynamisnik/hotel-frontend`
- `karynamisnik/hotel-admin-frontend`

## 6. Verify the running application

```bash
docker ps
```

Open:

- Guest frontend: http://localhost:8080
- Administration frontend: http://localhost:8081

Explain: Jenkins publishes new images but does not automatically redeploy the application. This is continuous delivery, not continuous deployment.

## Before class

- Verify Jenkins is running and monitoring `*/main`.
- Verify Docker Hub access and internet connectivity.
- Keep a previous successful build and failed build available as backup evidence.
- Allow time for PR checks, SCM polling, image builds and publishing. If time is limited, show a previously completed automatic build rather than waiting for a new one.
- Do not stop or recreate containers, expose credentials, or change release tags during the demonstration.
