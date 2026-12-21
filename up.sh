#!/bin/bash

set -a
source .env
set +a

docker compose up -d --build \
  --scale teachers-service=${TEACHERS_REPLICAS}
