const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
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
    const { form, submitter } = pending;
    form.dataset.confirmed = "true"; // lets the second submit go through
    modal.hide();
    form.requestSubmit(submitter);   // submitter keeps the button's name and value (e.g. newStatus)
});s
