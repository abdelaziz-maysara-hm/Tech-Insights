If you search for "Forcepoint Trusted Thin Client" today, you will land on a different company's website. The product is now **Everfox Trusted Thin Client (TTC)**. Everfox is the former Forcepoint Federal, the government business that took the new name in January 2024; Forcepoint itself continues as a separate commercial security company. TTC's lineage goes back further, to Raytheon's cross-domain work, which is why older documents and contracts carry three different brand names for the same family of products.

This article explains what TTC does, how a cross-domain access solution differs from ordinary VDI, and what to check if you are inheriting or evaluating one.

## The problem TTC solves

Defence and intelligence users often need to work on several networks at different classification levels: an unclassified network, a secret network, coalition networks and so on. The traditional answer is one physical computer per network, each with its own cabling, keyboard and monitor. That is expensive, takes space, and makes it easy to copy something onto the wrong machine.

A **cross-domain access solution** lets one endpoint show sessions from several networks at the same time, while guaranteeing that data cannot flow between them through the endpoint. In the US, such products are assessed against the National Cross Domain Strategy and Management Office (NCDSMO) "Raise the Bar" baseline. Everfox states that TTC meets that baseline and is approved for deployment in the US DoD, the intelligence community and Five Eyes partners.

## How it works, at a high level

- **A central management server** (Everfox calls it the Distribution Console) holds the configuration and distributes the client software and policy to endpoints.
- **The client software** runs on thin-client hardware, PCs or a virtual machine, and connects to virtual desktops on each network through standard VDI protocols such as Citrix, Microsoft remote desktop services and VMware.
- **Separation is enforced on the endpoint**: each session is isolated, nothing is stored locally, and clipboard or file movement between domains is blocked by design.
- **Authentication** uses smart cards such as CAC and SIPRNet tokens.

Everfox says the product scales to more than 60 networks and over 100,000 users. Those are vendor figures; treat them as the upper bound of design, not a sizing guide.

## What changed in 2026: Azure Virtual Desktop

On 23 February 2026 Everfox announced that Microsoft had approved TTC as a cross-domain secure access solution for all Azure clouds. Used with Azure Virtual Desktop, it provides smart-card single sign-on to several tenants across Azure Commercial, Government, Government Secret and Government Top Secret, including hybrid deployments. For agencies moving VDI into the cloud, this removes one reason to keep on-premises desktop farms.

## TTC compared with ordinary remote desktop

| | Standard VDI client | Cross-domain access (TTC) |
|---|---|---|
| Networks per endpoint | Usually one | Several, at different levels, at once |
| Assurance | General-purpose OS hardening | Assessed against the NCDSMO baseline |
| Data between sessions | Clipboard and drives often allowed | Blocked by design |
| Local storage | Often present | None |
| Typical users | Office staff, remote workers | Defence, intelligence, coalition operations |

If you only need remote apps on a single network, a regular platform is the right tool; see our [Windows RDS vs Citrix comparison](/comparison/windows-rds-vs-citrix-virtual-apps).

## If you are inheriting or evaluating TTC

1. **Map the brand history in your contracts.** Licences and support agreements may still say Raytheon or Forcepoint; confirm current support terms with Everfox.
2. **Treat the management server as a high-value asset.** Whoever controls policy controls which networks an endpoint can reach. Apply the same discipline as for any [segmented, compliance-bound network](/article/network-segmentation-compliance).
3. **Plan VDI capacity per domain.** TTC is only the access point; the desktops behind it still need sizing, patching and monitoring.
4. **Check accreditation scope.** Approval for one environment does not automatically cover another configuration.

If you came here looking for Forcepoint's commercial products, our [Forcepoint SSL VPN with RADIUS guide](/article/forcepoint-ssl-vpn-radius) covers the firewall side.

## FAQ

### Is Forcepoint Trusted Thin Client the same as Everfox Trusted Thin Client?

Yes. Forcepoint Federal became Everfox in January 2024, and the product continued under the Everfox name.

### Is TTC a zero trust product?

It supports zero trust goals by isolating access and enforcing policy per network, and Everfox describes it that way, but zero trust is an architecture, not a single product. See [zero trust explained practically](/article/zero-trust-explained-practically).

### Can commercial companies use TTC?

Everfox mentions defence contractors and commercial enterprises in multi-classification environments. Most deployments are government, so check licensing and export rules with the vendor.

## References

- [Everfox: Trusted Thin Client product page](https://www.everfox.com/products/cross-domain-solutions/trusted-thin-client)
- [Everfox: Forcepoint Federal rebrands as Everfox (January 2024)](https://www.everfox.com/blog/news/forcepoint-federal-rebrands-as-everfox/)
- [Everfox: Microsoft approves Trusted Thin Client for Azure clouds (February 2026)](https://www.everfox.com/blog/press-releases/microsoft-approves-everfoxs-trusted-thin-client-for-azure-clouds/)
- [Microsoft Learn: What is Azure Virtual Desktop?](https://learn.microsoft.com/en-us/azure/virtual-desktop/overview)
