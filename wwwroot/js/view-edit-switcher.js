document.addEventListener("DOMContentLoaded", () => {
    const switches = document.querySelectorAll("[data-view-edit-switch]");
    switches.forEach(switcher => {
        const view = switcher.querySelector("[data-view]");
        const edit = switcher.querySelector("[data-edit]");
        const editButton = switcher.querySelector("[data-edit-control]");
        const abortButton = switcher.querySelector("[data-abort-control]");

        if (!view || !edit || !editButton || !abortButton) return;
        editButton.addEventListener("click", () => {
            view.hidden = true;
            edit.hidden = false;
        });
        abortButton.addEventListener("click", () => {
            view.hidden = false;
            edit.hidden = true;
        });
    })
});
