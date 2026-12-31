var List = function () {
    var getParams = function () {
        var data = {};
        data.ShareOrderId = $.trim($("#txt_ShareOrderId").val());
        data.RefundOrderId = $.trim($("#txt_RefundOrderId").val());
        data.PayOrderId = $.trim($("#txt_PayOrderId").val());
        data.ReturnMchNo = $.trim($("#txt_ReturnMchNo").val());
        data.ReturnMchName = $.trim($("#txt_ReturnMchName").val());
        data.TransactionId = $.trim($("#txt_TransactionId").val());
        data.AccountType = $.trim($("#txt_AccountType").val());
        data.ShareReturnType = $.trim($("#txt_ShareReturnType").val());
        data.ShareReturnId = $.trim($("#txt_PayShareReturnId").val());
        data.Channel = $.trim($("#txt_Channel").val());
        data.Status = $("#txt_Status").val();
        data.MallId = $("#mallID").val();
        return data;
    };

    var searchList = function (pageIndex) {
        var _pageIndex = (pageIndex == null) ? 1 : pageIndex;
        var postData = {
            searchModel: getParams(),
            pageIndex: _pageIndex,
            pageSize: 10
        };
        var pageContent = $('#tbShareReturnOrderList');
        App.blockUI(pageContent, false);

        $.ajax({
            data: JSON.stringify(postData),
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/ShareReturnOrder/GetReturnOrderList"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.d && res.d.Data && res.d.Data.OrderList) {
                    var orderList = res.d.Data.OrderList;
                    var interFn = doT.template($("#returnOrderTemplate").text());
                    $("#tbShareReturnOrderList").html(interFn(orderList.Data));
                    $("#pager").mcPager({
                        pageIndex: orderList.PageIndex,
                        pageSize: 10,
                        className: "pagination",
                        totalPageCount: orderList.TotalCount,
                        ajaxProviderFormat: "List.searchList({0})"
                    });
                } else {
                    $('#tbShareReturnOrderList').html('<tr><td colspan="13" style="text-align:center;">暂无数据</td></tr>');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.e);
            }
        });
    };

    var dataExport = function () {
        var pageContent = $('#tbShareReturnOrderList');
        App.blockUI(pageContent, false);
        var postData = getParams();

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/ShareReturnOrder/ReturnOrdersExport"),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divRemarkContent").html(res.d.mess);
                $("#divRemark").modal('show');
            },
            error: function () {
                App.unblockUI(pageContent);
            }
        });
    };

    var addTip = function () {
        var x = 10;
        var y = 10;
        $(document).on("mouseover", ".lbShareErrMsg", function (e) {
            var isShowErr = $(this).attr("data-showErr");
            if (isShowErr == "false" || !isShowErr) {
                return false;
            }
            var ShareErrMsg = $(this).attr("data-ErrMsg");
            var tooltip = "<div id='tooltip'>"
                + "分账回退失败：" + ShareErrMsg + "<br/>"
                + "</div>";
            $("#tips").append(tooltip);
            $("#tooltip").css({
                "top": (e.pageY + y) + "px",
                "left": (e.pageX + x) + "px",
                opacity: "0.9",
                position: "absolute",
                background: "#458bc8",
                color: "#fff",
                padding: "5px"
            }).show(250);
        }).on("mouseout", ".lbShareErrMsg", function () {
            $("#tooltip").remove();
        });
    };

    var getParamsFromUrl = function () {
        $("#txt_PayOrderId").val(App.getURLParameter("payOrderId"));
    };

    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchList();
        });

        $("#btnExport").click(function () {
            dataExport();
        });

        $(document).delegate("label[name=goShareOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/ShareOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&shareOrderId=" + id);
        });

        $(document).delegate("label[name=goRefundOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/RefundOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&refundOrderId=" + id);
        });

        $(document).delegate("label[name=goPayOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/PaymentOrders/List?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
        });

        addTip();
        getParamsFromUrl();
        searchList();
    };

    return {
        init: function () {
            handleForm();
        },
        searchList: searchList
    };
}();
