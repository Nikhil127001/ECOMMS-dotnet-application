let grids = {};

function initOrderListGrid() {

    const elem = document.querySelector('#orderListData');
    if (!elem) return;
    const rowData = JSON.parse(elem.textContent);
    const columnDefs = [
        { headerName: "Order ID", field: "OrderId" },
        { headerName: "Product ID", field: "ProductId" },
        { headerName: "User ID", field: "UserId" },
        { headerName: "Quantity", field: "Quantity" },
        { headerName: "Total Price", field: "TotalPrice" },
        { headerName: "Discount", field: "Discount" },
        { headerName: "Tax", field: "Tax" },
        { headerName: "Grand Total", field: "GrandTotal" },
        { headerName: "Shipping Address", field: "ShippingAddress" },
        { headerName: "Order Date", field: "OrderDate" },
        { headerName: "Approval Status", field: "ApprovalStatus" },
        { headerName: "Approval Date", field: "ApprovalDate" },
        {
            headerName: "Approve",
            cellRenderer: (p) =>
                `<button onclick="ApproveOrder(${p.data.OrderId})" class="btn btn-success">Approve</button>`
        },
        {
            headerName: "Reject",
            cellRenderer: (p) =>
                `<button onclick="RejectOrder(${p.data.OrderId})" class="btn btn-danger">Reject</button>`
        }
    ];

    const gridDiv = document.querySelector("#orderListGrid");

    if (grids.orderList) grids.orderList.api.destroy();

    grids.orderList = {
        columnDefs,
        rowData,
        pagination: true,
        paginationPageSize: 10,
        defaultColDef: { sortable: true, filter: true, resizable: true },
        getRowId: (p) => String(p.data.OrderId)
    };

    new agGrid.Grid(gridDiv, grids.orderList);
}

function initMyOrdersGrid() {
    const elem = document.querySelector('#myOrdersData');
    if (!elem) return;

    const rowData = JSON.parse(elem.textContent);
    const columnDefs = [
        { headerName: "Order ID", field: "OrderId" },
        { headerName: "Quantity", field: "Quantity" },
        { headerName: "Total Price", field: "TotalPrice" },
        { headerName: "Discount", field: "Discount" },
        { headerName: "Tax", field: "Tax" },
        { headerName: "Grand Total", field: "GrandTotal" },
        { headerName: "Shipping Address", field: "ShippingAddress", editable: true },
        { headerName: "Country", field: "CountryName" },
        { headerName: "State", field: "StateName" },
        { headerName: "City", field: "CityName" },
        { headerName: "Order Date", field: "OrderDate" },
        { headerName: "Approval Status", field: "ApprovalStatus" },
        { headerName: "Approval Date", field: "ApprovalDate" },
        {
            headerName: "Update",
            cellRenderer: (p) =>
                `<button onclick="updateOrder(${p.data.OrderId})" class="btn btn-primary">Update</button>`
        },
        {
            headerName: "Delete",
            cellRenderer: (p) =>
                `<button onclick="deleteOrder(${p.data.OrderId})" class="btn btn-danger">Delete</button>`
        }
    ];

    const gridDiv = document.querySelector("#myOrdersGrid");

    if (grids.myOrders) grids.myOrders.api.destroy();

    grids.myOrders = {
        columnDefs,
        rowData,
        pagination: true,
        paginationPageSize: 10,
        defaultColDef: { sortable: true, filter: true, resizable: true },
        getRowId: (p) => String(p.data.OrderId)
    };

    new agGrid.Grid(gridDiv, grids.myOrders);
}
function initMyOrdersHistoryGrid() {
    const elem = document.querySelector('#myOrdersHistoryData');
    if (!elem) return;

    const rowData = JSON.parse(elem.textContent);
    const columnDefs = [
        { headerName: "Order ID", field: "OrderId" },
        { headerName: "Quantity", field: "Quantity" },
        { headerName: "Total Price", field: "TotalPrice" },
        { headerName: "Discount", field: "Discount" },
        { headerName: "Tax", field: "Tax" },
        { headerName: "Grand Total", field: "GrandTotal" },
        { headerName: "Shipping Address", field: "ShippingAddress"},
        { headerName: "Country", field: "CountryName" },
        { headerName: "State", field: "StateName" },
        { headerName: "City", field: "CityName" },
        { headerName: "Order Date", field: "OrderDate" },
        { headerName: "Approval Status", field: "ApprovalStatus" },
        { headerName: "Approval Date", field: "ApprovalDate" },
    ];

    const gridDiv = document.querySelector("#myOrdersHistoryGrid");

    if (grids.OrdersHistory) grids.OrdersHistory.api.destroy();

    grids.OrdersHistory = {
        columnDefs,
        rowData,
        pagination: true,
        paginationPageSize: 10,
        defaultColDef: { sortable: true, filter: true, resizable: true },
        getRowId: (p) => String(p.data.OrderId)
    };

    new agGrid.Grid(gridDiv, grids.OrdersHistory);
}

function updateOrder(orderId) {
    grids.myOrders.api.stopEditing();
    const rowNode = grids.myOrders?.api.getRowNode(orderId);
    const updatedOrder = {
        OrderId: rowNode.data.OrderId,
        ShippingAddress: rowNode.data.ShippingAddress
    };
    const URL = "/Customer/Order/UpdateUserOrder/";

    $.ajax({
        url: URL,
        type: "POST",
        data: JSON.stringify(updatedOrder),
        contentType: 'application/json; charset=utf-8',
        headers: {
            "Authorization": "Bearer " + sessionStorage.getItem("token")
        },
        success: function (res) {
            alert("Order updated successfully!");
        },
        error: function (err) {
            console.error("Error updating order:", err);
            console.log("Status:", err.status);
            console.log("Response:", err.responseText);
        }
    });

}

function deleteOrder(orderId) {

    const URL = "/Customer/Order/DeleteUserOrder/";
    $.ajax({
        url: URL,
        type: "POST",
        data: { OrderId: orderId },
        headers: {
            "Authorization": "Bearer " + sessionStorage.getItem("token")
        },
        success: function (res) {
            console.log("deleted");
            const rowNode = grids.myOrders.api.getRowNode(String(orderId));
            if (rowNode) {
                grids.myOrders.api.applyTransaction({ remove: [rowNode.data] });
            }
            alert("Order deleted successfully!");
 },
        error: function (err) {
            console.log("error");

        }
    });
}

function ApproveOrder(orderId) {
    const URL = "/Admin/Order/ApproveOrReject/";

    $.ajax({
        url: URL,
        type: "POST",
        data: {
            OrderId: orderId,
            status: "Approved"
        },
        headers: {
            "Authorization": "Bearer " + sessionStorage.getItem("token")
        },
        success: function (res) {
            if (res.success == true) {
                const rowNode = grids.orderList.api.getRowNode(String(orderId));
                if (rowNode) {
                    grids.orderList.api.applyTransaction({ remove: [rowNode.data] });
                }
                alert("Order Approved!")
            }
        },
        error: function (err) {
            console.log("error");
        }
    })
}
function RejectOrder(orderId) {
    const URL = "/Admin/Order/ApproveOrReject/";

    $.ajax({
        url: URL,
        type: "POST",
        data: {
            OrderId: orderId,
            status: "Rejected"
        },
        headers: {
            "Authorization": "Bearer " + sessionStorage.getItem("token")
        },
        success: function (res) {
            if (res.success == true) {
                const rowNode = grids.orderList.api.getRowNode(String(orderId));
                if (rowNode) {
                    grids.orderList.api.applyTransaction({ remove: [rowNode.data] });
                }
                alert("Order Rejected!")
            }
        },
        error: function (err) {
            console.log("error");
        }
    })
}
