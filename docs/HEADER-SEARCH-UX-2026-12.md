## 9 December 2026 (Cairo): Article search in the site header

- Header search now submits with Enter or a search button in both languages. Desktop suggestions are normal links with Tab and arrow navigation; Escape dismisses the list and returns focus to the search input. The label describes articles, not phone reviews.
- The localized Search page now reacts to URL query changes even when already open, preserves the locale when applying filters, and restores the query on browser Back.
- Chromium checks at desktop and 390 px covered Arabic IPv6 results, suggestion selection, Escape, changing language on an article, updating the search on the same route, Back, and an English mobile query containing an ampersand.

## Article directory

- Show the first 24 results and a result count. The remaining results are in a native disclosure, so opening them works by keyboard and without JavaScript. Existing topic hubs, filter buttons and article URLs are unchanged.
- The filter buttons expose their selected state. Changing a filter resets the disclosure, and article search ignores leading/trailing spaces.
- The build test compares every article link in both localized static directories with the sitemap. Chromium at Arabic 390 px and English desktop verified 24 initial results, 157 available, keyboard disclosure, search, filters, an empty search result, and reopening all articles without JavaScript.
