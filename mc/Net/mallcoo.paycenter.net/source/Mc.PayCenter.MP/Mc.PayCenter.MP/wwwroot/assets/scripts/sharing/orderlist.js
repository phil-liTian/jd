; (function () {
    //获取请求连接
    var getParams = function (index) {
        var data = {};
        data.ShareOrderId = $.trim($("#txt_ShareOrderId").val());
        data.ChannelShareOrderId = $.trim($("#txt_ChannelShareOrderId").val());
        data.PayOrderId = $.trim($("#txt_PayOrderId").val());
        data.MchNo = $.trim($("#txt_MchNo").val());
        data.MchName = $.trim($("#txt_MchName").val());
        data.TransactionId = $.trim($("#txt_TransactionId").val());
        data.AccountType = $.trim($("#txt_AccountType").val());
        data.ShareType = $.trim($("#txt_ShareType").val());
        data.Channel = $.trim($("#txt_Channel").val());
        data.Status = $("#txt_Status").val();
        data.MallId = $("#mallID").val();
        data.ShareOrderNo = $.trim($("#txt_ShareOrderNo").val());
        data.ShareFlowId = $.trim($("#txt_ShareFlowId").val());
        return data;
    };

    //初始化事件
    function initEvent() {
        //搜索按键点击事件
        $("#btnSearch").click(function () {
            searchList();
        });

        //重试分账相关任务
        $(".btnRetry").live("click", function () {
            var shareOrderId = $.trim($(this).attr("data-shareOrderId"));
            retryShare(shareOrderId);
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
                + "分账失败：" + ShareErrMsg + "<br/>"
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

    //重试分账
    function retryShare(shareOrderId) {
        if (!confirm("确定要进行重试分账？")) {
            return false;
        }
        var postData = {
            ShareOrderId: shareOrderId,
            MallId: $("#mallID").val()
        };
        var pageContent = $('#tbShareOrderList');
        App.blockUI(pageContent, false);
        $.ajax({
            data: postData,
            type: "POST",
            url: "/ShareOrder/ManualRetryShare",
            success: function (res) {
                if (res.Code == 1) {
                    alert("重试分账成功");
                } else {
                    alert("重试分账失败");
                }
                searchList();
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }


    //分账订单导出
    function dataExport() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = getParams();

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShareOrder/ShareOrdersExport",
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
            url: "/ShareOrder/GetOrderList",
            success: function (res) {
                if (res.Data.OrderList.TotalCount > 0) {
                    var shareOrderList = res.Data.OrderList.Data;
                    var strHtml = doT.template($("#shareOrderTemplate").html())(shareOrderList);
                    $('#tbShareOrderList').html(strHtml);
                }
                else {
                    $('#tbShareOrderList').html("<tr><td colspan='999' style='text-align: center;'>暂无数据</td></tr>");
                }
                $("#pager").mcPager({
                    pageIndex: res.Data.OrderList.PageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.Data.OrderList.TotalCount,
                    ajaxProviderFormat: "List.searchList({0})"
                });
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