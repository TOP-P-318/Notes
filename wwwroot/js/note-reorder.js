document.addEventListener("DOMContentLoaded", () => {
    const containers = document.querySelectorAll("[data-reorder-url]");
    containers.forEach(container => {
        let dragged = null;
        let orderChanged = false;
        const reorderables = container.querySelectorAll("[data-reorderable]");
        reorderables.forEach(reorderable => {
            reorderable.addEventListener("dragstart", (e) => { 
                if (e.target.closest("from, a, button, input, textarea")) {
                    e.preventDefault();
                    return;
                }

                dragged = reorderable;
                orderChanged = false;
                e.dataTransfer.effectAllowed = "move";
                e.dataTransfer.setData("text/plain", reorderable.dataset.noteId)
                reorderable.classList.add("dragging");
            });
            reorderable.addEventListener("dragend", () => {
                reorderable.classList.remove("dragging"); 
                if (dragged && orderChanged) void saveOrder(container);

                dragged = null;
                orderChanged = false;
            });
            reorderable.addEventListener("dragover", (e) => {
                e.preventDefault();

                if (!dragged) return;
                const target = e.target.closest("[data-reorderable]");
                if (!target || target === dragged) return;
                const targetRect = target.getBoundingClientRect();
                const targetCenterX = (targetRect.left + targetRect.right) / 2;
                if (e.clientX > targetCenterX) target.after(dragged)
                else target.before(dragged)

                orderChanged = true;
            });
        })

    })
});

async function saveOrder(container) {
    const url = container.dataset.reorderUrl;
    const csrfToken = document.querySelector("input[name='__RequestVerificationToken']")


    const formData = new FormData();

    formData.append("__RequestVerificationToken", csrfToken.value);
    const reorderables = container.querySelectorAll("[data-reorderable]");
    reorderables.forEach(reorderable => { 
        formData.append("ids", reorderable.dataset.noteId)
    });

    try {
        const response = await fetch(url, {
            method: "POST",
            body: formData,
        });
        if (!response.ok) throw new Error();
    } catch (err) {
        console.error(err)
    }

} 