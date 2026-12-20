# Thesis template

A LaTeX master's thesis template for **all fields of study at the Technical Faculty of the Academy named after Jakub from Paradyż in Gorzów Wielkopolski (Poland)**.

The template is provided **free of charge** under the [MIT License](LICENSE).

Repository layout:

| Directory | Contents |
|---|---|
| `template/` | The LaTeX thesis template (sources, `Makefile`, `README.md`). Edit the thesis here. |
| `tools/thesis-init/` | .NET tool that fills in the thesis data from `thesis.yml`. |
| `output/` | Generated thesis, created by `thesis-init apply` (git-ignored). |

Workflow:

```bash
thesis-init apply     # copies template/ to output/ and fills in the data (run from the repo root)
cd output
make build                          # -> output/main.pdf
```

The template's own documentation is in `template/README.md`.
