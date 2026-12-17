<!-- Template for the /breaking-change-doc skill; the writing rules are in SKILL.md. -->

# {{Headline: the changed behavior stated as a fact, without "new" or "now"}}

- **Ticket:** [{{CSHARP-NNNN}}](https://jira.mongodb.org/browse/{{CSHARP-NNNN}})
- **Ships in:** {{ version }}
<!-- OPTIONAL: other tickets that ship with or relate to this change. Repeat the item for each ticket. -->
- **Related:** [{{CSHARP-NNNN}}](https://jira.mongodb.org/browse/{{CSHARP-NNNN}}) {{one-line description}}
<!-- /OPTIONAL -->

{{Summary (1-3 sentences): the public API or behavior that changed, the direction (stricter, changed default, removed, renamed) and the motivation. Name the exact public members.}}

## {{ Behavior / API / etc }} before {{ version }}

{{Mechanism: what the behavior was before the version and why it was a problem. Say who is hit and under what conditions. Define the running example here. Keep it factual.}}

## {{ Behavior / API / etc }} since {{ version }}

Since {{ version }}, {{one-line statement of the rule}}:

<!-- Repeat the bullet for each rule. -->
- {{A rule of the behavior}}

<!-- OPTIONAL: the change surfaces as an exception or different output. Repeat the block below for each failing path, each with its exception details. -->
{{What fails, when, and with which exception type.}}

For example, {{the read, write or call path}} throws a `{{ExceptionType}}`:

```text
{{Exact message}}
```

{{Where the user sees a different or inner message, for example when using the API directly rather than as a member of a class.}}
<!-- /OPTIONAL -->

## Does this affect my application?

Your application is affected if {{all / any}} of these are true:

<!-- Repeat the bullet for each condition: the public API or configuration the user must be using (including indirect entry points), then the data or code shape that triggers the changed behavior. -->
- {{A condition for being affected}}

Your application is **not** affected if {{all / any}} of these are true:

<!-- Repeat the bullet for each unaffected case, for example an unchanged sibling API and who is responsible in that case (link to the Scenario). -->
- {{An unaffected case}}

<!-- OPTIONAL: keep together with the "Scenarios" section; delete both or neither. -->
More detailed examples with code and data are in [Scenarios](#scenarios).
<!-- /OPTIONAL -->

<!-- OPTIONAL: something that failed or behaved incorrectly before the change works since it. -->
The following cases were rejected or behaved incorrectly before {{ version }}, and work since {{ version }}:

<!-- Repeat the bullet for each fixed or newly supported case. -->
- {{A fixed case}}
<!-- /OPTIONAL -->

## What do I need to do?

<!-- OPTIONAL: keep "How to detect" only if the user needs extra steps or scripts to find out whether the breaking change affects them. -->
### How to detect

{{Detection steps: how to find out whether you are affected and what data you have. Use an ordered list if there are several steps.}}

```{{language, e.g. javascript}}
{{command}}       // {{what it lists; repeat the line for each variant for another data shape}}
```
<!-- /OPTIONAL -->

### How to fix

{{Intro: the changes to apply to code, data or infrastructure to mitigate the breaking change.}}

<!-- Repeat the bullet for each fix or step. -->
- {{What to change, with code or script examples if applicable}}

<!-- OPTIONAL: keep only if the change has a setting, switch or compatibility option that restores the behavior before the change. -->
### Temporary workaround

{{The setting, switch or option that keeps the behavior from before the change, and how to apply it.}}

```csharp
// ⚠️ {{What this workaround gives up, for example a weaker security posture}}
{{Code or configuration that applies the workaround}}
```

{{What the workaround costs (for example a weaker security posture), who should use it, and when it will be removed, if known.}}
<!-- /OPTIONAL -->

<!-- OPTIONAL: keep when the change has distinct user situations that need code and data to explain; delete together with the link in "Does this affect my application?". -->
## Scenarios

These cases show the code, the stored data and the fix for specific situations.

<!-- Repeat the "### N." block below once per scenario. A trivial scenario may be reduced to one code block, a sentence on the behavior change, and **Fix.** -->
### N. {{Scenario title: the user's situation}}

<!-- OPTIONAL: omit if there is no user code. -->
**Code**

```csharp
// ❌ {{Why this code breaks or misbehaves since {{ version }}}}
{{Minimal user code that triggers the change, using the running example}}
```
<!-- /OPTIONAL -->

<!-- OPTIONAL: omit if no stored or wire data is involved. -->
**Data**

```json
{{Minimal stored or wire data that triggers the change}}
```
<!-- /OPTIONAL -->

**What changed.** {{The behavior before vs. since the version, for this exact code and data. List sibling cases that behave the same way and cases that are unchanged, so the reader can generalize. If the rule has exact criteria, list them as bullets (`- {{criterion}}`).}}

**Fix.** {{Recommended fix in prose. Prefer the least invasive fix first; say what NOT to do and why.}}

```csharp
// ✅ {{Fix label. For several options, label each ("Fix, option 1: ...") and use one code block each; options that share code may share a label.}}
{{Fix code. If the fix is a small edit of the Code above, use a diff code block (lines starting with - and +) instead, with no marker line.}}
```

{{Caveats of the fix: what it accepts or rejects, and how to extend it.}}
<!-- /OPTIONAL -->
