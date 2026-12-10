# International SEO

Public pages are prerendered as HTML in English, Arabic, Urdu, and Indonesian. German (`de`) and French (`fr`) are accepted by the SEO API so later translations can be stored, but they are not routed yet.

## What is implemented

- Language URLs such as `/en/jeddah-airport-to-makkah`, `/id/transportasi-bandara-jeddah-ke-makkah`, `/ur/jeddah-airport-to-makkah`, and `/ar/النقل-من-مطار-جدة-إلى-مكة`.
- A language selector that keeps the same page in the other language.
- Right-to-left layout for Arabic and Urdu.
- Self-referencing canonical tags and `hreflang` links, including `x-default` to English.
- JSON-LD for `WebPage`, `BreadcrumbList`, and `FAQPage` only where the questions are visible. There is no address, telephone, rating, or price in the markup.
- `public/robots.txt` and `public/sitemap.xml`. Replace `DOMAIN_NAME` before you publish.
- Country pages for Pakistan, Indonesia, the UK, Malaysia, and Bangladesh. They explain how to send a request. They do not publish fares or journey times.
- Vehicle pages for the Staria, H-1, HiAce, and Camry, with alt text.
- An admin screen at `/admin/seo` and `POST /api/seo`. Script tags and `javascript:` are rejected.
- Guide articles are seeded as drafts (`IsPublished = false`). They stay out of the sitemap until you publish them after review.
- Analytics scripts load only after cookie consent and only if `GA4_MEASUREMENT_ID` or `GTM_CONTAINER_ID` is a real ID, not the placeholder.

## Search Console

1. Replace `DOMAIN_NAME` in `environment.production.ts`, `public/robots.txt`, `public/sitemap.xml`, and `Website:PublicBaseUrl`.
2. Deploy the Angular `dist` output and the API separately.
3. Redirect `https://DOMAIN_NAME/` to `https://DOMAIN_NAME/en/`. `public/index.html` also refreshes to `/en/`.
4. In Google Search Console, add the domain property and the HTML tag verification value as `GOOGLE_SITE_VERIFICATION`.
5. Submit `https://DOMAIN_NAME/sitemap.xml`.
6. Add the same site in Bing Webmaster Tools with `BING_SITE_VERIFICATION`.
7. Create a GA4 property yourself and set `GA4_MEASUREMENT_ID` to the `G-` ID. Leave it as the placeholder until then.

Unknown addresses show a not-found page. On a static host the HTTP status may still be 200 unless the host is configured to return 404 for missing files. Do not point every language at the English homepage.

This setup does not promise rankings or traffic.
