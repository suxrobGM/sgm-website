---
paths:
  - "src/SGM.WebApp/Components/Pages/Payment/**"
  - "src/SGM.WebApp/**/*FreeKassa*.cs"
---

# FreeKassa payments

This site is the registered merchant and proxies payments for meat.gg:

1. meat.gg sends the customer to `/pay/freekassa` with a signed link. `/pay/new` makes such links by
   hand, behind a passphrase.
2. The customer pays on FreeKassa and returns to `/pay/status`.
3. FreeKassa calls `api/freekassa/notify`, which relays the payment to meat.gg.

- Amounts are signed as strings, so `500` and `500.00` have different signatures. Pass them through
  unchanged.
- Verify the signature before anything else in the webhook. It is the only protection there: `DisableAntiforgery` turns
  off the check of where a request comes from.
- Answer `YES` only after the relay succeeds. FreeKassa resends the notification until it gets `YES`,
  so meat.gg can receive the same order twice.
- Order ids starting with `gen-` come from `/pay/new` and are not relayed.
- `/pay/status` only links back to https URLs on meat.gg and suxrobgm.net. Keep that check.
- `ProxySecret` must match `FREEKASSA_PROXY_SECRET` on meat.gg.
