document.addEventListener("DOMContentLoaded", () => {
    const csrfToken = document.querySelector("input[name='__RequestVerificationToken']")
    const togglers = document.querySelectorAll("[data-toggle-importance-url]");
    togglers.forEach(toggler => {
        const url = toggler.dataset.toggleImportanceUrl;

        const formData = new FormData();
        formData.append("__RequestVerificationToken", csrfToken.value);

        toggler.addEventListener("dblclick", async e => {
            if (e.target.closest("from, a, button, input, textarea")) return;

            try {
                const response = await fetch(url, {
                    method: "POST",
                    body: formData 
                });
                if (!response.ok) throw new Error();
                toggler.classList.toggle("note-important");
            } catch (err) {
                console.error(err);
            }
        })
     
    })
});
