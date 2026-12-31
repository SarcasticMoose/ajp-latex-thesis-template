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

| Tool | Needed for | Required? |
|---|---|---|
| TeX distribution ([TeX Live](https://tug.org/texlive/) or [MiKTeX](https://miktex.org/)) with **LuaLaTeX**, **biber** and **latexmk** | compiling the thesis | yes |
| **Times New Roman** font | the font the university requires | yes for the submitted thesis (without it the document falls back to TeX Gyre Termes, a Times clone with the same metrics) |
| GNU **make** and **flock** (from `util-linux`) | the `make build` / `make watch` / `make clean` shortcuts | no, you can call `latexmk` directly (see below) |
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | the `thesis-init` tool that fills in the thesis data | no, you can edit `template/definitions.tex` by hand |

The template loads fonts through `fontspec`, so it only builds with LuaLaTeX; `pdflatex` will not work. The full list of TeX packages is in `template/README.md`.

Pick the section for your system. Each one covers installing the tools, building `thesis-init` and compiling the thesis.

## Windows

### 1. Install the tools

1. Install [MiKTeX](https://miktex.org/download) or [TeX Live](https://tug.org/texlive/windows.html). Both include LuaLaTeX and biber. With MiKTeX, `latexmk` also needs Perl: install [Strawberry Perl](https://strawberryperl.com/) (TeX Live ships its own Perl).
2. Times New Roman comes with Windows.
3. Optional, for `thesis-init`:

   ```powershell
   winget install Microsoft.DotNet.SDK.10
   ```

The `Makefile` uses Unix tools (`flock`, `date`, `find`, `rm`), so it does not run in a plain `cmd` or PowerShell. Build with `latexmk` directly (step 4). If you prefer `make`, install [WSL](https://learn.microsoft.com/windows/wsl/install) and follow the [Linux](#linux) section inside it.

### 2. Check the installation

```powershell
lualatex --version
biber --version
latexmk --version
dotnet --version    # only for thesis-init (10.0 or newer)
```

### 3. Install thesis-init (optional)

From the repository root:

```powershell
dotnet publish tools/thesis-init -c Release -o "$env:USERPROFILE\thesis-init"
```

Then add `%USERPROFILE%\thesis-init` to `PATH` (Settings → System → About → Advanced system settings → Environment Variables) and open a new terminal. Without installing, run it as `dotnet run --project tools/thesis-init -- <command>` from the repository root.

### 4. Build the thesis

```powershell
thesis-init init      # asks for the thesis data and writes thesis.yml (run from the repo root)
thesis-init apply     # copies template/ to output/ and fills in the data
cd output
latexmk -lualatex -interaction=nonstopmode main.tex   # -> output\main.pdf
```

Without `thesis-init`, fill in `template/definitions.tex` by hand and run `latexmk` in `template/`.

## macOS

### 1. Install the tools

```bash
xcode-select --install          # Command Line Tools, includes make
brew install --cask mactex      # TeX Live, includes lualatex, biber and latexmk
brew install flock              # macOS has no flock; the Makefile needs it
brew install --cask dotnet-sdk  # optional, for thesis-init
```

This uses [Homebrew](https://brew.sh/). Times New Roman comes with macOS.

### 2. Check the installation

```bash
lualatex --version
biber --version
latexmk --version
make --version
dotnet --version    # only for thesis-init (10.0 or newer)
```

### 3. Install thesis-init (optional)

From the repository root:

```bash
dotnet publish tools/thesis-init -c Release -o ~/.local/share/thesis-init
mkdir -p ~/.local/bin
ln -s ~/.local/share/thesis-init/thesis-init ~/.local/bin/thesis-init   # make sure ~/.local/bin is on PATH
```

Without installing, run it as `dotnet run --project tools/thesis-init -- <command>` from the repository root.

### 4. Build the thesis

```bash
thesis-init init      # asks for the thesis data and writes thesis.yml (run from the repo root)
thesis-init apply     # copies template/ to output/ and fills in the data
cd output
make build            # -> output/main.pdf
```

Without `thesis-init`, fill in `template/definitions.tex` by hand and run `make build` in `template/`.

## Linux

### 1. Install the tools

Debian / Ubuntu:

```bash
sudo apt install texlive-full latexmk biber make util-linux
sudo apt install ttf-mscorefonts-installer   # Times New Roman (on Debian enable the "contrib" component first)
```

`texlive-full` is large (several GB), but it is the simplest option. The minimal package set is listed in `template/README.md`. On other distributions install the equivalent packages: a TeX Live with LuaLaTeX, biber and latexmk, plus `make`, `util-linux` (for `flock`) and the Microsoft core fonts.

For the .NET 10 SDK (optional, for `thesis-init`) follow the [Microsoft instructions for your distribution](https://learn.microsoft.com/dotnet/core/install/linux).

### 2. Check the installation

```bash
lualatex --version
biber --version
latexmk --version
make --version
fc-list | grep -i "times new roman"   # should print the font files
dotnet --version    # only for thesis-init (10.0 or newer)
```

### 3. Install thesis-init (optional)

From the repository root:

```bash
dotnet publish tools/thesis-init -c Release -o ~/.local/share/thesis-init
mkdir -p ~/.local/bin
ln -s ~/.local/share/thesis-init/thesis-init ~/.local/bin/thesis-init   # make sure ~/.local/bin is on PATH
```

Without installing, run it as `dotnet run --project tools/thesis-init -- <command>` from the repository root.

### 4. Build the thesis

```bash
thesis-init init      # asks for the thesis data and writes thesis.yml (run from the repo root)
thesis-init apply     # copies template/ to output/ and fills in the data
cd output
make build            # -> output/main.pdf
```

Without `thesis-init`, fill in `template/definitions.tex` by hand and run `make build` in `template/`.

## Notes

- The template is copied next to the published `thesis-init`, so the tool works from any directory.
- `make build` takes a lock: a second build started while one runs exits at once with code 75.

The template's own documentation is in `template/README.md`.
