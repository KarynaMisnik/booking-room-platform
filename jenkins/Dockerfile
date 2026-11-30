# Reuses the official Jenkins image
FROM jenkins/jenkins:lts-jdk21

# 	Grants permission to install packages
USER root

# Installs the Docker package and removes temporary package lists
RUN apt-get update && \
    apt-get install -y --no-install-recommends docker-cli && \
    rm -rf /var/lib/apt/lists/*

# Switches back to the non-root user    
USER jenkins