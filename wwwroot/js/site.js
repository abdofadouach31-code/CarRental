const confirmModalEl = document.getElementById("confirmModal");
if (confirmModalEl) {
    const modal = new bootstrap.Modal(confirmModalEl);
    let pending = null;

    // any form, or any button inside a form, with data-confirm asks for confirmation first
    document.addEventListener("submit", e => {
        const form = e.target;
        const message = e.submitter?.dataset.confirm ?? form.dataset.confirm;
        if (!message || form.dataset.confirmed) return;

        e.preventDefault();
        pending = { form, submitter: e.submitter };
        document.getElementById("confirmMessage").textContent = message;
        modal.show();
    });

    document.getElementById("confirmOk").addEventListener("click", () => {
        if (!pending) return;
        const { form, submitter } = pending;
        form.dataset.confirmed = "true"; // lets the second submit go through
        modal.hide();
        form.requestSubmit(submitter);   // submitter keeps the button's name and value (e.g. newStatus)
    });
}

// Additive: show/hide password toggle buttons
document.addEventListener("click", e => {
    const btn = e.target.closest("[data-password-toggle]");
    if (!btn) return;
    const inputId = btn.getAttribute("data-password-toggle");
    const input = document.getElementById(inputId);
    if (!input) return;

    const isHidden = input.type === "password";
    input.type = isHidden ? "text" : "password";
    btn.setAttribute("aria-label", isHidden ? "Masquer le mot de passe" : "Afficher le mot de passe");
    btn.setAttribute("aria-pressed", String(isHidden));

    const icon = btn.querySelector("i");
    if (icon) {
        icon.classList.toggle("bi-eye", !isHidden);
        icon.classList.toggle("bi-eye-slash", isHidden);
    }
});

// Additive: live image preview on car create/edit forms
const carImageInput = document.querySelector('input[type="file"][name="image"]');
if (carImageInput) {
    const previewContainer = document.getElementById("imagePreviewWrapper");
    const previewImg = document.getElementById("imagePreview");
    const removeCheckbox = document.getElementById("removeImage");

    carImageInput.addEventListener("change", () => {
        const file = carImageInput.files && carImageInput.files[0];
        if (!file || !previewImg || !previewContainer) return;
        if (!file.type.startsWith("image/")) return;

        const reader = new FileReader();
        reader.onload = ev => {
            previewImg.src = ev.target.result;
            previewContainer.classList.remove("d-none");
            if (removeCheckbox) removeCheckbox.checked = false;
        };
        reader.readAsDataURL(file);
    });
}
