var applyOrderList = function () {




    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#applyStartTime").val();
        var endDate = $("#applyEndTime").val();

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("创建结束时间必须大于开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }


    //查询列表
    var getlist = function (pageIndex,isQuery) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            model: {
                ApplyMentOrderId: $("#applyMentOrderId").val(),
                Channel: 1,
                ApplyUserName: $("#applyUserName").val(),
                AccountType: $("#merchantAccountType").val(),
                ShopName: $("#txt_shopName").val(),
                OrgType: $("#orgType").val(),
                MchId: $("#txt_WxMchId").val(),
                WxMerchantState: $("#applyMentStatus").val(),
                ApplyEndTime: $("#applyEndTime").val(),
                ApplyStartTime: $("#applyStartTime").val(),
                ShopAccountId: (isQuery != null || isQuery == true) ? 0 : $("#hiddenAccountId").val(),
                MallID: $("#mallID").val(),
                ShopId: $("#txt_shopId").val(),
            },
            jsFunc: "applyOrderList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/ShopApplyMentOrdersView",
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


    //导出
    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            debugger;
            var postData = {
                applyModel: {
                    ApplyMentOrderId: $("#applyMentOrderId").val(),
                    Channel: 1,
                    ApplyUserName: $("#applyUserName").val(),
                    AccountType: $("#merchantAccountType").val(),
                    ShopName: $("#txt_shopName").val(),
                    OrgType: $("#orgType").val(),
                    MchId: $("#txt_WxMchId").val(),
                    WxMerchantState: $("#applyMentStatus").val(),
                    ApplyEndTime: $("#applyEndTime").val(),
                    ApplyStartTime: $("#applyStartTime").val(),
                    ShopAccountId: $("#hiddenAccountId").val() || 0,
                    MallID: $("#mallID").val(),
                    ShopId: $("#txt_shopId").val(),
                }
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/ApplyMentOrdersExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        }
    }

    //更新商户状态
    var updateShopState = function (channel) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            Channel: channel
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/UpdateShopStateTask",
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

        $("#btnUpdateWxShopState").click(function () {
            updateShopState(1);
        });

        $("#switchNavId li").click(function () {
            var i = $(this).index();
            $(this).addClass('active').siblings('li').removeClass('active');
            $('.nav-con-c').eq(i).show().siblings('.nav-con-c').hide();
        });

        //导出数据
        $("#btnExport").click(function () {
            dataExport();
        });

        //点击获取体验码
        $(".btnVerifyqr").live("click", function () {
            var link = $(this).attr("data-qr");
            var state = $(this).attr("data-State");
            var orderId = $(this).attr("data-OrderId");

            var postData = {
                OrderId: orderId,
                ApplyMentState: state
            };
            var pageContent = $('#divList');
            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/GetApplyMentOrderResult",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res.Code == 1 && res.Data != null) {

                        var d = res.Data;
                        //初始化
                        $("#legalPersonLi").show();
                        $("#accountLi").show();
                        $("#legalPersonLi").addClass('active').siblings('li').removeClass('active');
                        $("#divlegalPersonContent").show().siblings('.nav-con-c').hide();

                        if (d.QrUrl != "" && d.QrUrl != null) {
                            $("#imgVerifyQr").attr("src", link);
                            if (d.VerifyExpireTime != "" && d.QrUrl != null) {
                                $("#verifyAccountInfo").text("请在" + d.VerifyExpireTime + "前，让用进件时填写的法人代表对应实名制注册的微信号进行扫码验证");
                            }
                            else {
                                $("#verifyAccountInfo").text("请让用进件时填写的法人代表对应实名制注册的微信号进行扫码验证");
                            }
                        }
                        else {
                            $("#accountLi").addClass('active').siblings('li').removeClass('active');
                            $("#legalPersonLi").hide();
                            $("#divlegalPersonContent").hide();
                            $("#divAccountContent").show();
                            
                        }
                        if (d.DestinationAccountName != "" && d.DestinationAccountName != null) {
                            $("#txtDestinationAccountName").val(d.DestinationAccountName);
                            $("#txtDestinationAccountBank").val(d.DestinationAccountBank);
                            $("#txtCity").val(d.City);
                            $("#txtDestinationAccountNumber").val(d.DestinationAccountNumber);
                            $("#txtPayAmount").val(d.PayAmount + "元");
                            $("#accountInfo").text("请在" + d.Deadline + "前,使用进件是填写的" + d.PaymentAccountName + " " + d.PaymentAccount + "向上述银行进行转账");
                        }
                        else {
                            $("#accountLi").removeClass('active');
                            $("#accountLi").hide();
                            $("#divAccountContent").hide();
                        }
                        $("#divVerify").modal('show');
                    }
                    else {
                        ShowError("状态已更新，请刷新页面");
                    }
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        });



        //点击获取体验码
        $(".btnsignqr").live("click", function () {
            var link = $(this).attr("data-qr");
            var name = $(this).attr("data-Name");
            $("#imgQr").attr("src", link);
            $("#txtContactName").text("超级管理员姓名:" + name);

            $("#divQr").modal("show");
        });

        //点击驳回原因
        $(".rejecthref").live("click", function () {
            var mallId = $(this).attr("data-mid");
            var accountType = $(this).attr("data-type");
            var accountId = $(this).attr("data-accountId");
            var linkUrl = "/PayAccount/ShopEdit?type=" + accountType + "&mid=" + mallId + "&accountId=" + accountId;
            var reason = $(this).next('.rejectReason').val();
            if (reason != "") {
                $("#btnEditApplyInfo").attr("href", linkUrl);
                $("#txtRejectReason").html(reason);

                $("#divReject").modal("show");
            }
        });
    }



    //初始化页面的基本数据
    var initPageData = function () {
        //订单号
        var mallId = $.trim(App.getURLParameter("mid"));
        if (mallId) {
            $("#mallID").val(mallId);
            $("#mallID").val(mallId);
            //四方聚合
            $("#orderJdaLinkUrl").attr("href", "/PayAccount/ShopJdaApplyMentOrders?mid=" + mallId);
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