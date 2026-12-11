---
name: breaking-change-doc
description: Produce a "breaking change details" document (docs/breaking-changes/{version}/CSHARP-NNNN-breaking-change.md) for the C# driver from actual changes (git diff / branch / PR) or from a change plan. Use when a change alters public behavior, defaults, exception types, serialized BSON shape or security posture, and users need upgrade guidance. Trigger on "write the breaking change doc", "breaking change details", "upgrade guide for CSHARP-NNNN".
argument-hint: '<ticket CSHARP-NNNN> <version> ["<changeset description>" | <base-ref> [<head-ref>] | --plan <path-or-text>]'
allowed-tools: Bash, Read, Glob, Grep, Write, Edit
---

# breaking-change-doc

Write the user-facing breaking-change document for one change, following `template.md` in this skill folder.

User args: `$ARGUMENTS`

**Required parameters**

- **Ticket**: `CSHARP-NNNN`, the headline ticket.
- **Version**: the driver version that first ships the change (for example `3.9.0`).

Both must be given in the args or the user's message. Exceptions and rules:

- In Diff mode a missing Ticket may be taken from the branch name or the commit subjects (`git log <base>..<head> --format=%s`), only if exactly one ticket key is found.
- Never infer the Version. Ask the user.
- If a parameter is missing, ask and do not continue until both are provided.

## Step 1: Determine the input mode

- **Diff mode** (default): the changeset is `git diff <base>...<head>`, given as a description (for example "the last 3 commits"), as refs (`<base-ref> [<head-ref>]`), or not given (base `main`, head `HEAD`; say the defaults are used). Resolve a description to a range and state the refs and the `git diff` command before continuing. If it is ambiguous or a ref does not exist, ask; never fall back silently to `main`. Uncommitted changes are included only if the range has no commits; if it has commits and the working tree also has uncommitted changes to the source, ask whether to include them.
- **Plan mode**: args contain `--plan`, or the user gave a description of intended changes. The plan is the source of truth for the "after"; read the code it names, and run the baseline release, to verify the "before". The changed code does not exist, so nothing about the "after" can be run or compiled: mark each such result, message and fix `TODO: verify (plan)` and never invent it. The Ticket must be given (it is not inferred).

## Step 2: Establish the baseline and confirm it is breaking

Apply "Versioning conventions" in AGENTS.md to find the baseline release tag and classify each candidate change. Record the baseline tag for Step 3 and the report.

If nothing is a break, say so and stop. In plan mode, note which statements are unverified.

## Step 3: Gather the facts

Collect from code and tests, not from memory:

- The public types, members and settings touched, with the old rules (`git show <tag>:<path>`) and the new rules (from the diff or the plan).
- The motivation (JIRA, PR, commits). For security fixes, state the risk as who can do what, without an exploit recipe.
- **Exact error messages and exception types**, from a real run or a test that asserts them (plan mode: for the "before" only; for the "after" take the text from the plan or mark it `TODO: verify (plan)`).
- Who is affected, including indirect entry points (helpers, conventions), and the closest unchanged sibling APIs (to name them, not to describe them).
- Cases that failed before the change and work since.
- Any setting that keeps the previous behavior.
- Related ticket keys with one-line descriptions.
- For each distinct user situation, a minimal code sample and the data that triggers it, preferably from existing tests, on one running example.
- Detection steps (see "How to detect") and fix options ranked simplest first, with trade-offs. Compile every fix, and run it if feasible (plan mode: not possible; mark `TODO: verify (plan)`).
- Anything uncertain: mark `TODO: verify` with the doubt; do not assume.

If the changes include unrelated breaking changes (different nature, functionality or security issue), stop and ask whether to produce several documents.

## Step 4: Write the document

Copy `template.md` to `docs/breaking-changes/{version}/CSHARP-NNNN-breaking-change.md` (`{version}` is the Version parameter; create the directory if missing) and fill it in. For several documents, use `docs/breaking-changes/{version}/CSHARP-NNNN-<suffix>-breaking-change.md`, each with its own Ticket and Version (ask for them). One document covers the headline ticket; other tickets go in the template's related-tickets item, and those needing their own examples become separate cases.

**Fill-in rules**

- Replace every `{{placeholder}}`; delete all HTML comments and `OPTIONAL` markers.
- Keep or delete each `OPTIONAL` block as a whole. Repeat blocks where a `Repeat` comment says so.
- Preserve the template's sections, order and headings. Order repeated items most common first, then edge cases; titles describe the user's situation, not driver internals.
- Every cross-reference must point at something that still exists.
- **Before and after symmetry.** The "before" and "after" sections show the same calls in the same order in one `csharp` block each, with results as trailing `//` comments (exception messages in the same form). Take results from a real run of both versions (plan mode: only the "before" is run; the "after" results are `TODO: verify (plan)`). If the behavior is not a call and result (removed member, changed default), use a before/after pair of the same shape. These blocks get no status marker. If one half cannot be produced, say why in one sentence.
- **How to detect** assumes the reader has not upgraded yet. Prefer, in order:
  1. Code searches (`grep`/`rg` patterns) for changed members, settings and indirect entry points; say what a match does and does not prove.
  2. Data searches (mongosh queries, config and connection string searches), one per data shape.
  3. A behavior check that runs on the current driver and reports whether the application depends on the old behavior.

  Add an "after the upgrade" check (log, exception, failing test) only when nothing above works; label it and put it last. Test every pattern, query and snippet on the version before the change with a matching and a non-matching sample, and state the limits of the search. Use neutral blocks.

**Audience and style**

- Write for an application developer upgrading. Lead with observable behavior, use their vocabulary, no internal class names.
- **Every statement must inform or tell the reader what to do.** Do not describe what does not exist or need action ("there is nothing to query", "no workaround exists"); delete the optional block or leave the item out. Exception: a missing replacement the reader would look for.
- **Document only what the change alters.** Do not restate behavior, defaults or rules the change leaves as they were, and do not list mechanisms that still apply. Naming the closest confusable unchanged API is enough for "not affected". Keep a sentence only if the reader's code, data or configuration behaves differently or it tells them what to do.
- Short paragraphs, one idea each, plain sentences, no marketing language. No emojis except status markers.
- **Status markers.** The first line of a code block is a comment with one marker and a short reason:
  - `❌` code that breaks or behaves differently: Scenario **Code** blocks.
  - `⚠️` works but is discouraged or costly: **Temporary workaround** blocks.
  - `✅` recommended code: **Fix** blocks.

  For `json` and `text` blocks put the marker in the sentence before the block. A small edit of broken code is a `diff` block with no marker line. Neutral blocks (searches, exact messages, correct data) get none.
- Wrap every class, member, parameter, exception type, namespace, setting value and file name in backticks, using exact public names.
- Do not use "new", "now", "old", "previous", "currently" or "used to" for behavior (fine inside API names and quoted messages). Anchor with "before {{ version }}" and "since {{ version }}", using the Version parameter.
- **Scenarios section:** do not mention the version; write "before the change" and "after the change". Keep text minimal: one short sentence per behavior, one-line markers.
- Pair every "X is rejected since {{ version }}" with an example and a fix.
- Use ONE running example with invented neutral names (`MyApp`, `Canvas`, `Payload`). Never use customer data.
- New files: UTF-8 without BOM, LF endings. Preserve the BOM when editing an existing file.

## Step 5: Verify before reporting

- Every public identifier exists (`Grep`; plan mode: the existing ones), and every error message matches the code or test that produces it.
- Every code sample compiles, including the ❌ blocks (they are the user's existing code). Plan mode: only the "before" code and ❌ blocks are checked; planned APIs and fixes stay `TODO: verify (plan)`.
- Every ❌ block has a matching ✅ fix, and every marker has a reason.
- No placeholders, comments, `OPTIONAL` markers or unmentioned `TODO: verify`; every link, ticket key and version is correct.
- Structure matches `template.md`.
- "How to detect" works before the upgrade and every search was tested.
- Before and after sections are symmetrical.
- No sentence restates unchanged behavior.
- The document matches the diff or plan (plan mode: the plan's stated behavior, not code): nothing claimed that the change does not do, no break left undocumented.

## Step 6: Report

Reply with: the path written, the baseline tag, the Ticket and Version used (state "Ticket was obtained indirectly from <source>, please double-check" if applicable), which `OPTIONAL` blocks were kept or dropped, the breaks documented (one line each), and anything unverified or assumed (in plan mode, the list of `TODO: verify (plan)` items). Do not commit unless asked; a commit message starts with the Ticket: `CSHARP-NNNN: Add breaking change details`.
