/*
 * Password Reset Notice: takes over the "Forgot Password" form in Jellyfin's web client, sends the same request
 * Jellyfin would, and shows the administrator's message instead of the path of a file on the server.
 *
 * Whenever something isn't as expected, the form is left to Jellyfin.
 *
 * This file is sent as it is, and Jellyfin's web client also runs in the browsers of older TVs, so it's kept to ES5.
 */
(function () {
    'use strict';

    var settings = /*SETTINGS*/{};
    var FORM = '.forgotPasswordForm';

    var leaveToJellyfin = false;

    function escapeHtml(text) {
        return text.replace(/[&<>"']/g, function (c) {
            return '&#' + c.charCodeAt(0) + ';';
        });
    }

    function showMessage() {
        window.Dashboard.alert({
            title: settings.title,
            message: escapeHtml(settings.message).replace(/\r?\n/g, '<br/>'),
            callback: function () {
                window.Dashboard.navigate(settings.nextPage);
            }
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
    function isFileReset(result) {
        return !!result && result.Action === 'PinCode' && !/^https?:/i.test(result.PinFile || '');
    }

    function requestReset(form, username) {
        var button = form.querySelector('[type="submit"]');

        function setBusy(busy) {
            if (button) {
                button.disabled = busy;
            }
        }

        setBusy(true);
        window.ApiClient.ajax({
            type: 'POST',
            url: window.ApiClient.getUrl('Users/ForgotPassword'),
            data: JSON.stringify({ EnteredUsername: username }),
            contentType: 'application/json',
            dataType: 'json'
        }).then(function (result) {
            setBusy(false);
            if (isFileReset(result)) {
                showMessage();
            } else {
                submitToJellyfin(form);
            }
        }, function (err) {
            console.error('[Password Reset Notice] The request failed, leaving it to Jellyfin.', err);
            setBusy(false);
            submitToJellyfin(form);
        });
    }

    // Listening on the way down to the form means this runs before Jellyfin's own handler.
    document.addEventListener('submit', function (event) {
        var form = event.target;
        var input = form.matches && form.matches(FORM) && form.querySelector('input');
        if (leaveToJellyfin || !input
            || !window.ApiClient || !window.ApiClient.ajax || !window.Dashboard || !window.Dashboard.alert) {
            return;
        }

        event.preventDefault();
        event.stopImmediatePropagation();

        // Phones often add a space after a suggested word. Usernames can't start or end with one, but Jellyfin
        // looks for exactly what was typed, finds nobody, and still reports success.
        requestReset(form, input.value.trim());
    }, true);

    // Keep phones from capitalizing or "correcting" the username.
    document.addEventListener('viewshow', function (event) {
        var input = event.target.querySelector && event.target.querySelector(FORM + ' input');
        if (input) {
            input.setAttribute('autocapitalize', 'none');
            input.setAttribute('autocorrect', 'off');
            input.setAttribute('spellcheck', 'false');
        }
    }, true);
})();
