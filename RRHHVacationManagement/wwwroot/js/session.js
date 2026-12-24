const AuthSession = {

    getToken() {
        return sessionStorage.getItem("jwtToken");
    },

    getRole() {
        return sessionStorage.getItem("userRole");
    },

    logout() {
        sessionStorage.removeItem("jwtToken");
        sessionStorage.removeItem("userRole");
        sessionStorage.removeItem("employeeName");

        window.location.href = "/login";
    },

    async fetch(url, options = {}) {

        const token = this.getToken();

        if (!token) {
            this.logout();
            return null;
        }

        const headers = new Headers(options.headers || {});

        headers.set("Authorization", `Bearer ${token}`);

        const response = await fetch(url, {
            ...options,
            headers
        });

        if (response.status === 401) {
            this.logout();
            return null;
        }

        return response;
    }
};