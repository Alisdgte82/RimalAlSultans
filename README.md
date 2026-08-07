# Hermes Placeholder Repository

Placeholder project for the [Hermes Agent](https://github.com/NousResearch/hermes-agent) devfile stack in the [devfile registry](https://github.com/devfile/registry).

The Hermes upstream repository is too large (~617 MB) to clone reliably during workspace startup within the default timeout. This lightweight repo serves as the starter project so that devfile commands appear in the IDE command palette ([eclipse-che/che#23479](https://github.com/eclipse-che/che/issues/23479)).

The Hermes container image ships pre-built — no source checkout is needed to run it.

## Retirement

Once [eclipse-che/che#23479](https://github.com/eclipse-che/che/issues/23479) is resolved and devfile commands no longer require a starter project to appear in the command palette, this repo should be retired and the devfile stack updated to point to the upstream repo or to drop the `starterProjects` section entirely.
