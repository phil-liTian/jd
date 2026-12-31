var orderList = function () {
    //查询列表
    var getlist = function (pageIndex, isQuery) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#hiddenMallId").val(),
            shopAccountId: $("#hiddenAccountId").val(),
            jsFunc: "applyOrderList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }



        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShopPayAccount/ApplyMentOrderListView",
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

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));
        $("#switchNavId li").click(function () {
            var i = $(this).index();
            $(this).addClass('active').siblings('li').removeClass('active');
            $('.nav-con-c').eq(i).show().siblings('.nav-con-c').hide();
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
                            $("#accountInfo").text("请使用进件是填写的" + d.PaymentAccountName + " " + d.PaymentAccount + "向上述银行进行转账");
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
            var accountId = $(this).attr("data-accountId");
            var linkUrl = "/ShopPayAccount/Add?accountId=" + accountId;
            var reason = $(this).next('.rejectReason').val();
            if (reason != "") {
                $("#btnEditApplyInfo").attr("href", linkUrl);
                $("#txtRejectReason").html(reason);

                $("#divReject").modal("show");
            }
        });
    }

    return {
        init: function () {
            handForm();
            getlist(1);
        },
        getlist: getlist
    }
}()