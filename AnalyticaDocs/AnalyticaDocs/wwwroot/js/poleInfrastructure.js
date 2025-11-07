// poleInfrastructure.js
// --- Quantity Increment/Decrement for all pole types and main pole counts ---
document.addEventListener("DOMContentLoaded", () => {
    // helpers
    const makeCantileverHtml = (poleType, pIndex, cIndex) => {
        const nameQty = `${poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Quantity`;
        const nameLen = `${poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Length`;
        return `
      <div class="flex items-center space-x-2 mb-2 cantilever-block" data-cindex="${cIndex}">
        <select name="${nameLen}" class="rounded border px-2 py-1">
          <option value="">Select Length</option>
          <option value="1 Meter">1 Meter</option>
          <option value="2 Meter">2 Meter</option>
          <option value="3 Meter">3 Meter</option>
          <option value="4 Meter">4 Meter</option>
        </select>
        <div class="flex items-center">
          <button type="button" class="qty-decrement px-2 py-1 bg-red-500 text-white rounded cantilever-decrement" data-qty-input-name="${nameQty}">-</button>
          <input type="number" name="${nameQty}" class="mx-2 w-16 text-center" value="1" min="1" />
          <button type="button" class="qty-increment px-2 py-1 bg-green-500 text-white rounded cantilever-increment" data-qty-input-name="${nameQty}">+</button>
        </div>
        <button type="button" class="remove-cantilever text-red-500">Remove</button>
      </div>`;
    };

    const makePoleHtml = (poleType, pIndex) => {
        return `<div class="p-3 border rounded pole-block" data-type="${poleType}" data-index="${pIndex}">
      <div class="flex justify-between items-center mb-2">
        <strong>Pole #${pIndex + 1}</strong>
        <button type="button" class="remove-pole text-red-600">Remove Pole</button>
      </div>
      <div class="cantilevers-container mb-2">
        ${makeCantileverHtml(poleType, pIndex, 0)}
      </div>
      <div><button type="button" class="add-cantilever px-2 py-1 text-indigo-600">Add Cantilever</button></div>
    </div>`;
    };

    // --- Main pole counts (Iron, Concrete, Telecom, Gantry) ---
    ["IronPoleCount", "ConcretePoleCount", "TelecomPoleCount", "GantryQuantity"].forEach(id => {
        const decBtn = document.querySelector(`button.qty-decrement[data-target='${id}']`);
        const incBtn = document.querySelector(`button.qty-increment[data-target='${id}']`);
        const input = document.getElementById(id);
        if (decBtn && input) {
            decBtn.addEventListener("click", (e) => {
                e.stopPropagation();
                input.value = Math.max(parseInt(input.min || "0"), parseInt(input.value || "0") - 1);
            });
        }
        if (incBtn && input) {
            incBtn.addEventListener("click", (e) => {
                e.stopPropagation();
                input.value = parseInt(input.value || "0") + 1;
            });
        }
    });

    function attachGlobalQtyHandlers(root = document) {
        // Only attach to cantilever increment/decrement to avoid double event
        root.querySelectorAll(".cantilever-increment").forEach(btn => {
            btn.onclick = (e) => {
                e.stopPropagation();
                const qtyName = btn.dataset.qtyInputName;
                let input;
                if (qtyName) {
                    input = root.querySelector(`input[name='${qtyName}']`);
                } else {
                    input = btn.parentElement.querySelector("input[type='number']");
                }
                if (input) {
                    input.value = Math.max(1, parseInt(input.value || "0") + 1);
                }
            };
        });
        root.querySelectorAll(".cantilever-decrement").forEach(btn => {
            btn.onclick = (e) => {
                e.stopPropagation();
                const qtyName = btn.dataset.qtyInputName;
                let input;
                if (qtyName) {
                    input = root.querySelector(`input[name='${qtyName}']`);
                } else {
                    input = btn.parentElement.querySelector("input[type='number']");
                }
                if (input) {
                    input.value = Math.max(parseInt(input.min || "0"), parseInt(input.value || "0") - 1);
                }
            };
        });
    }

    attachGlobalQtyHandlers();

    // generic add/remove poles
    const addPoleButtonMapping = [
        { btnId: "addSurveillancePole", containerId: "SurveillancePolesContainer", totalId: "SurveillanceTotal", poleType: "Surveillance" },
        { btnId: "addALPRPole", containerId: "ALPRPolesContainer", totalId: "ALPRTotal", poleType: "ALPR" },
        { btnId: "addTrafficPole", containerId: "TrafficPolesContainer", totalId: "TrafficTotal", poleType: "Traffic" }
    ];

    addPoleButtonMapping.forEach(cfg => {
        const btn = document.getElementById(cfg.btnId);
        const container = document.getElementById(cfg.containerId);
        const totalEl = document.getElementById(cfg.totalId);
        if (!btn || !container) return;

        const reindex = () => {
            const poles = container.querySelectorAll(".pole-block");
            poles.forEach((poleEl, pIndex) => {
                poleEl.dataset.index = pIndex;
                const header = poleEl.querySelector("strong");
                if (header) header.textContent = `Pole #${pIndex + 1}`;
                const cantBlocks = poleEl.querySelectorAll(".cantilever-block");
                cantBlocks.forEach((cEl, cIndex) => {
                    const select = cEl.querySelector("select");
                    const qtyInput = cEl.querySelector("input[type='number']");
                    if (select) select.name = `${cfg.poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Length`;
                    if (qtyInput) qtyInput.name = `${cfg.poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Quantity`;
                    const dec = cEl.querySelector(".cantilever-decrement");
                    const inc = cEl.querySelector(".cantilever-increment");
                    if (dec) dec.dataset.qtyInputName = qtyInput ? qtyInput.name : "";
                    if (inc) inc.dataset.qtyInputName = qtyInput ? qtyInput.name : "";
                });
            });
            if (totalEl) totalEl.textContent = String(container.querySelectorAll(".pole-block").length).padStart(2, "0");
            attachDynamicHandlers(container, cfg.poleType);
            attachGlobalQtyHandlers(container);
        };

        btn.addEventListener("click", () => {
            const currentCount = container.querySelectorAll(".pole-block").length;
            const html = makePoleHtml(cfg.poleType, currentCount);
            container.insertAdjacentHTML("beforeend", html);
            reindex();
        });

        attachDynamicHandlers(container, cfg.poleType);
        reindex();
    });

    function attachDynamicHandlers(container, poleType) {
        container.querySelectorAll(".remove-pole").forEach(rm => {
            rm.onclick = (ev) => {
                const poleBlock = ev.target.closest(".pole-block");
                if (poleBlock) {
                    poleBlock.remove();
                    const parent = poleBlock.parentElement;
                    const totalId = poleType === "Surveillance" ? "SurveillanceTotal" : (poleType === "ALPR" ? "ALPRTotal" : "TrafficTotal");
                    const totalEl = document.getElementById(totalId);
                    const containers = {
                        "Surveillance": document.getElementById("SurveillancePolesContainer"),
                        "ALPR": document.getElementById("ALPRPolesContainer"),
                        "Traffic": document.getElementById("TrafficPolesContainer")
                    };
                    const reContainer = containers[poleType];
                    const evts = new Event("reindex");
                    reContainer.dispatchEvent(evts);
                    const poles = reContainer.querySelectorAll(".pole-block");
                    poles.forEach((poleEl, pIndex) => {
                        poleEl.dataset.index = pIndex;
                        const header = poleEl.querySelector("strong");
                        if (header) header.textContent = `Pole #${pIndex + 1}`;
                        const cantBlocks = poleEl.querySelectorAll(".cantilever-block");
                        cantBlocks.forEach((cEl, cIndex) => {
                            const select = cEl.querySelector("select");
                            const qtyInput = cEl.querySelector("input[type='number']");
                            if (select) select.name = `${poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Length`;
                            if (qtyInput) qtyInput.name = `${poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Quantity`;
                            const dec = cEl.querySelector(".cantilever-decrement");
                            const inc = cEl.querySelector(".cantilever-increment");
                            if (dec) dec.dataset.qtyInputName = qtyInput ? qtyInput.name : "";
                            if (inc) inc.dataset.qtyInputName = qtyInput ? qtyInput.name : "";
                        });
                    });
                    const totalEl2 = document.getElementById(poleType + "Total");
                    if (totalEl2) totalEl2.textContent = String(reContainer.querySelectorAll(".pole-block").length).padStart(2, "0");
                }
            };
        });

        container.querySelectorAll(".add-cantilever").forEach(btn => {
            btn.onclick = (ev) => {
                const poleBlock = ev.target.closest(".pole-block");
                const pIndex = Array.from(container.querySelectorAll(".pole-block")).indexOf(poleBlock);
                const cCount = poleBlock.querySelectorAll(".cantilever-block").length;
                const html = makeCantileverHtml(poleType, pIndex, cCount);
                poleBlock.querySelector(".cantilevers-container").insertAdjacentHTML("beforeend", html);
                attachDynamicHandlers(container, poleType);
                attachGlobalQtyHandlers(container);
            };
        });

        container.querySelectorAll(".remove-cantilever").forEach(rm => {
            rm.onclick = (ev) => {
                const cBlock = ev.target.closest(".cantilever-block");
                if (cBlock) {
                    const poleBlock = ev.target.closest(".pole-block");
                    cBlock.remove();
                    const cantBlocks = poleBlock.querySelectorAll(".cantilever-block");
                    const pIndex = Array.from(container.querySelectorAll(".pole-block")).indexOf(poleBlock);
                    cantBlocks.forEach((cEl, cIndex) => {
                        const select = cEl.querySelector("select");
                        const qtyInput = cEl.querySelector("input[type='number']");
                        if (select) select.name = `${poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Length`;
                        if (qtyInput) qtyInput.name = `${poleType}Poles[${pIndex}].Cantilevers[${cIndex}].Quantity`;
                        const dec = cEl.querySelector(".cantilever-decrement");
                        const inc = cEl.querySelector(".cantilever-increment");
                        if (dec) dec.dataset.qtyInputName = qtyInput ? qtyInput.name : "";
                        if (inc) inc.dataset.qtyInputName = qtyInput ? qtyInput.name : "";
                    });
                }
            };
        });
    }

    ["SurveillancePolesContainer", "ALPRPolesContainer", "TrafficPolesContainer"].forEach(id => {
        const c = document.getElementById(id);
        if (c) {
            c.addEventListener("reindex", () => {
                // noop
            });
        }
    });

    // --- Camera access for image capture ---
    function launchCamera(inputName) {
        const input = document.querySelector(`input[name='${inputName}']`);
        if (input) {
            // For mobile browsers, set capture attribute to environment to force camera
            input.setAttribute('capture', 'environment');
            input.setAttribute('accept', 'image/*');
            // Remove any previous click event listeners to avoid double prompt
            input.removeEventListener('click', input._captureClickHandler);
            input._captureClickHandler = function(e) {
                e.stopPropagation();
            };
            input.addEventListener('click', input._captureClickHandler);
            input.click();
        }
    }
    // Only attach one handler per button
    [
        ['captureExistingPoleImage', 'ExistingPoleImages'],
        ['captureSurveillanceImage', 'SurveillanceDept.Images'],
        ['captureALPRImage', 'ALPRDept.Images'],
        ['captureTrafficImage', 'TrafficDept.Images'],
        ['captureGantryImage', 'Gantry.Images']
    ].forEach(([btnId, inputName]) => {
        const btn = document.getElementById(btnId);
        if (btn) {
            btn.onclick = function(e) {
                e.preventDefault();
                launchCamera(inputName);
            };
        }
    });
});
