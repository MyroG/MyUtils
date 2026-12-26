---
layout: default
title: Random events
nav_order: 4
parent: Examples
---

# Randomize a custom event

Use **MyEventSender** to send to every target together. Enable **Randomize** to reveal **Probability (%)**. At **25%**, each trigger has a one-in-four chance of sending to the whole list. At **0%** nothing fires, and at **100%** every trigger fires. Leave **Randomize** off to send every time.

Use **MyRandomEventSender** to pick one target per send. For example, assign three sound players and set **Event Name** to `SetOn` to play one at random. Each assigned slot has equal odds. Empty slots are skipped and the same target can be picked twice in a row.

Both senders use **Local** scope. **MyRandomEventSender** picks exactly one assigned target per trigger, before any delay. Only **MyEventSender** has **Randomize** and **Probability** settings.

[All examples]({% link examples.md %}) · [Script reference]({% link components.md %})
