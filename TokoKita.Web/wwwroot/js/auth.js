
"use strict";

window.TokoAuth = (() => {

    let accessToken = null;

    let expiresAt = 0;

    let pendingToken = null;

    const config = document.getElementById("authConfig");

    async function loadToken() {

        if (!config) {
            throw new Error("Konfigurasi login tidak tersedia.");
        }

        const csrfToken = document.querySelector(
            '#authCsrf input[name="__RequestVerificationToken"]'
        )?.value;

        const response = await fetch(
            config.dataset.tokenUrl,
            {
                method: "POST",

                credentials: "same-origin",

                cache: "no-store",

                headers: {
                    "Accept": "application/json",

                    "RequestVerificationToken": csrfToken
                }
            }
        );

        if (!response.ok || response.redirected) {
            throw new Error("Sesi login telah berakhir.");
        }

        const data = await response.json();

        accessToken = data.accessToken;

        expiresAt = Date.now() +
            (data.expiresIn * 1000);

        return accessToken;
    }

    async function getToken() {

        if (accessToken &&
            Date.now() < expiresAt - 30000) {

            return accessToken;
        }

        if (!pendingToken) {

            pendingToken = loadToken()
                .finally(() => {
                    pendingToken = null;
                });
        }

        return pendingToken;
    }

    function clearToken() {

        accessToken = null;

        expiresAt = 0;
    }

    async function apiFetch(url, options = {}) {

        const target = new URL(
            url,
            window.location.href
        );

        if (target.origin !== window.location.origin) {

            throw new Error(
                "Token hanya boleh digunakan pada API TokoKita."
            );
        }

        let token;

        try {

            token = await getToken();

        } catch (error) {

            clearToken();

            window.location.assign(
                config.dataset.loginUrl
            );

            throw error;
        }

        const headers = new Headers(options.headers);

        headers.set(
            "Authorization",
            `Bearer ${token}`
        );

        const response = await fetch(target, {
            ...options,
            headers,
            credentials: "omit",
            redirect: "error",
            cache: "no-store"
        });

        if (response.status === 401) {

            clearToken();

            // Jangan mengulang transaksi POST/PUT/DELETE
            // secara otomatis.

            throw new Error(
                "Token tidak valid. Muat ulang halaman."
            );
        }

        return response;
    }

    return {
        getToken,
        apiFetch,
        clearToken
    };

})();
