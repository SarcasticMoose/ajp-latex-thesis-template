MAIN = main
DONE = .build-done
# Lock shared by all compilations (terminal, preview tools, containers):
# parallel latexmk runs corrupt the .aux files. If the lock is taken, make exits immediately with code 75.
LOCK = .latexmk.lock
FLOCK = flock -n -E 75 $(LOCK)
AUX_EXTS = aux bbl bbl-SAVE-ERROR bcf bcf-SAVE-ERROR blg fdb_latexmk fls glo gls ist lof log lot out run.xml synctex.gz toc xdv

.PHONY: all clean build watch

all: build clean

# After a successful build, writes the $(DONE) marker that preview reloading relies on.
build:
	$(FLOCK) latexmk -lualatex -interaction=nonstopmode $(MAIN).tex
	@date +%s%N > $(DONE)

# Watches .tex/.bib changes and rebuilds main.pdf (Ctrl+C stops); auxiliary files are not cleaned.
# After ALL latexmk passes finish successfully, a marker file $(DONE) is written. External tools can
# watch it to reload a preview only when the PDF is complete, not an intermediate version.
# Both $$success_cmd and $$warning_cmd write the marker: with warnings (e.g. unresolved references,
# also "unreferenced destination" with \includeonly) latexmk only calls $$warning_cmd, and the PDF is complete.
# On error ($$failure_cmd) the marker is not changed.
watch:
	@test -f $(MAIN).pdf && date +%s%N > $(DONE) || true
	$(FLOCK) latexmk -lualatex -interaction=nonstopmode -pvc -view=none \
		-e '$$success_cmd = q(date +%s%N > $(DONE))' \
		-e '$$warning_cmd = $$success_cmd' $(MAIN).tex

# Removes main.* auxiliary files and those of the chapters (\include creates separate .aux/.toc/.lof/.lot
# in content/), as well as logs of runs without a job name (e.log, texput.log). main.pdf is kept.
clean:
	rm -f $(foreach ext,$(AUX_EXTS),$(MAIN).$(ext)) $(DONE) e.log texput.log
	find content -type f \( -name '*.aux' -o -name '*.toc' -o -name '*.lof' -o -name '*.lot' -o -name '*.glo' \) -delete
