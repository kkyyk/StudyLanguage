<!--
================================================================================
SYNC IMPACT REPORT
================================================================================
Version change: 1.0.0 → 1.0.1

Modified Sections:
  - Added "Project Context" section clarifying brownfield status

Rationale:
  This is a PATCH-level update that adds contextual clarification without
  changing any principles or governance rules. The new section helps developers
  understand this is a completed brownfield project where constitution serves
  as documentation of implemented practices rather than greenfield guidance.

Templates Status:
  ✅ No template changes required - this is documentation-only clarification

Follow-up Actions: None
================================================================================
-->

# StudyLanguage Constitution

## Project Context

**Project Status**: Brownfield (Completed Implementation)

This constitution documents the architectural principles and development practices **already implemented** in the StudyLanguage codebase. This is NOT a greenfield project - all features have been built, tested, and delivered following these principles.

**Key Facts**:
- All User Stories (US1-US4) are complete and deployed
- Test suite is comprehensive (42/42 passing: Contract, Service, Integration tests)
- Production-ready with Docker support, multi-database capability (SQLite/MSSQL), and observability
- Frontend and backend fully integrated as a single ASP.NET Core SPA application

**Constitution Purpose**:
- **For Maintainers**: This document explains WHY the code is structured the way it is
- **For Future Changes**: New features or modifications MUST follow these existing patterns for consistency
- **For Onboarding**: Use this as a reference to understand the project's architectural decisions

This constitution serves as both: (1) a record of what was done, and (2) a guide for maintaining consistency in future work.

## Core Principles

### I. Clarity Over Cleverness

All code MUST prioritize readability and clarity over clever optimizations or abstractions.

- Code MUST be understandable by a developer unfamiliar with the codebase within 5 minutes
- Variable, function, and class names MUST clearly express their purpose and intent
- Complex logic MUST include explanatory comments; simple code SHOULD be self-documenting
- Premature optimization is PROHIBITED; optimize only when profiling proves necessity
- Abstractions MUST simplify understanding, not obscure intent

**Rationale**: Code is read far more often than it is written. Clarity reduces onboarding time, debugging effort, and maintenance burden.

### II. Test-Driven Development (TDD) — NON-NEGOTIABLE

All new features MUST follow the TDD cycle: Red → Green → Refactor.

- Tests MUST be written BEFORE implementation code
- Tests MUST fail initially (Red phase) to prove they test the right behavior
- Implementation MUST be minimal to pass tests (Green phase)
- Refactoring MUST occur only after tests pass; tests MUST remain green
- No feature branch may merge without passing test coverage for new functionality
- Contract tests MUST exist for all public APIs and service boundaries

**Rationale**: TDD ensures every line of code has a reason to exist, prevents regression, and produces inherently testable designs.

### III. Structured Observability

Every service MUST emit structured logs and traceable metrics.

- All log entries MUST use structured format (JSON) with consistent fields: timestamp, level, correlation_id, service, message
- Every request MUST carry a correlation/trace ID propagated across service boundaries
- Metrics MUST be exposed for: latency (p50, p95, p99), error rates, throughput, and resource utilization
- Error logs MUST include stack traces, input context (sanitized), and recovery suggestions
- Observability code MUST NOT be an afterthought; it is part of the definition of done

**Rationale**: Production debugging without observability is guesswork. Structured data enables automated alerting, dashboards, and root cause analysis.

### IV. Minimum Viable Complexity

If a simpler approach works, adopt it first.

- Solutions MUST start with the simplest viable implementation
- Additional complexity MUST be justified with documented evidence (performance data, user requirements, technical constraints)
- YAGNI (You Aren't Gonna Need It): Do NOT implement features "just in case"
- Dependencies MUST be minimized; each external library requires justification
- Configuration SHOULD use sensible defaults; only expose options users actually need

**Rationale**: Complexity is the enemy of reliability. Every layer of abstraction is a potential failure point and cognitive overhead.

### V. Library-First Architecture

Every feature MUST start as a self-contained, independently testable module or library.

- Features MUST be designed as libraries first, then integrated into applications
- Libraries MUST have zero knowledge of their host application (no upward dependencies)
- Each library MUST include: clear public API, comprehensive tests, usage documentation
- Libraries MUST be independently versioned and releasable
- Inter-library dependencies MUST form a directed acyclic graph (no circular dependencies)

**Rationale**: Library-first forces separation of concerns, enables parallel development, and produces reusable, testable components.

### VI. Intent-Driven Development

Every line of code MUST trace back to a documented user or business intent.

- All implementations MUST reference a user story, requirement, or business objective
- Code without traceable intent is technical debt and MUST be flagged for review
- Commit messages MUST reference the intent being addressed (e.g., "Implements US-001: User login")
- Dead code and unused features MUST be removed promptly
- Speculative features without clear intent are PROHIBITED

**Rationale**: Code that doesn't serve a purpose wastes resources and clutters the codebase. Traceability enables impact analysis and prioritization.

### VII. Clean Architecture (KISS)

Architecture MUST follow clean architecture principles with simplicity as the guiding constraint.

- Dependencies MUST point inward: external frameworks → interfaces → use cases → entities
- Business logic MUST be independent of UI, database, and external services
- Layers MUST communicate through well-defined interfaces, not concrete implementations
- The simplest architecture that meets requirements MUST be chosen
- Architectural decisions MUST be documented with rationale in ADRs (Architecture Decision Records)

**Rationale**: Clean architecture enables technology changes without business logic rewrites. KISS ensures architecture serves the product, not the other way around.

## Quality Gates

Code MUST pass all quality gates before merge:

- **Test Coverage**: New code MUST have tests; coverage MUST NOT decrease
- **Lint & Format**: All code MUST pass linting and formatting checks (automated)
- **Observability Check**: New services/endpoints MUST include logging and metrics
- **Complexity Review**: New abstractions MUST include justification comments
- **Intent Traceability**: PRs MUST reference the user story or requirement being addressed
- **Documentation**: Public APIs MUST have updated documentation

## Development Workflow

1. **Specification**: Define user stories with acceptance criteria (spec.md)
2. **Planning**: Create implementation plan with constitution compliance check (plan.md)
3. **Test First**: Write failing tests based on acceptance criteria
4. **Implement**: Write minimal code to pass tests
5. **Refactor**: Improve design while keeping tests green
6. **Review**: Verify all quality gates and constitution compliance
7. **Merge**: Only after all checks pass

## Governance

This Constitution supersedes all other development practices and conventions.

- All code reviews MUST verify constitution compliance
- Violations MUST be documented and remediated before merge
- Complexity beyond simple solutions MUST include written justification
- Constitution amendments require: documented proposal, team review, version increment, migration plan for existing code

**Amendment Process**:
1. Propose change with rationale in a pull request to this document
2. Team review with minimum 48-hour comment period
3. Unanimous consent for principle changes; majority for clarifications
4. Update version following semantic versioning rules
5. Document migration requirements for existing code if applicable

**Versioning Policy**:
- MAJOR: Principle removal or backward-incompatible redefinition
- MINOR: New principle or material expansion of existing guidance
- PATCH: Clarification, wording improvements, typo fixes

**Version**: 1.0.1 | **Ratified**: 2026-01-12 | **Last Amended**: 2026-01-14
