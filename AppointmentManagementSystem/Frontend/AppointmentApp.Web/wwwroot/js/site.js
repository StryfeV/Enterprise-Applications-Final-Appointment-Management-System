// Javascript for the entire site used to handle specific events on the frontend
(function () {
    "use strict";

    const api = (path, options = {}) => fetch(path, {
        ...options,
        headers: { "Content-Type": "application/json", ...(options.headers || {}) }
    });

    // 
    function showToast(message, isError = false) {
        const region = document.getElementById("toastRegion");
        if (!region || !message) return;
        const toast = document.createElement("div");
        toast.className = `toast-message${isError ? " is-error" : ""}`;
        toast.textContent = message;
        region.appendChild(toast);
        window.setTimeout(() => toast.remove(), 4200);
    }

    //
    function setConnectionState(state) {
        const indicator = document.getElementById("connectionStatus");
        if (!indicator) return;
        indicator.classList.remove("is-online", "is-offline");
        indicator.classList.add(state === "online" ? "is-online" : state === "offline" ? "is-offline" : "");
        indicator.title = state === "online" ? "Live updates are connected" : state === "offline" ? "Live updates are offline" : "Connecting to live updates";
    }

    // Sets up the kanban board as seen from the home/index page
    function setupBoard() {
        const board = document.getElementById("kanbanBoard");
        if (!board) return;
        const cacheKey = board.dataset.cacheKey;
        if (window.taskflowBoard) {
            localStorage.setItem(cacheKey, JSON.stringify({ savedAt: new Date().toISOString(), tasks: window.taskflowBoard.tasks }));
        }
        const search = document.getElementById("boardSearch");
        const cards = [...board.querySelectorAll("[data-task-card]")];
        search?.addEventListener("input", () => {
            const value = search.value.toLowerCase().trim();
            cards.forEach(card => { card.hidden = value && !card.dataset.search.toLowerCase().includes(value); });
        });
        document.getElementById("refreshBoard")?.addEventListener("click", () => window.location.reload());
        window.addEventListener("offline", () => {
            const cached = localStorage.getItem(cacheKey);
            if (cached) document.getElementById("cacheBadge")?.removeAttribute("hidden");
            showToast("You are offline. The latest saved board is still available.", true);
        });
    }

    function saveAuth(response) {
        localStorage.setItem("taskflowToken", response.accessToken);
        localStorage.setItem("taskflowUser", JSON.stringify({ id: response.id, name: response.name, username: response.username, role: response.role }));
    }

    function setupAuth() {
        const form = document.getElementById("loginForm") || document.getElementById("registerForm");
        if (!form) return;
        form.addEventListener("submit", async event => {
            event.preventDefault();
            const error = document.getElementById("authError");
            error.hidden = true;
            const body = Object.fromEntries(new FormData(form).entries());
            const endpoint = form.id === "loginForm" ? "/api/auth/login" : "/api/auth/register";
            try {
                const response = await api(endpoint, { method: "POST", body: JSON.stringify(body) });
                const result = await response.json();
                if (!response.ok) throw new Error(result.message || "We could not complete that request.");
                saveAuth(result);
                window.location.href = "/";
            } catch (requestError) {
                error.textContent = requestError.message;
                error.hidden = false;
            }
        });
        document.querySelectorAll("[data-google-login]").forEach(button => button.addEventListener("click", () => showToast("Google sign-in needs a configured Google client ID.")));
    }

    function setupSignalR() {
        if (!window.signalR) return;
        const currentUser = JSON.parse(localStorage.getItem("taskflowUser") || "null");
        const userQuery = currentUser?.id ? `?userId=${encodeURIComponent(currentUser.id)}` : "";
        const connection = new signalR.HubConnectionBuilder().withUrl(`/hubs/notifications${userQuery}`).withAutomaticReconnect().build();
        connection.onreconnecting(() => setConnectionState("connecting"));
        connection.onreconnected(() => setConnectionState("online"));
        connection.onclose(() => setConnectionState("offline"));
        ["TaskCreated", "TaskUpdated", "TaskDeleted"].forEach(eventName => connection.on(eventName, () => {
            showToast(eventName.replace("Task", "Task ") + " · board refreshed");
            if (window.location.pathname === "/") window.setTimeout(() => window.location.reload(), 700);
        }));
        connection.on("NotificationReceived", notification => showToast(notification.message || "You have a new notification."));
        connection.start().then(() => setConnectionState("online")).catch(() => setConnectionState("offline"));
    }

    document.addEventListener("DOMContentLoaded", () => {
        setupBoard();
        setupAuth();
        setupSignalR();
        if (window.taskflowToast) showToast(window.taskflowToast);
    });

    window.taskflow = { showToast };
}());