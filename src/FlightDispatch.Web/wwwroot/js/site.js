document.querySelectorAll('button[data-confirm]').forEach((button) => {
    button.addEventListener('click', () => {
        if (!window.confirm(button.dataset.confirm)) {
            return false;
        }
    });
});
