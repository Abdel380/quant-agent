# Architecture

The root README maps modules to responsibilities. [ADR 0001](../adr/0001-modular-monorepo-foundation.md) records the current foundation and its limits. [GitHub setup](github-setup.md) lists repository administration tasks.

At this stage all twelve production projects are independent, and only the host has executable code. Each test project references the host. There are no business interfaces or cross-language runtime bridges. This deliberately leaves dependency direction open for team validation while providing a compilable solution.

When the first real vertical slice is designed, agree on contracts, reference direction, configuration and data boundaries, cancellation/error semantics, and how offline research artifacts will be evaluated and consumed. Record the decision before introducing cross-module dependencies.
