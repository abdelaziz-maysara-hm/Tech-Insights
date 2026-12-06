The names cause real confusion in meetings and in search results. **Microsoft Sentinel** is Microsoft's cloud SIEM and SOAR service: it collects logs from everything, correlates them and runs automated responses. **SentinelOne** is a separate company whose core product, the Singularity platform, is endpoint protection and EDR/XDR: an agent on each device that blocks and investigates threats. They solve different problems, and many organisations run both, with SentinelOne feeding alerts into Sentinel.

## What each product is for

**Microsoft Sentinel**

- Ingests logs from Microsoft 365, Entra ID, Azure, firewalls, Linux syslog, other clouds and third-party tools through data connectors.
- Detects threats with analytics rules written in KQL, plus built-in and community content from the Content hub.
- Investigates with incidents, entity pages and hunting queries.
- Responds with playbooks built on Azure Logic Apps.
- Is moving into the Microsoft Defender portal; Microsoft has said Sentinel will no longer be supported in the Azure portal after 31 March 2027.

**SentinelOne Singularity**

- Installs an agent on Windows, macOS, Linux and cloud workloads.
- Prevents and detects malware and suspicious behaviour on the device, with rollback on supported Windows systems.
- Gives analysts process trees, timelines and remote response (isolate, kill, remediate).
- Extends into identity, cloud and data products, including its own SIEM offering and the Purple AI assistant.

## Side by side

| | Microsoft Sentinel | SentinelOne Singularity |
|---|---|---|
| Category | SIEM + SOAR | EPP / EDR / XDR |
| Main data source | Logs from many systems | Its own endpoint agent telemetry |
| Deployment | Azure service, no agent of its own | Agent on every endpoint |
| Query language | KQL | SentinelOne's own query languages |
| Can it stop malware on a laptop? | Not by itself; it triggers actions in other tools | Yes, on the device |
| Typical buyer | SOC that needs one place for all logs | Team replacing antivirus with EDR |
| Pricing model | Mostly by data ingested and retained | Mostly per endpoint, by tier |

Check current pricing on each vendor's page; both change plans regularly.

## Choosing between them, or using both

- **You need endpoint protection.** Sentinel cannot replace an EDR. Compare SentinelOne with Microsoft Defender for Endpoint and others; our [Microsoft Defender vs SentinelOne comparison](/comparison/microsoft-defender-vs-sentinelone) and [CrowdStrike Falcon vs SentinelOne](/comparison/crowdstrike-falcon-vs-sentinelone) cover that decision.
- **You need a SIEM.** SentinelOne's agent alone does not collect firewall, VPN or SaaS logs. Compare Sentinel with other SIEMs; see [CrowdStrike Falcon vs Microsoft Sentinel](/comparison/crowdstrike-falcon-vs-microsoft-sentinel) and our [SOC incident response guide](/article/soc-incident-response-guide).
- **You run both.** Install the SentinelOne solution from the Sentinel Content hub so endpoint alerts land next to identity and network events. Then write correlation rules, for example a SentinelOne detection on a host followed by a risky sign-in from the same user.

## Questions to ask before buying

1. Which logs must we keep, for how long, and what does that cost in ingestion?
2. Which endpoints and operating systems must be protected, including servers and Linux?
3. Who triages alerts at 3 a.m.: our team, an MSSP or a vendor's managed service?
4. How will detections map to MITRE ATT&CK? Our guide on [turning ATT&CK into detections](/article/mitre-attack-to-detections) helps structure that.

## FAQ

### Is Microsoft Sentinel the same as SentinelOne?

No. Microsoft Sentinel is a cloud SIEM and SOAR from Microsoft. SentinelOne is an independent security company best known for endpoint protection and EDR.

### Can SentinelOne replace a SIEM?

SentinelOne sells a SIEM product, but its endpoint agent alone does not collect logs from firewalls, identity providers or SaaS apps. Decide based on which data you must centralise.

### Does Microsoft Sentinel include endpoint protection?

No. Sentinel collects and correlates alerts. Endpoint protection comes from an EDR such as Microsoft Defender for Endpoint or SentinelOne, which can feed Sentinel.

## References

- [Microsoft Learn: What is Microsoft Sentinel?](https://learn.microsoft.com/en-us/azure/sentinel/overview)
- [Microsoft Learn: Microsoft Sentinel in the Microsoft Defender portal](https://learn.microsoft.com/en-us/azure/sentinel/microsoft-sentinel-defender-portal)
- [Microsoft Learn: Discover and manage Sentinel content (Content hub)](https://learn.microsoft.com/en-us/azure/sentinel/sentinel-solutions-deploy)
- [SentinelOne Singularity platform](https://www.sentinelone.com/platform/)
- [MITRE ATT&CK](https://attack.mitre.org/)
