/*
 * Password Reset Notice: takes over the "Forgot Password" form in Jellyfin's web client, sends the same request
 * Jellyfin would, and shows the administrator's message instead of the path of a file on the server.
 *
 * Whenever something isn't as expected, the form is left to Jellyfin.
 */
(() => {
    'use strict';

    const settings = /*SETTINGS*/{};
    const FORM = '.forgotPasswordForm';

    let leaveToJellyfin = false;

    const escapeHtml = text => text.replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);

    function showMessage() {
        window.Dashboard.alert({
            title: settings.title,
            message: escapeHtml(settings.message).replace(/\r?\n/g, '<br/>'),
            callback: () => window.Dashboard.navigate(settings.nextPage)
        });
    }

    function submitToJellyfin(form) {
        leaveToJellyfin = true;
        try {
            form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));
        } finally {
            leaveToJellyfin = false;
        }
    }

    // A web address means that this person's resets are handled by another provider, not by a file that jfa-go reads.
    const isFileReset = result => result?.Action === 'PinCode' && !/^https?:/i.test(result.PinFile || '');

    async function requestReset(form, username) {
        const button = form.querySelector('[type="submit"]');
        if (button) {
            button.disabled = true;
        }

        try {
            const result = await window.ApiClient.ajax({
                type: 'POST',
                url: window.ApiClient.getUrl('Users/ForgotPassword'),
                data: JSON.stringify({ EnteredUsername: username }),
                contentType: 'application/json',
                dataType: 'json'
            });

            if (isFileReset(result)) {
                showMessage();
                return;
            }
        } catch (err) {
            console.error('[Password Reset Notice] The request failed, leaving it to Jellyfin.', err);
        } finally {
            if (button) {
                button.disabled = false;
            }
        }

        submitToJellyfin(form);
    }

    // Listening on the way down to the form means this runs before Jellyfin's own handler.
    document.addEventListener('submit', event => {
        const form = event.target;
        const input = form.matches?.(FORM) && form.querySelector('input');
        if (leaveToJellyfin || !input || !window.ApiClient?.ajax || !window.Dashboard?.alert) {
            return;
        }

        event.preventDefault();
        event.stopImmediatePropagation();

        // Phones often add a space after a suggested word. Usernames can't start or end with one, but Jellyfin
        // looks for exactly what was typed, finds nobody, and still reports success.
        requestReset(form, input.value.trim());
    }, true);

    // Keep phones from capitalizing or "correcting" the username.
    document.addEventListener('viewshow', event => {
        const input = event.target.querySelector?.(`${FORM} input`);
        if (input) {
            input.setAttribute('autocapitalize', 'none');
            input.setAttribute('autocorrect', 'off');
            input.setAttribute('spellcheck', 'false');
        }
    }, true);
})();
