# Accepted starting assumptions

Working name: PaikariFlow. Initial niche: electrical-goods wholesalers in Bangladesh.
BDT, online-only, one base unit per SKU; manual payment references. Supplier payables,
full accounting, manufacturing, offline mode and live gateways are outside v1.

Workflow: purchase order -> receipt -> stock -> sales order -> reservation -> dispatch
-> invoice -> payment. Returns link to original deliveries and credit notes.

Core invariants for future modules:
- available = sellable on-hand minus reservations;
- no overselling; quantity and money use decimal;
- posted transactions are corrected by reversals, not direct edits;
- every business record is tenant-owned and branch permissions are server-enforced;
- repeated requests must not duplicate stock or payments.

These are planning assumptions, not customer-validated policies. Validate approval
limits, taxes, rounding, opening balances and returns with a pilot customer before launch.
