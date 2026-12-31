; (function () {
    //获取请求连接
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

    //初始化事件
    function initEvent() {
        //搜索按键点击事件
        $("#btnSearch").click(function () {
            searchList();
        });
        addTip();
        //设置基本值
        getParamsFromUrl();

        //导出
        $("#btnExport").click(function () {
            dataExport();
        });
    }
    //从url上面读取值，写入文本框
    function getParamsFromUrl() {
        $("#txt_PayOrderId").val(App.getURLParameter("payOrderId"));
    }


    //添加分账失败描述
    function addTip() {
        var x = 10;
        var y = 10;
        $(".lbShareErrMsg").live("mouseover", function (e) {
            var isShowErr = $(this).attr("data-showErr");
            if (isShowErr == "false" || !isShowErr) {
                return false;
            }
            var ShareErrMsg = $(this).attr("data-ErrMsg");
            var tooltip = "<div id='tooltip'>"
                + "分账回退失败：" + ShareErrMsg + "<br/>"
                + "</div>"; //创建DIV元素
            $("#tips").append(tooltip); //追加到文档中
            $("#tooltip").css({
                "top": (e.pageY + y) + "px",
                "left": (e.pageX + x) + "px",
                opacity: "0.9",
                position: "absolute",
                background: "#458bc8",
                color: "#fff",
                padding: "5px"
            }).show(250); //设置X  Y坐标， 并且显示
        }).live("mouseout", function () {
            $("#tooltip").remove(); //移除
        });
    };


    //分帐单
    $(document).delegate("label[name=goShareOrder]", 'click', function () {
        var id = $(this).data("id");
        location.href = mpGlobalUtils.createPageRoutePath("/ShareOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&shareOrderId=" + id);
    });

    //退款单
    $(document).delegate("label[name=goRefundOrder]", 'click', function () {
        var id = $(this).data("id");
        location.href = mpGlobalUtils.createPageRoutePath("/RefundOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&refundOrderId=" + id);
    });

    //支付订单
    $(document).delegate("label[name=goPayOrder]", 'click', function () {
        var id = $(this).data("id");
        location.href = mpGlobalUtils.createPageRoutePath("/PaymentOrders/List?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
    });



    //分账订单导出
    function dataExport() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = getParams();

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ShareReturnOrder/ReturnOrdersExport"),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divRemarkContent").html(res.d.mess);
                $("#divRemark").modal('show');
            },
            error: function (res) {

            }
        });
    }

    //查询方法
    function searchList(pageIndex) {
        var postData = {
            searchModel: getParams(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: postData,
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/ShareReturnOrder/GetReturnOrderList"),
            success: function (res) {
                if (res.Data && res.Data.OrderList) {
                    var orderList = res.Data.OrderList || [];
                    var returnOrderList = orderList.Data;
                    var strHtml = doT.template($("#returnOrderTemplate").html())(returnOrderList);
                    $('#tbShareReturnOrderList').html(strHtml);
                    $("#pager").mcPager({
                        pageIndex: orderList.PageIndex,
                        pageSize: 10,
                        className: "pagination",
                        totalPageCount: orderList.TotalCount,
                        ajaxProviderFormat: "List.searchList({0})"
                    });
                }
                else {
                    $('#tbShareReturnOrderList').html("<tr><td colspan='999' style='text-align: center;'>暂无数据</td></tr>");
                }
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });

    }

    window.List = {
        init: function () {
            initEvent();
            $("#btnSearch").click();
        },
        searchList: searchList
    };
}())