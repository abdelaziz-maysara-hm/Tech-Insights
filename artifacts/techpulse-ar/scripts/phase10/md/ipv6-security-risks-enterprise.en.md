Many networks that describe themselves as "IPv4-only" are running IPv6 anyway. Windows, macOS, Linux, Android and iOS all enable IPv6 by default, and Windows prefers it over IPv4 when both are available. If the network team never planned for IPv6, nobody is controlling who hands out IPv6 addresses, routes or DNS servers on the LAN. That gap, rather than anything wrong with the protocol itself, is the most common IPv6 security problem in enterprise networks.

This guide covers the risks that show up in real assessments and the controls that address them. The IETF's operational guidance, RFC 9099, is the best single reference if you want more depth.

## Risk 1: rogue router advertisements and DHCPv6

IPv6 hosts learn their default router from Router Advertisements (RAs) and can get DNS settings from RAs or DHCPv6. Any device on the segment can send them. An attacker who answers DHCPv6 requests on a Windows network can make themselves the clients' IPv6 DNS server. Because Windows prefers IPv6, name lookups go to the attacker, which is the basis of the well-known mitm6 technique; it is usually combined with NTLM relay against services that accept it.

**Controls:**

- **RA Guard** (RFC 6105) and **DHCPv6 Guard** on access switches, so only uplink ports may send RAs and DHCPv6 replies. RFC 7113 explains why implementations must also handle extension headers to be effective.
- Deploy IPv6 deliberately, with your own routers and DHCPv6, so clients have a legitimate configuration.
- Reduce the payoff: require SMB and LDAP signing, enable Extended Protection, and work on [retiring NTLM](/article/disable-ntlm-windows-migration-guide).

You can watch for unexpected RAs on a segment with `tcpdump -n -i eth0 'icmp6 and ip6[40] == 134'`.

## Risk 2: firewall rules that only exist for IPv4

A server that is locked down on IPv4 may be wide open on IPv6 if host firewalls or ACLs were written with IPv4 addresses only. Check parity in both directions: every inbound rule on IPv4 should have an IPv6 equivalent or an explicit deny. Our [firewall misconfiguration audit](/article/firewall-misconfigurations-audit) applies to both address families.

## Risk 3: filtering ICMPv6 like ICMP

Blocking all ICMP was common practice on IPv4. Doing the same on IPv6 breaks the network: Neighbor Discovery, router discovery and Path MTU Discovery all depend on ICMPv6, and IPv6 routers do not fragment packets in transit. RFC 4890 lists which ICMPv6 types to allow and which to drop at the perimeter. Allow "Packet Too Big" in particular, or large transfers will stall.

## Risk 4: tunnels that bypass controls

Transition technologies such as 6to4, Teredo and ISATAP can carry IPv6 inside IPv4 and around your inspection. Block them at the perimeter (IP protocol 41 for 6in4/6to4, UDP 3544 for Teredo) unless you use them on purpose, and disable them on clients through policy.

## Risk 5: extension headers and fragments

IPv6 extension headers and fragmentation can hide the upper-layer header from simple filters. RFC 7112 requires the full header chain to be in the first fragment; drop fragments that violate it and review how your firewall handles extension headers. Policies that drop all packets with extension headers can also break legitimate traffic, so test.

## Risk 6: logging and attribution

Clients use temporary, randomised addresses (RFC 8981) that change regularly, which is good for privacy and hard for incident response. Log neighbour tables or use your switches' device-tracking features so an IPv6 address in a firewall log can be tied to a MAC address and a port. Make sure your SIEM parses IPv6 fields properly.

## Do not just disable IPv6 on Windows

Microsoft does not recommend disabling IPv6 and states that some Windows components may not work correctly without it. If you need IPv4 to be preferred while you prepare, change the prefix policy (the `DisabledComponents` registry value `0x20`) rather than unbinding IPv6. You can view the current order with `netsh interface ipv6 show prefixpolicies`.

## A short checklist

1. Inventory where IPv6 is active: `ip -6 addr`, `Get-NetIPAddress -AddressFamily IPv6`, switch neighbour tables.
2. Enable RA Guard and DHCPv6 Guard on access ports.
3. Bring firewall and ACL rules to IPv6 parity.
4. Filter ICMPv6 per RFC 4890; block unused tunnels.
5. Log address-to-MAC mappings and check SIEM parsing.
6. Add IPv6 to your [segmentation design](/article/network-segmentation-compliance) and to [DNS security](/article/dns-security-filtering-dnssec) controls.

## FAQ

### Is IPv6 less secure than IPv4?

No. IPv6 is not inherently weaker. The common problems come from IPv6 being enabled but unmanaged, so controls that exist for IPv4 are missing for IPv6.

### Should we disable IPv6 if we do not use it?

On Windows, Microsoft advises against disabling it. A better path is to control it on the network (RA Guard, DHCPv6 Guard, firewall parity) and to prefer IPv4 through prefix policy if needed.

### Does IPv6 make network scanning impossible?

It makes brute-force scanning of a /64 impractical, but attackers find hosts through DNS, logs, predictable addresses and neighbour discovery on the local segment. Do not rely on address space as a control.

## References

- [RFC 9099: Operational Security Considerations for IPv6 Networks](https://www.rfc-editor.org/rfc/rfc9099)
- [RFC 6105: IPv6 Router Advertisement Guard](https://www.rfc-editor.org/rfc/rfc6105)
- [RFC 7113: Implementation Advice for IPv6 RA-Guard](https://www.rfc-editor.org/rfc/rfc7113)
- [RFC 4890: Recommendations for Filtering ICMPv6 Messages in Firewalls](https://www.rfc-editor.org/rfc/rfc4890)
- [RFC 7112: Implications of Oversized IPv6 Header Chains](https://www.rfc-editor.org/rfc/rfc7112)
- [RFC 8981: Temporary Address Extensions for SLAAC](https://www.rfc-editor.org/rfc/rfc8981)
- [Microsoft Learn: Guidance for configuring IPv6 in Windows](https://learn.microsoft.com/en-us/troubleshoot/windows-server/networking/configure-ipv6-in-windows)
