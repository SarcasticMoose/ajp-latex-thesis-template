# Thesis template (LaTeX)

A master's thesis template for students of Akademia im. Jakuba z Paradyża in Gorzów Wielkopolski, Poland. The title page, declarations, margins, headers, bibliography and glossary follow the university requirements (Rector's Ordinance No. 34/0101/2021). The template has only the structure and empty sample chapters; you write the content.

For installing the tools, `thesis-init` and the build lock, see the main README in the repository root.

## TeX packages and fonts

The template builds only with LuaLaTeX and uses biber for the bibliography. Besides the TeX distribution it needs:

- Times New Roman, required by the university (on Debian/Ubuntu: `ttf-mscorefonts-installer`).
- TeX Gyre Termes (`texgyretermes-*.otf`, in the `tex-gyre` package or `texlive-fonts-extra`). Times New Roman has no small caps, so the title page takes them from Termes. If Times New Roman is not installed (on Overleaf, for example), the whole document falls back to Termes, a Times clone with the same metrics.

On Debian/Ubuntu, instead of `texlive-full` you can install only `texlive-luatex`, `texlive-lang-polish`, `texlive-fonts-extra`, `texlive-bibtex-extra` and `texlive-science`.

## Building

```bash
make build        # one-off build -> main.pdf
make watch        # rebuild on every change (Ctrl+C to stop)
make clean        # remove auxiliary files (main.pdf is kept)
```

Without `make`: `latexmk -lualatex -interaction=nonstopmode main.tex`.

## What to edit

| File / directory | Contents |
|---|---|
| `definitions.tex` | Thesis data: title, author, student ID, major, supervisor, city. Fill this in first, by hand or with `thesis-init`. |
| `content/title-page.tex` | Title page layout (usually unchanged). |
| `content/declarations.tex` | Student declarations (annexes no. 3 and 4). The wording follows university regulations; do not change it without consulting the supervisor. |
| `content/chapters/introduction.tex` | Introduction. |
| `content/chapters/chapter-N/` | Chapters (`chapter-N.tex`) and sections (`sections/section-M.tex`). |
| `content/glossary.tex`, `glossary-entries.tex` | Glossary (add entries in `glossary-entries.tex`). |
| `bibliography.bib` | Sources in BibTeX format; replace the sample entry. |
| `configuration.tex` | Packages, margins, heading formatting. Change only when necessary. |
| `graphics/` | Images. The university logo is `graphics/university-logo.pdf`. Put figures in a subdirectory per chapter. |

Cite with `\cite{key}`, where `key` is the identifier in the first line of a BibTeX entry.

Tables are numbered continuously across the thesis (see `configuration.tex`). Put the source line under a table with `\zrodlotabeli{opracowanie własne}` (own elaboration). The list of tables ("Spis tabel") is printed only when the thesis has at least one table.

Footnotes are numbered continuously and always placed at the bottom of the page. Widows and orphans (single lines of a paragraph at the top or bottom of a page) are suppressed.

## Adding a chapter

1. Create `content/chapters/chapter-5/chapter-5.tex` and a `sections/` directory.
2. Add `\include{content/chapters/chapter-5/chapter-5}` to `main.tex` (before `\printbibliography`).
3. Add `\input{...}` lines for the sections inside the chapter file.

## Quick compilation

While working on a single chapter, you can add `\includeonly{...}` before `\begin{document}` in `main.tex` (uncomment and adjust the list there). Only the listed files are compiled. The table of contents and bibliography may be incomplete until you restore the full list.

## Before submitting

Check the requirements in the current graduation regulations of your university, since they may have changed since this template was made.
