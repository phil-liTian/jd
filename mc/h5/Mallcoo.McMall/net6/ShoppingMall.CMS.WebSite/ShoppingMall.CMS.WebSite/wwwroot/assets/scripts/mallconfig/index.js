(function () {
    function init() {
        kfInit();
        if (authWxEpress) {
            getMallWxAppId();
        }
        //“客服接入”按钮功能
        $('input[type=radio][name=radioSwitch]').change(function () {
            if (this.value == 1 && $('#QiyukfCode').val === "") { //&& ($('#QiyukfCode').val() === "" || $('#QiyukfCode').val() === text)
                $('#QiyukfCode').val("@Model.QiyukfCode");

            } else if (this.value == 2 && $('#QiyukfCode2').val === "") {
                $('#QiyukfCode2').val("@Model.QiyukfCode2");
            }
            kfInit();
        });

        //积分金额换算比例 “积分”文本框值变更事件
        $(document).delegate("#ProductBonus", "change", function () {
            var val = $(this).val();
            if (val > 9999) {
                $(this).val(9999);
            }
        });

        $("#settingBtn").click(function () {
            $("#ProductBonusNew").val($("#txtProductBonus").val());
            //$('#settingDiv').modal({backdrop: 'static'});
            $("#settingDiv").modal("show");
        })
        $('#IsVipOnly').on('switchChange.bootstrapSwitch', function (event, state) {
            if (state) {
                $("#AllMemberLimit_div").show();
            } else {
                $("#AllMemberLimit_div").hide();
                $.uniform.update($("#AllMemberLimit").attr("checked", false));
                configMember();
            }
        });

        $('#OpenWxMiniExpress').on('switchChange.bootstrapSwitch', function (event, state) {
            if (state) {
                $("#select_appID").show();
            } else {
                $("#select_appID").hide();
            }
        });

        $('#IsUseGroup').on('switchChange.bootstrapSwitch', function (event, state) {
            if (state) {
                $("#select_brokerageAccount").show();
            } else {
                $("#select_brokerageAccount").hide();
            }
        });

        checkAllChecked();

    }

    function checkAllChecked() {
        var isAllChecked = true;
        var mallCardCheckCount = $("input[name='MallCardLevels']:checkbox").length;
        var mallCardCheckedCount = $("input[name='MallCardLevels']:checkbox:checked").length;
        if (mallCardCheckCount != mallCardCheckedCount) { isAllChecked = false; }
        if (isAllChecked) {
            var vipCardCheckCount = $("input[name='VIPCardLevels']:checkbox").length;
            var vipCardCheckedCount = $("input[name='VIPCardLevels']:checkbox:checked").length;
            if (vipCardCheckCount != vipCardCheckedCount) { isAllChecked = false; }
            if (isAllChecked && mallCardCheckCount == 0 && vipCardCheckCount == 0) {
                isAllChecked = false;
            }
        }
        $.uniform.update($("#checkAll").attr("checked", isAllChecked));
    }

    //“客服接入”初始化
    function kfInit() {
        var a = $("input[name='radioSwitch']:checked").val();
        var text = "请输入。。。";
        if (a == 1) //开通七鱼云
        {
            var t = $('#QiyukfCode');
            if ($.trim(t.val()) === "") {
                text = "请输入接入代码";
                $('#QiyukfCode').val("");
                $('#QiyukfCode').attr('placeholder', text);
            }
            $("#QiyukfCode").css('display', 'block');
            $("#QiyukfCode2").css('display', 'none');
        }
        if (a == 2) //开通七鱼云
        {
            var t = $('#QiyukfCode2');
            if ($.trim(t.val()) === "") {
                text = "请输入客服页面提醒文案，如：抱歉，该功能即将上线，敬请期待！如有问题请联系商场客服人员。联系电话：138XXXXXXXX";
                $('#QiyukfCode2').val("");
                $('#QiyukfCode2').attr('placeholder', text);
            }
            $("#QiyukfCode").css('display', 'none');
            $("#QiyukfCode2").css('display', 'block');
        }
    }

    //商场自定义名称 正则验证
    var mallCustomNameRegExp = new RegExp("^[a-zA-Z0-9\u4e00-\u9fa5]+$");

    var flag = false;
    //保存
    function save() {

        var data = $("#form1").ToMVCData();
        if ($("#IsProductChangeOnSale").is(':checked') == true) {
            data.IsProductChangeOnSale = true;
        } else {
            data.IsProductChangeOnSale = false;
        }
        if ($("#IsAllowOfflineReturn").is(':checked') == true) {
            data.IsAllowOfflineReturn = true;
        } else {
            data.IsAllowOfflineReturn = false;
        }
        if ($("#IsNoticeCustomer").is(':checked') == true) {
            data.IsNoticeCustomer = true;
        } else {
            data.IsNoticeCustomer = false;
        }
        if ($("#IsVipOnly").is(':checked') == true) {
            data.IsVipOnly = true;
        } else {
            data.IsVipOnly = false;
        }
        if ($("#isStopService").is(':checked') == true) {
            data.IsStopService = true;
        } else {
            data.IsStopService = false;
        }
        if ($("#IsUsePCL").is(':checked') == true) {
            data.IsUsePCL = true;
        } else {
            data.IsUsePCL = false;
        }
        if ($("#HidePCL").is(':checked') == true) {
            data.HidePCL = true;
        } else {
            data.HidePCL = false;
        }
        if ($("#IsSupportPointDeduction").is(':checked') == true) {
            data.IsSupportPointDeduction = true;
        } else {
            data.IsSupportPointDeduction = false;
        }

        if ($("#IsSupportInvoice").is(':checked') == true) {
            data.IsSupportInvoice = true;
        } else {
            data.IsSupportInvoice = false;
        }
        data.HideMarkPrice = $("#HideMarkPrice").is(':checked');
        data.IsSupportVAT = $("#IsSupportVAT").is(':checked');

        if ($("#WxOrderUpload").is(':checked') == true) {
            data.WxOrderUpload = true;
        } else {
            data.WxOrderUpload = false;
        }

        var val = $('input:radio[name="radioSwitch"]:checked').val();
        if (val != null) {
            data.CustServiceStatus = val;
        }
        data.TakeOutProduct = $("#TakeOutProduct").is(':checked');
        data.OpenWxMiniExpress = $("#OpenWxMiniExpress").bootstrapSwitch("state");
        data.IsUseGroup = $("#IsUseGroup").bootstrapSwitch("state");
       
        //商场自定义名称验证
        if (data.MallCustomName != null && data.MallCustomName != "") {
            if (!mallCustomNameRegExp.test(data.MallCustomName)) {
                App.showTips("商场自定义名称仅支持输入中文、英文及数字", 2500);
                return;
            }
        }
        if (data.IsUseGroup && !data.MallBrokerageMerchant) {
            App.showTips("请选择商场抽佣账号", 2500);
            return;
        }
        if (data.IsUseGroup) {
            data.MallBrokerageMerchantName = $("#MallBrokerageMerchant option:selected").data("name");
        }

        if (flag) {
            return;
        }
        $('#btnSave').attr("disabled", "disabled");

        $.ajax({
            type: "POST",
            data: data,
            url: "/MallConfig/AddUpdate",
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                } else {
                    App.showTips("保存成功", 2500);
                    //$('#QiyukfCode').val(res.model.QiyukfCode);
                    //$('#QiyukfCode2').val(res.model.QiyukfCode2);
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

    var isAdjust = false;
    //积分金额换算比率调整
    function adjustBonusRate() {
        if (isAdjust) {
            App.showTips("正在调整中，请勿重复点击", 2500);
            return;
        }


        var param = {
            MallID: $("#MallID").val(),
            ProductBonus: $("#ProductBonusNew").val()
        };
        var intProductBonus = parseInt(param.ProductBonus);
        if (intProductBonus != param.ProductBonus) {
            App.showTips("积分金额换算比率只能为整数", 2500);
            return;
        }

        isAdjust = true;
        $.ajax({
            type: "POST",
            data: param,
            url: "/MallConfig/AdjustBonusRate",
            success: function (res) {
                if (res.Code == 1) {
                    $("#settingDiv").modal("hide");
                    App.showTips("保存成功", 2500);
                    setTimeout(function () { window.location.reload(); }, 3000)

                } else {
                    App.showTips("保存失败：" + res.Message, 2500);

                }
            },
            error: function (res) {
                App.showTips("保存失败", 2500);
            },
            complete: function (res) {
                isAdjust = false;
                $("#btnSave").removeAttr("disabled");
            }
        })
    }

    //积分金额兑换比例 重置
    function resetBonusRate() {
        if (isAdjust) {
            App.showTips("正在调整中，请勿重复点击", 2500);
            return;
        }
        isAdjust = true;
        var param = {
            MallID: $("#MallID").val(),
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/MallConfig/ResetBonusRate",
            success: function (res) {
                if (res.Code == 1) {
                    $("#settingDiv").modal("hide");
                    App.showTips("重置成功", 2500);
                    setTimeout(function () { window.location.reload(); }, 3000)
                } else {
                    App.showTips("重置失败：" + res.Message, 2500);
                }
            },
            error: function (res) {
                App.showTips("重置失败", 2500);
            },
            complete: function (res) {
                isAdjust = false;
                $("#btnSave").removeAttr("disabled");
            }
        })
    }

    function btnSupportInvoice() {
        var open = $("#IsSupportInvoice").is(':checked');
        if (open) {
            $("#supportVAT_id").show();
        } else {
            $("#supportVAT_id").hide();
            $("#IsSupportVAT").prop('checked', false);
            $.uniform.update();
        }
    }
    function clickAll() {
        var isChecked = $("#checkAll").is(":checked");
        $.uniform.update($("input[name='MallCardLevels']").attr("checked", isChecked));
        $.uniform.update($("input[name='VIPCardLevels']").attr("checked", isChecked));
    }

    function configMember() {
        var isChecked = $("#AllMemberLimit").is(":checked");
        if (isChecked) {
            $("#select_memberLevel").show();
        } else {
            $("#select_memberLevel").hide();
        }
    }

    function getMallWxAppId() {
        $.ajax({
            type: "POST",
            data: null,
            url: "/WxMiniExpressConfig/GetMallWxAppID?mallId=" + $("#MallID").val(),
            success: function (res) {
                if (res.Code == 1) {
                    var len = res.Data.length;
                    if (len > 1) {
                        $("#WxMiniAppID").append("<option value=\"\">请选择小程序appId</option>");
                    }

                    for (var i = 0; i < res.Data.length; i++) {

                        var op = "<option  value=\"" + res.Data[i] + "\">" + res.Data[i] + "</option>";
                        $("#WxMiniAppID").append(op);
                    }
                    $("select[name='WxMiniAppID']").find("option[value='" + selectWxAppId + "']").prop("selected", true);

                } else {
                    //App.showTips("获取微信小程序AppID失败", 2500);
                }
            },
            error: function (res) {

            },
            complete: function (res) {

            }
        });

    }

    var mallconfig = {
        kfInit: kfInit,
        save: save,
        init: init,
        adjustBonusRate: adjustBonusRate,
        resetBonusRate: resetBonusRate,
        btnSupportInvoice: btnSupportInvoice,
        clickAll: clickAll,
        configMember: configMember,
        checkAllChecked: checkAllChecked
    }
    window.mallconfig = mallconfig;
})();