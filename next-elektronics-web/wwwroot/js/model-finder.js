const modelFinder = document.querySelector("[data-model-finder]");

if (modelFinder) {
    const search = modelFinder.querySelector("[data-model-search]");
    const input = search.querySelector("input");
    const feedback = search.querySelector("[data-model-feedback]");
    const empty = modelFinder.querySelector("[data-model-empty]");
    const normalize = value => value.toLocaleLowerCase("tr-TR").normalize("NFD").replace(/\p{M}/gu, "").replaceAll("ı", "i");
    const groups = Array.from(modelFinder.querySelectorAll("[data-model-series]"), details => ({
        details,
        options: Array.from(details.querySelectorAll("[data-model-option]"), option => ({
            element: option,
            text: normalize(`${details.dataset.modelSeries} ${option.dataset.modelOption}`)
        }))
    }));
    let previousOpenGroups = null;

    const filter = () => {
        const terms = normalize(input.value).split(/\s+/u).filter(term => term && term !== "dji");
        const searching = terms.length > 0;

        if (searching && previousOpenGroups === null) {
            previousOpenGroups = new Set(groups.filter(group => group.details.open));
        }

        let count = 0;
        for (const group of groups) {
            let hasMatch = false;
            for (const model of group.options) {
                const match = terms.every(term => model.text.includes(term));
                model.element.hidden = !match;
                if (match) {
                    hasMatch = true;
                    count++;
                }
            }

            group.details.hidden = !hasMatch;
            if (searching || previousOpenGroups !== null) {
                group.details.open = searching ? hasMatch : previousOpenGroups.has(group);
            }
        }

        empty.hidden = count !== 0;
        feedback.textContent = searching ? `${count} model bulundu.` : "";
        if (!searching) previousOpenGroups = null;
    };

    input.addEventListener("input", filter);
    search.hidden = false;
    filter();
}
