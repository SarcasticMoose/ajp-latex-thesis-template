# Thesis template

A LaTeX template for master's theses in every field of study at the Technical Faculty of Akademia im. Jakuba z Paradyża in Gorzów Wielkopolski, Poland. It is free to use under the [MIT License](LICENSE).

What's in the repository:

| Directory | Contents |
|---|---|
| `template/` | The LaTeX thesis template (sources, `Makefile`, `README.md`). Edit the thesis here. |
| `tools/thesis-init/` | .NET tool that fills in the thesis data from `thesis.yml`. |
| `output/` | Generated thesis, created by `thesis-init apply` (git-ignored). |

## Requirements

| Tool | Needed for | Required? |
|---|---|---|
| TeX distribution ([TeX Live](https://tug.org/texlive/) or [MiKTeX](https://miktex.org/)) with LuaLaTeX, biber and latexmk | compiling the thesis | yes |
| Times New Roman font | the font the university requires | yes for the submitted thesis (without it the document falls back to TeX Gyre Termes, a Times clone with the same metrics) |
| GNU make and flock (from `util-linux`) | the `make build` / `make watch` / `make clean` shortcuts | no, you can call `latexmk` directly (see below) |
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | the `thesis-init` tool that fills in the thesis data | no, you can edit `template/definitions.tex` by hand |

The template loads fonts through `fontspec`, so it only builds with LuaLaTeX; `pdflatex` will not work. The full list of TeX packages is in `template/README.md`.

## Installing the tools

### Windows

1. Install [MiKTeX](https://miktex.org/download) or [TeX Live](https://tug.org/texlive/windows.html). Both include LuaLaTeX and biber. With MiKTeX, `latexmk` also needs Perl: install [Strawberry Perl](https://strawberryperl.com/) (TeX Live ships its own Perl).
2. Times New Roman comes with Windows.
3. Optional, for `thesis-init`:

   ```powershell
   winget install Microsoft.DotNet.SDK.10
   ```

The `Makefile` uses Unix tools (`flock`, `date`, `find`, `rm`), so it does not run in a plain `cmd` or PowerShell. Build with `latexmk` directly (see [Building the thesis](#building-the-thesis)). If you prefer `make`, install [WSL](https://learn.microsoft.com/windows/wsl/install) and follow the [Linux](#linux) steps inside it.

### macOS

```bash
xcode-select --install          # Command Line Tools, includes make
brew install --cask mactex      # TeX Live, includes lualatex, biber and latexmk
brew install flock              # macOS has no flock; the Makefile needs it
brew install --cask dotnet-sdk  # optional, for thesis-init
```

This uses [Homebrew](https://brew.sh/). Times New Roman comes with macOS.

### Linux

Debian / Ubuntu:

```bash
sudo apt install texlive-full latexmk biber make util-linux
sudo apt install ttf-mscorefonts-installer   # Times New Roman (on Debian enable the "contrib" component first)
```

`texlive-full` is large (several GB), but it is the simplest option. The minimal package set is listed in `template/README.md`. On other distributions install the equivalent packages: a TeX Live with LuaLaTeX, biber and latexmk, plus `make`, `util-linux` (for `flock`) and the Microsoft core fonts.

For the .NET 10 SDK (optional, for `thesis-init`) follow the [Microsoft instructions for your distribution](https://learn.microsoft.com/dotnet/core/install/linux).

## Checking the installation

```bash
lualatex --version
biber --version
latexmk --version
make --version                        # macOS and Linux
fc-list | grep -i "times new roman"   # Linux: should print the font files
dotnet --version                      # only for thesis-init (10.0 or newer)
```

## Installing thesis-init (optional)

Run these from the repository root. On macOS and Linux:

```bash
dotnet publish tools/thesis-init -c Release -o ~/.local/share/thesis-init
mkdir -p ~/.local/bin
ln -s ~/.local/share/thesis-init/thesis-init ~/.local/bin/thesis-init   # make sure ~/.local/bin is on PATH
```

On Windows (PowerShell):

```powershell
dotnet publish tools/thesis-init -c Release -o "$env:USERPROFILE\thesis-init"
```

Then add `%USERPROFILE%\thesis-init` to `PATH` (Settings → System → About → Advanced system settings → Environment Variables) and open a new terminal.

Without installing, run it as `dotnet run --project tools/thesis-init -- <command>` from the repository root.

## Building the thesis

```bash
thesis-init init      # asks for the thesis data and writes thesis.yml (run from the repo root)
thesis-init apply     # copies template/ to output/ and fills in the data
cd output
make build            # -> output/main.pdf
```

On Windows, where `make` doesn't run, replace `make build` with:

```powershell
latexmk -lualatex -interaction=nonstopmode main.tex   # -> output\main.pdf
```

Without `thesis-init`, fill in `template/definitions.tex` by hand and run the same build command in `template/`.

### Rebuilding on every change

```bash
make watch            # rebuilds main.pdf whenever a .tex or .bib file changes (Ctrl+C to stop)
```

### The build lock

Two latexmk runs working on the same files at once corrupt the `.aux` files. To prevent that, `make build` and `make watch` start latexmk through `flock`, which locks `.latexmk.lock` in the build directory. If the lock is already taken, the command exits at once with code 75 and builds nothing.

`make watch` holds the lock for as long as it runs, not only while a rebuild is in progress. So while a watcher is running, `make build` and a second `make watch` in the same directory fail with code 75. You don't need them then, because the watcher rebuilds the PDF after every save. For a one-off build, stop the watcher with Ctrl+C first.

The lock belongs to the running process, and the system releases it when that process ends, including after Ctrl+C or a crash. The `.latexmk.lock` file stays on disk, which is normal: an existing file doesn't block the next build. Each directory has its own lock, so a build in `template/` doesn't block one in `output/`.

Calling `latexmk` directly skips the lock. Don't run it by hand while `make watch` is running. On Windows without WSL, where the `make` targets don't run, nothing guards against parallel builds, so run one `latexmk` at a time.

## Notes

- The template is copied next to the published `thesis-init`, so the tool works from any directory.

The template's own documentation is in `template/README.md`.
