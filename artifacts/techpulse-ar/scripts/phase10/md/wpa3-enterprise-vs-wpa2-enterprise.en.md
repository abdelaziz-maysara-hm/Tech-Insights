WPA2-Enterprise with 802.1X is still the most common setup for corporate Wi-Fi, and it is not broken. So what does WPA3-Enterprise actually add, and is it worth the migration effort? The honest answer: the protocol changes are smaller than for WPA3-Personal, the most important benefit is mandatory management-frame protection, and the biggest real-world risk in enterprise Wi-Fi (clients that do not check the RADIUS server's certificate) is a configuration problem you have to fix either way.

## What stays the same

WPA3-Enterprise still uses IEEE 802.1X with a RADIUS server and EAP methods such as EAP-TLS, PEAP and EAP-TTLS. Your NPS, ISE, ClearPass or FreeRADIUS server, your certificates and your user directory remain. If you already run [802.1X with certificates](/article/802-1x-certificate-authentication), most of the hard work is done.

## What changes

**Protected Management Frames (PMF, IEEE 802.11w) become mandatory.** In WPA2, PMF is optional and often off, which allows simple deauthentication attacks that kick clients off the network or push them toward an evil twin access point. WPA3 requires PMF on the connection.

**Three modes, which are easy to confuse:**

| Mode | What it means | Use when |
|---|---|---|
| WPA3-Enterprise only | PMF required; stronger key-management suites | All clients support WPA3 |
| WPA3-Enterprise transition | Same SSID accepts WPA2 and WPA3 clients; PMF optional for WPA2 | Mixed fleet during migration |
| WPA3-Enterprise 192-bit | CNSA-aligned suite: GCMP-256, HMAC-SHA-384, EAP-TLS with specific strong ciphers | Government, defence, high-assurance sites |

The 192-bit mode is a different, stricter profile that requires EAP-TLS and matching support on the RADIUS server and every client. Most organisations do not need it.

**6 GHz requires WPA3.** Wi-Fi 6E and Wi-Fi 7 networks in the 6 GHz band must use WPA3 (or Enhanced Open); transition mode is not allowed there. If you plan to use 6 GHz, WPA3-Enterprise is not optional. Wi-Fi 7 certification raises the bar further with newer cipher and key-management requirements; follow your vendor's design guide.

## The risk WPA3 does not fix for you

The classic attack on enterprise Wi-Fi is an evil twin: a fake access point with your SSID and a fake RADIUS server. If the client does not validate the server certificate, it happily runs PEAP-MSCHAPv2 against the attacker, who captures a challenge-response that can be cracked offline.

Defences, in order of impact:

1. **Configure server certificate validation** on every client: trusted root CA, and the exact server name. Push it through Group Policy or MDM; never let users click "connect anyway". Recent versions of the WPA3 specification add client requirements in this area, but your managed profile is what really decides.
2. **Move to EAP-TLS** with device or user certificates, so there is no password to capture.
3. **Mind MS-CHAPv2 on Windows.** Windows Defender Credential Guard blocks single sign-on with MS-CHAPv2, and Microsoft notes that NTLMv1-derived credentials used by MS-CHAPv2 are affected by its NTLMv1 removal. Both are further reasons to move to certificates.

## Migration plan

1. **Inventory clients.** Check which laptops, phones, scanners, printers and IoT devices support WPA3-Enterprise. Old handhelds and embedded devices are usually the blockers.
2. **Fix certificate validation first**, on WPA2 today. It is the biggest security gain and it is independent of WPA3.
3. **Enable PMF "optional"** (capable) on existing WPA2 SSIDs to find clients that break.
4. **Create a WPA3 transition SSID** or enable transition on the main SSID, then watch logs for which clients still connect with WPA2.
5. **Move capable clients to WPA3-only**, and keep legacy devices on a separate, restricted SSID and VLAN with [segmentation](/article/network-segmentation-compliance).
6. **Plan 6 GHz** with WPA3-only from day one.

For hardware generations, see our [Wi-Fi 6 vs Wi-Fi 5 practical comparison](/article/wifi-6-vs-wifi-5-practical).

## FAQ

### Is WPA2-Enterprise still secure?

With correct server certificate validation, EAP-TLS or strong credentials, and PMF enabled where possible, WPA2-Enterprise remains a reasonable setup. WPA3-Enterprise mainly makes the good settings mandatory.

### Do we need new RADIUS servers for WPA3-Enterprise?

Usually not for WPA3-Enterprise only or transition mode. The 192-bit mode needs RADIUS and client support for its specific EAP-TLS cipher suites.

### Will old devices stop connecting?

They can keep using a WPA2 or transition SSID. Isolate them on a restricted network and plan their replacement.

## References

- [Wi-Fi Alliance: Wi-Fi security (WPA3)](https://www.wi-fi.org/discover-wi-fi/security)
- [Wi-Fi Alliance: WPA3 and Wi-Fi Enhanced Open deployment and implementation guide](https://www.wi-fi.org/file/wpa3-and-wi-fi-enhanced-open-deployment-and-implementation-guide-2025)
- [Microsoft Learn: Credential Guard considerations and known issues](https://learn.microsoft.com/en-us/windows/security/identity-protection/credential-guard/considerations-known-issues)
- [Microsoft Support: Upcoming changes to NTLMv1 in Windows 11 24H2 and Windows Server 2025](https://support.microsoft.com/en-us/topic/upcoming-changes-to-ntlmv1-in-windows-11-version-24h2-and-windows-server-2025-c0554217-cdbc-420f-b47c-e02b2db49b2e)
