Post-quantum cryptography stopped being a research topic in August 2024, when NIST published its first three standards. Since then it has moved into the software most organisations already run: current Chrome builds negotiate a hybrid post-quantum key exchange by default, OpenSSL 3.5 ships the new algorithms, and the IETF has published the TLS mechanism as an RFC. For an IT or security team, the question is no longer whether to plan for it, but what to do first and what can safely wait.

## What actually changed

A large enough quantum computer running Shor's algorithm would break the public-key maths behind RSA, Diffie-Hellman and elliptic-curve cryptography. Symmetric ciphers such as AES and hash functions such as SHA-256 are far less affected; longer keys (AES-256) are the usual answer there.

NIST's response is a set of new public-key algorithms:

| Standard | Algorithm | Replaces | Used for |
|---|---|---|---|
| FIPS 203 | ML-KEM (from CRYSTALS-Kyber) | ECDH, RSA key transport | Key establishment |
| FIPS 204 | ML-DSA (from CRYSTALS-Dilithium) | RSA and ECDSA signatures | Digital signatures |
| FIPS 205 | SLH-DSA (from SPHINCS+) | Same, as a hash-based backup | Digital signatures |

FN-DSA (from Falcon) is planned as FIPS 206 and was still a draft at the time of writing. In March 2025 NIST also selected HQC as a second key-establishment algorithm, built on different maths from ML-KEM, so there is a fallback if a weakness is ever found in lattices.

In October 2026 NIST published the final version of NIST IR 8547, its transition plan. It treats RSA and elliptic-curve algorithms as deprecated after 2030 and disallowed after 2035 for US federal systems. Even outside government, those dates are what vendors are building their roadmaps around.

## Why key exchange comes first

The urgent risk is "harvest now, decrypt later": traffic recorded today can be decrypted years from now if the key exchange that protected it is broken. Signatures are different. A forged signature only matters once someone can actually forge it, so authentication can follow a little later.

That is why the first real deployment is **hybrid key exchange in TLS 1.3**. RFC 10024 (August 2026) defines groups that combine a classical exchange with ML-KEM, most commonly `X25519MLKEM768`. If either half holds, the session key is safe, which protects you against both a quantum attacker and an undiscovered flaw in the newer algorithm.

## Where it is already switched on

- **Browsers.** Chrome made X25519MLKEM768 its default in Chrome 131, replacing the earlier Kyber-based draft group.
- **OpenSSL.** Version 3.5 (April 2025, a long-term-support release) includes ML-KEM, ML-DSA and SLH-DSA, and its default TLS group list offers the hybrid group.
- **Servers and CDNs.** Many reverse proxies and CDNs already accept the hybrid group, so your public site may be using it without any change on your side.

You can check a server from a machine with OpenSSL 3.5 or later:

```bash
openssl s_client -connect www.example.com:443 -groups X25519MLKEM768 </dev/null
```

If the handshake succeeds and the summary names the hybrid group, that endpoint already supports it. If it fails, the server does not offer the group yet.

## A practical migration plan

1. **Inventory where public-key crypto lives.** TLS endpoints, VPN gateways, SSH, code signing, S/MIME, internal PKI, HSMs, and the libraries inside your own applications. A cryptographic bill of materials (CBOM) is the formal name; a spreadsheet is a fine start.
2. **Rank by data lifetime.** Data that must stay confidential for ten years or more (health, legal, state, long-lived IP) and the links that carry it come first.
3. **Upgrade libraries, then enable hybrid TLS.** Most of the work is getting to current versions of OpenSSL, BoringSSL, Go, Java or .NET and your proxies, then turning on the hybrid group.
4. **Test middleboxes.** A post-quantum key share makes the TLS ClientHello larger, and some older firewalls, load balancers and TLS inspection devices mishandle a ClientHello that spans more than one packet. Test through the same path real users take.
5. **Ask vendors for dates.** VPN, firewall and HSM vendors each have their own roadmap for ML-KEM in IKEv2 and for ML-DSA certificates. Put the question in renewals.
6. **Design for crypto agility.** Avoid hard-coded algorithms and key sizes so the next change is a configuration update, not a rewrite.

Certificates are the slow part. Public CAs are not issuing ML-DSA TLS certificates for browsers yet, so the Web PKI will stay on RSA and ECDSA for a while. Internal PKI is where you can start experimenting, using the checks in [our PKI health check](/article/pki-health-check-checklist).

## FAQ

### Do we need to replace AES?

No. Symmetric encryption is not broken by Shor's algorithm. AES-256 is the usual recommendation for long-term protection.

### Is hybrid mode just a temporary compromise?

It is a deliberate safety margin. The new algorithms are young compared with ECDH, so combining both means a flaw in either one alone does not expose the session.

### When will quantum computers break RSA?

Nobody can give a reliable date. The plan is driven by data lifetime and migration time, not by a prediction. Moving key exchange now is cheap compared with the cost of exposing recorded traffic later.

### Does our VPN need to change?

Eventually. IKEv2 and vendor VPNs are getting post-quantum options on their own schedules. Ask your vendor, and see [how the TLS handshake works](/article/tls-handshake-explained) for the concepts that carry over.

## References

- [NIST FIPS 203: Module-Lattice-Based Key-Encapsulation Mechanism Standard](https://csrc.nist.gov/pubs/fips/203/final)
- [NIST FIPS 204: Module-Lattice-Based Digital Signature Standard](https://csrc.nist.gov/pubs/fips/204/final)
- [NIST FIPS 205: Stateless Hash-Based Digital Signature Standard](https://csrc.nist.gov/pubs/fips/205/final)
- [NIST IR 8547: Transition to Post-Quantum Cryptography Standards](https://www.nist.gov/publications/transition-post-quantum-cryptography-standards)
- [NIST selects HQC as fifth algorithm for post-quantum encryption (March 2025)](https://www.nist.gov/news-events/news/2025/03/nist-selects-hqc-fifth-algorithm-post-quantum-encryption)
- [RFC 10024: Post-Quantum Traditional (PQ/T) Hybrid Key Agreement Mechanisms for TLS 1.3](https://www.rfc-editor.org/rfc/rfc10024)
- [OpenSSL 3.5 series release notes](https://www.openssl.org/news/openssl-3.5-notes.html)
- [Google Security Blog: A new path for Kyber on the web](https://security.googleblog.com/2024/09/a-new-path-for-kyber-on-web.html)
