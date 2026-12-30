# GVK_ShipCoreFramework

The grid classes of the GV: Deserts of Kharak (GVK) server, as a content pack for the Ship Core Framework mod.

## Agent skills

### Required skills

Load skills with the Skill tool before you read or edit what they cover, in every task, follow-ups included.

Baseline, loaded first for any task here (skip it for typos, README, CI or git housekeeping):
- `se-dev-kharak`: GVK server context, zones, factions, naming and the owner's workflow.
- `se-dev-shipcore`: every core, limit and content pack definition here.

Triggers, loaded only when your task hits them:
- When you write player-facing text (Workshop description, release notes), load `elements-of-style`.
- When you edit AGENTS.md or CLAUDE.md, load `writing-for-agents`.

## Design and reference files

Commit the source of every live model under `Source/<item>/`, whatever its size, in the same pull request as the model: its finished `.blend`, small-grid version included, its build scripts and the `.blend` files they start from (owner, 2026-12-26). In a public repo, check each `.blend` for packed images first: the owner's concept art and game screenshots stay local.

Keep design notes, tool data, final renders, icons and reference images up to about 5 MB each in `Docs/design/<item>/`; put trial `.blend` files, high-resolution reference sheets and videos in `C:\Users\blayl\source\reference\GVK_ShipCoreFramework\<item>\` and link them from the design doc, never only in a session scratchpad. Full rule: `~/.agents/owner-rules/design-files.md`.
