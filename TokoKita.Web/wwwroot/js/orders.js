
"use strict";

document.addEventListener("DOMContentLoaded", () => {

    const page = document.getElementById("orderPage");

    if (!page) return;

    const PRODUCTS_URL = page.dataset.productsUrl;
    const ORDERS_URL = page.dataset.ordersUrl;
    const CATEGORIES_URL = page.dataset.categoriesUrl;

    const $ = id => document.getElementById(id);

    let products = [];
    let cart = new Map();

    let isCheckingOut = false;
    let isLoading = false;

    // =====================================
    // HELPERS
    // =====================================

    const money = value =>
        new Intl.NumberFormat("id-ID", {
            style: "currency",
            currency: "IDR",
            maximumFractionDigits: 2
        }).format(value);

    function escapeHtml(value) {

        const div = document.createElement("div");

        div.textContent = String(value ?? "");

        return div.innerHTML;
    }

    async function request(url, method = "GET", data = null) {

        const options = {
            method,
            cache: "no-store",
            headers: {
                "Accept": "application/json"
            }
        };

        if (data !== null) {
            options.headers["Content-Type"] =
                "application/json";

            options.body = JSON.stringify(data);
        }

        const response = await TokoAuth.apiFetch(
            url,
            options
        );

        let result = null;

        if (response.status !== 204) {

            const type =
                response.headers.get("content-type") ?? "";

            result = type.includes("json")
                ? await response.json()
                : await response.text();
        }

        if (!response.ok) {

            const error = new Error(
                result?.detail ||
                result?.title ||
                `HTTP ${response.status}`
            );

            error.status = response.status;

            throw error;
        }

        return result;
    }

    function showError(message) {

        return Swal.fire({
            icon: "error",
            title: "Transaksi Gagal",
            text: message
        });
    }

    // =====================================
    // LOAD CATEGORIES
    // =====================================

    async function loadCategories() {

        const categories = await request(CATEGORIES_URL);

        categories.forEach(category => {

            const option =
                document.createElement("option");

            option.value = category.name;

            option.textContent = category.name;

            $("categoryFilter").appendChild(option);
        });
    }

    // =====================================
    // LOAD PRODUCTS
    // =====================================

    async function loadProducts() {

        isLoading = true;

        $("productLoading")
            .classList.remove("d-none");

        renderCart();

        try {

            products = await request(PRODUCTS_URL);

            if (!Array.isArray(products)) {
                throw new Error(
                    "Format data produk tidak valid."
                );
            }

            // Sesuaikan cart dengan stok terbaru.

            for (const [id, qty] of cart.entries()) {

                const product = products.find(
                    x => x.id === id
                );

                if (!product || product.stock <= 0) {

                    cart.delete(id);

                } else if (qty > product.stock) {

                    cart.set(id, product.stock);
                }
            }

        } finally {

            isLoading = false;

            $("productLoading")
                .classList.add("d-none");

            renderProducts();

            renderCart();
        }
    }

    // =====================================
    // RENDER PRODUCT CATALOG
    // =====================================

    function renderProducts() {

        const search =
            $("searchProduct").value.toLowerCase();

        const category =
            $("categoryFilter").value;

        const filtered = products.filter(product => {

            const matchName =
                product.name.toLowerCase()
                    .includes(search);

            const matchCategory =
                !category || product.category === category;

            return matchName && matchCategory;
        });

        if (filtered.length === 0) {

            $("productGrid").innerHTML = `
                <div class="col-12 text-center py-5 text-muted">
                    Produk tidak ditemukan.
                </div>
            `;

            return;
        }

        $("productGrid").innerHTML = filtered.map(product => {

            const id = Number(product.id);

            const stock = Number(product.stock);

            const selected = cart.get(id) || 0;

            const remaining = stock - selected;

            const disabled =
                remaining <= 0 || isCheckingOut || isLoading;

            return `
                <div class="col-sm-6 col-xl-4">

                    <div class="pos-product">

                        <div class="d-flex
                                    justify-content-between mb-3">

                            <span class="badge text-bg-light">
                                ${escapeHtml(product.category)}
                            </span>

                            <small class="text-muted">
                                Stok ${remaining}
                            </small>

                        </div>

                        <h6 class="fw-bold">
                            ${escapeHtml(product.name)}
                        </h6>

                        <div class="product-price">
                            ${money(product.price)}
                        </div>

                        <div class="promo-label">
                            ${product.category === "Promo"
                                ? "Diskon 10%"
                                : "&nbsp;"}
                        </div>

                        <button type="button"
                                class="btn btn-outline-primary
                                       w-100 btn-add"
                                data-id="${id}"
                                ${disabled ? "disabled" : ""}>

                            ${remaining <= 0
                                ? "Stok Habis"
                                : "+ Tambah"}

                        </button>

                    </div>

                </div>
            `;

        }).join("");
    }

    // =====================================
    // SHOPPING CART
    // =====================================

    function changeQuantity(id, change) {

        if (isCheckingOut || isLoading) return;

        const product = products.find(
            x => x.id === id
        );

        if (!product) return;

        const current = cart.get(id) || 0;

        const next = current + change;

        if (next > product.stock) return;

        if (next <= 0) {

            cart.delete(id);

        } else {

            cart.set(id, next);
        }

        renderProducts();

        renderCart();
    }

    function calculateCart() {

        let subtotal = 0;
        let discount = 0;
        let totalQuantity = 0;

        for (const [id, qty] of cart.entries()) {

            const product = products.find(
                x => x.id === id
            );

            if (!product) continue;

            const amount = product.price * qty;

            subtotal += amount;

            totalQuantity += qty;

            if (product.category === "Promo") {

                discount += Math.round(
                    amount * 0.10 * 100
                ) / 100;
            }
        }

        return {
            subtotal,
            discount,
            total: subtotal - discount,
            totalQuantity
        };
    }

    function renderCart() {

        const disabled =
            isCheckingOut || isLoading;

        if (cart.size === 0) {

            $("cartItems").innerHTML = `
                <div class="text-center text-muted py-5">
                    Keranjang masih kosong.
                </div>
            `;

        } else {

            $("cartItems").innerHTML =
                Array.from(cart.entries())
                    .map(([id, qty]) => {

                const product = products.find(
                    x => x.id === id
                );

                if (!product) return "";

                return `
                    <div class="cart-item">

                        <div class="fw-semibold">
                            ${escapeHtml(product.name)}
                        </div>

                        <div class="small text-muted">
                            ${money(product.price)} / unit
                        </div>

                        <div class="d-flex justify-content-between
                                    align-items-center mt-2">

                            <div class="btn-group">

                                <button type="button"
                                        class="btn btn-outline-secondary
                                               btn-sm btn-minus"
                                        data-id="${id}"
                                        ${disabled ? "disabled" : ""}>
                                    −
                                </button>

                                <button class="btn btn-light btn-sm"
                                        disabled>
                                    ${qty}
                                </button>

                                <button type="button"
                                        class="btn btn-outline-secondary
                                               btn-sm btn-plus"
                                        data-id="${id}"
                                        ${disabled || qty >= product.stock
                                            ? "disabled" : ""}>
                                    +
                                </button>

                            </div>

                            <strong>
                                ${money(product.price * qty)}
                            </strong>

                        </div>

                    </div>
                `;
            }).join("");
        }

        const totals = calculateCart();

        $("cartCount").textContent =
            totals.totalQuantity;

        $("cartSubtotal").textContent =
            money(totals.subtotal);

        $("cartDiscount").textContent =
            money(totals.discount);

        $("cartTotal").textContent =
            money(totals.total);

        $("btnCheckout").disabled =
            cart.size === 0 || disabled;

        $("btnClearCart").disabled =
            cart.size === 0 || disabled;

        $("btnCheckout").textContent =
            isCheckingOut
                ? "Memproses transaksi..."
                : "Checkout";
    }

    // =====================================
    // CHECKOUT
    // =====================================

    async function checkout() {

        if (cart.size === 0 ||
            isCheckingOut ||
            isLoading) return;

        const confirmation = await Swal.fire({

            title: "Konfirmasi Checkout",

            text: "Total estimasi pembayaran: " +
                money(calculateCart().total),

            icon: "question",

            showCancelButton: true,

            confirmButtonText: "Ya, Checkout",

            cancelButtonText: "Batal"
        });

        if (!confirmation.isConfirmed) return;

        if (isCheckingOut ||
            isLoading ||
            cart.size === 0) return;

        isCheckingOut = true;

        renderProducts();

        renderCart();

        let order;

        try {

            const payload = {

                items: Array.from(cart.entries())
                    .map(([productId, quantity]) => ({
                        productId,
                        quantity
                    }))
            };

            // Hanya ID dan quantity dikirim ke backend.

            order = await request(
                ORDERS_URL,
                "POST",
                payload
            );

        } catch (error) {

            await showError(
                error.message +
                (error.status
                    ? ""
                    : " Periksa riwayat transaksi sebelum mengulang.")
            );

            try {
                await loadProducts();
            } catch (refreshError) {
                console.error(refreshError);
            }

            return;

        } finally {

            isCheckingOut = false;

            renderProducts();

            renderCart();
        }

        // Transaksi telah berhasil di backend.

        cart.clear();

        renderCart();

        let refreshFailed = false;

        try {

            await loadProducts();

        } catch (error) {

            refreshFailed = true;

            console.error(error);
        }

        await Swal.fire({

            icon: refreshFailed ? "warning" : "success",

            title: "Transaksi Berhasil",

            text: `Order #${order.id} - ${money(order.total)}` +
                (refreshFailed
                    ? ". Muat ulang halaman untuk memperbarui stok."
                    : ""),

            confirmButtonText: "Selesai"
        });
    }

    // =====================================
    // EVENT LISTENERS
    // =====================================

    $("productGrid").addEventListener("click", event => {

        const button = event.target.closest(".btn-add");

        if (button) {
            changeQuantity(Number(button.dataset.id), 1);
        }
    });

    $("cartItems").addEventListener("click", event => {

        const plus = event.target.closest(".btn-plus");

        const minus = event.target.closest(".btn-minus");

        if (plus) {
            changeQuantity(Number(plus.dataset.id), 1);
        }

        if (minus) {
            changeQuantity(Number(minus.dataset.id), -1);
        }
    });

    $("searchProduct").addEventListener(
        "input",
        renderProducts
    );

    $("categoryFilter").addEventListener(
        "change",
        renderProducts
    );

    $("btnClearCart").addEventListener("click", () => {

        if (isCheckingOut || isLoading) return;

        cart.clear();

        renderProducts();

        renderCart();
    });

    $("btnCheckout").addEventListener(
        "click",
        checkout
    );

    // =====================================
    // INITIALIZATION
    // =====================================

    async function initialize() {

        try {

            await Promise.all([
                loadCategories(),
                loadProducts()
            ]);

        } catch (error) {

            showError(error.message);
        }
    }

    initialize();
});
