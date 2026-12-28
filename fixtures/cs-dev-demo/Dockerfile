# cs-dev-demo dev image — the lane instance mounts the LIVE source at runtime;
# the image is only the pinned execution environment (SDK + curl for probes).
# dotnet watch does the hot reload — polling is mandatory because inotify
# events do not propagate through virtiofs mounts (rs-lane lesson, measured).
FROM mcr.microsoft.com/dotnet/sdk:10.0.404-noble AS dev

RUN apt-get update \
 && apt-get install -y --no-install-recommends curl \
 && rm -rf /var/lib/apt/lists/*

ENV DOTNET_USE_POLLING_FILE_WATCHER=1 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    NUGET_PACKAGES=/nuget-cache

WORKDIR /brick
