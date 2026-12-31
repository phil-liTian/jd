var List = function () {

    /* 检查券码 */
    var checkCoupon = function () {
        FilData("", "", 1);
        if (vcodeCommon.formatRestore($("#txt_CheckVCode").val()) == "") {
            $("#downloadDiv").hide();
            ShowErrMess("请输入券码", true);
            return;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.mallId = $("#mallID").val();
        postData.vcode = vcodeCommon.formatRestore($("#txt_CheckVCode").val());

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/coupon/Cancellation/CheckCoupon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1 || res.code == 1) {
                    FilData(res.data, res.optime, 2);
                    //searchCancelList(1);
                } else {
                    $("#cancelDiv").hide();
                    $("#downloadDiv").hide();

                    ShowErrMess(res.Message || res.message, true);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    /* 填充数据 */
    var FilData = function (item, optime, state) {
        if (state == 1) {
            $("#hidVCode").val("");
            $("#hidUserID").val(0);
            $("#lblCVIName").html("");
            $("#lblOperatorTime").html("");
            $("#lblNickName").html("");
            $("#lblMobile").html("");
            $("#lblMallOrShop").html("");
            $("#lbloperatorName").html("");
            $("#cancelDiv").hide();
            $("#txt_ResetDesc").val("");
        } else {
            $("#hidVCode").val(item.VCode);
            $("#hidUserID").val(item.UserID);
            $("#lblCVIName").html(item.Name);
            $("#lblOperatorTime").html(item.OperatorTime);
            $("#lblNickName").html(item.NickName);
            $("#lblMobile").html(item.Mobile);
            if (item.Verification == 2) {
                $("#lblMallOrShop").html("项目");
                $("#lbloperatorName").html(item.OperatorMallName);
            } else if (item.Verification == 3) {
                $("#lblMallOrShop").html("商家");
                $("#lbloperatorName").html(item.OperatorShopName);
            }
            $("#cancelDiv").show();
        }
    }
    /* 退券 */
    var RevokeCoupon = function () {
        //获取选择的原因集合
        var chk_value = [];
        $('input[name="CancelTypeList"]:checked').each(function () {
            chk_value.push(Number($(this).val()));
        });

        if (chk_value.length < 1) {
            ShowErrMess("请选择撤销原因", true);
            return;
        }
        if (chk_value.length == 1 && chk_value[0] == 1) {
            var desc = $("#txt_ResetDesc").val().replace(/\s/g, "");
            if (desc == "") {
                ShowErrMess("请填写撤销原因", true);
                return;
            }
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.MallID = $("#mallID").val();
        postData.UserID = $("#hidUserID").val();
        postData.VCode = $("#hidVCode").val();


        postData.CancelTypeList = chk_value;
        postData.CancelDesc = $("#txt_ResetDesc").val();
        $.ajax({
            type: "POST",
            data:JSON.stringify(postData) ,
            contentType: "application/json",
            dataType: "json",
            url: "/api/coupon/Cancellation/ResetCoupon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.code == 1) {
                    FilData("", "", 1);
                    ShowErrMess("撤销核销成功，该券将于2小时内退回券包。", true);
                } else {
                    ShowErrMess(res.Message, true);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //初始化方法
    var handForm = function (obj) {
        var _that = obj;
        $('#txt_ChangeTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        //check券是否已经核销
        $("#btnCheck").click(function () {
            checkCoupon();
        });

        //退券
        $("#btnCancelRecord").click(function () {
            RevokeCoupon();
        });

        //券码输入
        $("#txt_CheckVCode").bind('input propertychange', function () {
            $(this).val(vcodeCommon.format($(this).val(), ' '));
        });

    }

    return {
        init: function () {
            handForm(this);
        }
    }
}();