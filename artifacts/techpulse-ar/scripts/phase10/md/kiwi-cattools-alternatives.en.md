**Start with Oxidized** if you need a free Kiwi CatTools replacement for scheduled configuration backups and Git history. **Consider RANCID** if you already run it and want to retain its backup and diff workflow. These tools are free to use, but you still provide hosting and maintain them.

**Shortlisting SolarWinds Network Configuration Manager (NCM)?** Compare it with CatTools when you need backups plus centrally managed changes and compliance checks. If scheduled backups and email reports are all you need, test that workflow before replacing CatTools or buying a more complex product.

## Is moving necessary at all?

Not always. Check the support and end-of-life dates for your installed CatTools version before deciding to upgrade or replace it. If your only pain is an old version, upgrading inside the product is the cheapest path.

Moving makes sense when you need things CatTools was not built for: version history in Git, multi-user web access, API integration with ticketing or IPAM, or running on Linux.

## What CatTools does that you must replace

- **Scheduled config backups** over SSH or Telnet, with device-specific scripts for many vendors.
- **Change detection and reports**, usually emailed.
- **"Command-run" activities**: push the same command set to a group of devices.
- **Built-in TFTP server** for older devices and firmware jobs.
- **Credential storage** for every device.

Write down which of these you actually use. Most teams use the first two heavily and the third occasionally.

## Free options and managed replacements compared

| Option | Runs on | Backups in Git | Push changes | Effort to run |
|---|---|---|---|---|
| Oxidized | Linux, container | Yes, native | No | Low to medium |
| RANCID | Linux | CVS/SVN/Git | Limited (clogin) | Medium |
| rConfig (open-source core) | Linux | Via export | Yes | Medium |
| Unimus | Linux, Windows, container | Export | Yes (mass config push) | Low |
| ManageEngine Network Configuration Manager | Windows, Linux | No | Yes | Low |
| Python with Netmiko or Nornir | Anywhere | Your choice | Yes | You maintain the code |

## Example: Oxidized with Git history

Oxidized polls devices, stores each configuration as a file in a Git repository and gives you a small web UI. A minimal configuration looks like this:

```yaml
username: backup
password: <from-your-vault>
model: ios
interval: 3600
source:
  default: csv
  csv:
    file: /home/oxidized/.config/oxidized/router.db
    delimiter: !ruby/regexp /:/
    map: { name: 0, model: 1 }
output:
  default: git
  git:
    repo: /home/oxidized/configs.git
```

Every change becomes a Git commit, so `git log -p` shows exactly what changed on which device and when. Use a read-only account on the devices for backups.

## Example: a CatTools-style command run in Python

```python
from netmiko import ConnectHandler

devices = [{"device_type": "cisco_ios", "host": "10.0.0.1"},
           {"device_type": "cisco_ios", "host": "10.0.0.2"}]
for d in devices:
    d.update(username="netops", password=get_secret("netops"))  # load from your vault
    with ConnectHandler(**d) as conn:
        print(d["host"], conn.send_command("show ip interface brief"))
```

This replaces simple CatTools activities. For anything bigger, frameworks such as Nornir or Ansible add inventory, parallelism and error handling; our [Ansible vs PowerShell DSC comparison](/comparison/ansible-vs-powershell-dsc) covers the trade-offs of each approach.

## Migration checklist

1. Export the CatTools device list and recreate it as a CSV or inventory file.
2. Move credentials into a vault rather than a plain file, and rotate them during the move.
3. Run the new tool alongside CatTools for two or three backup cycles and compare the files.
4. Keep the old archive for audit, read-only.
5. Send change notifications to the same place your team already watches, such as your [syslog server](/article/syslog-server-setup-basics) or chat.

If you also run Infoblox NetMRI, see our [NetMRI alternatives guide](/article/infoblox-netmri-alternatives); one tool can often replace both.

## FAQ

### Is there a free alternative to Kiwi CatTools?

Yes. Oxidized and RANCID are free and open source, and rConfig has an open-source core. For pushing commands, Python with Netmiko or Ansible are free as well.

### Can Oxidized push configuration changes?

No. Oxidized only backs up and versions configurations. Pair it with Ansible, Nornir or another tool if you need to push changes.

### Do these tools support non-Cisco devices?

Yes. Oxidized, RANCID, Unimus and Netmiko all support many vendors, including Juniper, Fortinet, Aruba, MikroTik and others. Check the model list for your exact devices.

## References

- [SolarWinds: KCT 3.12.7 release notes](https://documentation.solarwinds.com/en/success_center/kct-legacy/content/release_notes/kct-legacy_3-12-7_release_notes.htm)
- [SolarWinds: Kiwi CatTools documentation (KCT NG)](https://documentation.solarwinds.com/en/success_center/kct/content/kct_documentation.htm)
- [Oxidized on GitHub](https://github.com/ytti/oxidized)
- [Netmiko on GitHub](https://github.com/ktbyers/netmiko)
- [Nornir documentation](https://nornir.readthedocs.io/)
- [RANCID project page](https://shrubbery.net/rancid/)

- [SolarWinds Network Configuration Manager](https://www.solarwinds.com/network-configuration-manager)
