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
                MallId: $("#mallID").val()
            },
            jsFunc: "orderList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        var AccountTypeDescMap = { 1: '商户', 2: '项目', 3: '猫酷平台', 4: '个人' };
        var JdAMerchantStateDescMap = { 0: '未申请', 10: '审核中', 20: '通过', 30: '激活', 40: '驳回', 80: '冻结', 90: '已作废' };
        var OrgTypeDescMap = { 10: '小微商户', 15: '个人卖家', 20: '个体工商户', 30: '企业', 35: '事业单位', 40: '政府机关', 50: '社会组织' };
        var VerifyStateDescMap = { 0: '未申请', 10: '审核中', 20: '通过', 30: '激活', 40: '驳回' };

        $.ajax({
            type: "POST",
            contentType: 'application/json',
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/ShopJdaApplyMentOrdersView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.d && res.d.List) {
                    var list = res.d.List.map(function(item) {
                        item.AccountTypeDesc = AccountTypeDescMap[item.AccountType] || '';
                        item.JdAMerchantStateDesc = JdAMerchantStateDescMap[item.JdAMerchantState] || '';
                        item.OrganizationTypeDesc = OrgTypeDescMap[item.OrganizationType] || '';
                        item.WhiteBillVerifyStateDesc = VerifyStateDescMap[item.WhiteBillVerifyState] || '';
                        item.HeLiQrVerifyStateDesc = VerifyStateDescMap[item.HeLiQrVerifyState] || '';
                        item.HeLiPosVerifyStateDesc = VerifyStateDescMap[item.HeLiPosVerifyState] || '';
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
                        ajaxProviderFormat: "orderList.getlist({0})"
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
            contentType: 'application/json',
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/AddChannelMerchantStateRenewTask"),
            success: function (res) {
                if (res.m==1) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.d.mess || res.d.Mess);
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
            $("#orderLinkUrl").attr("data-href", "/PayAccount/ShopApplyMentOrders?mid=" + mallId);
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