; (function () {
    var currentIndex = 1;
    var pageSize = 10;
    var currentPageData = [];

    //获取请求连接
    var getParams = function (index) {
        var data = {};
        data.mchId = parseInt($.trim($("#txt_MchId").val())) || 0;
        data.payChannel = parseInt($("#selPayChannel").val()) || 0;
        data.orderNo = $.trim($("#txt_OrderNo").val());
        data.paymentOrderId = $.trim($("#txt_PaymentOrderId").val());
        data.fundOverseaOrderNo = $.trim($("#txt_FundOverseaOrderNo").val());
        data.startTime = $.trim($("#startTime").val());
        data.endTime = $.trim($("#endTime").val());
        data.searchKey = $.trim($("#txt_SearchKey").val());
        data.QueryStatus = $("#txt_Status").val();
        data.Pager = {
            pageIndex: index || 1,
            pageSize: pageSize,
            totalCount: 0,
            data: []
        };
        data.MallId = parseInt($("#mallID").val()) || 0;
        return data;
    };


    //添加资金出境失败描述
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
                + "资金出境失败：" + ShareErrMsg + "<br/>"
                + "</div>"; //创建DIV元素
            $("#tips").append(tooltip); //追加到文档中
            $("#tooltip").css({
                "top": (e.pageY + y) + "px",
                "left": (e.pageX - 200) + "px",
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


    //初始化事件
    function initEvent() {
        //搜索按键点击事件
        $("#btnSearch").click(function () {
            searchList();
        });

        addTip();
        //导出
        $("#btnExport").click(function () {
            dataExport();
        });
    }


    //支付订单
    $(document).delegate("label[name=goPayOrderById]", 'click', function () {
        var id = $(this).data("id");
        location.href = mpGlobalUtils.createPageRoutePath("/PaymentOrders/List?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
    });

    //支付订单
    $(document).delegate("label[name=goPayOrderByTid]", 'click', function () {
        var id = $(this).data("id");
        location.href = mpGlobalUtils.createPageRoutePath("/PaymentOrders/List?mallID=" + $("#mallID").val() + "&groupID=3&transactionId=" + id);
    });


    //出境订单表导出
    function dataExport() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = getParams();

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/FundOversea/FundOverseaOrdersExport"),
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
    function searchList(index) {
        var postData = getParams(index);
        //设置当前页面地址
        currentIndex = index || 1;
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: JSON.stringify(postData),
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/api/FundOverseaApi/GetList"),
            success: function (res) {
                if (res == null || res.m != 1) {
                    App.showTips(res.e);
                    return;
                }
                currentPageData = res.d.Data.Data || [];
                var strHtml = doT.template($("#fundOverseaOrderTemplate").html())(currentPageData);
                $('.divFundOverseaOrderTable').html(strHtml);

                $("#pager").mcPager({
                    pageIndex: res.d.Data.PageIndex,
                    pageSize: pageSize,
                    className: "pagination",
                    totalPageCount: res.d.Data.TotalCount,
                    ajaxProviderFormat: "List.searchList({0})"
                });
                fixedTableColumn('', '', 2);
            },
            error: function (res) {
                App.showTips(res.responseText);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /**
     *  点击商品信息
     * @param {any} index
     */
    function goodInfoClick(index) {
        var currentItem = currentPageData[index];
        if (currentItem) {
            $("#divGoodsInfoContent").html(doT.template($("#goodsInfoTemplate").html())(currentItem));
            $("#divGoodsInfo").modal("show");
        }
    }

    /**
     * 点击卖家信息
     * @param {any} index
     */
    function sellerInfoClick(index) {
        var currentItem = currentPageData[index];
        if (currentItem) {
            $("#divSellerInfoContent").html(doT.template($("#sellerInfoTemplate").html())(currentItem));
            $("#divSellerInfo").modal("show");
        }
    }

    var timer = {
        initTimer: function (inputId, startName, endName) {
            inputId = inputId || "time";
            startName = startName || "startTime";
            endName = endName || "endTime";
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": "清除",
                    "format": "YYYY-MM-DD HH:mm:ss",
                },
                "startDate": new Date().dateAdd("d", -6),
                "endDate": new Date().dateAdd("d", 1)
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(end.format('YYYY-MM-DD HH:mm:ss'));
                $("#" + inputId).val(start.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + end.format('YYYY-MM-DD HH:mm:ss'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                $("#" + inputId).val('');
                $("input[name=" + startName + "]").val('');
                $("input[name=" + endName + "]").val('');
            });
        }
    }



    window.List = {
        init: function () {
            timer.initTimer("time", "startTime", "endTime");
            initEvent();
            $("#btnSearch").click();
        },
        searchList: searchList,
        goodInfoClick: goodInfoClick,
        sellerInfoClick: sellerInfoClick
    };
}())