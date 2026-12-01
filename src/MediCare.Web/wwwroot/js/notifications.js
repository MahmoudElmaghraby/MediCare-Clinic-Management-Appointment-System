// Real-time in-app notifications over SignalR. Shows a Bootstrap toast
// and increments the navbar badge. Notifications are best effort: if the
// connection fails, the rest of the page keeps working.
(function () {
    var badge = document.getElementById("notification-badge");
    var count = 0;

    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/notifications")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveNotification", function (message) {
        count++;
        if (badge) {
            badge.textContent = count;
            badge.style.display = "";
        }

        var container = document.getElementById("notification-toasts");
        if (container) {
            var toast = document.createElement("div");
            toast.className = "toast show align-items-center text-bg-primary border-0";
            toast.setAttribute("role", "alert");
            toast.innerHTML = '<div class="d-flex"><div class="toast-body"></div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div>';
            toast.querySelector(".toast-body").textContent = message;
            container.appendChild(toast);
            setTimeout(function () { toast.remove(); }, 8000);
        }
    });

    connection.start().catch(function () { /* notifications are best effort */ });
})();
