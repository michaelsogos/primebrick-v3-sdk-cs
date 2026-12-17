# syntax=docker/dockerfile:1
# PrimeBrick.Sdk — ONE multi-stage Dockerfile (dev-container doctrine W21):
# the `runtime` baseline IS the production toolchain exactly — the pinned
# .NET SDK that CI uses. `dev` is a purely additive layer activated at
# docker level (--target dev), never project files.
# Smart App Control is bypassed by architecture: the container world simply
# has no SAC — it is never disabled or weakened on the host.

# ── runtime — production baseline toolchain (pinned exact) ──────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0.404-noble AS runtime
WORKDIR /src

# ── dev — additive layer: dev-loop conveniences only ────────────────────────
FROM runtime AS dev
ENV NUGET_PACKAGES=/nuget-cache
