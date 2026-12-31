(function () {
    function init() {
        $("input[type=radio][name=MgMessageType]").change(function (res) {
            var val = $('input[type=radio][name=MgMessageType]:checked').val();
            $("input[type=checkbox][name='chkUserID']:checked").click();
            if (val == "2") {
                $("#chkDiv").css("display", "block");
            } else {
                $("#chkDiv").css("display", "none");
            }
        })

        initPhoto();
        $('#SupportInvoice').on('switchChange.bootstrapSwitch', function (event, state) {
            //var isChecked = $("#SupportInvoice").bootstrapSwitch("state")
            //console.log(state)
            if (state) {
                $("#supportVATInvoice").show();
                $("#SupportCouponInvoice").show();
                $("#supportInvoiceAfterOrder").show();
            } else {
                $("#supportVATInvoice").hide();
                $("#SupportCouponInvoice").hide();
                $("#supportInvoiceAfterOrder").hide();
            }
        });

        $("input[type=radio][name=ThawType]").change(function (res) {
            var val = $('input[type=radio][name=ThawType]:checked').val();
            if (val == "1") {
                $("#coupon_thraw_tip").show();
            } else {
                $("#coupon_thraw_tip").hide();
            }
        })
        initInputmask();
        $('#IsRegularOpen').on('switchChange.bootstrapSwitch', function (event, state) {
            if (state) {
                $("#DivIsRegularOpen").show();
                if (regularType == 1) {

                }
            } else {
                $("#DivIsRegularOpen").hide();
            }
            var regularType = $("input[name='RegularType']:checked").val()
            changeRegularType(regularType);
        });
    }
    var flag = false;
    //保存
    function save() {

        if (flag) {
            return;
        }

        $('#btnSave').attr("disabled", "disabled");

        var data = $("#form1").ToMVCData();
        data.IsOpenStockUp = data.IsOpenStockUp == "on" ? true : false;
        data.IsOpenMgMessage = data.IsOpenMgMessage == "on" ? true : false;
        data.AutoRefund = data.AutoRefund == "on";
        data.UserIds = [];
        $('input[type="checkbox"][name="chkUserID"]:checked').each(function (index, value) {
            data.UserIds.push($(value).val());
        });
        if (data.IsOpenMgMessage && data.MgMessageType == 2 && data.UserIds.length == 0) {
            App.showTips("请选择猫管家消息通知推送账号", 2000);
            flag = false;
            $("#btnSave").removeAttr("disabled");
            return;
        }
        data.IsOpenRefund = data.IsOpenRefund == "on" ? true : false;
        data.SupportInvoice = data.SupportInvoice == "on" ? true : false;
        //data.ShowTakeOutProduct = data.ShowTakeOutProduct == "on" ? true : false;
        data.SupportVATInvoice = $("input[type=checkbox][name='SupportVATInvoice']").is(":checked");
        data.InvoiceAfterOrder = $("input[type=checkbox][name='InvoiceAfterOrder']").is(":checked");
        data.SupportCouponInvoice = $("input[type=checkbox][name='SupportCouponInvoice']").is(":checked");
        var url = "/ShopBaseConfig/AddUpdate";
        if (isPCL && !isGroup) {
            if (data.ShopName.length == 0 || data.ShopName.length > 15) {
                App.showTips("自定义店铺名称必填并且最多15字符", 2000);
                $("#btnSave").removeAttr("disabled");
                return;
            }
            if (data.Mobile.length > 13) {
                App.showTips("客服电话最多13个字符", 2000);
                $("#btnSave").removeAttr("disabled");
                return;
            }
            url = "/ShopBaseConfig/AddUpdatePCL"
        }
        else if (isGroup) {
            if (data.ShopName.length == 0 || data.ShopName.length > 15) {
                App.showTips("自定义店铺名称必填并且最多15字符", 2000);
                $("#btnSave").removeAttr("disabled");
                return;
            }
            url = "/ShopBaseConfig/AddUpdateGroup"
        }
        data.OpenShopService = data.OpenShopService == "on" ? true : false;
        data.IsRegularOpen = data.IsRegularOpen == "on" ? true : false;
        $.ajax({
            type: "POST",
            data: data,
            url: url,
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips(res.Message, 2500);
                } else {
                    App.showTips("保存成功", 2500);
                    setTimeout(function () {
                        window.location.reload();
                    }, 1500)
                }
            },
            error: function (res) {
                App.showTips("保存失败", 2500);
            },
            complete: function (res) {
                flag = false;
                $("#btnSave").removeAttr("disabled");
            }
        });
    }

    function btnChange() {
        if ($("#IsOpenStockUp").is(':checked') == true) {
            App.showConfirm({
                msg: "开启后需要后台确认备货后用户才可以上门提货<br/><span style='color:#428bca;'>(确认备货前不会发送提货码给用户)</span>",
                yesBtnShow: false,
                cancelBtnShow: true,
                cancelBtnText: "关闭"
            });
            $("#returnDiv").show();
            $("#isOpenRefund").prop("checked", true);
            $.uniform.update();
        } else {
            $("#returnDiv").hide();
            $("#isOpenRefund").prop("checked", false);
            $.uniform.update();
        }
    }
    function btnMgMsgChange() {
        if ($("#IsOpenMgMessage").is(':checked') == true) {
            $("#radioDiv").css("display", "block");
        } else {
            $("#radioDiv").css("display", "none");
        }
        $("input[type=radio][name=MgMessageType][value='1']").click();
    }
    function btnOpenShopServiceChange() {
        if ($("#OpenShopService").is(':checked') == true) {
            $("#DivOpenShopService").css("display", "block");
        } else {
            $("#DivOpenShopService").css("display", "none");
        }
    }

    function initPhoto() {
        GoodPhoto.init($("#img_SharePhoto"), "sharePhoto", {
            whType: 0,
            mb: 2,
            sugWidth: 0,
            sugHeight: 0,
            fileType: "png,jpeg,jpg"
        }, function (resJSON) {
            $("#ServicePhoto").val("mc/" + resJSON.filePath);
        }, function () {
            $("#SharePhoto").val("");
        }, null, "请上传2M以内的图片")
    }

    //初始化 inputmask
    var initInputmask = function () {
        $("#DivIsRegularOpen").children("div:last").find("input").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
        $("#takeOut_div").children("div:last").find("input").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
    }

    var changeRegularType = function (type) {
        if (type == 2) {
            $(".RegularTime").hide();
        } else {
            $(".RegularTime").show();
        }
    }

    var config = {
        save: save,
        init: init,
        btnChange: btnChange,
        btnMgMsgChange: btnMgMsgChange,
        btnOpenShopServiceChange: btnOpenShopServiceChange,
        changeRegularType: changeRegularType
    }
    window.config = config;
})();