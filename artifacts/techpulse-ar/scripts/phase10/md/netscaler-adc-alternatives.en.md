NetScaler (sold as Citrix ADC for a few years before the original name returned in 2023) does several jobs at once: load balancing, TLS offload, global server load balancing, a web application firewall and, for Citrix shops, the Gateway that fronts virtual apps and desktops. That breadth is why replacing it is rarely a like-for-like swap. Teams usually start looking after a renewal quote, a move to the cloud, or a run of urgent patch cycles such as CitrixBleed (CVE-2023-4966) and CVE-2025-5777 in 2025, both in the Gateway and AAA functions.

This guide separates those jobs so you can replace each one with the right tool, or decide that staying is the better option.

## Step 1: split NetScaler into roles

| Role | What it does | Typical replacements |
|---|---|---|
| ADC / load balancer | L4/L7 balancing, health checks, persistence, content switching | F5 BIG-IP LTM, HAProxy, NGINX, Progress Kemp LoadMaster, A10 Thunder |
| TLS offload | Certificates and ciphers at the edge | Any of the above, or a cloud load balancer |
| GSLB | DNS-based site failover | F5 BIG-IP DNS, cloud DNS traffic steering, Cloudflare Load Balancing |
| WAF | OWASP-style protection for web apps | F5 Advanced WAF, cloud WAFs, Cloudflare or Akamai |
| Gateway (SSL VPN, ICA proxy) | Remote access to Citrix apps and desktops | Citrix's cloud gateway service, F5 BIG-IP APM with Citrix integration, or a ZTNA product for non-Citrix apps |

Many organisations find that the Gateway is the only role that ties them to NetScaler, and the load balancing can move freely.

## Step 2: pick by environment

**Mostly on-premises, large estate.** F5 BIG-IP is the closest equivalent in breadth (LTM for balancing, APM for access, Advanced WAF, BIG-IP DNS for GSLB). Expect a similar operational model and a migration of iRules or policies rather than a redesign.

**Cost-sensitive or engineering-led teams.** HAProxy (open source, with a commercial Enterprise edition) and NGINX are fast, well documented and automation-friendly. You give up the GUI-driven appliance model and gain configuration in Git.

**Mid-size with a GUI preference.** Progress Kemp LoadMaster and A10 Thunder offer appliance-style management, virtual editions and simpler licensing models; compare current terms directly with the vendors.

**Moving to the cloud.** AWS Elastic Load Balancing, Azure Application Gateway and Front Door, and Google Cloud Load Balancing remove the appliance entirely. Pair them with the provider's WAF and DNS steering.

**Remote access beyond Citrix.** If the Gateway mostly provides VPN access, consider a zero trust access product instead of another gateway. See [zero trust explained practically](/article/zero-trust-explained-practically) and our [Twingate vs traditional VPN comparison](/comparison/twingate-vs-traditional-vpn-client).

## A small HAProxy example

To make the open-source option concrete, here is a minimal HTTPS front end with health-checked back ends:

```text
frontend web_https
    bind :443 ssl crt /etc/haproxy/certs/site.pem alpn h2,http/1.1
    default_backend app_servers

backend app_servers
    balance roundrobin
    option httpchk GET /health
    server app1 10.0.10.11:8080 check
    server app2 10.0.10.12:8080 check
```

Keep certificates on the new platform under the same [expiry monitoring](/article/certificate-expiry-monitoring) as before; certificate moves are where cutovers most often fail.

## Migration checklist

1. Export the running config (`show ns runningConfig`) and list every virtual server, service group, monitor, policy and certificate.
2. Translate rewrite and responder policies by hand; there is no reliable automatic converter between vendors.
3. Rebuild health checks first and confirm them before moving traffic.
4. Move one application at a time using DNS or upstream routing, with a quick path back.
5. Review firewall rules for the new VIPs and remove the old ones afterwards, as in our [firewall misconfiguration audit](/article/firewall-misconfigurations-audit).

## Staying on NetScaler

Staying is reasonable if the Gateway is central to your Citrix environment. In that case, keep firmware current, follow the vendor's security bulletins, restrict management interfaces to an admin network, and after any Gateway vulnerability follow the published guidance on ending active sessions, not only patching.

## FAQ

### What is the closest alternative to NetScaler?

For breadth on-premises, F5 BIG-IP. For pure load balancing, HAProxy and NGINX are widely used and well supported.

### Can we replace NetScaler Gateway for Citrix Virtual Apps?

Yes, but options are narrower: Citrix's own cloud gateway service, or F5 BIG-IP APM, which documents Citrix integration. Test HDX/ICA traffic carefully.

### Is NetScaler the same as Citrix ADC?

Yes. The product was renamed Citrix ADC around 2018 and returned to the NetScaler name in 2023.

## References

- [CVE-2023-4966 (CitrixBleed) record](https://www.cve.org/CVERecord?id=CVE-2023-4966)
- [CVE-2025-5777 record](https://www.cve.org/CVERecord?id=CVE-2025-5777)
- [NetScaler product documentation](https://docs.netscaler.com/)
- [HAProxy documentation](https://docs.haproxy.org/)
- [F5 BIG-IP documentation](https://techdocs.f5.com/)
- [CISA guidance on CitrixBleed (AA23-325A)](https://www.cisa.gov/news-events/cybersecurity-advisories/aa23-325a)
