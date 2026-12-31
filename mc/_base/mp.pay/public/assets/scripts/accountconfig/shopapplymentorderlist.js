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
                MallId: $("#mallID").val(),
                ShopId: $("#txt_shopId").val()
            },
            jsFunc: "applyOrderList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        // 枚举映射字典
        var ChannelDescMap = { 1: '电商收付通', 2: '商圈收付通', 3: '聚合支付' };
        var AccountTypeDescMap = { 1: '商户', 2: '项目', 3: '猫酷平台', 4: '个人' };
        var WxMerchantStateDescMap = { 0: '未申请', 10: '资料校验中', 20: '待账户验证', 30: '审核中', 40: '已驳回', 50: '待签约', 60: '完成', 70: '已冻结', 71: '已作废' };
        var OrgTypeDescMap = { 10: '小微商户', 15: '个人卖家', 20: '个体工商户', 30: '企业', 35: '事业单位', 40: '政府机关', 50: '社会组织' };

        $.ajax({
            type: "POST",
            contentType: 'application/json',
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/ShopApplyMentOrdersView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.d && res.d.List) {
                    var list = res.d.List.map(function(item) {
                        item.ChannelDesc = ChannelDescMap[item.Channel] || '';
                        item.AccountTypeDesc = AccountTypeDescMap[item.AccountType] || '';
                        item.WxMerchantStateDesc = WxMerchantStateDescMap[item.WxMerchantState] || '';
                        item.OrganizationTypeDesc = OrgTypeDescMap[item.OrganizationType] || '';
                        return item;
                    });
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            list: list,
                        },
                    });
                    $("#pager").mcPager({
                        pageIndex: res.d.PageIndex || pageIndex || 1,
                        pageSize: res.d.PageSize || 10,
                        totalPageCount: res.d.Total || 0,
                        className: "pagination",
                        ajaxProviderFormat: "applyOrderList.getlist({0})"
                    });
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
            var postData = {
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

            $.ajax({
                type: "POST",
                contentType: 'application/json',
                data:JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PayAccount/ApplyMentOrdersExport"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    var mallId = $("#mallID").val();
                    var msg = res.d.mess;
                    if(msg && msg.indexOf('请等待一段时间') === 0) {
                        msg = "请等待一段时间后<a class='btn default btn-xs purple' href='javascript:void(0);' data-href='/ExportTask/List?mallID=" + mallId + "&groupID=3'>下载中心</a>页面下载";
                    }
                    $("#divMsg").html(msg);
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
            channel: channel
        }
        $.ajax({
            type: "POST",
            data: (postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/UpdateShopStateTask"),
            success: function (res) {
                if (res.m==1) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.d.mess || res.d.Mess);
                    $("#divTipsForm").modal('show');
                }
                else {
                    ShowError(res.d.mess || res.d.Mess);
                }
           
            },
            error: function (res) {
                ShowError(res);
            }
        });
    }




    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $("#applyStartTime").daterangepicker({
            singleDatePicker: true,
            timePicker: true,
            timePickerSeconds: true,
            timePicker24Hour: true,
            autoUpdateInput: false,
            locale: {
                format: 'YYYY-MM-DD HH:mm:ss',
                applyLabel: '确定',
                cancelLabel: '取消',
            }
        });
        $("#applyStartTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#applyStartTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        $("#applyEndTime").daterangepicker({
            singleDatePicker: true,
            timePicker: true,
            timePickerSeconds: true,
            timePicker24Hour: true,
            autoUpdateInput: false,
            startDate: moment().endOf('day'),
            locale: {
                format: 'YYYY-MM-DD HH:mm:ss',
                applyLabel: '确定',
                cancelLabel: '取消',
            }
        });
        $("#applyEndTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#applyEndTime").on('cancel.daterangepicker', function() {
            $(this).val('');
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
                contentType: "application/json;charset=UTF-8",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PayAccount/GetApplyMentOrderResult"),
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res.m === 1 && res.d != null) {

                        var d = res.d;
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
                $("#btnEditApplyInfo").attr("data-href", linkUrl);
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
            $("#orderJdaLinkUrl").attr("data-href", "/PayAccount/ShopJdaApplyMentOrders?mid=" + mallId);
            //商圈收付通
            $("#orderWxbCircleLinkUrl").attr("data-href", "/PayAccount/ShopCircleApplyMentOrders?mid=" + mallId);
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