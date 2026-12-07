# Coding standards

Judgement calls for review. Mechanical rules are enforced by `scripts/check.sh`, not listed here. The glossary (`GLOSSARY.md`) and the ADRs (`docs/adr/`) also apply.

## API behaviour

- **Lists people read sort case-insensitively.** Ordering by a name or title compares without case, so "acme" sits next to "Acme" and before "Zeta". A test for the ordering uses mixed-case values.
- **Errors speak the API's language.** Every error is keyed by the field name a client sends (`name`, `address.city`, `companyId`) and its message names no internal type, namespace or class.

## Tests

- **Every request field's rules have an HTTP test.** Required, trimming and maximum length are each proven through the API, the maximum at the limit and one over. Domain tests alone don't prove the rule reaches the client.
