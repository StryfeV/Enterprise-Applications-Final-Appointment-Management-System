// Frontend-Backend Integration: HTTP client, JWT management, SignalR, error handling, loading states
(function () {
    "use strict";

    const STATUS_NAMES = ["Scheduled", "InProgress", "Review", "Completed", "Archived"];
    const STATUS_VALUES = {
        Scheduled: 0,
        InProgress: 1,
        Review: 2,
        Completed: 3,
        Archived: 4
    };

    const getToken = () => localStorage.getItem("taskflowToken");
    const getCurrentUser = () => {
        try {
            return JSON.parse(localStorage.getItem("taskflowUser") || "null");
        } catch {
            return null;
        }
    };

    function saveAuth(response) {
        localStorage.setItem("taskflowToken", response.accessToken);
        if (response.refreshToken) {
            localStorage.setItem("taskflowRefreshToken", response.refreshToken);
        }
        localStorage.setItem("taskflowUser", JSON.stringify({
            id: response.id,
            name: response.name,
            username: response.username,
            role: response.role
        }));
    }

    function clearAuth() {
        localStorage.removeItem("taskflowToken");
        localStorage.removeItem("taskflowRefreshToken");
        localStorage.removeItem("taskflowUser");
    }

    function isAuthPage() {
        const path = window.location.pathname.toLowerCase();
        return path.startsWith("/account/login") || path.startsWith("/account/register");
    }

    function setButtonLoading(button, isLoading, loadingText = "Loading...") {
        if (!button) return;
        if (isLoading) {
            if (!button.dataset.originalHtml) {
                button.dataset.originalHtml = button.innerHTML;
            }
            button.disabled = true;
            button.innerHTML = `<span class="spinner-border spinner-border-sm me-1" aria-hidden="true"></span>${loadingText}`;
        } else {
            button.disabled = false;
            if (button.dataset.originalHtml) {
                button.innerHTML = button.dataset.originalHtml;
            }
        }
    }

    function extractErrorMessage(data, fallback) {
        if (!data) return fallback;
        if (typeof data === "string") return data;
        if (data.message) return data.message;
        if (data.errors && typeof data.errors === "object") {
            const messages = Object.values(data.errors).flat().filter(Boolean);
            if (messages.length > 0) return messages.join(" ");
        }
        if (data.title) return data.title;
        return fallback;
    }

    async function api(path, options = {}) {
        const token = getToken();
        const headers = {
            "Content-Type": "application/json",
            ...(options.headers || {})
        };
        if (token) {
            headers.Authorization = `Bearer ${token}`;
        }

        const response = await fetch(path, { ...options, headers });
        const contentType = response.headers.get("content-type") || "";
        const data = response.status !== 204 && contentType.includes("json")
            ? await response.json().catch(() => null)
            : await response.text().catch(() => null);

        if (response.status === 401) {
            if (!path.startsWith("/api/auth/login") && !path.startsWith("/api/auth/register")) {
                clearAuth();
                if (!isAuthPage()) {
                    window.location.href = "/Account/Login";
                }
            }
            throw new Error(extractErrorMessage(data, "Unauthorized. Please sign in again."));
        }
        if (response.status === 403) {
            throw new Error("Access Denied");
        }
        if (response.status === 404) {
            throw new Error("Resource not found");
        }
        if (response.status >= 500) {
            throw new Error("Something went wrong. Please try again.");
        }
        if (!response.ok) {
            throw new Error(extractErrorMessage(data, "We could not complete that request."));
        }

        return data;
    }

    function showToast(message, isError = false) {
        const region = document.getElementById("toastRegion");
        if (!region || !message) return;
        const toast = document.createElement("div");
        toast.className = `toast-message${isError ? " is-error" : ""}`;
        toast.textContent = message;
        region.appendChild(toast);
        window.setTimeout(() => toast.remove(), 4200);
    }

    function setConnectionState(state) {
        const indicator = document.getElementById("connectionStatus");
        if (!indicator) return;
        indicator.classList.remove("is-online", "is-offline");
        indicator.classList.add(state === "online" ? "is-online" : state === "offline" ? "is-offline" : "");
        indicator.title = state === "online" ? "Live updates are connected" : state === "offline" ? "Live updates are offline" : "Connecting to live updates";
    }

    function normalizeStatus(status) {
        if (typeof status === "number") return STATUS_NAMES[status] || "Scheduled";
        return status || "Scheduled";
    }

    function escapeHtml(text) {
        const div = document.createElement("div");
        div.textContent = text ?? "";
        return div.innerHTML;
    }

    function getInitials(name) {
        if (!name) return "?";
        return name.trim().split(/\s+/).slice(0, 2).map(p => p[0]).join("").toUpperCase();
    }

    function updateNavUser(user) {
        const navUser = document.getElementById("navUserName");
        const logoutBtn = document.getElementById("logoutButton");
        const loginLink = document.getElementById("loginNavLink");
        if (!navUser || !logoutBtn || !loginLink) return;

        if (user && getToken()) {
            navUser.textContent = `${user.name} (${user.role})`;
            navUser.classList.remove("d-none");
            logoutBtn.classList.remove("d-none");
            loginLink.classList.add("d-none");
            logoutBtn.onclick = () => {
                clearAuth();
                window.location.href = "/Account/Login";
            };
        } else {
            navUser.classList.add("d-none");
            logoutBtn.classList.add("d-none");
            loginLink.classList.remove("d-none");
        }
    }

    async function setupSession() {
        if (isAuthPage()) return true;

        const token = getToken();
        if (!token) {
            window.location.href = "/Account/Login";
            return false;
        }

        updateNavUser(getCurrentUser());
        try {
            const me = await api("/api/auth/me");
            localStorage.setItem("taskflowUser", JSON.stringify(me));
            updateNavUser(me);
            return true;
        } catch (err) {
            showToast(err.message, true);
            return false;
        }
    }

    let refreshBoardTasks = null;

    function renderBoard(tasks) {
        const board = document.getElementById("kanbanBoard");
        if (!board) return;

        const grouped = {
            scheduled: [],
            active: [],
            completed: [],
            archived: []
        };

        tasks.forEach(task => {
            const status = normalizeStatus(task.appointmentStatus ?? task.status);
            if (status === "Scheduled") grouped.scheduled.push({ ...task, statusName: status });
            else if (status === "InProgress" || status === "Review") grouped.active.push({ ...task, statusName: status });
            else if (status === "Completed") grouped.completed.push({ ...task, statusName: status });
            else if (status === "Archived") grouped.archived.push({ ...task, statusName: status });
        });

        const totalEl = document.getElementById("boardTotalCount");
        if (totalEl) totalEl.textContent = String(tasks.length);

        const searchTerm = (document.getElementById("boardSearch")?.value || "").toLowerCase().trim();

        Object.entries(grouped).forEach(([colKey, items]) => {
            const colEl = board.querySelector(`[data-column="${colKey}"]`);
            if (!colEl) return;

            const countEl = colEl.querySelector(".column-count");
            if (countEl) countEl.textContent = String(items.length);

            const stackEl = colEl.querySelector(".task-stack");
            if (!stackEl) return;

            if (items.length === 0) {
                stackEl.innerHTML = `<div class="empty-column"><span aria-hidden="true">✦</span><p>Nothing here yet.<br /><small>Enjoy the breathing room.</small></p></div>`;
                return;
            }

            stackEl.innerHTML = items.map(task => {
                const title = escapeHtml(task.title);
                const desc = escapeHtml(task.description || "No description yet.");
                const statusLower = task.statusName.toLowerCase();
                const assigneeName = task.assignedTo?.name || "Unassigned";
                const initials = escapeHtml(getInitials(task.assignedTo?.name));
                const dateLabel = task.startDateTime
                    ? new Date(task.startDateTime).toLocaleDateString(undefined, { month: "short", day: "numeric" })
                    : "";
                const searchText = `${task.title || ""} ${task.description || ""}`.toLowerCase();
                const hiddenAttr = searchTerm && !searchText.includes(searchTerm) ? " hidden" : "";
                const archivedClass = task.statusName === "Archived" ? " is-archived" : "";

                return `<a class="task-card${archivedClass}" href="/Tasks/Details?id=${task.id}" data-task-card data-search="${escapeHtml(searchText)}"${hiddenAttr}>
                    <div class="task-card-top"><span class="status-pill status-${statusLower}">${escapeHtml(task.statusName)}</span><span class="task-menu" aria-hidden="true">•••</span></div>
                    <h3>${title}</h3>
                    <p>${desc}</p>
                    <div class="task-card-footer"><span class="avatar" title="${escapeHtml(assigneeName)}">${initials}</span><span class="task-date">${escapeHtml(dateLabel)}</span></div>
                </a>`;
            }).join("");
        });
    }

    function setupBoard() {
        const board = document.getElementById("kanbanBoard");
        if (!board) return;

        const cacheKey = board.dataset.cacheKey;
        const search = document.getElementById("boardSearch");
        const refreshBtn = document.getElementById("refreshBoard");
        const loadingLabel = document.getElementById("boardLoading");

        if (window.taskflowBoard) {
            localStorage.setItem(cacheKey, JSON.stringify({ savedAt: new Date().toISOString(), tasks: window.taskflowBoard.tasks }));
        }

        search?.addEventListener("input", () => {
            const value = search.value.toLowerCase().trim();
            board.querySelectorAll("[data-task-card]").forEach(card => {
                card.hidden = value && !card.dataset.search.toLowerCase().includes(value);
            });
        });

        refreshBoardTasks = async (showButtonSpinner = false) => {
            if (loadingLabel) loadingLabel.hidden = false;
            if (showButtonSpinner) setButtonLoading(refreshBtn, true);
            try {
                const result = await api("/api/tasks?page=1&pageSize=100");
                const tasks = result?.data || [];
                localStorage.setItem(cacheKey, JSON.stringify({ savedAt: new Date().toISOString(), tasks }));
                renderBoard(tasks);
            } catch (err) {
                showToast(err.message, true);
            } finally {
                if (loadingLabel) loadingLabel.hidden = true;
                if (showButtonSpinner) setButtonLoading(refreshBtn, false);
            }
        };

        refreshBtn?.addEventListener("click", () => refreshBoardTasks(true));
        window.addEventListener("offline", () => {
            const cached = localStorage.getItem(cacheKey);
            if (cached) document.getElementById("cacheBadge")?.removeAttribute("hidden");
            showToast("You are offline. The latest saved board is still available.", true);
        });

        refreshBoardTasks(false);
    }

    function setupTaskForm() {
        const form = document.getElementById("taskForm");
        if (!form) return;

        const errorBox = document.getElementById("taskFormError");
        const submitBtn = form.querySelector('button[type="submit"]');

        form.addEventListener("submit", async event => {
            event.preventDefault();
            if (window.jQuery && window.jQuery.fn?.valid && !window.jQuery(form).valid()) {
                return;
            }

            if (errorBox) errorBox.hidden = true;
            setButtonLoading(submitBtn, true);

            const id = Number(form.querySelector('[name="Input.Id"]')?.value || 0);
            const statusText = form.querySelector('[name="Input.Status"]')?.value || "Scheduled";
            const payload = {
                id,
                title: form.querySelector('[name="Input.Title"]')?.value.trim() || "",
                description: form.querySelector('[name="Input.Description"]')?.value || "",
                appointmentStatus: STATUS_VALUES[statusText] ?? 0,
                assignedToId: Number(form.querySelector('[name="Input.AssignedToId"]')?.value || 0),
                createdById: Number(form.querySelector('[name="Input.CreatedById"]')?.value || 0),
                startDateTime: form.querySelector('[name="Input.StartDateTime"]')?.value,
                endDateTime: form.querySelector('[name="Input.EndDateTime"]')?.value
            };

            try {
                if (id === 0) {
                    const created = await api("/api/tasks", {
                        method: "POST",
                        body: JSON.stringify(payload)
                    });
                    window.location.href = `/Tasks/Details?id=${created.id}`;
                } else {
                    await api(`/api/tasks/${id}`, {
                        method: "PUT",
                        body: JSON.stringify(payload)
                    });
                    window.location.href = `/Tasks/Details?id=${id}`;
                }
            } catch (err) {
                if (errorBox) {
                    errorBox.textContent = err.message;
                    errorBox.hidden = false;
                }
                showToast(err.message, true);
                setButtonLoading(submitBtn, false);
            }
        });
    }

    function setupGoogleSignIn() {
        const clientId = document.body?.dataset?.googleClientId;
        const container = document.getElementById("googleSignInButton");
        const fallbackBtn = document.querySelector("[data-google-login]");
        const errorBox = document.getElementById("authError");
        if (!container && !fallbackBtn) return;

        async function handleCredentialResponse(response) {
            if (!response?.credential) return;
            if (errorBox) errorBox.hidden = true;
            try {
                const result = await api("/api/auth/google", {
                    method: "POST",
                    body: JSON.stringify({ idToken: response.credential })
                });
                saveAuth(result);
                window.location.href = "/";
            } catch (err) {
                if (errorBox) {
                    errorBox.textContent = err.message;
                    errorBox.hidden = false;
                }
                showToast(err.message, true);
            }
        }

        function initGoogle() {
            if (!clientId || !window.google?.accounts?.id) return false;
            window.google.accounts.id.initialize({
                client_id: clientId,
                callback: handleCredentialResponse
            });
            if (container) {
                window.google.accounts.id.renderButton(container, {
                    theme: "outline",
                    size: "large",
                    width: container.parentElement?.clientWidth ? Math.min(360, container.parentElement.clientWidth - 40) : 320
                });
                if (fallbackBtn) fallbackBtn.hidden = true;
            }
            return true;
        }

        if (!initGoogle()) {
            let attempts = 0;
            const timer = window.setInterval(() => {
                attempts += 1;
                if (initGoogle() || attempts >= 20) {
                    window.clearInterval(timer);
                }
            }, 250);
        }

        fallbackBtn?.addEventListener("click", () => {
            if (!clientId) {
                showToast("Google Client ID is not configured in Authentication:Google:ClientId.", true);
                return;
            }
            if (!window.google?.accounts?.id) {
                showToast("Google sign-in script is still loading or blocked. Try again in a moment.", true);
                return;
            }
            initGoogle();
            window.google.accounts.id.prompt();
        });
    }

    function setupAuth() {
        const form = document.getElementById("loginForm") || document.getElementById("registerForm");
        if (!form) return;

        const submitBtn = form.querySelector('button[type="submit"]');
        form.addEventListener("submit", async event => {
            event.preventDefault();
            const error = document.getElementById("authError");
            error.hidden = true;
            setButtonLoading(submitBtn, true);

            const body = Object.fromEntries(new FormData(form).entries());
            const endpoint = form.id === "loginForm" ? "/api/auth/login" : "/api/auth/register";
            try {
                const result = await api(endpoint, { method: "POST", body: JSON.stringify(body) });
                saveAuth(result);
                window.location.href = "/";
            } catch (requestError) {
                error.textContent = requestError.message;
                error.hidden = false;
                setButtonLoading(submitBtn, false);
            }
        });

        setupGoogleSignIn();
    }

    function setupSignalR() {
        if (!window.signalR || isAuthPage()) return;
        const currentUser = getCurrentUser();
        const userQuery = currentUser?.id ? `?userId=${encodeURIComponent(currentUser.id)}` : "";
        const connection = new signalR.HubConnectionBuilder()
            .withUrl(`/hubs/notifications${userQuery}`, {
                accessTokenFactory: () => getToken() || ""
            })
            .withAutomaticReconnect()
            .build();

        connection.onreconnecting(() => setConnectionState("connecting"));
        connection.onreconnected(() => setConnectionState("online"));
        connection.onclose(() => setConnectionState("offline"));
        ["TaskCreated", "TaskUpdated", "TaskDeleted"].forEach(eventName => connection.on(eventName, () => {
            showToast(eventName.replace("Task", "Task ") + " · board updated");
            if (refreshBoardTasks) refreshBoardTasks(false);
        }));
        connection.on("NotificationReceived", notification => showToast(notification.message || "You have a new notification."));
        connection.start().then(() => setConnectionState("online")).catch(() => setConnectionState("offline"));
    }

    document.addEventListener("DOMContentLoaded", async () => {
        setupAuth();
        const authenticated = await setupSession();
        if (authenticated && !isAuthPage()) {
            setupBoard();
            setupTaskForm();
            setupSignalR();
        }
        if (window.taskflowToast) showToast(window.taskflowToast);
    });

    window.taskflow = { api, showToast, setButtonLoading };
}());