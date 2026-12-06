Most PKI incidents are not about broken cryptography. They come from how the PKI is run: a certificate template that lets anyone request a certificate for anyone, a CA server treated like any other member server, revocation that nobody checks, or a private key copied to a share years ago. This guide walks through the weaknesses that show up again and again in real assessments, especially in Active Directory Certificate Services (AD CS), and what to do about each one.

If you need a refresher on how CAs, chains and templates fit together, start with [how a certificate authority works](/article/pki-certificate-authority-explained).

## 1. Templates that allow impersonation

In 2021 SpecterOps published "Certified Pre-Owned", which catalogued AD CS escalation paths named ESC1 onward. The most common one is still ESC1: a template that

- allows client authentication (or any purpose),
- lets the requester supply the subject name (`ENROLLEE_SUPPLIES_SUBJECT`),
- does not need manager approval, and
- can be enrolled by a broad group such as Domain Users.

Together those let a normal user request a certificate as a domain admin and log on with it. The fix is boring but effective: remove the "supply in request" flag where it is not needed, narrow enrolment permissions, and require CA manager approval on templates that must keep it.

Related findings include templates with dangerous write permissions (ESC4) and the CA-wide `EDITF_ATTRIBUTESUBJECTALTNAME2` flag (ESC6), which turns every template into an impersonation risk.

## 2. Weak certificate-to-account mapping

Before 2022, a domain controller could map a certificate to an account using weak attributes, which enabled attacks such as CVE-2022-26923 ("Certifried"). Microsoft's KB5014754 introduced strong mapping using a security identifier extension, and domain controllers moved to Full Enforcement with the September 9, 2025 updates. If certificate logons broke around that time, the answer is to reissue certificates with the SID extension or add explicit strong mappings, not to look for a way back to weak mapping.

## 3. NTLM relay to enrolment endpoints

The HTTP web enrolment pages and some RPC endpoints can be targets for NTLM relay (ESC8, and the PetitPotam coercion technique from 2021). Microsoft's advisory ADV210003 recommends enabling Extended Protection for Authentication and requiring HTTPS, or removing web enrolment if you do not use it. Reducing NTLM overall helps here too.

## 4. The CA is not treated as Tier 0

An enterprise CA can issue logon certificates for any account, so whoever controls it controls the domain. Common gaps: the CA runs other roles, admins log on to it from ordinary workstations, backups of the CA key sit on a file server, and no HSM protects the key. An offline root, an HSM-protected issuing CA and Tier 0 admin practices close most of this. See our [Active Directory identity security guide](/article/active-directory-identity-security-guide) for the tiering model.

## 5. Revocation that does not work

Revocation is only useful if clients can reach it. Watch for CRLs that expire because the publishing task failed, CDP URLs pointing at a decommissioned server, and applications configured not to check revocation at all. Note that the public ecosystem is shifting: Let's Encrypt ended its OCSP service in August 2025 and now relies on CRLs, so do not assume OCSP is always available.

## 6. Long lifetimes and manual renewal

Long-lived certificates widen the window if a key leaks, and manual renewal is how outages happen. Public TLS certificate lifetimes are falling under CA/Browser Forum ballot SC-081: 200 days maximum from 15 March 2026, with further steps down to 47 days by 2029. Internally you set your own limits, but the same logic applies. [Expiry monitoring](/article/certificate-expiry-monitoring) and automated enrolment are the practical answers.

## 7. Weak algorithms and keys

SHA-1 signatures, 1024-bit RSA keys and old templates that still allow them should be gone. Inventory them now, because the same inventory is the first step of a [post-quantum migration](/article/post-quantum-cryptography-migration-guide).

## How to find these issues

| Tool | What it checks |
|---|---|
| `certutil -v -template` / `certutil -getreg` | Template and CA flags, natively |
| Locksmith (open source, PowerShell) | Common AD CS misconfigurations with suggested fixes |
| PSPKIAudit (open source) | Templates and CA settings against the ESC list |
| Certipy (open source) | Enumeration from an attacker's point of view; use only with written authorisation |

Run them on a schedule, not once. For a full checklist, use our [PKI health check](/article/pki-health-check-checklist).

## FAQ

### Is AD CS itself insecure?

No. The issues are configuration choices. A well-scoped template set, a protected CA and strong mapping make AD CS a solid platform.

### Which finding should we fix first?

Any template that combines client authentication, requester-supplied subject and broad enrolment rights. It is a direct path to domain admin.

### Do these issues affect 802.1X Wi-Fi certificates?

The same templates are often used for [802.1X certificate authentication](/article/802-1x-certificate-authentication), so check them too, especially if they allow client authentication for any subject.

## References

- [SpecterOps: Certified Pre-Owned (AD CS research)](https://posts.specterops.io/certified-pre-owned-d95910965cd2)
- [Microsoft KB5014754: Certificate-based authentication changes on Windows domain controllers](https://support.microsoft.com/en-us/topic/kb5014754-certificate-based-authentication-changes-on-windows-domain-controllers-ad2c23b0-15d8-4340-a468-4d4f3b188f16)
- [Microsoft ADV210003: Mitigating NTLM relay attacks on AD CS](https://msrc.microsoft.com/update-guide/vulnerability/ADV210003)
- [Microsoft Learn: Securing PKI](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2012-r2-and-2012/dn786443(v=ws.11))
- [RFC 5280: Internet X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [CA/Browser Forum Ballot SC-081v3](https://cabforum.org/2025/04/11/ballot-sc081v3-introduce-schedule-of-reducing-validity-and-data-reuse-periods/)
- [Let's Encrypt: OCSP service has reached end of life](https://letsencrypt.org/2025/08/06/ocsp-service-has-reached-end-of-life)
