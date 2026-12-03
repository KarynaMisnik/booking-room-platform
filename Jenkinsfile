// Defines the entire CI/CD workflow
pipeline {
    agent any // Runs the pipeline on an available Jenkins executor

    triggers {
        pollSCM('H/2 * * * *') // Checks the Git repository for changes approximately every five minutes
    }

// Defines the individual phases of the pipeline
    stages {
        stage('Verify Workspace') {
            steps {
                sh 'pwd'
                sh 'ls -la'
            }
        }
        stage('Build Backend') {
    steps {
        sh '''
            HOST_WORKSPACE="$(docker volume inspect jenkins_home --format '{{.Mountpoint}}')/${WORKSPACE#/var/jenkins_home/}"

            docker run --rm \
                --user "$(id -u):$(id -g)" \
                -e HOME=/tmp \
                -e DOTNET_CLI_HOME=/tmp \
                -e NUGET_PACKAGES=/tmp/nuget \
                -v "$HOST_WORKSPACE:/app" \
                -w /app/backend \
                mcr.microsoft.com/dotnet/sdk:10.0 \
                dotnet build
        '''
    }
}

stage('Test Backend') {
    steps {
        sh '''
            HOST_WORKSPACE="$(docker volume inspect jenkins_home --format '{{.Mountpoint}}')/${WORKSPACE#/var/jenkins_home/}"

            docker run --rm \
                --user "$(id -u):$(id -g)" \
                -e HOME=/tmp \
                -e DOTNET_CLI_HOME=/tmp \
                -e NUGET_PACKAGES=/tmp/nuget \
                -v "$HOST_WORKSPACE:/app" \
                -w /app \
                mcr.microsoft.com/dotnet/sdk:10.0 \
                dotnet test tests/Backend.Tests/Backend.Tests.csproj
        '''
    }
}

stage('Build Guest Frontend') {
    steps {
        sh '''
            HOST_WORKSPACE="$(docker volume inspect jenkins_home --format '{{.Mountpoint}}')/${WORKSPACE#/var/jenkins_home/}"

            docker run --rm \
                --user "$(id -u):$(id -g)" \
                -e HOME=/tmp \
                -v "$HOST_WORKSPACE:/app" \
                -w /app/frontend \
                node:24-alpine \
                sh -c 'npm ci && npm run build'
        '''
    }
}
stage('Build Admin Frontend') {
    steps {
        sh '''
            HOST_WORKSPACE="$(docker volume inspect jenkins_home --format '{{.Mountpoint}}')/${WORKSPACE#/var/jenkins_home/}"

            docker run --rm \
                --user "$(id -u):$(id -g)" \
                -e HOME=/tmp \
                -v "$HOST_WORKSPACE:/app" \
                -w /app/admin-frontend \
                node:24-alpine \
                sh -c 'npm ci && npm run build'
        '''
    }
}
stage('Build Docker Images') {
    steps {
        sh '''
            docker build -t hotel-backend:jenkins-${BUILD_NUMBER} ./backend

            docker build -t hotel-frontend:jenkins-${BUILD_NUMBER} ./frontend

            docker build -t hotel-admin-frontend:jenkins-${BUILD_NUMBER} ./admin-frontend
        '''
    }
}
stage('Publish Docker Images') {
    steps {
        withCredentials([usernamePassword(
            credentialsId: 'dockerhub-credentials',
            usernameVariable: 'DOCKERHUB_USER',
            passwordVariable: 'DOCKERHUB_TOKEN'
        )]) {
            sh '''
                set +x

                export DOCKER_CONFIG="$(mktemp -d)"
                trap 'rm -rf "$DOCKER_CONFIG"' EXIT

                echo "$DOCKERHUB_TOKEN" | docker login \
                    -u "$DOCKERHUB_USER" --password-stdin

                for IMAGE in hotel-backend hotel-frontend hotel-admin-frontend
                do
                    docker tag "$IMAGE:jenkins-${BUILD_NUMBER}" \
                        "$DOCKERHUB_USER/$IMAGE:jenkins-${BUILD_NUMBER}"

                    docker push "$DOCKERHUB_USER/$IMAGE:jenkins-${BUILD_NUMBER}"
                done
            '''
        }
    }
}
    }
}