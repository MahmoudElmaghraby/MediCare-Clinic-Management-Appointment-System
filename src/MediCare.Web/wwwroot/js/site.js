// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Dark/light theme toggle. The choice is saved in localStorage and the
// saved theme is applied before first paint by an inline script in _Layout.
// This only works with Bootstrap 5.3+, which is the version shipped in
// wwwroot/lib/bootstrap — data-bs-theme did nothing on Bootstrap 5.1.
(function () {
    var toggle = document.getElementById("theme-toggle");
    if (!toggle) {
        return;
    }

    function updateLabel(theme) {
        toggle.textContent = theme === "dark" ? "\u2600 Light" : "\u263E Dark";
        toggle.setAttribute("aria-pressed", theme === "dark" ? "true" : "false");
    }

    updateLabel(document.documentElement.getAttribute("data-bs-theme") || "light");

    toggle.addEventListener("click", function () {
        var next = document.documentElement.getAttribute("data-bs-theme") === "dark"
            ? "light"
            : "dark";
        document.documentElement.setAttribute("data-bs-theme", next);
        try {
            localStorage.setItem("medicare-theme", next);
        } catch (e) { /* private mode */ }
        updateLabel(next);
    });
})();
