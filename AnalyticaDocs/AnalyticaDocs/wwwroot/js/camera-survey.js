document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".quantity").forEach((container) => {
        const input = container.querySelector("input");
        const inc = container.querySelector(".increment");
        const dec = container.querySelector(".decrement");

        if (inc) {
            inc.addEventListener("click", () => {
                input.value = parseInt(input.value || 0) + 1;
            });
        }
        if (dec) {
            dec.addEventListener("click", () => {
                const val = parseInt(input.value || 0);
                if (val > 0) input.value = val - 1;
            });
        }
    });
});

document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".capture-btn").forEach(btn => {
        btn.addEventListener("click", function () {
            const inputId = btn.getAttribute("data-input-id");
            const input = document.getElementById(inputId);
            if (input) {
                input.setAttribute("accept", "image/*");
                input.setAttribute("capture", "environment");
                input.click();
            }
        });
    });
});