NordVPN Meshnet and Tailscale both connect your own devices into a private network over the internet, so you can reach a home server, a lab box or a friend's game host without port forwarding. Meshnet comes bundled inside the NordVPN apps; Tailscale is a dedicated product built around that one job. Which one fits depends less on speed than on who you are: a home user who already pays for NordVPN, or a team that needs access rules, identity and auditability.

## First, the 2025 back-and-forth

In August 2025 NordVPN announced it would shut Meshnet down at the end of that year. On 29 September 2025 it reversed the decision in a post titled "Meshnet stays": Meshnet features would stay live and supported, the team would look at improvements, and Meshnet would be open-sourced, without a date. Much of what was written in between still says Meshnet is going away; it is not. The client-side library behind Meshnet, libtelio, is already public on GitHub under GPL-3.0.

The episode is still useful as a reminder: a feature bundled into a consumer product depends on that product's priorities. Factor that in if you plan to build something important on it.

## How they compare

| | NordVPN Meshnet | Tailscale |
|---|---|---|
| Where it lives | Inside NordVPN apps (desktop, mobile, Linux CLI) | Separate client on desktop, mobile, Linux, NAS, containers |
| Tunnel technology | NordLynx, NordVPN's WireGuard-based protocol | WireGuard |
| Sign-in | Nord Account | Your identity provider (Google, Microsoft, GitHub, Okta and others) |
| Access control | Per-device permissions (allow routing, file sharing, local network access) | Central policy file with ACLs and grants, tags and groups |
| Route traffic through a device | Yes | Yes (exit nodes) |
| Reach a whole LAN behind a device | Local network access through a peer | Subnet routers |
| Names for devices | Meshnet device names | MagicDNS |
| Self-hosted control plane | No | Not official; Headscale is a community option |
| Teams and admin features | Limited | Admin console, device approval, audit logs, SSH access policy |

## When Meshnet makes sense

- You already use NordVPN and want to reach your own devices without installing anything else.
- You need simple sharing: a home media server, files between your laptops, a game session with friends.
- You do not need central policy or single sign-on.

## When Tailscale makes sense

- More than one person is involved and you need rules such as "developers can reach staging, not production".
- You want sign-in tied to a company identity provider with MFA, and devices removed when someone leaves.
- You want subnet routers to reach networks with devices that cannot run a client (printers, cameras, OT gear), with policy controlling who reaches them.
- You may later need self-hosting (via Headscale) or want to compare with NetBird; our [Tailscale vs ZeroTier vs NetBird guide](/article/tailscale-vs-zerotier-vs-netbird) covers that.

## Security habits for either one

1. **Keep the device list short and known.** Remove old phones and laptops.
2. **Be deliberate about routing and LAN access.** Letting a peer route through you, or reach your local network, is the most powerful permission in both products.
3. **Do not expose admin interfaces just because you can.** A mesh network removes port forwarding, not the need for strong authentication on the service itself.
4. **For business use, write default-deny rules** and review them; see [zero trust explained practically](/article/zero-trust-explained-practically).

If you are weighing a mesh against a classic tunnel, our [VPN basics](/article/vpn-basics-what-it-does) and the [Tailscale vs site-to-site VPN comparison](/comparison/tailscale-vs-traditional-site-to-site-vpn) explain the trade-offs.

## FAQ

### Is NordVPN Meshnet being discontinued?

No. NordVPN announced a shutdown in August 2025 but reversed it on 29 September 2025. Meshnet remains supported and is planned to be open-sourced.

### Do I need a NordVPN subscription to use Meshnet?

Meshnet has been offered with a free Nord Account, but terms can change. Check NordVPN's current Meshnet page before relying on it.

### Is Tailscale free?

Tailscale has a free personal plan and paid plans for teams. Limits change, so check the current pricing page.

## References

- [NordVPN: Meshnet stays (29 September 2025)](https://nordvpn.com/blog/meshnet-stays/)
- [libtelio, the Meshnet client library, on GitHub](https://github.com/NordSecurity/libtelio)
- [Tailscale: How Tailscale works](https://tailscale.com/blog/how-tailscale-works)
- [Tailscale docs: access control (ACLs)](https://tailscale.com/kb/1018/acls)
- [Tailscale docs: subnet routers](https://tailscale.com/kb/1019/subnets)
- [Tailscale docs: exit nodes](https://tailscale.com/kb/1103/exit-nodes)
