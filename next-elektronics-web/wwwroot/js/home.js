const guide = document.querySelector("[data-symptom-guide]");

if (guide) {
    const tabList = guide.querySelector("[data-guide-tabs]");
    const tabs = Array.from(tabList.querySelectorAll("a"));
    const panels = Array.from(guide.querySelectorAll("[data-guide-panel]"));

    const selectTab = selected => {
        tabs.forEach((tab, index) => {
            const active = index === selected;
            tab.setAttribute("aria-selected", String(active));
            tab.tabIndex = active ? 0 : -1;
            panels[index].hidden = !active;
        });
    };

    tabList.setAttribute("role", "tablist");
    tabList.setAttribute("aria-label", "Cihaz türü");
    tabs.forEach((tab, index) => {
        const panel = panels[index];
        tab.setAttribute("role", "tab");
        tab.setAttribute("aria-controls", panel.id);
        panel.setAttribute("role", "tabpanel");
        panel.setAttribute("aria-labelledby", tab.id);

        tab.addEventListener("click", event => {
            event.preventDefault();
            selectTab(index);
        });

        tab.addEventListener("keydown", event => {
            const last = tabs.length - 1;
            let next = index;
            switch (event.key) {
                case "ArrowLeft": next = index === 0 ? last : index - 1; break;
                case "ArrowRight": next = index === last ? 0 : index + 1; break;
                case "Home": next = 0; break;
                case "End": next = last; break;
                case " ": break;
                default: return;
            }
            event.preventDefault();
            selectTab(next);
            tabs[next].focus();
        });
    });

    const linkedPanel = panels.findIndex(panel => `#${panel.id}` === window.location.hash);
    selectTab(Math.max(0, linkedPanel));
}
