# Topic discovery after the program-directory release

Articles, Guides and Troubleshooting now link to existing topic hubs, in each language, with up to eight topics selected by the number of matching articles in that listing. The full taxonomy is still available from Categories. These are ordinary links rendered in the initial HTML; no new URL, filter page or sitemap entry is needed.

Topic hubs separate practical guides, troubleshooting and other articles; overlapping how-to / troubleshooting entries appear once in the troubleshooting section. Existing video, comparison and tool links remain in place.

## Search Console baseline (8 December 2026)

- Domain property: `netsecatlas.com` (not the legacy domain). Search type: Web. The 28 days from 9 November to 6 December showed 5.54K impressions, 7 clicks, 0.1% CTR and an average position of 41.5. Three-month reference: 6.48K impressions and 23 clicks.
- The English Postman/Insomnia comparison had 648 impressions, 0 clicks and average position 7 across all queries. The exact query “postman vs insomnia” had 35 impressions, 0 clicks and average position 18.1; many other queries did not describe an actual Postman/Insomnia comparison. Evaluate qualified queries separately, not just page totals.
- The comparison now describes REST API testing and a practical migration check rather than claiming unmeasured performance gains. Sources: [Postman monitors](https://learning.postman.com/docs/monitoring-your-api/setting-up-monitor) and [Insomnia imports and exports](https://developer.konghq.com/insomnia/import-export/).
- Both sitemaps reported Success. The page-indexing report (updated 4 December, all known URLs) showed 694 indexed and 331 not indexed, including 118 redirects, 121 discovered but not indexed, 21 crawled but not indexed and 35 not found. The 10 visible 404 examples were all last crawled on 17 November: six now return HTTP 200 with self-canonicals, and four return intended legacy redirect documents (HTTP 200 with canonical targets). Existing 404 validation was already running. No blanket redirects or resubmissions were made; this sample does not establish that the other 25 URLs are resolved.

After enough post-release data is available, compare equal 28-day periods for the English comparison and the exact query. Track the topic hubs (/ar/topic/ and /en/topic/) separately from program and video launches. Use clicks, impressions, CTR and position together; sitemap inclusion alone is not proof of indexing.
