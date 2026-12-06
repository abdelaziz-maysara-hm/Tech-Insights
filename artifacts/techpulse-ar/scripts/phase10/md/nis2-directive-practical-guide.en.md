NIS2, Directive (EU) 2022/2555, is the EU's main cybersecurity law for organisations that run essential services. Member states had to turn it into national law by 17 October 2024. Many were late, and by late 2026 most, though not all, had national laws in force. That delay matters less than it seems: the obligations come from the directive, and national laws mostly add the registration process, the authority you report to, and local details.

This guide is for IT and security teams who need to know, in practical terms, whether NIS2 applies and what it asks for. It is not legal advice; your national law and regulator have the final word.

## Does it apply to you?

NIS2 covers medium and large organisations in the sectors listed in its two annexes. As a rule, "medium" means 50 or more employees, or annual turnover and balance sheet above €10 million. Some entities are covered regardless of size, such as DNS service providers, top-level domain registries and qualified trust service providers.

- **Annex I (high criticality):** energy, transport, banking, financial market infrastructure, health, drinking water, waste water, digital infrastructure (including cloud, data centres, CDNs, DNS), ICT service management (managed service and managed security service providers), public administration and space.
- **Annex II (other critical sectors):** postal and courier services, waste management, chemicals, food, manufacturing of medical devices, computers, electronics, machinery and vehicles, digital providers (marketplaces, search engines, social networks) and research.

Entities are classed as **essential** or **important**; both have the same security duties, but supervision and maximum fines differ.

**Outside the EU?** If you offer covered services in the EU, you may be in scope directly. Even if you are not, your EU customers must manage supply-chain risk under NIS2, so expect security questionnaires and contract clauses. This is how NIS2 reaches many providers in the Middle East and North Africa.

## What it requires

**Article 20: governance.** The management body must approve the cybersecurity risk-management measures, oversee them, and can be held liable for failures. Members of management must take training.

**Article 21: risk-management measures.** An "all-hazards" approach covering at least:

1. Risk analysis and information system security policies
2. Incident handling
3. Business continuity, backup management, disaster recovery and crisis management
4. Supply chain security
5. Security in acquisition, development and maintenance, including vulnerability handling and disclosure
6. Policies to assess the effectiveness of these measures
7. Basic cyber hygiene and training
8. Cryptography and, where appropriate, encryption
9. Human resources security, access control and asset management
10. Multi-factor or continuous authentication, and secured communications

For digital infrastructure and ICT service providers, Commission Implementing Regulation (EU) 2024/2690 spells these measures out in technical detail.

**Article 23: incident reporting** for significant incidents, to the national CSIRT or authority:

| Deadline | What |
|---|---|
| Within 24 hours of becoming aware | Early warning, including whether it may be malicious or cross-border |
| Within 72 hours | Incident notification with an initial assessment |
| Within one month | Final report with root cause and mitigation |

**Article 34: fines.** Up to €10 million or 2% of worldwide annual turnover for essential entities, and €7 million or 1.4% for important entities, whichever is higher.

## A 90-day starting plan

1. **Confirm scope** with legal: sector, size, which countries, essential or important. Register with the national authority where required.
2. **Brief the board** and set up the approval and training cycle Article 20 expects.
3. **Gap assessment against Article 21**, using ISO/IEC 27001 controls if you already have them; most map well.
4. **Rehearse reporting.** Write the 24/72-hour process, decide who files, and run a tabletop. Our [SOC incident response guide](/article/soc-incident-response-guide) is a good base.
5. **Supplier inventory**: which suppliers touch critical systems, what you require from them, how you check.
6. **Quick technical wins**: MFA everywhere ([our Conditional Access baseline](/article/entra-conditional-access-baseline)), tested backups, [vulnerability management](/article/endpoint-vulnerability-management-guide) and [network segmentation](/article/network-segmentation-compliance).

## FAQ

### Is NIS2 already in force?

The directive is in force and the transposition deadline was 17 October 2024. Most member states have national laws in force; check the status and registration deadlines in each country where you operate.

### Does NIS2 require ISO 27001 certification?

No. Certification is not mandatory, but an ISO/IEC 27001 programme covers much of Article 21 and makes evidence easier to produce.

### How is NIS2 different from DORA?

DORA is a regulation for the financial sector with its own ICT risk and reporting rules. For financial entities in DORA's scope, DORA applies instead of NIS2's equivalent provisions.

## References

- [Directive (EU) 2022/2555 (NIS2) on EUR-Lex](https://eur-lex.europa.eu/eli/dir/2022/2555/oj)
- [Commission Implementing Regulation (EU) 2024/2690](https://eur-lex.europa.eu/eli/reg_impl/2024/2690/oj)
- [European Commission: NIS2 Directive overview](https://digital-strategy.ec.europa.eu/en/policies/nis2-directive)
- [ENISA: NIS2 technical implementation guidance](https://www.enisa.europa.eu/publications/nis2-technical-implementation-guidance)
