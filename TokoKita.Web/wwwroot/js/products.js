
"use strict";

document.addEventListener("DOMContentLoaded", function () {

    // =========================================
    // CONFIGURATION
    // =========================================

    const page = document.getElementById("productPage");

    if (!page) return;

    const API_URL = page.dataset.apiUrl;

    const isAdmin = page.dataset.isAdmin === "true";

    const productForm =
        document.getElementById("productForm");

    const modalElement =
        document.getElementById("productModal");

    const productModal =
        bootstrap.Modal.getOrCreateInstance(modalElement);

    const btnCreate = document.getElementById("btnCreate");
    const btnSave = document.getElementById("btnSave");
    const btnRefresh = document.getElementById("btnRefresh");

    const fieldNames = [
        "Name",
        "Category",
        "Price",
        "Stock"
    ];

    let isSaving = false;
    let isLoading = false;
    let isOpeningForm = false;
    let isDeleting = false;

    // =========================================
    // FORMAT RUPIAH
    // =========================================

    function formatRupiah(value) {

        return new Intl.NumberFormat("id-ID", {
            style: "currency",
            currency: "IDR",
            maximumFractionDigits: 2
        }).format(value ?? 0);

    }

    // =========================================
    // API REQUEST HELPER
    // =========================================

    async function requestApi(
        endpoint = "",
        method = "GET",
        data = null
    ) {

        const options = {
            method: method,
            headers: {
                "Accept": "application/json"
            },
            cache: "no-store"
        };

        if (data !== null) {

            options.headers["Content-Type"] =
                "application/json";

            options.body = JSON.stringify(data);

        }

        const response = await TokoAuth.apiFetch(
            `${API_URL}${endpoint}`,
            options
        );

        let result = null;

        if (response.status !== 204) {

            const contentType =
                response.headers.get("content-type") ?? "";

            if (contentType.includes("json")) {

                result = await response.json();

            } else {

                result = await response.text();

            }

        }

        if (!response.ok) {

            const error = new Error(
                result?.detail ||
                result?.title ||
                `Request gagal. HTTP ${response.status}`
            );

            error.status = response.status;
            error.data = result;

            throw error;

        }

        return result;

    }

    // =========================================
    // INITIALIZE DATATABLE
    // =========================================

    const table = new DataTable("#productTable", {

        data: [],

        processing: true,

        serverSide: false,

        pageLength: 10,

        lengthMenu: [5, 10, 25, 50],

        order: [[0, "asc"]],

        autoWidth: false,

        columns: [

            // ID
            {
                data: "id",
                defaultContent: "-"
            },

            // NAMA PRODUK
            {
                data: "name",
                defaultContent: "-",
                render: DataTable.render.text()
            },

            // KATEGORI
            {
                data: "category",
                defaultContent: "-",
                render: DataTable.render.text()
            },

            // HARGA
            {
                data: "price",
                defaultContent: "-",
                className: "text-end",

                render: function (data, type) {

                    if (type === "display") {

                        return formatRupiah(
                            Number(data ?? 0)
                        );

                    }

                    return Number(data ?? 0);
                }
            },

            // STOK
            {
                data: "stock",
                defaultContent: "0",
                className: "text-center",

                render: function (data, type) {

                    const stock = Number(data ?? 0);

                    if (type !== "display") {
                        return stock;
                    }

                    let color = "success";

                    if (stock === 0) {
                        color = "danger";
                    } else if (stock <= 10) {
                        color = "warning";
                    }

                    return `
                        <span class="badge text-bg-${color}">
                            ${stock} unit
                        </span>
                    `;
                }
            },

            // AKSI
            {
                data: null,

                defaultContent: "",

                visible: isAdmin,

                orderable: false,

                searchable: false,

                className: "text-center",

                render: function (data, type, row) {

                    if (!isAdmin || type !== "display") {
                        return "";
                    }

                    const id = Number(row.id);

                    if (!Number.isSafeInteger(id) || id <= 0) {
                        return "";
                    }

                    return `
                        <div class="d-flex gap-2
                                    justify-content-center">

                            <button type="button"
                                    class="btn btn-outline-primary
                                        btn-sm btn-edit"
                                    data-id="${id}">
                                Edit
                            </button>

                            <button type="button"
                                    class="btn btn-outline-danger
                                        btn-sm btn-delete"
                                    data-id="${id}">
                                Hapus
                            </button>

                        </div>
                    `;
                }
            }

        ],

        language: {

            search: "Cari produk:",

            lengthMenu: "Tampilkan _MENU_ data",

            info: "Menampilkan _START_–_END_ dari _TOTAL_ produk",

            infoEmpty: "Tidak ada produk",

            infoFiltered: "(difilter dari _MAX_ produk)",

            zeroRecords: "Produk tidak ditemukan",

            emptyTable: "Belum ada produk",

            processing: "Memproses data...",

            paginate: {
                first: "Awal",
                last: "Akhir",
                next: "Berikutnya",
                previous: "Sebelumnya"
            }
        }

    });


    // =========================================
    // LOADING STATE
    // =========================================

    function setTableLoading(status) {

        document.getElementById("tableLoader")
            .classList.toggle("d-none", !status);

        document.getElementById("tableContainer")
            .setAttribute("aria-busy", String(status));

        btnRefresh.disabled = status;

    }

    function setFormLoading(status) {

        document.getElementById("formLoader")
            .classList.toggle("d-none", !status);

        productForm
            .setAttribute("aria-busy", String(status));

        btnSave.disabled = status;

        btnSave.textContent = status
            ? "Memproses..."
            : "Simpan Produk";

        fieldNames.forEach(function (field) {
            document.getElementById(field).disabled = status;
        });

        modalElement
            .querySelectorAll("[data-bs-dismiss]")
            .forEach(function (button) {
                button.disabled = status;
            });

    }

    // =========================================
    // NOTIFICATION
    // =========================================

    function showSuccess(message) {

        return Swal.fire({
            icon: "success",
            title: "Berhasil",
            text: message,
            timer: 1800,
            showConfirmButton: false,
            timerProgressBar: true
        });

    }

    function showError(message) {

        return Swal.fire({
            icon: "error",
            title: "Terjadi Kesalahan",
            text: message,
            confirmButtonText: "Tutup"
        });

    }

    // =========================================
    // SUMMARY CARDS
    // =========================================

    function updateSummary(products) {

        const totalStock = products.reduce(
            (total, product) =>
                total + Number(product.stock),
            0
        );

        const totalValue = products.reduce(
            (total, product) =>
                total +
                Number(product.price) *
                Number(product.stock),
            0
        );

        document.getElementById("totalProducts")
            .textContent = products.length;

        document.getElementById("totalStock")
            .textContent =
                totalStock.toLocaleString("id-ID");

        document.getElementById("totalInventoryValue")
            .textContent = formatRupiah(totalValue);

    }

    // =========================================
    // GET ALL PRODUCTS
    // =========================================

    async function loadProducts() {

        if (isLoading) return false;

        isLoading = true;

        const tableError =
            document.getElementById("tableError");

        tableError.classList.add("d-none");

        setTableLoading(true);

        try {

            const products = await requestApi();

            console.log("Product API Response:", products);

            if (!Array.isArray(products)) {

                throw new Error(
                    "Response API bukan array produk."
                );

            }

            const validProducts = products.every(product =>
                product !== null &&
                typeof product === "object" &&
                Number.isSafeInteger(product.id) &&
                typeof product.name === "string" &&
                typeof product.category === "string" &&
                typeof product.price === "number" &&
                Number.isInteger(product.stock)
            );

            if (!validProducts) {

                throw new Error(
                    "Struktur data produk tidak sesuai."
                );

            }

            table.clear();

            table.rows.add(products);

            table.draw(false);

            updateSummary(products);

            return true;

        } catch (error) {

            console.error("Load Products Error:", error);

            tableError.textContent =
                "Gagal mengambil daftar produk. " +
                error.message;

            tableError.classList.remove("d-none");

            return false;

        } finally {

            isLoading = false;

            setTableLoading(false);

        }
    }

    // =========================================
    // VALIDATION
    // =========================================

    function clearValidation() {

        fieldNames.forEach(function (field) {

            document.getElementById(field)
                .classList.remove("is-invalid");

            document.getElementById(`error-${field}`)
                .textContent = "";

        });

        const formError =
            document.getElementById("formError");

        formError.textContent = "";

        formError.classList.add("d-none");

    }

    function showFormError(message) {

        const formError =
            document.getElementById("formError");

        formError.textContent = message;

        formError.classList.remove("d-none");

    }

    function setFieldError(field, message) {

        const input = document.getElementById(field);

        const feedback =
            document.getElementById(`error-${field}`);

        if (!input || !feedback) return;

        input.classList.add("is-invalid");

        feedback.textContent = message;

    }

    function showValidationErrors(errors) {

        clearValidation();

        let hasUnknownError = false;

        Object.entries(errors ?? {})
            .forEach(function ([key, messages]) {

                const field = fieldNames.find(
                    name =>
                        name.toLowerCase() ===
                        key.toLowerCase()
                );

                if (field) {

                    const message = Array.isArray(messages)
                        ? messages.join(" ")
                        : String(messages);

                    setFieldError(field, message);

                } else {

                    hasUnknownError = true;

                }

            });

        if (hasUnknownError) {
            showFormError("Terdapat input yang tidak valid.");
        }

    }

    function validateForm(data) {

        let valid = true;

        if (!data.name ||
            data.name.length > 100) {

            setFieldError(
                "Name",
                "Nama wajib diisi, maksimal 100 karakter."
            );

            valid = false;

        }

        const categories = [
            "Elektronik",
            "Fashion",
            "Makanan",
            "Promo"
        ];

        if (!categories.includes(data.category)) {

            setFieldError(
                "Category",
                "Silakan pilih kategori yang valid."
            );

            valid = false;

        }

        if (data.price === null ||
            !Number.isFinite(data.price) ||
            data.price < 1 ||
            data.price > 1000000000) {

            setFieldError(
                "Price",
                "Harga harus antara Rp1 dan Rp1 miliar."
            );

            valid = false;

        }

        if (!Number.isInteger(data.stock) ||
            data.stock < 0 ||
            data.stock > 1000000) {

            setFieldError(
                "Stock",
                "Stok harus bilangan bulat antara 0 dan 1.000.000."
            );

            valid = false;

        }

        return valid;

    }

    // =========================================
    // RESET FORM
    // =========================================

    function resetForm() {

        productForm.reset();

        document.getElementById("productId")
            .value = "";

        document.getElementById("Stock")
            .value = "0";

        clearValidation();

    }

    // =========================================
    // OPEN CREATE MODAL
    // =========================================

    function openCreateModal() {
         if (!isAdmin) return;

        if (isOpeningForm || isSaving || isDeleting) return;

        resetForm();

        document.getElementById("productModalTitle")
            .textContent = "Tambah Produk";

        productModal.show();

    }

    // =========================================
    // GET PRODUCT DETAIL / EDIT
    // =========================================

    async function openEditModal(id) {
         if (!isAdmin) return;

        if (isOpeningForm || isSaving || isDeleting) return;

        isOpeningForm = true;

        resetForm();

        document.getElementById("productModalTitle")
            .textContent = "Edit Produk";

        productModal.show();

        setFormLoading(true);

        try {

            const product = await requestApi(`/${id}`);

            document.getElementById("productId")
                .value = product.id;

            document.getElementById("Name")
                .value = product.name;

            document.getElementById("Category")
                .value = product.category;

            document.getElementById("Price")
                .value = product.price;

            document.getElementById("Stock")
                .value = product.stock;

        } catch (error) {

            productModal.hide();

            showError(
                "Gagal mengambil detail produk. " +
                error.message
            );

        } finally {

            isOpeningForm = false;

            setFormLoading(false);

        }

    }

    // =========================================
    // CREATE / UPDATE PRODUCT
    // =========================================

    async function saveProduct(event) {

        event.preventDefault();
        if (!isAdmin) return;

        if (isSaving || isOpeningForm) return;

        clearValidation();

        const id =
            document.getElementById("productId").value;

        const priceValue =
            document.getElementById("Price").value;

        const stockValue =
            document.getElementById("Stock").value;

        const payload = {

            name: document.getElementById("Name")
                .value.trim(),

            category: document.getElementById("Category")
                .value,

            price: priceValue === ""
                ? null
                : Number(priceValue),

            stock: stockValue === ""
                ? null
                : Number(stockValue)

        };

        if (!validateForm(payload)) {

            productForm.querySelector(".is-invalid")
                ?.focus();

            return;

        }

        const isEdit = id !== "";

        isSaving = true;

        setFormLoading(true);

        try {

            if (isEdit) {

                // PUT /api/products/{id}

                await requestApi(
                    `/${id}`,
                    "PUT",
                    payload
                );

            } else {

                // POST /api/products

                await requestApi(
                    "",
                    "POST",
                    payload
                );

            }

            productModal.hide();

            const refreshed = await loadProducts();

            const message = isEdit
                ? "Produk berhasil diperbarui."
                : "Produk berhasil ditambahkan.";

            if (refreshed) {

                showSuccess(message);

            } else {

                Swal.fire({
                    icon: "warning",
                    title: "Data berhasil disimpan",
                    text: message +
                        " Namun tabel belum berhasil diperbarui. " +
                        "Silakan klik Refresh Data."
                });

            }

        } catch (error) {

            if (error.status === 400 &&
                error.data?.errors) {

                showValidationErrors(error.data.errors);

            } else if (error.status === 404) {

                showFormError(
                    "Produk tidak ditemukan atau sudah dihapus."
                );

            } else {

                showFormError(error.message);

            }

        } finally {

            isSaving = false;

            setFormLoading(false);

        }

    }

    // =========================================
    // DELETE PRODUCT
    // =========================================

    async function deleteProduct(id) {
        if (!isAdmin) return;

        if (isDeleting || isSaving || isOpeningForm) return;

        isDeleting = true;

        try {

            const confirmation = await Swal.fire({

                title: "Hapus Produk?",

                text: "Produk yang dihapus tidak dapat dikembalikan.",

                icon: "warning",

                showCancelButton: true,

                confirmButtonColor: "#dc3545",

                cancelButtonColor: "#6c757d",

                confirmButtonText: "Ya, Hapus",

                cancelButtonText: "Batal",

                reverseButtons: true

            });

            if (!confirmation.isConfirmed) return;

            Swal.fire({

                title: "Menghapus produk...",

                allowOutsideClick: false,

                allowEscapeKey: false,

                showConfirmButton: false,

                didOpen: function () {
                    Swal.showLoading();
                }

            });

            // DELETE /api/products/{id}

            await requestApi(`/${id}`, "DELETE");

            const refreshed = await loadProducts();

            if (refreshed) {

                showSuccess("Produk berhasil dihapus.");

            } else {

                Swal.fire({
                    icon: "warning",
                    title: "Produk berhasil dihapus",
                    text: "Klik Refresh Data untuk memperbarui tabel."
                });

            }

        } catch (error) {

            showError(
                "Gagal menghapus produk. " +
                error.message
            );

        } finally {

            isDeleting = false;

        }

    }

    // =========================================
    // EVENT LISTENERS
    // =========================================

    btnCreate?.addEventListener(
        "click",
        openCreateModal
    );
    btnRefresh.addEventListener(
        "click",
        loadProducts
    );

    productForm.addEventListener(
        "submit",
        saveProduct
    );

    document.getElementById("productTable")
        .addEventListener("click", function (event) {

            const editButton =
                event.target.closest(".btn-edit");

            const deleteButton =
                event.target.closest(".btn-delete");

            if (editButton) {

                openEditModal(
                    Number(editButton.dataset.id)
                );

            }

            if (deleteButton) {

                deleteProduct(
                    Number(deleteButton.dataset.id)
                );

            }

        });

    modalElement.addEventListener(
        "hide.bs.modal",
        function (event) {

            if (isOpeningForm ||
                (isSaving && btnSave.disabled)) {

                // Penutupan programatis setelah operasi
                // ditangani pada bagian finally.
                // Jangan blokir hide() yang dipanggil kode.

                if (event.clickDismiss === true) {
                    event.preventDefault();
                }

            }

        }
    );

    fieldNames.forEach(function (field) {

        document.getElementById(field)
            .addEventListener("input", function () {

                this.classList.remove("is-invalid");

                document.getElementById(`error-${field}`)
                    .textContent = "";

            });

    });

    // =========================================
    // INITIAL LOAD
    // =========================================

    loadProducts();

});
