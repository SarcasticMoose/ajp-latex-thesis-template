# Thesis Template (LaTeX)

A master's thesis template prepared for students of the Academy named after Jakub from Paradyż in Gorzów Wielkopolski (Poland).
The layout of the title page, declarations, margins, headers, bibliography and glossary follows the university requirements (Rector's Ordinance No. 34/0101/2021).
The template contains only the structure and empty sample chapters; the content has to be written by the author.

## Requirements

- TeX Live (or MiKTeX) with:
  - **LuaLaTeX** (engine, required by `fontspec`),
  - **biber** (bibliography, `biblatex`),
  - **latexmk** (optional, but used by the `Makefile`),
  - the **Times New Roman** font (required by the university; on Debian/Ubuntu: `ttf-mscorefonts-installer`),
  - the **TeX Gyre Termes** font (`texgyretermes-*.otf`), available in the `tex-gyre` package or `texlive-fonts-extra`. Times New Roman has no small caps, so the title page takes them from Termes. If Times New Roman is not installed (e.g. on Overleaf), the whole document falls back to Termes, a metric-compatible Times clone.
- GNU `make` and `flock` (from `util-linux`; on macOS `brew install flock`). Both are optional: you can call `latexmk` directly (see "Building"). The `make` targets do need `flock`, though. They take a lock, so a second build started while one is running exits at once with code 75 instead of corrupting the `.aux` files.

On Debian/Ubuntu:

```bash
sudo apt install texlive-full latexmk biber make
```

(A full installation is the simplest option; the minimal packages needed are `texlive-luatex`, `texlive-lang-polish`, `texlive-fonts-extra`, `texlive-bibtex-extra` and `texlive-science`.)

## Building

```bash
make build        # one-off build -> main.pdf
make watch        # rebuild on every change (Ctrl+C to stop)
make clean        # remove auxiliary files
```

Without `make`:

```bash
latexmk -lualatex -interaction=nonstopmode main.tex
```

## What to edit

| File / directory | Contents |
|---|---|
| `definitions.tex` | **Thesis data**: title, author, student ID, major, supervisor, city. Fill this in first. |
| `content/title-page.tex` | Title page (layout; usually unchanged). |
| `content/declarations.tex` | Student declarations (annexes no. 3 and 4). The wording follows university regulations; do not change it without consulting the supervisor. |
| `content/chapters/introduction.tex` | Introduction. |
| `content/chapters/chapter-N/` | Chapters (`chapter-N.tex`) and sections (`sections/section-M.tex`). |
| `content/glossary.tex`, `glossary-entries.tex` | Glossary (entries are added in `glossary-entries.tex`). |
| `bibliography.bib` | Sources in BibTeX format; the sample entry should be replaced. |
| `configuration.tex` | Packages, margins, heading formatting. Change only when necessary. |
| `graphics/` | Images. University logo: `graphics/university-logo.pdf`. Put figures in subdirectories per chapter. |

Citations: `\cite{key}`, where `key` is the identifier in the first line of a BibTeX entry.
Tables are numbered continuously across the thesis (see `configuration.tex`); source line under a table: `\zrodlotabeli{opracowanie własne}` (own elaboration).
The list of tables ("Spis tabel") is printed only when the thesis contains at least one table.
Footnotes are numbered continuously and always placed at the bottom of the page; widows and orphans (single lines of a paragraph at the top or bottom of a page) are suppressed.

## Adding a chapter

1. Create `content/chapters/chapter-5/chapter-5.tex` and a `sections/` directory.
2. Add `\include{content/chapters/chapter-5/chapter-5}` to `main.tex` (before `\printbibliography`).
3. Add `\input{...}` lines for the sections inside the chapter file.

## Quick compilation

While working on a single chapter, you can add `\includeonly{...}` before `\begin{document}` in `main.tex`
(uncomment and adjust the list there). Only the listed files are compiled; the table of contents and bibliography
may be incomplete until the full list is restored.

## License and origin

The template may be used freely by students. Before submitting the thesis, check the requirements of the
current graduation regulations at your own university.

## Filling the template from YAML (optional)

`thesis-init` is a small .NET console tool (source in `tools/thesis-init`, run from the repository root). It reads one `thesis.yml` file, copies this `template/` directory to `output/` and writes the thesis data into the copies of `definitions.tex` and `configuration.tex`. The template itself stays untouched:

```bash
thesis-init init     # asks the questions; add --sample for the commented file
thesis-init apply    # generates output/ from template/
```

Then build the generated thesis in `output/` (`cd output && make build`). See `tools/thesis-init/README.md` for details. The tool needs the .NET 10 SDK; the template works without it.
