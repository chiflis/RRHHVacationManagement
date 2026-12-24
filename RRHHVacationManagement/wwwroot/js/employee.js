document.addEventListener("DOMContentLoaded", () => {

    const token = sessionStorage.getItem("jwtToken");
    const role = sessionStorage.getItem("userRole");

    if (!token || role !== "Employee") {
        window.location.href = "/login";
        return;
    }

    const headers = {
        "Authorization": `Bearer ${token}`
    };

    const showMessage = (text, isError = false) => {
        const message = document.getElementById("message");

        message.textContent = text;
        message.className =
            `alert ${isError ? "alert-danger" : "alert-success"}`;
    };

    const loadBalance = async () => {
        const response = await AuthSession.fetch("/vacation-requests/balance", {
            headers
        });

        if (!response || !response.ok) {
            showMessage("Unable to load vacation balance.", true);
            return;
        }

        const data = await response.json();

        document.getElementById("employeeName").textContent = data.name;

        document.getElementById("vacationBalance").textContent =
            data.availableVacationDays;
    };

    const loadRequests = async () => {
        const response = await AuthSession.fetch("/vacation-requests", {
            headers
        });

        if (!response || !response.ok) {
            showMessage("Unable to load vacation requests.", true);
            return;
        }

        const requests = await response.json();

        const tbody = document.getElementById("requestsTable");
        tbody.innerHTML = "";

        requests.forEach(request => {

            const row = document.createElement("tr");

            const addCell = (value) => {
                const cell = document.createElement("td");
                cell.textContent = value ?? "-";
                row.appendChild(cell);
            };

            addCell(request.startDate);
            addCell(request.endDate);
            addCell(request.businessDays);
            addCell(request.status);

            const actionCell = document.createElement("td");

            if (request.status === "Pending") {

                const button = document.createElement("button");

                button.type = "button";
                button.textContent = "Cancel";
                button.className = "btn btn-sm btn-danger";

                button.dataset.id = request.id;

                actionCell.appendChild(button);
            }

            row.appendChild(actionCell);

            tbody.appendChild(row);
        });
    };

    const calculateBusinessDays = () => {
        const start = document.getElementById("startDate").value;
        const end = document.getElementById("endDate").value;

        if (!start || !end) return;

        let current = new Date(start + "T12:00:00");
        const last = new Date(end + "T12:00:00");

        let days = 0;

        while (current <= last) {
            const day = current.getDay();

            if (day !== 0 && day !== 6)
                days++;

            current.setDate(current.getDate() + 1);
        }

        document.getElementById("businessDays").textContent = days;
    };

    document.getElementById("startDate")
        .addEventListener("change", calculateBusinessDays);

    document.getElementById("endDate")
        .addEventListener("change", calculateBusinessDays);

    document.getElementById("vacationForm")
        .addEventListener("submit", async event => {

            event.preventDefault();

            const response = await AuthSession.fetch("/vacation-requests", {
                method: "POST",
                headers: {
                    ...headers,
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    startDate: document.getElementById("startDate").value,
                    endDate: document.getElementById("endDate").value,
                    reason: document.getElementById("reason").value
                })
            });

            if (!response || !response.ok) {
                const error = await response.json();

                showMessage(
                    error.message || "Unable to create request.",
                    true
                );

                return;
            }

            showMessage("Vacation request created successfully.");

            document.getElementById("vacationForm").reset();

            document.getElementById("businessDays").textContent = "0";

            await loadBalance();
            await loadRequests();
        });

    document.getElementById("requestsTable")
        .addEventListener("click", async event => {

            const button = event.target.closest("button[data-id]");

            if (!button) return;

            const response = await AuthSession.fetch(
                `/vacation-requests/${button.dataset.id}`,
                {
                    method: "DELETE",
                    headers
                }
            );

            if (!response || !response.ok) {
                showMessage("Unable to cancel request.", true);
                return;
            }

            showMessage("Vacation request cancelled.");

            await loadRequests();
        });

    loadBalance();
    loadRequests();
});