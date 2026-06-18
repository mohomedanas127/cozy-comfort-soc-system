function setLoading(button, loading) {
    if (!button) return;

    if (loading) {
        button.dataset.oldText = button.innerHTML;
        button.disabled = true;
        button.innerHTML = `<span class="spinner"></span>Processing...`;
    } else {
        button.disabled = false;
        button.innerHTML = button.dataset.oldText;
    }
}
