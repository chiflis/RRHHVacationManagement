document.addEventListener("DOMContentLoaded", () => {

    const token = sessionStorage.getItem("jwtToken");
    const role = sessionStorage.getItem("userRole");

    if (!token || role !== "Manager") {
        window.location.href = "/login";
        return;
    }

    const headers = {
        "Authorization": `Bearer ${token}`
    };

    const tbody = document.getElementById("requestsTable");
    const emptyMessage = document.getElementById("emptyMessage");
    const message = document.getElementById("message");

    const showMessage = (text, isError = false) => {
        message.textContent = text;
        message.className =
            `alert ${isError ? "alert-danger" : "alert-success"}`;
    };

    const loadRequests = async () => {

        try {
            const response = await AuthSession.fetch(
                "/vacation-requests/pending",
                { headers }
            );

            if (!response || !response.ok) {
                throw new Error(
                    "Unable to load pending vacation requests."
                );
            }

            const requests = await response.json();

            tbody.innerHTML = "";

            emptyMessage.classList.toggle(
                "d-none",
                requests.length > 0
            );

            requests.forEach(request => {

                const row = document.createElement("tr");

                const addCell = (value) => {
                    const cell = document.createElement("td");
                    cell.textContent = value ?? "-";
                    row.appendChild(cell);
                };

                addCell(request.employeeName);
                addCell(request.startDate);
                addCell(request.endDate);
                addCell(request.businessDays);
                addCell(request.reason || "-");

                const actionsCell = document.createElement("td");

                const createButton = (text, action, color) => {

                    const button = document.createElement("button");

                    button.type = "button";
                    button.textContent = text;

                    button.className = `btn btn-sm ${color} me-2`;

                    button.dataset.id = request.id;
                    button.dataset.action = action;

                    return button;
                };

                actionsCell.appendChild(
                    createButton("Approve", "approve", "btn-success")
                );

                actionsCell.appendChild(
                    createButton("Reject", "reject", "btn-danger")
                );

                row.appendChild(actionsCell);

                tbody.appendChild(row);
            });

        } catch (error) {
            showMessage(error.message, true);
        }
    };

    tbody.addEventListener("click", async event => {

        const button = event.target.closest("button[data-action]");

        if (!button) return;

        const requestId = button.dataset.id;
        const action = button.dataset.action;

        const confirmed = confirm(
            `Are you sure you want to ${action} this request?`
        );

        if (!confirmed) return;

        try {
            const response = await AuthSession.fetch(
                `/vacation-requests/${requestId}/${action}`,
                {
                    method: "PUT",
                    headers
                }
            );

            if (!response || !response.ok) {

                const error = await response.json();

                throw new Error(
                    error.message || "Unable to process request."
                );
            }

            showMessage(
                `Vacation request ${action === "approve" ? "approved" : "rejected"} successfully.`
            );

            await loadRequests();

        } catch (error) {
            showMessage(error.message, true);
        }
    });

    loadRequests();
});