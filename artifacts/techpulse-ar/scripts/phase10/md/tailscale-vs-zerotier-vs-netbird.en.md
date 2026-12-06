Tailscale, ZeroTier and NetBird all build a private overlay network between your devices, wherever they are, without opening inbound ports or running a classic VPN concentrator. From the outside they look alike: install a client, sign in, and machines can reach each other by private address. The differences that matter are underneath: which protocol carries the traffic, who runs the control plane, what you can self-host and under which licence, and how access rules are written.

## How each one works

**Tailscale** uses WireGuard for the data path. A hosted coordination server distributes keys and policy; devices then connect directly, peer to peer, and fall back to Tailscale's DERP relays when NAT traversal fails. The clients are open source (BSD-3); the coordination service is not. Headscale is an independent open-source implementation of the control server for teams that must self-host.

**ZeroTier** uses its own protocol and emulates a Layer 2 Ethernet switch, so broadcast and multicast work across the overlay. That helps with legacy discovery protocols, some games and lab setups. Root servers help peers find each other, and you can run your own network controller. Since version 1.16 (2025) the core is under MPL-2.0, while the controller code is under ZeroTier's source-available licence, which restricts commercial use; read it before self-hosting a controller for a business.

**NetBird** also uses WireGuard (kernel or userspace) and focuses on being fully self-hostable. It has a management service, a signal service and relays. Clients are BSD-3; since v0.53.0 (2025) the server-side components and dashboard are AGPLv3. A hosted cloud version is available as well.

## Comparison table

| | Tailscale | ZeroTier | NetBird |
|---|---|---|---|
| Data plane | WireGuard | ZeroTier protocol | WireGuard |
| Network layer | Layer 3 | Layer 2 (virtual Ethernet) | Layer 3 |
| Hosted control | Yes | Yes | Yes |
| Self-hosted control | Via Headscale (community project) | Own controller, source-available licence | Official, AGPLv3 |
| Access rules | Policy file (ACLs and grants) | Flow rules per network | Groups and policies in the dashboard or API |
| SSO / identity | Major IdPs | Varies by plan | Major IdPs, including self-hosted options |
| Notable extras | MagicDNS, Tailscale SSH, subnet routers, exit nodes | Bridging, multicast | Posture checks, network routes, exit nodes |

Plans and free-tier limits change often, so compare current pricing on each vendor's site rather than relying on any table.

## Which one fits

- **You want the least operational work.** Tailscale's hosted service is the most polished, and its documentation is excellent. Good for small teams and homelabs, and for companies comfortable with a SaaS control plane.
- **You need Layer 2.** ZeroTier is the only one of the three that bridges Ethernet, which matters for broadcast-based discovery or certain industrial and lab protocols.
- **You must own the control plane.** NetBird offers an official, open-source, self-hosted server. Headscale with Tailscale clients is the other common route.

## Security points that apply to all three

1. **Write default-deny rules.** A flat overlay where every device reaches every other device recreates the problem segmentation was meant to solve; see [network segmentation for compliance](/article/network-segmentation-compliance).
2. **Tie sign-in to your identity provider with MFA**, and remove devices when people leave.
3. **Be careful with subnet routers and exit nodes**, which extend the overlay into whole networks.
4. **Log connections** into your SIEM where the product supports it.

For how these tools compare with older designs, read [Tailscale vs a traditional site-to-site VPN](/comparison/tailscale-vs-traditional-site-to-site-vpn), [WireGuard vs OpenVPN](/comparison/wireguard-vs-openvpn) and our [VPN basics](/article/vpn-basics-what-it-does). The ideas behind identity-based access are in [zero trust explained practically](/article/zero-trust-explained-practically).

## FAQ

### Is NetBird a fully open-source Tailscale alternative?

Largely yes: clients are BSD-3 and the server components are AGPLv3, so you can self-host the whole stack. Check the AGPL obligations if you modify and offer it as a service.

### Is ZeroTier based on WireGuard?

No. ZeroTier uses its own protocol and works at Layer 2. Tailscale and NetBird use WireGuard at Layer 3.

### Can I self-host Tailscale?

Not the official coordination server. Headscale is an open-source, community-maintained alternative that works with the standard Tailscale clients.

## References

- [Tailscale: How Tailscale works](https://tailscale.com/blog/how-tailscale-works)
- [Headscale on GitHub](https://github.com/juanfont/headscale)
- [ZeroTier documentation](https://docs.zerotier.com/)
- [ZeroTier source-available licence (nonfree directory)](https://github.com/zerotier/ZeroTierOne/blob/dev/nonfree/LICENSE.md)
- [NetBird documentation](https://docs.netbird.io/)
- [NetBird: moving server components to AGPLv3](https://netbird.io/knowledge-hub/netbird-agpl-announcement)
- [WireGuard](https://www.wireguard.com/)
