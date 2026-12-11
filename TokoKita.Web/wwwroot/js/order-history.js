
"use strict";

document.addEventListener("DOMContentLoaded", async () => {

    const page = document.getElementById("historyPage");

    if (!page) return;

    const $ = id => document.getElementById(id);

    const money = value =>
        new Intl.NumberFormat("id-ID", {
            style: "currency",
            currency: "IDR"
        }).format(value ?? 0);

    const date = value =>
        new Date(value).toLocaleString("id-ID", {
            timeZone: "Asia/Jakarta"
        });

    function escapeHtml(value) {

        const div = document.createElement("div");

        div.textContent = String(value ?? "");

        return div.innerHTML;
    }

    async function get(url) {

        const response = await TokoAuth.apiFetch(url, {
            cache: "no-store"
        });

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}`);
        }

        return await response.json();
    }

    const invoiceModal = bootstrap.Modal
        .getOrCreateInstance($("invoiceModal"));

    const table = new DataTable("#orderTable", {

        data: [],

        order: [[0, "desc"]],

        pageLength: 10,

        columns: [
            { data: "id" },
            {
                data: "orderDate",
                render: (value, type) =>
                    type === "display"
                        ? date(value)
                        : value
            },
            { data: "totalQuantity" },
            {
                data: "discount",
                render: (value, type) =>
                    type === "display"
                        ? money(value)
                        : value
            },
            {
                data: "total",
                render: (value, type) =>
                    type === "display"
                        ? money(value)
                        : value
            },
            {
                data: null,
                orderable: false,
                searchable: false,

                render: (value, type, row) => {

                    const id = Number(row.id);

                    if (type !== "display" ||
                        !Number.isSafeInteger(id)) return "";

                    return `
                        <button type="button"
                                class="btn btn-outline-primary
                                       btn-sm btn-invoice"
                                data-id="${id}">
                            Invoice
                        </button>
                    `;
                }
            }
        ]
    });

    try {

        const [orders, sales, best] =
            await Promise.all([

                get(page.dataset.ordersUrl),

                get(page.dataset.salesUrl),

                get(page.dataset.bestUrl)

            ]);

        table.clear();

        table.rows.add(orders).draw();

        $("totalOrders").textContent =
            sales.totalOrders;

        $("totalRevenue").textContent =
            money(sales.totalRevenue);

        $("totalSold").textContent =
            sales.totalSold;

        $("totalDiscount").textContent =
            money(sales.totalDiscount);

        const maxSold = Math.max(
            1,
            ...best.map(x => x.totalSold)
        );

        $("bestSellers").innerHTML = best.length
            ? best.map(product => `

                <div class="mb-3">

                    <div class="d-flex
                                justify-content-between">

                        <strong>
                            ${escapeHtml(product.productName)}
                        </strong>

                        <span>
                            ${Number(product.totalSold)} unit
                        </span>

                    </div>

                    <div class="progress mt-2">

                        <div class="progress-bar"
                             style="width: ${
                                 Math.min(
                                     100,
                                     product.totalSold /
                                     maxSold * 100
                                 )
                             }%">

                        </div>

                    </div>

                </div>

            `).join("")
            : `<p class="text-muted">
                   Belum ada data penjualan.
               </p>`;

    } catch (error) {

        Swal.fire({
            icon: "error",
            title: "Gagal memuat transaksi",
            text: error.message
        });
    }

    // =====================================
    // OPEN INVOICE
    // =====================================

    async function showInvoice(id) {

        $("invoiceContent").textContent =
            "Memuat invoice...";

        $("btnPrintInvoice").disabled = true;

        invoiceModal.show();

        try {

            const order = await get(
                `${page.dataset.ordersUrl}/${id}/invoice`
            );

            $("invoiceContent").innerHTML = `

                <div class="text-center mb-4">

                    <h2 class="fw-bold">TOKOKITA.</h2>

                    <p>INVOICE #${Number(order.id)}</p>

                    <small>
                        ${escapeHtml(date(order.orderDate))}
                    </small>

                </div>

                <div class="table-responsive">

                    <table class="table">

                        <thead>
                            <tr>
                                <th>Produk</th>
                                <th>Qty</th>
                                <th>Harga</th>
                                <th>Diskon</th>
                                <th>Subtotal</th>
                            </tr>
                        </thead>

                        <tbody>

                            ${order.items.map(item => `
                                <tr>
                                    <td>
                                        ${escapeHtml(item.productName)}
                                    </td>
                                    <td>
                                        ${Number(item.quantity)}
                                    </td>
                                    <td>${money(item.unitPrice)}</td>
                                    <td>${money(item.discount)}</td>
                                    <td>${money(item.subtotal)}</td>
                                </tr>
                            `).join("")}

                        </tbody>

                    </table>

                </div>

                <div class="text-end">

                    <p>
                        Subtotal: ${money(order.subtotal)}
                    </p>

                    <p class="text-success">
                        Diskon: ${money(order.discount)}
                    </p>

                    <h4 class="fw-bold">
                        Total: ${money(order.total)}
                    </h4>

                </div>

                <hr />

                <p class="text-center">
                    Terima kasih telah berbelanja.
                </p>

            `;

            $("btnPrintInvoice").disabled = false;

        } catch (error) {

            $("invoiceContent").textContent =
                "Gagal memuat invoice: " + error.message;
        }
    }

    $("orderTable").addEventListener("click", event => {

        const button = event.target.closest(".btn-invoice");

        if (button) {
            showInvoice(Number(button.dataset.id));
        }
    });

    // =====================================
    // PRINT INVOICE
    // =====================================

    $("btnPrintInvoice").addEventListener("click", () => {

        const printWindow = window.open(
            "",
            "_blank",
            "width=800,height=600"
        );

        if (!printWindow) return;

        printWindow.opener = null;

        const doc = printWindow.document;

        doc.title = "Invoice TokoKita";

        const style = doc.createElement("style");

        style.textContent = `
            body { font-family: Arial; padding: 30px; }
            table { width: 100%; border-collapse: collapse; }
            th, td { padding: 10px; border-bottom: 1px solid #ddd; }
            .text-center { text-align: center; }
            .text-end { text-align: right; }
        `;

        doc.head.appendChild(style);

        const content = doc.importNode(
            $("invoiceContent"),
            true
        );

        doc.body.appendChild(content);

        printWindow.focus();

        printWindow.print();
    });

});
