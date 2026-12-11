// Prevents a form from being submitted twice by a double click.
// The listener is on the document, so it runs after jQuery validation and after
// confirm() dialogs: if those cancelled the submit, nothing is disabled.
document.addEventListener('submit', function (e) {
    if (e.defaultPrevented) return;
    var buttons = e.target.querySelectorAll('button[type=submit]');
    buttons.forEach(function (btn) {
        btn.disabled = true;
        btn.dataset.originalText = btn.textContent;
        btn.textContent = 'Please wait...';
    });
});

// When the user comes back with the browser Back button, enable the buttons again
window.addEventListener('pageshow', function () {
    document.querySelectorAll('button[type=submit][disabled]').forEach(function (btn) {
        btn.disabled = false;
        if (btn.dataset.originalText) btn.textContent = btn.dataset.originalText;
    });
});
