; (function () {
    var currentIndex = 1;
    var pageSize = 10;
    var currentPageData = [];

    //获取请求连接
    var getParams = function (index) {
        var data = {};
        data.ID = $.trim($("#txt_Id").val());
        data.PaymentOrderId = $.trim($("#txt_PaymentOrderId").val());
        data.FundOverseaOrderNo = $.trim($("#txt_FundOverseaOrderNo").val());
        data.TransactionId = $.trim($("#txt_TransactionId").val());

        data.ForeignCurrency = $("#selForeignCurrency").val();
        data.ExchangeStartRateTime = $.trim($("#exchangeStartRateTime").val());
        data.ExchangeEndRateTime = $.trim($("#exchangeEndRateTime").val());

        data.PayeeInfo= { };
        //收款人识别号
        data.PayeeInfo.PayeeId = $.trim($("#txt_PayeeId").val());

        data.ExpressInfo = {};
        //物流信息
        data.ExpressInfo.CourierNumber = $.trim($("#txt_CourierNumber").val());
        data.ExpressInfo.ExpressCompanyName = $.trim($("#txt_ExpressCompanyName").val());

        data.SellerInfo = {};
        //卖家信息
        data.SellerInfo.OverseaBusinessName = $.trim($("#txt_OverseaBusinessName").val());
        data.GoodsInfoList = [];
        var goodsName = $.trim($("#txt_GoodsName").val());
        if (goodsName != '' && goodsName.length > 0) {
            var goodsInfo = {};
            //商品信息
            goodsInfo.GoodsName = $.trim($("#txt_GoodsName").val());
            data.GoodsInfoList.push(goodsInfo);
        }

        data.FundOverseaRecordId = $.trim($("#txt_FundOverseaRecordId").val());
        data.ChannelFundOverseaId = $.trim($("#txt_ChannelFundOverseaId").val());
        data.MchNo = $.trim($("#txt_MchNo").val());

        data.ChargeMchNo = $.trim($("#txt_ChargeMchNo").val()); 
        data.QueryStatus = $("#txt_Status").val();
        data.Pager = {
            PageIndex: index || 1,
            PageSize: pageSize
        };
        data.MallId = $("#mallID").val();
        data.ExchangeStartRateTime = $("#exchangeStartRateTime").val();
        data.ExchangeEndRateTime = $("#exchangeEndRateTime").val();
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

        //重试补差相关任务
        $(".btnRetry").live("click", function () {
            var fundOverseaorderid = $.trim($(this).attr("data-fundOverseaorderid"));
            retryFundOversea(fundOverseaorderid);
        });

        addTip();
        //导出
        $("#btnExport").click(function () {
            dataExport();
        });

        $(".goodsName").live("click", function () { });
    }


    //支付订单
    $(document).delegate("label[name=goPayOrderById]", 'click', function () {
        var id = $(this).data("id");
        location.href = "/PaymentOrders/List/?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id;
    });

    //支付订单
    $(document).delegate("label[name=goPayOrderByTid]", 'click', function () {
        var id = $(this).data("id");
        location.href = "/PaymentOrders/List/?mallID=" + $("#mallID").val() + "&groupID=3&transactionId=" + id;
    });


    //出境订单表导出
    function dataExport() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = getParams();

        $.ajax({
            type: "POST",
            data: postData,
            url: "/FundOversea/FundOverseaOrdersExport",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divRemarkContent").html(res.mess);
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
            data: postData,
            type: "POST",
            url: "/api/FundOverseaApi/GetList",
            success: function (res) {
                if (res == null || res.m != 1) {
                    App.showTips(res.e);
                    return;
                }
                currentPageData = res.d.Data;
                var strHtml = doT.template($("#fundOverseaOrderTemplate").html())(currentPageData);
                $('.divFundOverseaOrderTable').html(strHtml);

                $("#pager").mcPager({
                    pageIndex: res.d.PageIndex,
                    pageSize: pageSize,
                    className: "pagination",
                    totalPageCount: res.d.TotalCount,
                    ajaxProviderFormat: "List.searchList({0})"
                });
                fixedTableColumn('', '', 2);
            },
            error: function (res) {
                App.showTips(res.e);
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
        } else {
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
        } else {
        }
    }

    var timer = {
        initTimer: function (inputId, startName, endName) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": "清除",
                    "format": "YYYY/MM/DD HH:mm",
                },
                "startDate": new Date().dateAdd("d", -6),
                "endDate": new Date().dateAdd("d", 1)
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + endName + "]").val(end.format('YYYY/MM/DD HH:mm'));
                $("#" + inputId).val(start.format('YYYY/MM/DD HH:mm') + ' 至 ' + start.format('YYYY/MM/DD HH:mm'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY/MM/DD HH:mm') + ' 至 ' + picker.endDate.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm'));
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
            timer.initTimer("time", "exchangeStartRateTime", "exchangeEndRateTime");
            initEvent();
            $("#btnSearch").click();
        },
        searchList: searchList,
        goodInfoClick: goodInfoClick,
        sellerInfoClick: sellerInfoClick
    };
}())