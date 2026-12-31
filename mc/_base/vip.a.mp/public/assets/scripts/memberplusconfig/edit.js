
var Edit = function () {

    var form = $('#form');
    var _Saving = false;

    //保存弹窗（开启审核提醒）
    function saveForAuditConfirm() {
        $("#div_Delete_Meessage").text("确认要开启退款审核吗？？");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind().click(function () {
            doSave(2);
        });
    }
    //保存弹窗（关闭审核时的待审核数量提醒）
    function saveForAuditCountConfirm(count) {
        $("#btn_Delete_Cancel").hide();
        $("#btn_Delete_Confirm").text("知道了");

        var href = Menu.siteUrl_MP + "a/memberight/refundlist?mallID=" + $("#MallID").val() + "&groupID=5";
        $("#div_Delete_Meessage").html("目前存在 " + count + " 笔待审核的退单，请处理后再进行操作。<a href='" + href + "' target='_blank'>去处理</a>");
        $('#div_Delete_Confirm').modal('show');
        $('#btn_Delete_Confirm').unbind();
    }

    //退款审核值变更事件
    function refundAuditChange() {
        var isRefundAudit = $("#IsRefundAudit").prop("checked");
        //关闭退款审核时，开启弹窗提醒
        if (!isRefundAudit && $("#hidden_IsRefundAudit").val() === "true") {
            var count = $("#hidden_WaitAuditCount").val();
            if (count > 0) {
                //弹窗
                saveForAuditCountConfirm(count);
                //拒绝开关状态改变
                $("#IsRefundAudit").trigger("click");
            }
        }
    }

    //保存
    var doSave = function (type) {
        var formJson = form.serializeObject();

        //协议
        if (formJson.Agreement) {
            formJson.Agreement = encodeURIComponent(formJson.Agreement);
            formJson.Agreement = window.filterXSSVal(formJson.Agreement);
        }
        //允许到期前变更付费会员卡级
        if (formJson.AllowRenew) {
            formJson.AllowRenew = true;
        }
        //允许使用卡券
        if (formJson.AllowCoupon) {
            formJson.AllowCoupon = true;
        }
        //允许到期前变更付费会员卡级
        if (formJson.CardSwitch) {
            formJson.CardSwitch = true;
        }

        if (formJson.AgreementSelected) {
            formJson.AgreementSelected = true;
        }

        if (formJson.IsShowRedeem) {
            formJson.IsShowRedeem = true;
        }

        if (formJson.IsShare) {
            formJson.IsShare = true;
        }

        if (formJson.IsRefundAudit) {
            formJson.IsRefundAudit = true;
        }

        formJson.DescType = parseInt($("input[name='descType']:checked").val());;

        if (!validEx(formJson)) {
            _Saving = false;
            return;
        }

        if (type != 2) {
            //开启退款审核时，开启强弹窗校验
            if (formJson.IsRefundAudit && $("#hidden_IsRefundAudit").val() === "false") {
                _Saving = false;
                saveForAuditConfirm();
                return;
            }
        }

        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(formJson ),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/vip/memberPlusConfig/doSave",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    App.showTips(res.Code === 1 ? "保存成功！" : res.Message, 1500, function () {
                        window.location.reload();
                    });
                } else {
                    App.showTips(res.Message, 1500, function () {
                        _Saving = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
                _Saving = false;
            }
        });
    }

    //处理表单
    var handleForm = function () {

        //photo init
        ImgUploader.Create(1, $("#divEnabledPhoto"), "EnabledPhoto", 1, 40, 40, 4);
        $("#divEnabledPhoto .thumbnail").css("width", 100);
        ImgUploader.Create(1, $("#divDisabledPhoto"), "DisabledPhoto", 1, 40, 40, 4);
        $("#divDisabledPhoto .thumbnail").css("width", 100);
        ImgUploader.Create(1, $("#divLabel"), "Label", 1, 72, 28, 1);
        $("#divLabel .thumbnail").css("width", 100);
        // console.log('a===', $("#divEnabledPhoto").data("photo"));
        
        if ($("#divEnabledPhoto").data("photo")) {
            MpTools.setPhotoVal("EnabledPhoto", $("#divEnabledPhoto").data("photo"));
        }
        if ($("#divDisabledPhoto").data("photo")) {
            MpTools.setPhotoVal("DisabledPhoto", $("#divDisabledPhoto").data("photo"));
        }
        if ($("#divPageDetailPhoto").data("photo")) {
            MpTools.setPhotoVal("PageDetailPhoto", $("#divPageDetailPhoto").data("photo"));
        }

        if ($("#divLabel").data("photo")) {
            MpTools.setPhotoVal("Label", $("#divLabel").data("photo"));
        }

        $('#btnSave').click(function () {
            if (_Saving) {
                return;
            }
            _Saving = true;
            doSave(1);
        });

        $("#AllowRenew").change(function (e) {
            var visible = $("#AllowRenew").is(":checked");
            if (visible) {
                $("#RebuyDayBeforeExpired").closest(".row").show();
            }
            else {
                $("#RebuyDayBeforeExpired").closest(".row").hide();
            }
        });

        $("#CardSwitch").change(function (e) {
            var visible = $("#CardSwitch").is(":checked");
            if (visible) {
                $("#ChangeCardAdvanceDay").closest(".row").show();
            }
            else {
                $("#ChangeCardAdvanceDay").closest(".row").hide();
            }
        });

        var inputFlag = true;
        $('#SubTitle').on('compositionstart', function () {
            inputFlag = false;
        });
        $('#SubTitle').on('compositionend', function () {
            inputFlag = true;
        });

        $("#SubTitle").on("input", function (e) {
            var $that = $(this);
            var limitLen = $that.attr("maxcodelength")                      //定义所需字节数
            $that.attr('maxlength', limitLen);
            setTimeout(function () {
                if (inputFlag) {
                    $that[0].value = MpTools.autoMatchInput(limitLen, $that.val());
                    //$that.attr('maxlength', limitLen);
                }
            }, 0);
        });

        //提示
        $("p.frm_tips").hover(function () {
            $(this).siblings("a.frm_tips").show();
        }, function () {
            $(this).siblings("a.frm_tips").hide();
        });
    }

    //提交前的数据校验
    var validEx = function (formJson) {
        var flag = false;
        var err = "";
        if (!formJson.Title || formJson.Title.length > 8) {
            err = "请输入付费会员名称，最多8个字!";
        }
        if (!formJson.SubTitle || !MpTools.validChinLength(8, formJson.SubTitle)) {
            err = "请输入付费会员简称，最多4个字!";
        }
        else if (formJson.DescType != 1 && formJson.DescType != 2) {
            err = "请选择未开通用户跳转链接类别！";
        }
        else if (formJson.DescType == 2 && (!formJson.DescUrl || formJson.DescUrl.length > 200)) {
            err = "您选择的是“自定义链接”，请输入链接地址，最多200个字符！";
        }
        else if (formJson.DescType == 2 && !Tools.isURL(formJson.DescUrl)) {
            err = "您输入的“自定义链接地址”是 无效的URL，请重新输入";
        }
        else if (!formJson.Desc || formJson.Desc.length > 15) {
            err = "请输入付费会员宣传文案，最多15个字!";
        }
        else if (!formJson.EnabledPhoto || !formJson.DisabledPhoto) {
            err = "请上传付费会员图标!";
        }
        else if (!formJson.Label || !formJson.Label) {
            err = "请上传付费会员标签";
        }
        else if (formJson.RebuyDayBeforeExpired <= 0 || formJson.RebuyDayBeforeExpired > 9999) {
            err = "续费时间 填写有误！请输入正整数，不超过9999";
        }
        //等于0时，表示不限制
        else if (formJson.CardSwitch && (formJson.ChangeCardAdvanceDay < 0 || formJson.ChangeCardAdvanceDay > 9999)) {
            err = "变更卡级时间 填写有误！请输入正整数，不超过9999";
        }
        else {
            flag = true;
        }

        if (!flag) {
            App.showTips(err);
        }

        return flag;
    }

    //绑定 未开通用户跳转链接类别 change事件
    var descTypeClick = function () {
        $(document).delegate("input[name='descType']", 'change', function () {
            var descType = parseInt($(this).val());
            //付费会员首页
            if (descType == 1) {
                $("#DescUrl").hide();
            }
            else if (descType == 2) { //自定义链接
                $("#DescUrl").show();
            }
        });
    }

    return {
        init: function () {
            handleForm();
            //绑定 未开通用户跳转链接类别 点击事件
            descTypeClick();
            //绑定退款审核开关值变更事件
            $(document).delegate("#IsRefundAudit", "change", refundAuditChange);
        },
    };
}();