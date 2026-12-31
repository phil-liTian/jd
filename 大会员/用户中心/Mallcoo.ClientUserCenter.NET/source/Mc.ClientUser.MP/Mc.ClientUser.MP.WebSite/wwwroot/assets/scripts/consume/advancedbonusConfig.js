
/*var shopModuleListObj = {
    StrongSerialNumberShopIDList: [],
    UsersJudgedRepeatShopList: []
};*/

var curHandleKey = "";
var curHandleShopCountKey = "";


var BonusConfig = function () {

    var formConfig = $("#FormBonusConfig");
    var indexNum = 100;
    var formReturn = $('#formReturnBonusRule');

    var formAdvanceConfig = $('#formAdvanceConfig');

    var vm = {
        Load: function () {
            vm.loadValidate();
            $("#btnSave").bind("click", vm.SubmitFrom);
            $("#IsOpenInvoiceDiscern").change(function () {
                if ($(this).is(':checked')) {
                    $("#divIsOpenCsTicketBonusReceiptDiscern").show();
                    //$("#divIsMallcooOutSource").show();
                    //$("#divInvoiceAutomaticPass").show();
                } else {
                    $("#divIsOpenCsTicketBonusReceiptDiscern").hide();
                    $("#IsOpenCsTicketBonusReceiptDiscern").parent("div").removeClass("switch-on").addClass("switch-off");
                    $("#IsOpenCsTicketBonusReceiptDiscern").attr("checked", false);
                    //$("#divIsMallcooOutSource").hide();
                    //$("#divInvoiceAutomaticPass").hide();
                }
            });
            $("#IsMallcooOutSource").change(function () {
                if ($(this).is(':checked')) {
                    $("#divIsNotShowReceiptDiscernResult").show();
                } else {
                    $("#divIsNotShowReceiptDiscernResult").hide();
                }
            });
            
            //退货退积分规则-强制退货渠道配置初始化刷数据
            $("#btnRefreshForceReturnChannelConfig").click(function () {
                vm.RefreshForceReturnChannelConfigData();
            });
            //订单消费金额支持录入外币
            $("#AmountSupportForeign").change(function () {
                if ($(this).is(':checked')) {
                    $("#divExchangeRate").show();
                } else {
                    $("#divExchangeRate").hide();
                }
            });
        },
        SubmitFrom: function () {

            if (formConfig.validate().form() && formReturn.validate().form() && formAdvanceConfig.validate().form() ) {
                var formData = formConfig.serializeObject();
                formData.IsOpenInvoiceDiscern = $("#IsOpenInvoiceDiscern").is(":checked");
                formData.IsMallcooOutSource = $("#IsMallcooOutSource").is(":checked");
                formData.IsNotShowReceiptDiscernResult = $("#IsNotShowReceiptDiscernResult").is(":checked");
                formData.IsHideMallAdvanceRule = $("#IsHideMallAdvanceRule").is(":checked");
                formData.IsHidePosTicketBonusUrlExport = $("#IsHidePosTicketBonusUrlExport").is(":checked");
              /*  formData.StrongSerialNumberShopList = shopModuleListObj.StrongSerialNumberShopIDList;
                formData.UsersJudgedRepeatShopList = shopModuleListObj.UsersJudgedRepeatShopList;*/
                //formData.IsOpenCsTicketBonusAboveLimit = $("#IsOpenCsTicketBonusAboveLimit").is(":checked");
                formData.IsOpenCsTicketBonusReceiptDiscern = $("#IsOpenCsTicketBonusReceiptDiscern").is(":checked");
                var formReturnData = formReturn.serializeObject();
                formReturnData.IsOpenReturnCoupon = $("#IsOpenReturnCoupon").is(":checked");
                formReturnData.IsOpenThirdCRMReturn = $("#IsOpenThirdCRMReturn").is(":checked");
                var forceReturnChannelList = [];
                $("input[type='checkbox'][name='ForceReturnChannelList']").each(function () {
                    if ($(this).is(":checked")) {
                        forceReturnChannelList.push($(this).val());
                    }
                });
                formReturnData.ForceReturnChannelList = forceReturnChannelList;

                var formAdvanceConfigData = formAdvanceConfig.serializeObject();
                formAdvanceConfigData.AmountSupportForeign = $("#AmountSupportForeign").is(":checked");
                // ConsumeBonusCheckEnabled / PosSalesVerifyEnabled 不由本页提交，避免冲掉工单刷库值


                var pageContent = $('form');
                var postData = {
                    postData: encodeURIComponent(JSON.stringify(formData)),
                    postReturnData: encodeURIComponent(JSON.stringify(formReturnData)),
                    forceReturnChannelList: JSON.stringify(forceReturnChannelList),
                    postAdvanceConfigData: encodeURIComponent(JSON.stringify(formAdvanceConfigData)),
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/Consume/AdvancedBonusConfig?mallID=" + formData.MallID,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        //App.showTips(res.msg, 1500, function () {
                        //    window.location.reload();
                        //});
                        if (res != null && res != "") {
                            if (res.success == true) {
                                App.showTips("操作成功！", 1500, function () {
                                    window.location.reload();
                                });

                            } else {
                                App.showTips(res.err, 2500);
                            }
                        }

                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips("操作失败，请重试!", 2500);
                    }
                });
            }


        }
        , loadValidate: function () {
            var error = $('.alert-danger', formConfig);
            var success = $('.alert-success', formConfig);
            $("#FormBonusConfig").validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input

                ignore: "",
                rules: {

                },

                messages: {

                },

                invalidHandler: function (event, validator) { //display error alert on form submit
                    success.hide();
                    error.show();
                },
                highlight: function (element) { // hightlight error inputs
                    $(element)
                        .closest('.form-group').addClass('has-error'); // set error class to the control group
                },
                unhighlight: function (element) { // revert the change done by hightlight
                    $(element)
                        .closest('.form-group').removeClass('has-error'); // set error class to the control group
                },
                success: function (label) {
                    label
                        .closest('.form-group').removeClass('has-error'); // set success class to the control group
                },
                submitHandler: function (form) {
                    success.show();
                    error.hide();
                }

            });

            var error1 = $('.alert-danger', formReturn);
            var success1 = $('.alert-success', formReturn);

            formReturn.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input
                ignore: "",
                rules: {
                    CanByReturnDay: {
                        required: true,
                        digits: true,
                        min: 1,
                        max: 366
                    },
                    LowerLimitBonus: {
                        required: true,
                        digits: true,
                        IsIntGtZero: true
                    }
                },

                messages: {
                    CanByReturnDay: {
                        required: "请输入时间",
                        digits: "请输入合法数字",
                        min: "不能小于1天",
                        max: "不能大于366天"
                    },
                    LowerLimitBonus: {
                        required: "请输入积分",
                        digits: "请输入合法数字",
                        IsIntGtZero: "请输入合法数字"
                    }
                },

                invalidHandler: function (event, validator) { //display error alert on form submit
                    success1.hide();
                    error1.show();
                },
                highlight: function (element) { // hightlight error inputs
                    $(element)
                        .closest('.form-group').addClass('has-error'); // set error class to the control group
                },
                unhighlight: function (element) { // revert the change done by hightlight
                    $(element)
                        .closest('.form-group').removeClass('has-error'); // set error class to the control group
                },
                success: function (label) {
                    label
                        .closest('.form-group').removeClass('has-error'); // set success class to the control group
                },
                submitHandler: function (form) {
                    success1.show();
                    error1.hide();
                }
            });

            var error2 = $('.alert-danger', formAdvanceConfig);
            var success2 = $('.alert-success', formAdvanceConfig);
            formAdvanceConfig.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input
                ignore: "",
                rules: {
                    ExchangeRate: {
                        Decimal4: {
                            depends: function (element) {
                                return $('#AmountSupportForeign').is(':checked');
                            }
                        }
                    }
                },

                messages: {
                    CanByReturnDay: {
                        required: "请输入时间",
                        digits: "请输入合法数字",
                        min: "不能小于1天",
                        max: "不能大于366天"
                    },
                    LowerLimitBonus: {
                        required: "请输入积分",
                        digits: "请输入合法数字",
                        IsIntGtZero: "请输入合法数字"
                    }
                },

                invalidHandler: function (event, validator) { //display error alert on form submit
                    success2.hide();
                    error2.show();
                },
                highlight: function (element) { // hightlight error inputs
                    $(element)
                        .closest('.form-group').addClass('has-error'); // set error class to the control group
                },
                unhighlight: function (element) { // revert the change done by hightlight
                    $(element)
                        .closest('.form-group').removeClass('has-error'); // set error class to the control group
                },
                success: function (label) {
                    label
                        .closest('.form-group').removeClass('has-error'); // set success class to the control group
                },
                submitHandler: function (form) {
                    success2.show();
                    error2.hide();
                }
            });

        },
        //弹出选择商户控件
        InitSelShopList: function () {
            var pageContent = $('#seller_DivModal');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: "/Module/ShowShop?mallID=" + $("#MallID").val(),
                success: function (res) {
                    $("#seller_Content").html(res);
                    App.unblockUI(pageContent);
                    //
                    //$("#seller_DivModal").addClass('seller_SelShopCss');
                    $('#seller_Modal').modal('show');
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        },
        //退货退积分规则-强制退货渠道配置初始化刷数据
        RefreshForceReturnChannelConfigData: function () {

            $.ajax({
                type: "POST",
                xhrFields: { withCredentials: true },
                url: "/Consume/RefreshForceReturnChannelConfigData?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.showTips("操作成功！", 1500, function () {
                        window.location.reload();
                    });
                },
                error: function (res) {
                    App.showTips('处理异常!');
                    App.unblockUI(pageContent);
                }
            });
        }
    };
    //拓展验证方法

    jQuery.validator.addMethod("IsInt30", function (value, element) {
        // value = parseInt(value);
        return this.optional(element) || (value > 0 && value <= 30);

    }, "天数只能为1到30数字");

    jQuery.validator.addMethod("IsIntGtZero", function (value, element) {
        value = parseInt(value);
        return this.optional(element) || value >= 0;
    }, "请输入合法数字");

    jQuery.validator.addMethod("Decimal4", function (value, element) {
        return this.optional(element) || /^\d{1,10}(\.\d{1,4})?$/.test(value);
    }, "请输入最多4位小数的数字");

    return {
        init: function () {
            vm.Load();
        }
    };
}();