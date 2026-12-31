var orderList = function () {
    //查询列表
    var getlist = function (pageIndex, isQuery) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            model: {
                ApplyMentOrderId: $("#applyMentOrderId").val(),
                ApplyUserName: $("#applyUserName").val(),
                ShopNum: $("#txt_shopNum").val(),
                ShopName: $("#txt_shopName").val(),
                OrgType: $("#orgType").val(),
                CustomerNum: $("#txt_customerId").val(),
                MerchantState: $("#applyMentStatus").val(),
                ApplyEndTime: $("#applyEndTime").val(),
                ApplyStartTime: $("#applyStartTime").val(),
                ShopAccountId: (isQuery != null || isQuery == true) ? 0 : $("#hiddenAccountId").val(),
                MallID: $("#mallID").val(),

            },
            jsFunc: "orderList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }



        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/ShopJdaApplyMentOrdersView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', 1);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });

    }

    //添加更新渠道商户状态任务
    var updateShopState = function (channel) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            Channel: channel,
            MallID: $("#mallID").val()
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/AddChannelMerchantStateRenewTask",
            success: function (res) {
                if (res.success) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                }
                else {
                    ShowError(res.mess);
                }

            },
            error: function (res) {
                ShowError(res);
            }
        });
    }




    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $(".startForm_Date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn'
        });

        $(".endForm_Date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn'
        });
        $("#btnModel").click(function () {
            $('#myModal').modal({ backdrop: 'static' });
        });
        $("#btnSearch").click(function () {
            getlist(1, true);
        });

        $("#btnUpdateJdaMerchantState").click(function () {
            updateShopState(38);
        });
   
        //点击驳回原因
        $(".rejecthref").live("click", function () {
            var reason = $(this).next('.rejectReason').val();
            if (reason != "") {
                $("#txtRejectReason").html(reason);

                $("#divReject").modal("show");
            }
        });

        //点击查看渠道支付商户号
        $(".mchNumsHref").live("click", function () {
            var QrUmsMchId = $(this).next('.channelMchNum').attr("data-QrUmsMchId");
            var QrAliMchId = $(this).next('.channelMchNum').attr("data-QrAliMchId");
            var QrWxMchId = $(this).next('.channelMchNum').attr("data-QrWxMchId");
            var PosMchId = $(this).next('.channelMchNum').attr("data-PosMchId");

            $(".QrWxMch").html(QrWxMchId);
            $(".QrAliMch").html(QrAliMchId);
            $(".QrUmsMch").html(QrUmsMchId);
            $(".PosMch").html(PosMchId);

            $("#divHeLiMchNums").modal("show");
        });

    }



    //初始化页面的基本数据
    var initPageData = function () {
        //订单号
        var mallId = $.trim(App.getURLParameter("mid"));
        if (mallId) {
            $("#mallID").val(mallId);
            //电商收付通
            $("#orderLinkUrl").attr("href", "/PayAccount/ShopApplyMentOrders?mid=" + mallId);
            //商圈收付通
            $("#orderWxbCircleLinkUrl").attr("href", "/PayAccount/ShopCircleApplyMentOrders?mid=" + mallId);
        }
    }

    return {
        init: function () {
            initPageData();
            handForm();
            getlist(1);
        },
        getlist: getlist
    }
}()