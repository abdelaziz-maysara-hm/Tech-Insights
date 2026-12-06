"Seven-second subnetting" is the name Professor Messer gave to a quick mental method he teaches for CompTIA Network+ candidates: build two small tables at the start of the exam, then answer subnet questions by lookup and simple subtraction instead of converting everything to binary. The name is a promise of speed, not a rule; the point is that the method is fast and repeatable. This article walks through our own version of it, with worked examples, and shows where binary still matters.

If you want a printable reference instead, use our [subnetting and CIDR cheat sheet](/article/subnetting-cheat-sheet-cidr).

## The two tables

Write these down once (on the exam's scratch sheet, or on a sticky note at work).

**Table 1: prefix to mask value in the "interesting" octet**

| Bits in the octet | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Mask value | 128 | 192 | 224 | 240 | 248 | 252 | 254 | 255 |
| Block size (256 − value) | 128 | 64 | 32 | 16 | 8 | 4 | 2 | 1 |

**Table 2: which octet is interesting**

- /1 to /8: first octet
- /9 to /16: second octet
- /17 to /24: third octet
- /25 to /32: fourth octet

To find how many bits fall in the interesting octet, subtract the octet's starting boundary: for /27, 27 − 24 = 3 bits, so the mask value is 224 and the block size is 32.

## The four steps

1. **Find the interesting octet and its mask value** from the tables.
2. **Block size = 256 − mask value.** Subnets start at multiples of the block size in that octet.
3. **Network address** = the largest multiple of the block size that is less than or equal to the address's value in that octet. Octets to the right become 0.
4. **Broadcast address** = next network − 1 in that octet; octets to the right become 255. Usable hosts sit between the two.

The number of usable hosts is 2^(host bits) − 2, where host bits = 32 − prefix.

## Worked example 1: 192.168.10.77/27

- /27 → fourth octet, 3 bits → mask 255.255.255.224, block size 32.
- Multiples of 32: 0, 32, 64, 96… The largest ≤ 77 is **64**.
- Network: **192.168.10.64**. Next network: .96, so broadcast **192.168.10.95**.
- Usable: .65 to .94, which is 2^5 − 2 = **30 hosts**.

## Worked example 2: 10.20.150.9/20

- /20 → third octet, 20 − 16 = 4 bits → mask 255.255.240.0, block size 16.
- Multiples of 16 in the third octet: …128, 144, 160… The largest ≤ 150 is **144**.
- Network: **10.20.144.0**. Next network: 10.20.160.0, so broadcast **10.20.159.255**.
- Usable: 10.20.144.1 to 10.20.159.254, which is 2^12 − 2 = **4,094 hosts**.

## Worked example 3: are two hosts on the same subnet?

Are 172.16.5.130/26 and 172.16.5.190/26 on the same subnet? /26 gives block size 64 in the fourth octet. 130 and 190 both fall in the 128–191 block, so yes: network 172.16.5.128, broadcast 172.16.5.191. Change the second host to .200 and it lands in the 192–255 block, a different subnet. This is the check you run when two devices "should" talk but traffic goes to the gateway instead.

## Where the shortcut stops

- **/31 and /32.** RFC 3021 allows /31 on point-to-point links with two usable addresses and no broadcast; /32 is a single host route. The "minus 2" rule does not apply.
- **Supernetting and route summaries** need you to think in binary boundaries, as RFC 4632 describes for CIDR.
- **IPv6** uses a different approach entirely; subnets are normally /64, and nobody counts hosts.

Practise with ten random addresses a day for a week and the steps become automatic. Pair it with our [common network ports cheat sheet](/article/common-network-ports-cheat-sheet) and [PowerShell network troubleshooting commands](/article/powershell-network-troubleshooting-commands) when you move from the exam to real networks.

## FAQ

### Who created seven-second subnetting?

The name and the method are taught by Professor Messer in his free CompTIA Network+ training videos. This article explains the idea in our own words and examples.

### Do I still need to learn binary?

Yes, for understanding. The tables are a shortcut built on binary place values; knowing why 224 means three bits helps with summaries, wildcard masks and troubleshooting.

### Does this work for the CCNA exam too?

Yes. The arithmetic is the same for any IPv4 subnetting question, whichever certification you are preparing for.

## References

- [Professor Messer: Seven Second Subnetting (CompTIA Network+ N10-009)](https://www.professormesser.com/network-plus/n10-009/n10-009-video/seven-second-subnetting-n10-009/)
- [RFC 4632: Classless Inter-domain Routing (CIDR)](https://www.rfc-editor.org/rfc/rfc4632)
- [RFC 3021: Using 31-bit prefixes on IPv4 point-to-point links](https://www.rfc-editor.org/rfc/rfc3021)
- [RFC 1918: Address allocation for private internets](https://www.rfc-editor.org/rfc/rfc1918)
