document.addEventListener("DOMContentLoaded", () => {

    const loginForm = document.getElementById("loginForm");

    if (!loginForm) return;

    loginForm.addEventListener("submit", async (event) => {

        event.preventDefault();

        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;

        const errorMessage = document.getElementById("errorMessage");

        errorMessage.classList.add("d-none");

        try {
            const response = await fetch("/auth/login", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    email,
                    password
                })
            });

            if (!response.ok) {
                throw new Error("Invalid email or password.");
            }

            const data = await response.json();

            sessionStorage.setItem("jwtToken", data.token);
            sessionStorage.setItem("userRole", data.role);
            sessionStorage.setItem("employeeName", data.name);

            if (data.role === "Manager") {
                window.location.href = "/Manager";
            } else {
                window.location.href = "/Employee";
            }

        } catch (error) {
            errorMessage.textContent = error.message;
            errorMessage.classList.remove("d-none");
        }
    });
});