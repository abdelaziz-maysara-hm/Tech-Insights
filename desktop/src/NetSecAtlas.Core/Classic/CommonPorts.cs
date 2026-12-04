namespace NetSecAtlas.Core;

public record PortRef(int Port, string Protocol, string Name, string Description);

public static class CommonPorts
{
    public static readonly PortRef[] All =
    [
        new(20, "TCP", "FTP-data", "FTP data transfer"),
        new(21, "TCP", "FTP", "FTP control"),
        new(22, "TCP", "SSH", "Secure Shell"),
        new(23, "TCP", "Telnet", "Unencrypted remote login (avoid)"),
        new(25, "TCP", "SMTP", "Mail transfer"),
        new(53, "UDP/TCP", "DNS", "Domain Name System"),
        new(67, "UDP", "DHCP", "DHCP server"),
        new(68, "UDP", "DHCP", "DHCP client"),
        new(69, "UDP", "TFTP", "Trivial file transfer (PXE boot, network devices)"),
        new(80, "TCP", "HTTP", "Web (unencrypted)"),
        new(88, "TCP/UDP", "Kerberos", "Kerberos authentication"),
        new(110, "TCP", "POP3", "Mail retrieval"),
        new(123, "UDP", "NTP", "Network Time Protocol"),
        new(135, "TCP", "RPC", "Windows RPC endpoint mapper"),
        new(137, "UDP", "NetBIOS-NS", "NetBIOS name service"),
        new(138, "UDP", "NetBIOS-DGM", "NetBIOS datagram service"),
        new(139, "TCP", "NetBIOS", "Legacy file sharing"),
        new(143, "TCP", "IMAP", "Mail retrieval"),
        new(161, "UDP", "SNMP", "Network management"),
        new(162, "UDP", "SNMP-trap", "SNMP traps sent by devices"),
        new(389, "TCP", "LDAP", "Directory services"),
        new(443, "TCP", "HTTPS", "Secure web"),
        new(445, "TCP", "SMB", "Windows file sharing"),
        new(464, "TCP/UDP", "Kpasswd", "Kerberos password change"),
        new(465, "TCP", "SMTPS", "Secure mail submission"),
        new(500, "UDP", "IKE", "IPsec key exchange"),
        new(514, "UDP", "Syslog", "Syslog"),
        new(547, "UDP", "DHCPv6", "DHCPv6 server"),
        new(587, "TCP", "SMTP", "Authenticated mail submission"),
        new(601, "TCP", "Syslog-TCP", "Reliable syslog over TCP (RFC 3195)"),
        new(636, "TCP", "LDAPS", "Secure LDAP"),
        new(647, "TCP", "DHCP failover", "Windows Server DHCP failover partners"),
        new(853, "TCP", "DoT", "DNS over TLS"),
        new(993, "TCP", "IMAPS", "Secure IMAP"),
        new(995, "TCP", "POP3S", "Secure POP3"),
        new(1194, "UDP", "OpenVPN", "OpenVPN default"),
        new(1433, "TCP", "SQL Server", "Microsoft SQL Server"),
        new(1521, "TCP", "Oracle", "Oracle Database"),
        new(1701, "UDP", "L2TP", "L2TP VPN (with IPsec)"),
        new(1723, "TCP", "PPTP", "PPTP VPN (obsolete, avoid)"),
        new(1812, "UDP", "RADIUS", "RADIUS authentication"),
        new(1813, "UDP", "RADIUS-acct", "RADIUS accounting"),
        new(1900, "UDP", "SSDP", "UPnP discovery"),
        new(2049, "TCP/UDP", "NFS", "Network File System"),
        new(3268, "TCP", "Global Catalog", "Active Directory Global Catalog (LDAP)"),
        new(3269, "TCP", "Global Catalog SSL", "Active Directory Global Catalog over TLS"),
        new(3306, "TCP", "MySQL", "MySQL / MariaDB"),
        new(3389, "TCP", "RDP", "Remote Desktop"),
        new(3478, "UDP", "STUN/TURN", "NAT traversal for calls and video meetings"),
        new(4500, "UDP", "IPsec NAT-T", "IPsec VPN through NAT"),
        new(5060, "TCP/UDP", "SIP", "VoIP signalling"),
        new(5061, "TCP", "SIP-TLS", "VoIP signalling over TLS"),
        new(5353, "UDP", "mDNS", "Multicast DNS (Bonjour, local discovery)"),
        new(5355, "UDP", "LLMNR", "Link-local name resolution (often disabled for security)"),
        new(5432, "TCP", "PostgreSQL", "PostgreSQL"),
        new(5900, "TCP", "VNC", "Virtual Network Computing"),
        new(5985, "TCP", "WinRM", "PowerShell remoting over HTTP"),
        new(5986, "TCP", "WinRM-HTTPS", "PowerShell remoting over HTTPS"),
        new(6379, "TCP", "Redis", "Redis (never expose to the internet)"),
        new(6514, "TCP", "Syslog-TLS", "Syslog over TLS (RFC 5425)"),
        new(8080, "TCP", "HTTP-alt", "Alternate HTTP / proxies"),
        new(8443, "TCP", "HTTPS-alt", "Alternate HTTPS"),
        new(9100, "TCP", "Raw printing", "Direct printing (JetDirect / port 9100)"),
        new(27017, "TCP", "MongoDB", "MongoDB (never expose to the internet)"),
        new(51820, "UDP", "WireGuard", "WireGuard VPN default"),
    ];

    /// <summary>Finds ports by number ("443"), name ("rdp") or description words. Empty query returns everything.</summary>
    public static IEnumerable<PortRef> Search(string query)
    {
        query = (query ?? "").Trim();
        if (query.Length == 0) return All;
        if (int.TryParse(query, out var n)) return All.Where(p => p.Port == n);
        return All.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || p.Description.Contains(query, StringComparison.OrdinalIgnoreCase));
    }
}
