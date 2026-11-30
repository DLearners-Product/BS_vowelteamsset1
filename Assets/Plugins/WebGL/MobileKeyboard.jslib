
mergeInto(LibraryManager.library, {
    FocusMobileInput: function () {
        console.log("FocusMobileInput called");

        var inputs = document.querySelectorAll("input, textarea");

        if (inputs.length > 0) {
            inputs[0].focus();
        }
    }
});
