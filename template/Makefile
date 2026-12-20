MAIN = main
DONE = .build-done
AUX_EXTS = aux bbl bbl-SAVE-ERROR bcf blg fdb_latexmk fls log out run.xml synctex.gz toc

.PHONY: all clean build watch

all: build clean

build:
	latexmk -lualatex -interaction=nonstopmode $(MAIN).tex

# Watches .tex/.bib changes and rebuilds main.pdf (Ctrl+C stops); auxiliary files are not cleaned.
# After ALL latexmk passes finish successfully, a marker file $(DONE) is written. External tools can
# watch it to reload a preview only when the PDF is complete, not an intermediate version.
# Both $$success_cmd and $$warning_cmd write the marker: with warnings (e.g. unresolved references,
# also "unreferenced destination" with \includeonly) latexmk only calls $$warning_cmd, and the PDF is complete.
# On error ($$failure_cmd) the marker is not changed.
watch:
	@test -f $(MAIN).pdf && date +%s%N > $(DONE) || true
	latexmk -lualatex -interaction=nonstopmode -pvc -view=none \
		-e '$$success_cmd = q(date +%s%N > $(DONE))' \
		-e '$$warning_cmd = $$success_cmd' $(MAIN).tex

clean:
	rm -f $(foreach ext,$(AUX_EXTS),$(MAIN).$(ext)) $(DONE)
