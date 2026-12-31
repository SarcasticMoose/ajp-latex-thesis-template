# thesis-init

A small console tool that fills the thesis template from one YAML file, so you do not edit LaTeX macros by hand.

It is built with Spectre.Console (commands, prompts and a live progress view) and System.Reactive (the step state is an observable stream that the live view subscribes to).

## Requirements

- .NET 10 SDK

## Usage

All paths are relative to the current directory. Defaults: `thesis.yml` and `output`. The template is `template/` in the current directory if there is one, otherwise the copy shipped with the tool (copied next to it on build), so the tool works from any directory.

```bash
thesis-init init                          # asks the questions and writes thesis.yml
thesis-init init --sample                 # writes the commented sample instead
thesis-init init --apply                  # asks the questions, writes thesis.yml and applies it at once
thesis-init apply                         # copies template/ to output/ and fills it
thesis-init apply -f my.yml -t template -o output
```

During development, use `dotnet run -- <command>` from `tools/thesis-init` with the paths adjusted (e.g. `dotnet run -- apply -f ../../thesis.yml -t ../../template -o ../../output`).

`apply` never edits `template/`. It copies the whole template into the output directory and fills the copy, so the generated thesis is in `output/` (ignored by git). Build it there: `cd output && make build`.

Options:

| Command | Option | Meaning |
|---|---|---|
| `init` | `-f, --file <PATH>` | Output file (default `thesis.yml`, in the current directory). |
| `init` | `-s, --sample` | Write the commented sample instead of asking questions. |
| `init` | `--force` | Overwrite an existing file. |
| `init` | `-a, --apply` | Run `apply` right after writing the file (one step instead of two). |
| `init` | `-t, --template <DIR>`, `-o, --output <DIR>` | With `--apply`: same as for `apply`. |
| `apply` | `-f, --file <PATH>` | Input file (default `thesis.yml`). |
| `apply` | `-t, --template <DIR>` | Template directory (default: `template` in the current directory if it exists, otherwise the copy shipped with the tool). |
| `apply` | `-o, --output <DIR>` | Output directory for the generated thesis (default `output`). |

## What `apply` changes

- `output/`: a fresh copy of every file in `template/`, then:
- `definitions.tex`: the `\Auto...` macros (title, author, student ID, field of study, study mode, POL-on code, thesis type, supervisor). Values are escaped for LaTeX (`& % $ # _ { } ~ ^`). The university name, faculty (Wydział Techniczny) and city (Gorzów Wielkopolski) are fixed in `template/definitions.tex` and are not asked for.
- `configuration.tex`: page margins, paragraph indent, and the biblatex style and sorting.
- `graphics/university-logo.pdf`: copied from `university.logo` (relative to the template directory), if set.

The steps run in the order above, and `apply` stops at the first one that fails. `thesis.yml` is read and checked before anything is copied, so an invalid value leaves `output/` untouched.

The tool only rewrites lines it knows, and each must appear exactly once in the template. If one is missing, changed or duplicated, `apply` stops with an error. The template has already been copied by then, and files filled in by earlier steps keep their changes. For example, when a line in `configuration.tex` doesn't match, `definitions.tex` is already filled in, but `configuration.tex` stays as in the template. A file is never left half-written. Fix the template and run `apply` again.

> [!WARNING]
> Each `apply` copies the template again and overwrites every file in the output directory that also exists in the template, including the chapters, `bibliography.bib` and `definitions.tex`. Files that exist only in the output directory are kept. Once you write the thesis in `output/`, running `apply` again replaces your text with the template's sample files. Back up `output/` first, or run `apply -o <new directory>` and copy only `definitions.tex` from there.

## Field rules

- `thesis.studyMode` is a switch: `full-time` (printed as "studia stacjonarne") or `part-time` ("studia niestacjonarne").
- `thesis.type` is a switch: `master` (the only value available now, printed as "Praca dyplomowa magisterska"). `engineer` is reserved and rejected until it is enabled in `ThesisTypes.cs`.
- `studentId` (nr albumu) and `polonCode` accept digits only, 4 to 10 of them. These limits are an assumption; adjust them in `Config/FieldRules.cs` if your school uses other lengths.
- Other fields (author, supervisor, bibliography style and sorting, margins, logo) are checked by the same rules in `Config/FieldRules.cs`, both in the prompts and when reading `thesis.yml`.

## Notes

- Line endings must be LF for the patterns to match.
- Only PDF logos are supported.
- Declarations (`content/declarations.tex`) and the title-page layout are not generated; they use the macros from `definitions.tex`.
