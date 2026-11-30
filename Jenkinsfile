// Defines the entire CI/CD workflow
pipeline {
    agent any // Runs the pipeline on an available Jenkins executor

    triggers {
        pollSCM('H/5 * * * *') // Checks the Git repository for changes approximately every five minutes
    }

// Defines the individual phases of the pipeline
    stages {
        stage('Verify Workspace') {
            steps {
                sh 'pwd'
                sh 'ls -la'
            }
        }
    }
}