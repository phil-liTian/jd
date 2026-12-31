var AdvancedConfig = function () {
    var formCardVoucher = $('#formCardVoucher');

    var postData = function (mid) {
        var formData = formCardVoucher.serializeObject();
        formData.MallID = mid;
        if (formData.IsWXCoupon == "on" || $("#IsWXCoupon").attr("disabled") != undefined) {
            formData.IsWXCoupon = true;
        }
        else {
            formData.IsWXCoupon = false;
        };
        if (formData.IsWXAPN == "on") {
            formData.IsWXAPN = true;
        }
        else {
            formData.IsWXAPN = false;
        };
        if (formData.IsVerifyPhone == "on") {
            formData.IsVerifyPhone = true;
        }
        else {
            formData.IsVerifyPhone = false;
        };
        if (formData.IsPwdForVerify == "on") {
            formData.IsPwdForVerify = true;
        }
        else {
            formData.IsPwdForVerify = false;
        };
        if (formData.TypeList != null && formData.TypeList != "") {
            formData.TypeList = formData.TypeList.split(',');
        } else {
            formData.TypeList = [];
        }
        var productModuleCodeList = [];
        $("#table_2 input:checkbox:checked").each(function () {
            productModuleCodeList.push($(this).val());
        });
        $("#table_2 input:radio:checked").each(function () {
            var parname = $(this).attr("Name").split('_')[1];
            if ($("input[name='" + parname + "']").is(":checked")) {
                productModuleCodeList.push($(this).val());
            }
        });

        var productPackage = $("input[type='radio'][name='ProductPackage']:checked");

        var data = {
            productModuleCodeList: JSON.stringify(productModuleCodeList),
            formData: JSON.stringify(formData),
            issupwebnavi: $("#IsSupWebNavi").is(":checked") ? true : false,
            ishavemaproute: $("#IsHaveMapRoute").is(":checked") ? true : false,
            productPackageID: $(productPackage).attr("data-ID"),
            productPackageCode: $(productPackage).attr("data-Code")
        }
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: data,
            url: "/Mall/PostAdvancedConfig",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success == true) {
                    App.showTips("保存成功");
                    setTimeout(function () {
                        //window.location.reload();
                    }, 2000);
                } else {
                    App.showTips("保存失败," + res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
    }


    var LoadMallCardSetting = function () {
        var rqData = "mallID=" + $("#MallID").val();
        var pageContent = $('#mallcardsetting');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: rqData,
            url: CallUrl.clientUserUrl + "/Service/MallCardSettingEditor",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#mallcardsetting").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("卡配置加载失败!");
            }
        });
    }

    ///启用微信券体系
    var changeWX = function () {
        if ($("#IsWXCoupon").is(":checked")) {
            $("#divwx").slideDown();
        } else {
            $("#divwx").slideUp();
        }
    }
    ///启用口令核销
    var changeCD = function () {
        if ($("#IsPwdForVerify").is(":checked")) {
            $("#divpass").slideDown();
        } else {
            $("#divpass").slideUp();
        }
    }

    //保存
    var postConfig = function (mid) {
        postData(mid);
        //PostMallCardSettingData(mid);   //服务端接口已初始化MallCardSetting
    }


    var checkClick = function (elem) {
        if ($(elem).is(":checked")) {
            var c = $("input[name='ModuleCode_" + $(elem).attr("Name") + "']");
            if (!c.is(":checked")) {
                if (c.length > 0) {
                    $(c[0]).attr("checked", true);
                    $(c[0]).parent('span').addClass("checked");
                }
            }
        } else {
            var c = $("input[name='ModuleCode_" + $(elem).attr("Name") + "']");
            if (c.length > 0) {
                c.each(function () {
                    $(this).attr("checked", false);
                    $(this).parent('span').removeClass("checked");
                })

            }
        }
    }

    return {
        init: function () {
            LoadMallCardSetting();
            $("#IsWXCoupon").change(function () {
                changeWX();
            });
            $("#IsPwdForVerify").change(function () {
                changeCD();
            });
            changeWX();
            changeCD();
            window.PostAdvancedConfig = postConfig;
        },
        checkClick: checkClick
    };
}();