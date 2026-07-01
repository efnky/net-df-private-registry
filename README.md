# net-df-private-registry — Bölüm 3

Dockerfile: `sdk:8.0` build (self-contained, InvariantGlobalization) → runtime base **mcr olmayan registry'den** (`public.ecr.aws/docker/library/debian:12-slim`), net8.0.
Beklenen: bilinmeyen registry/base → libc=unknown → OTel inject SKIP; build+boot çalışmalı. Port 8080. Kök endpoint: `net-df-private-registry (...)`.
