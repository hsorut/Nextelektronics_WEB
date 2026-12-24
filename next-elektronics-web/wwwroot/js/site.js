const device = document.querySelector("[data-device-select]");
if (device) {
    const brand = document.querySelector("[data-device-brand]");
    const model = document.querySelector("[data-device-model]");
    const updateDeviceFields = event => {
        const drone = device.value === "1";
        const wasDrone = brand.readOnly;
        if (event && drone !== wasDrone) model.value = "";
        brand.readOnly = drone;
        if (drone) {
            brand.value = "DJI";
            model.setAttribute("list", "dji-modeller");
        } else {
            if (event && wasDrone) brand.value = "";
            model.removeAttribute("list");
        }
    };
    device.addEventListener("change", updateDeviceFields);
    updateDeviceFields();
}

const photo = document.querySelector("#Photo");
const clearPhoto = document.querySelector("[data-clear-photo]");
if (photo && clearPhoto) {
    const showPhotoAction = () => {
        const selected = photo.files[0];
        clearPhoto.hidden = !selected;
        photo.setCustomValidity(selected && selected.size > 2 * 1024 * 1024 ? "Fotoğraf en fazla 2 MB olabilir." : "");
    };
    photo.addEventListener("change", showPhotoAction);
    clearPhoto.addEventListener("click", () => {
        photo.value = "";
        showPhotoAction();
        photo.focus();
    });
    showPhotoAction();
}

const arrivalCargo = document.querySelector("#arrival-cargo");
document.querySelectorAll("[data-carrier-fields]").forEach(cargoFields => {
    const arrival = cargoFields.hasAttribute("data-cargo-fields") ? arrivalCargo : null;
    const dhl = cargoFields.querySelector("[data-dhl-carrier]");
    const manualField = cargoFields.querySelector("[data-manual-carrier]");
    const manualInput = manualField.querySelector("input");
    const inputs = cargoFields.querySelectorAll("input");
    const updateCargoFields = () => {
        cargoFields.hidden = !!arrival && !arrival.checked;
        manualField.hidden = dhl?.checked ?? false;
        inputs.forEach(input => {
            input.disabled = cargoFields.hidden || (input === manualInput && manualField.hidden);
        });
    };
    cargoFields.querySelectorAll('input[type="radio"]').forEach(radio => radio.addEventListener("change", updateCargoFields));
    if (arrival) {
        document.querySelectorAll('[name="Input.ArrivalMethod"]').forEach(radio => radio.addEventListener("change", updateCargoFields));
    }
    updateCargoFields();
});

document.querySelectorAll("[data-copy-target]").forEach(button => {
    const target = document.getElementById(button.dataset.copyTarget);
    const feedback = document.getElementById(button.dataset.copyFeedback || "copy-feedback");
    if (!target || !feedback) return;

    button.hidden = false;
    button.addEventListener("click", async () => {
        const isLink = target instanceof HTMLAnchorElement;
        const isInput = target instanceof HTMLInputElement;
        const copyLabel = button.dataset.copyLabel;
        const value = isLink ? target.href : isInput ? target.value : target.textContent.trim();
        if (!value) return;

        try {
            await navigator.clipboard.writeText(value);
            feedback.textContent = isLink ? "Takip bağlantısı kopyalandı."
                : `${copyLabel || "Kargo takip numarası"} kopyalandı.`;
        } catch {
            if (isInput) {
                target.focus();
                target.select();
            } else if (!isLink) {
                const selection = window.getSelection();
                const range = document.createRange();
                range.selectNodeContents(target);
                selection?.removeAllRanges();
                selection?.addRange(range);
            }
            feedback.textContent = isLink ? "Bağlantıyı “Servis Durumunu Aç” menüsünden kopyalayabilirsiniz."
                : copyLabel ? "Kodu seçip kopyalayabilirsiniz." : "Takip numarasını seçip kopyalayabilirsiniz.";
        }
    });
});

const trackingForm = document.querySelector('[data-tracking-form="auto"]');
const token = window.location.hash.slice(1);
if (trackingForm && token) {
    trackingForm.elements.Link.value = token.slice(0, 600);
    trackingForm.requestSubmit();
}
const trackingResult = document.querySelector("[data-published-token]");
if (trackingResult) {
    const hash = "#" + trackingResult.dataset.publishedToken;
    if (window.location.hash !== hash || window.location.search) {
        window.history.replaceState(null, "", window.location.pathname + hash);
    }
}

const mobileMenu = document.querySelector(".mobile-nav");
if (mobileMenu) {
    document.addEventListener("click", event => {
        if (mobileMenu.open && !mobileMenu.contains(event.target)) mobileMenu.open = false;
    });
    mobileMenu.addEventListener("keydown", event => {
        if (event.key === "Escape" && mobileMenu.open) {
            mobileMenu.open = false;
            mobileMenu.querySelector("summary").focus();
        }
    });
}
