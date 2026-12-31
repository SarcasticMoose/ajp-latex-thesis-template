# Thesis template

A LaTeX master's thesis template for **all fields of study at the Technical Faculty of the Academy named after Jakub from Paradyż in Gorzów Wielkopolski (Poland)**.

The template is provided **free of charge** under the [MIT License](LICENSE).

Repository layout:

| Directory | Contents |
|---|---|
| `template/` | The LaTeX thesis template (sources, `Makefile`, `README.md`). Edit the thesis here. |
| `tools/thesis-init/` | .NET tool that fills in the thesis data from `thesis.yml`. |
| `output/` | Generated thesis, created by `thesis-init apply` (git-ignored). |

## Requirements

To compile the thesis you need:

- a TeX distribution: [TeX Live](https://tug.org/texlive/) (Linux, macOS, Windows) or [MiKTeX](https://miktex.org/) (Windows). Both include `biber` and `latexmk`, which the `Makefile` uses.
- **LuaLaTeX** as the engine. The template loads fonts through `fontspec`, so `pdflatex` will not work.
- the Microsoft **Times New Roman** font, which the university requires. Windows and macOS come with it. On Debian/Ubuntu install `ttf-mscorefonts-installer`. If the font is missing, the document falls back to TeX Gyre Termes, a Times clone with the same metrics, but the submitted thesis should be built with Times New Roman.

The full list of packages is in `template/README.md`.

## Workflow

```bash
thesis-init apply     # copies template/ to output/ and fills in the data (run from the repo root)
cd output
make build                          # -> output/main.pdf
```

The template's own documentation is in `template/README.md`.
