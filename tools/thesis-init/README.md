# thesis-init

A small console tool that fills the thesis template from one YAML file, so you do not edit LaTeX macros by hand.

It is built with Spectre.Console (commands, prompts and a live progress view) and System.Reactive (the step state is an observable stream that the live view subscribes to).

## Requirements

- .NET 10 SDK

## Usage

All paths are relative to the current directory, so run the tool from the thesis repository root (the directory that contains `template/`). Defaults: `thesis.yml`, `template`, `output`.

```bash
thesis-init init                          # asks the questions and writes thesis.yml
thesis-init init --sample                 # writes the commented sample instead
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
| `apply` | `-f, --file <PATH>` | Input file (default `thesis.yml`). |
| `apply` | `-t, --template <DIR>` | Template directory (default `template`). |
| `apply` | `-o, --output <DIR>` | Output directory for the generated thesis (default `output`). |

## What `apply` changes

- `output/`: a fresh copy of every file in `template/`, then:
- `definitions.tex`: the `\Auto...` macros (title, author, student ID, major, POL-on code, thesis type, supervisor, city, university and faculty names). Values are escaped for LaTeX (`& % $ # _ { } ~ ^`). A line break in a university name becomes a LaTeX line break.
- `configuration.tex`: page margins, paragraph indent, and the biblatex style and sorting.
- `graphics/university-logo.pdf`: copied from `university.logo` (relative to the template directory), if set.

The tool only rewrites lines it knows. If a template line is changed or duplicated, `apply` stops with an error and does not write a partial result. Running `apply` again with the same file gives the same result (the output is re-copied from the template each time).

## Field rules

- `thesis.type` is a switch: `master` (the only value available now, printed as "Praca dyplomowa magisterska"). `engineer` is reserved and rejected until it is enabled in `ThesisTypes.cs`.
- `studentId` (nr albumu) and `polonCode` accept digits only, 4 to 10 of them. These limits are an assumption; adjust them in `Config/FieldRules.cs` if your school uses other lengths.
- Other fields (author, supervisor, city, bibliography style and sorting, margins, logo) are checked by the same rules in `Config/FieldRules.cs`, both in the prompts and when reading `thesis.yml`.

## Notes

- Line endings must be LF for the patterns to match.
- Only PDF logos are supported.
- Declarations (`content/declarations.tex`) and the title-page layout are not generated; they use the macros from `definitions.tex`.
