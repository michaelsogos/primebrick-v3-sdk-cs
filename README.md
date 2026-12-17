# PrimeBrick.Sdk

Part of the [primebrick](https://github.com/michaelsogos) polyglot fabric — the C# conformance consumer of `primebrick-v3-fabric-spec`.

**Status: pre-conformance scaffold.** This repository carries the activation baseline (CS-W00): enforcement chain, project hygiene, CI. Implementation surface arrives surface-per-surface through the conversion pipeline, measured against the fabric compliance matrix — never claimed ahead of execution.

## The chain

```bash
docker build -t primebrick-v3-sdk-cs:dev --target dev -f Dockerfile .
MSYS_NO_PATHCONV=1 docker run --rm -v "/path/to/primebrick-parent:/ws" -v primebrick-nuget-cache:/nuget-cache -w /ws/primebrick-v3-sdk-cs primebrick-v3-sdk-cs:dev bash scripts/chain.sh
```

standards → build → test. First failing gate stops the chain.

## License

MIT — see [LICENSE](LICENSE).
