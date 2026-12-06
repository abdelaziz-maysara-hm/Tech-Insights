Passkeys have moved from consumer sign-in pages into corporate identity platforms. For an IT team the appeal is simple: a passkey cannot be phished, because the browser only releases a signature to the exact site it was registered for. There is nothing for a user to type into a fake login page. This guide explains the terms, the decision between synced and device-bound passkeys, and a rollout plan that does not lock people out.

## The vocabulary, briefly

- **FIDO2** is the umbrella: the W3C **WebAuthn** API that browsers expose to websites, plus the FIDO Alliance **CTAP** protocol that browsers use to talk to authenticators such as security keys or phones.
- A **passkey** is a FIDO2 credential: a key pair where the private key stays with the user's authenticator and the public key is stored by the service.
- **Device-bound passkeys** never leave one piece of hardware: a YubiKey or similar security key, Windows Hello on a TPM, or a passkey held in Microsoft Authenticator.
- **Synced passkeys** are backed up and synchronised by a passkey provider such as Apple iCloud Keychain, Google Password Manager or a password manager, so they survive a lost phone.

Both kinds are phishing-resistant. The difference is control and recovery.

## Synced or device-bound?

| Question | Synced passkeys | Device-bound passkeys |
|---|---|---|
| Lost device | Restored from the provider account | Need a backup key or re-enrolment |
| Who controls the key | The user's provider account (often personal) | The organisation, if it issues the hardware |
| Cost | Usually none | Hardware keys cost money per user |
| Assurance | NIST SP 800-63B-4 allows syncable authenticators at AAL2 when its conditions are met | Required for AAL3, where keys must be non-exportable |
| Good fit | Most staff, contractors, BYOD | Admins, finance, high-risk roles, shared kiosks |

A common pattern is synced passkeys for the general workforce and device-bound keys for privileged accounts. Our [YubiKey vs authenticator app comparison](/comparison/yubikey-vs-authenticator-app) covers the hardware side.

## Rollout plan

**1. Check platform support.** Confirm what your identity provider supports and which settings exist. In Microsoft Entra ID, passkey profiles let you allow or block synced passkeys per group and restrict which authenticator models (by AAGUID) are accepted. Okta, Google Workspace, Duo and others have equivalent controls.

**2. Decide on attestation.** Requiring attestation lets you accept only specific authenticator models, which matters for device-bound keys. Synced passkeys often do not provide attestation, so a policy that requires it will exclude them.

**3. Fix enrolment and recovery first.** The weakest point of any passwordless system is how a person gets a credential in the first place, and how they recover. Use a short-lived bootstrap such as Entra's Temporary Access Pass after identity verification, and write down the help-desk process for a lost device. If recovery falls back to SMS, an attacker will simply aim at recovery.

**4. Pilot with IT, then a friendly department.** Measure sign-in success, help-desk tickets and which browsers or older apps fail.

**5. Enforce with policy.** Use Conditional Access authentication strengths (or your IdP's equivalent) to require phishing-resistant methods for admins and sensitive apps first; see our [Conditional Access baseline](/article/entra-conditional-access-baseline). Then widen.

**6. Remove weaker methods.** Once coverage is high, disable SMS and voice for most users, and keep any exception list short and reviewed.

## Things that trip teams up

- **Legacy protocols.** Apps that use basic authentication, old VPN clients or RADIUS-only flows cannot use passkeys directly; they need modernisation or an identity-aware proxy.
- **Shared devices.** Shift workers on shared PCs are better served by security keys than by phones.
- **Cross-device sign-in.** Signing in on a PC with a phone uses Bluetooth proximity (the hybrid transport); test it in your offices, where Bluetooth may be disabled.

For broader MFA context see our [practical 2FA guide](/article/2fa-practical-guide).

## FAQ

### Are passkeys more secure than an authenticator app with push notifications?

For phishing, yes. Push and one-time codes can be relayed by a fake login page or approved by mistake. A passkey only works on the real site's domain.

### Can we stop employees from using personal iCloud or Google passkeys?

Yes, if your identity provider supports it. Allow only device-bound passkeys, or only specific authenticator models, for the groups that need tighter control.

### What happens when someone loses their only passkey?

They need a recovery path: a second registered passkey or security key, or an identity-verified help-desk process that issues a temporary credential. Plan this before rollout.

## References

- [W3C Web Authentication (WebAuthn) Level 3](https://www.w3.org/TR/webauthn-3/)
- [FIDO Alliance: Passkeys](https://fidoalliance.org/passkeys/)
- [NIST SP 800-63B-4: Authentication and Authenticator Management](https://csrc.nist.gov/pubs/sp/800/63/b/4/final)
- [Microsoft Learn: Enable synced passkeys in Microsoft Entra ID](https://learn.microsoft.com/en-us/entra/identity/authentication/how-to-synced-passkeys)
- [CISA: Implementing phishing-resistant MFA (fact sheet)](https://www.cisa.gov/sites/default/files/publications/fact-sheet-implementing-phishing-resistant-mfa-508c.pdf)
