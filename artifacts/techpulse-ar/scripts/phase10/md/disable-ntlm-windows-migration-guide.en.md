Microsoft has made its direction on NTLM explicit. In its "Retiring NTLM" FAQ (September 2026, updated October 2026) the Windows team says NTLM is deprecated, will be **disabled by default in the next major release of Windows Server and Windows client** (a target it describes as subject to change), and will stay in the code for a while so administrators can turn it back on by policy. Versions already in the market, including Windows Server 2019, 2022 and 2025 and Windows 10 and 11, keep supporting NTLM.

So nothing breaks tomorrow. But the work that decides how painful the change will be (finding who uses NTLM and why) takes months, and it can start today. This guide follows the order Microsoft recommends: audit, prioritise, fix, then block in rings.

## Why NTLM has to go

NTLM has no mutual authentication and relies on weak cryptography. It is what makes credential relay and pass-the-hash attacks work, and it shows up in nearly every internal penetration test. Kerberos, which Windows already prefers, avoids most of those weaknesses; see [how Kerberos authentication works](/article/kerberos-authentication-explained).

NTLMv1 is already gone: Microsoft blocked it starting with Windows 11 version 24H2 and Windows Server 2025. Note one side effect it documents: some MS-CHAPv2 flows used for Wi-Fi, wired 802.1X and VPN rely on NTLMv1-derived credentials, so single sign-on in those scenarios may be affected.

## Step 1: find out who uses NTLM, and why

Turn on auditing before changing anything.

- **Enhanced NTLM auditing** (Windows 11 24H2/25H2 and Windows Server 2025) records the account, source machine, process, target and a *fallback reason*: missing SPN, IP address used, no line of sight to a domain controller, local account, or hard-coded NTLM. That process name is your work list.
- On older versions, use the **NTLM Operational** event log and the "Network security: Restrict NTLM: Audit…" Group Policy settings, plus Security event **4624**, which shows the authentication package for each logon.
- On a client, `klist` is a quick check: if you expected Kerberos and there is no ticket for the target, NTLM was used.

Collect several weeks of data from domain controllers, servers and clients, and forward it to your SIEM so you can group it.

## Step 2: group by root cause

Most NTLM traffic falls into a few buckets, and fixing a bucket fixes hundreds of events at once:

| Root cause | Typical fix |
|---|---|
| Connecting by IP address (`\\10.1.2.30\share`) | Use DNS names; for targets you cannot change, Kerberos for IP addresses with the `TryIPSPN` client setting and an IP-based SPN |
| Missing, duplicate or wrong SPN | `setspn -Q` to find, `setspn -X` to detect duplicates, then correct the account |
| Application hard-codes NTLM | Change it to request Negotiate; open cases with vendors |
| Local accounts over the network | LocalKDC (in preview) for many cases; review whether a local account is needed at all |
| No domain controller line of sight | IAKerb (in preview) where the server can proxy Kerberos |

Microsoft is explicit that it cannot fix missing or duplicate SPNs for you. That directory hygiene is your part of the project.

## Step 3: fix the easy wins

1. Retire any remaining NTLMv1 dependencies.
2. Replace IP addresses with names in drive mappings, scripts, connection strings and runbooks.
3. Register missing SPNs and remove duplicates.
4. Update in-house code: search for `NTLM` and `NTLMSSP`, and request Negotiate instead.
5. Ask vendors of appliances and line-of-business apps for Kerberos support dates.

IAKerb and LocalKDC are in Windows Insider builds, and Microsoft says they will reach general availability for Windows Server 2025 and Windows 11 "in the coming months". You do not need to wait for them to start steps 1 to 5.

## Step 4: block in rings

Start with the accounts that matter most and the services that matter least: add privileged accounts to the Protected Users group (which cannot use NTLM), then block NTLM for a pilot set of servers using the "Restrict NTLM" policies, with explicit exceptions where needed. Widen the rings as the audit data stays quiet. Microsoft says new centralised blocking policies (allow, audit, block for SSO only, block entirely) are coming.

Tie this to your broader [Active Directory identity security](/article/active-directory-identity-security-guide) and [Group Policy](/article/group-policy-basics-for-sysadmins) practices, and keep [local admin passwords rotated](/article/windows-local-admin-password-rotation) to limit lateral movement while NTLM is still around.

## FAQ

### Will NTLM stop working on Windows Server 2022 or Windows 11?

No. According to Microsoft, default disablement applies to the next major release. In-market versions keep supporting NTLM.

### Can we re-enable NTLM after it is disabled by default?

Initially yes, through Group Policy or the registry. Microsoft says that option will narrow over time.

### What is the single most useful first step?

Turn on NTLM auditing on domain controllers and collect a few weeks of data. Without it you are guessing which applications will break.

## References

- [Microsoft: Retiring NTLM, frequently asked questions](https://techcommunity.microsoft.com/blog/windows-itpro-blog/retiring-ntlm-frequently-asked-questions/4550522)
- [Microsoft Support: Upcoming changes to NTLMv1 in Windows 11 24H2 and Windows Server 2025](https://support.microsoft.com/en-us/topic/upcoming-changes-to-ntlmv1-in-windows-11-version-24h2-and-windows-server-2025-c0554217-cdbc-420f-b47c-e02b2db49b2e)
- [Microsoft Learn: Network security: Restrict NTLM policies](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-10/security/threat-protection/security-policy-settings/network-security-restrict-ntlm-audit-ntlm-authentication-in-this-domain)
- [Microsoft Learn: Configuring Kerberos for IP addresses](https://learn.microsoft.com/en-us/windows-server/security/kerberos/configuring-kerberos-over-ip)
- [Microsoft Learn: Protected Users security group](https://learn.microsoft.com/en-us/windows-server/security/credentials-protection-and-management/protected-users-security-group)
