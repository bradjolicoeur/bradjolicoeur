# The Last Summer at Bear Pond: CMS content

The website renders `/books/the-last-summer-at-bear-pond` using the
`the-last-summer-at-bear-pond` landing page and the `bear-pond` content group.
The landing page's Title and Description supply metadata; Hero Title, Hero
Phrase, and Hero Image Url supply the hero and book listing. Body contains the
story synopsis in Markdown, without layout HTML or CSS.

The content group contains these blocks:

| Slug | Title | Body |
| --- | --- | --- |
| `bear-pond-setting` | Hero eyebrow | Place and year |
| `bear-pond-tagline` | Internal name | Hero tagline |
| `bear-pond-story-intro` | Story heading | Introductory note |
| `bear-pond-interlude` | Interlude eyebrow | Interlude text |
| `bear-pond-author` | Author name | Author biography |

Block bodies support Markdown; raw HTML is not rendered. Keep all five blocks
in the group and retain their slugs. The website caches the landing page and
blocks for 20 minutes, so edits may not appear immediately.
