A PKI rarely fails loudly. It degrades: a CRL publishing task stops, a template drifts, a root certificate edges toward expiry, and one Monday morning Wi-Fi, VPN and smart-card logons all fail together. A scheduled health check catches those problems while they are still quiet. This is the checklist we use, written for a Microsoft AD CS environment but useful for any internal PKI.

Plan for about half a day the first time, then an hour each quarter.

## Before you start

Collect three things: the list of CAs (root, issuing, any policy CAs), the list of published templates, and the systems that depend on certificates (802.1X, VPN, LDAPS, web servers, code signing). Without that inventory you cannot judge what an expired CRL would actually break.

## Check 1: chain, validity and CRL health

Open **pkiview.msc** (Enterprise PKI) on a machine with the AD CS tools. It shows each CA, its AIA and CDP locations, and flags anything expired, expiring or unreachable in one view. Then confirm from the command line:

```powershell
certutil -ping                         # is the CA service answering?
certutil -CAInfo                       # CA name, type, certificate count
certutil -verify -urlfetch .\leaf.cer  # build the chain and fetch every AIA/CDP URL
```

`-urlfetch` is the most useful single test: it shows whether a normal client can actually download each CRL and CA certificate. A URL that works only from the CA itself is a classic finding.

Look specifically at:

- **CRL next-update dates.** Base and delta CRLs must be republished before they expire, with some overlap.
- **The offline root's CRL.** It is published manually and is the one most often forgotten. Put the date in a calendar.
- **CA certificate lifetimes.** An issuing CA cannot issue certificates that outlive its own certificate, so renewal must happen well before the end.

## Check 2: templates and permissions

List the published templates and review each one:

```powershell
certutil -CATemplates
certutil -v -template "WebServer"
```

For each template ask: does it allow client authentication? Can the requester supply the subject? Who can enrol? Who can edit it? Any template combining the first three answers with a broad group is a priority fix; [our PKI vulnerabilities guide](/article/pki-vulnerabilities-common-weaknesses) explains why. Unpublish templates nobody uses.

Also check the CA-wide flags with `certutil -getreg policy\EditFlags` and make sure `EDITF_ATTRIBUTESUBJECTALTNAME2` is not set.

## Check 3: issued certificates

Export what the CA has issued and look for patterns rather than single entries:

```powershell
certutil -view -restrict "Disposition=20" -out "RequestID,RequesterName,CommonName,NotAfter,CertificateTemplate" csv > issued.csv
```

Useful questions: which certificates expire in the next 60 days and are not auto-enrolled? Who requested certificates from sensitive templates? Are there certificates for names you do not recognise? Feed the expiry list into [certificate expiry monitoring](/article/certificate-expiry-monitoring).

## Check 4: keys, algorithms and lifetimes

- Signature algorithm on CA certificates and templates: SHA-256 or better, no SHA-1.
- Key sizes: at least RSA 2048 or an equivalent ECC curve; HSM protection for CA keys.
- Validity periods that match your renewal automation. NIST SP 800-57 gives guidance on cryptoperiods.
- Note which systems could not handle a new algorithm. That list feeds your [post-quantum plan](/article/post-quantum-cryptography-migration-guide).

## Check 5: backup, audit and access

- A recent CA backup (database and key), stored separately and **tested by a restore** in a lab: `Backup-CARoleService` in PowerShell or `certutil -backup`.
- CA auditing enabled (`certutil -setreg CA\AuditFilter 127`, plus the Object Access audit policy) and the events sent to your SIEM.
- Only Tier 0 admins can log on to the CA, from privileged access workstations.

## Turning results into a report

Keep it short: a table of findings with severity, owner and due date, plus the next dates that matter (root CRL, CA certificate renewals). Repeat quarterly and after any major change.

## FAQ

### How often should we run a PKI health check?

Quarterly is a reasonable rhythm, plus after migrations, CA renewals and template changes. CRL and expiry checks should be monitored continuously.

### Does this apply to non-Microsoft CAs?

Yes. The commands differ, but chain building, CRL reachability, template or profile control, key protection and backups apply to any CA.

### What breaks first when a CRL expires?

Usually anything that checks revocation strictly: 802.1X with NPS, VPN certificate authentication and smart-card logon. Web browsers are often more tolerant, which hides the problem.

## References

- [Microsoft Learn: certutil command reference](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/certutil)
- [Microsoft Learn: Backup-CARoleService](https://learn.microsoft.com/en-us/powershell/module/adcsadministration/backup-caroleservice)
- [NIST SP 800-57 Part 1 Rev. 5: Recommendation for Key Management](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
- [RFC 5280: X.509 Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [SpecterOps: Certified Pre-Owned](https://posts.specterops.io/certified-pre-owned-d95910965cd2)
