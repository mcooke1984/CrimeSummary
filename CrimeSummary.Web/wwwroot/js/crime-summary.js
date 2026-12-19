// Small progressive enhancement for the search form. The page works without it
// (the server validates everything); this just makes it nicer to use.
(function () {
    var form = document.getElementById('search-form');
    if (!form) {
        return;
    }

    var postcodeGroup = document.getElementById('postcode-fields');
    var coordinateGroup = document.getElementById('coordinate-fields');
    var button = document.getElementById('search-button');
    var buttonText = button.textContent;

    function currentMode() {
        var checked = form.querySelector('input[name="Mode"]:checked');
        return checked ? checked.value : 'postcode';
    }

    // Show only the fields for the chosen mode. Hidden fields are disabled so they are not
    // sent (keeps the URL tidy), and visible ones are marked required for instant feedback.
    function updateMode() {
        var usePostcode = currentMode() === 'postcode';
        setGroup(postcodeGroup, usePostcode);
        setGroup(coordinateGroup, !usePostcode);
    }

    function setGroup(group, visible) {
        group.hidden = !visible;
        var inputs = group.querySelectorAll('input');
        for (var i = 0; i < inputs.length; i++) {
            inputs[i].disabled = !visible;
            inputs[i].required = visible;
        }
    }

    var radios = form.querySelectorAll('input[name="Mode"]');
    for (var i = 0; i < radios.length; i++) {
        radios[i].addEventListener('change', updateMode);
    }

    form.addEventListener('submit', function () {
        button.disabled = true;
        button.textContent = 'Searching\u2026';
    });

    // Coming back with the browser's Back button can restore the disabled button.
    window.addEventListener('pageshow', function () {
        button.disabled = false;
        button.textContent = buttonText;
        updateMode();
    });

    updateMode();
})();