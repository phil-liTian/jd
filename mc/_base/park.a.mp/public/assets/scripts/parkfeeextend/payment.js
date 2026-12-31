var Payment = function () {
    var postData = null;
    var getFeePostData = null;
    //submit后弹出  
    //type 0:点击提交后，校验总停车费用有变动时，弹窗提示
    //type 1:点击提交后，校验正常时，弹窗提示
    var showMessage = function (type, res) {
        $("#divMessage").html("");
        var msg = "<div id='divMsg' class='modal-body'>";
        switch (type) {
            case 0:
                msg += "<input id='rtotalFee' hidden='hidden' value='" + res.parkingTotalFee + "'>";
                msg += "<p style='color:#ff0000;font-weight:bold;font-size:15px;margin-left:18px'>总停车费有变动</p>";
                msg += "<p style='margin-left:20px;'>当前总停车费：" + res.parkingTotalFee / 100.0 + "元</p>";
                msg += "<p style='margin-left:20px;'>当前应付车费：" + res.needPayAmount / 100.0 + "元</p></div>";
                msg += "<div class='modal-footer'><button type='button' class='btn green' id='btnPay'>确认支付</button>";
                msg += "<button type='button' data-dismiss='modal' class='btn green' id=''>返回</button></div>";
                break;
            case 1:
                msg += "<p style='color:#ff0000;font-weight:bold;font-size:15px;margin-left:18px'>" + res.err + "</p><div>";
                msg += "<div class='modal-footer'><button type='button' data-dismiss='modal' class='btn green' id='btnOK'>确定</button></div>";
                break;
            default:
        }
        $("#divMessage").html(msg);
        $("#divConfirm").modal('show');
    }

    //车牌验证失败后弹出
    var showErrorInfo = function (e, err) {
        $("#divMessage").html("");
        var msg = "<div id='divMsg' class='modal-body'><p style='color:#ff0000;font-weight:bold;font-size:15px;margin-left:18px'>" + err + "</p>";
        msg += "<div class='form-group'><label class='col-md-2 control-label'>车牌号：</label><div class='col-md-9'>";
        msg += "<input value='" + e + "' id='resetPlateNo' name='PlateNo' type='text' placeholder='请输入车牌号' class='form-control'></div></div></div>";
        msg += "<div class='modal-footer'>";
        msg += "<button type='button' class='btn green' id='btnConfirm'>重新查询</button>";
        msg += "<button type='button' data-dismiss='modal' class='btn green' id=''>返回</button></div>";
        $("#divMessage").html(msg);
        $("#divConfirm").modal('show');
    }

    //会员权益验证后弹出
    var showErrorInfo2 = function (cardNo, mobile, err) {
        $("#divMessage").html("");
        var msg = "<div id='divMsg' class='modal-body'><p style='color:#ff0000;font-weight:bold;font-size:15px;margin-left:18px'>" + err + "</p>";
        msg += "<div><table><tr><td>会员权益：</td><td class='td-even'><input type='radio' id='radioCardNo'></td><td class='td-odd'><input value='' id='_cardNo' name='MemberRights' type='text' placeholder='会员卡号' class='form-control'></td></tr>";
        msg += "<tr><td></td><td class='td-even'><input type='radio' id='radioMobile'></td><td class='td-odd'><input value='' id='_mobile' name='MemberRights' type='text' placeholder='手机号' class='form-control'></td></tr></table></div></div>";
        msg += "<div class='modal-footer'>";
        msg += "<button type='button' class='btn green' id='btnConfirm'>重新查询</button>";
        msg += "<button type='button' data-dismiss='modal' class='btn green' id='btnSkip'>跳过</button></div>";
        msg += "<style>.modal-body .td-even{width: 30px;} .modal-body .td-odd{width: 350px;} .modal-body tr{height:40px;} .modal-body div{margin-left:20px;}</style>";
        msg += "<script>$('#_mobile').attr('readonly', 'readonly');$('#_cardNo').attr('readonly', 'readonly')</script>";
        //if (cardNo != "" && cardNo != null) {
        //    msg += "<script>$('#radioCardNo').attr('checked','checked') </script>";
        //    msg += "<script>$('#_mobile').attr('readonly', 'readonly')</script>";
        //}

        //if (mobile != "" && mobile != null) {
        //    msg += "<script>$('#radioMobile').attr('checked','checked') </script>";
        //    msg += "<script>$('#_cardNo').attr('readonly', 'readonly')</script>";
        //}

        $("#divMessage").html(msg);
        $("#divConfirm").modal('show');
    }

    //车牌验证
    var verfyPlateNo = function (plateNo) {
        var regex = /^[\u4e00-\u9fa5]{1}[A-Z_a-z]{1}[A-Z_a-z_0-9]{5}$/;
        var regex2 = /^[\u4e00-\u9fa5]{1}[A-Z_a-z]{1}[A-Z_a-z_0-9]{4}$/;
        var regex3 = /^[\u4e00-\u9fa5]{1}[A-Z_a-z]{1}[A-Z_a-z_0-9]{6}$/;
        if (plateNo[6] == '学') {
            if (regex2.test(plateNo.substring(0, 6))) {
                $("#plateNo").val(plateNo);
                return true;
            }
            else {
                showErrorInfo(plateNo, "车牌号 填写错误");
                return false;
            }
        } else {
            if ((regex.test(plateNo) && plateNo.length == 7) || (regex3.test(plateNo) && plateNo.length == 8)) {
                $("#plateNo").val(plateNo);
                return true;
            }
            else {
                showErrorInfo(plateNo, "车牌号 填写错误");
                return false;
            }
        }
    }

    //会员卡号验证
    var cardNo = function (cardNo) {
        if (cardNo.length > 0 || cardNo != "") {
            $("#cardNo").val(cardNo);
            $("#radCardNo").attr("checked", 'checked');
            return true;
        }
        else {
            showErrorInfo2(cardNo, "", "会员卡号/手机号 填写错误");
            return false;
        }
    }

    //手机号验证
    var mobile = function (mobile) {
        if ((/^1\d{10}$/.test(mobile))) {
            $("#mobile").val(mobile);
            $("#radMobile").attr("checked", 'checked');
            return true;
        }
        else {
            showErrorInfo2("", mobile, "会员卡号/手机号 填写错误");
            return false;
        }
    }

    //初始化
    var handle = function () {
        //支付
        $("#divList1").on('click', '#btnSubmit', function () {
            postData = {
                mallID: $("#mallID").val(),
                parkID: $("#parkID").val(),
                plateNo: $("#plateNo").val(),
                totalFee: $("#totalFee").val(),
                cardNo: $("#cardNo").val(),
                mobile: $("#mobile").val()
            };
            submit();
        });

        //车费变动后确认支付
        $("#divMessage").on('click', '#btnPay', function () {
            postData = {
                mallID: $("#mallID").val(),
                parkID: $("#parkID").val(),
                plateNo: $("#plateNo").val(),
                totalFee: $("#rtotalFee").val(),
                cardNo: $("#cardNo").val(),
                mobile: $("#mobile").val()
            };
            submit();
        });

        $("#btnSearch").click(function () {
            $("#divList1").html("");
            if (!verfyPlateNo($("#plateNo").val())) {
                return;
            }
            if ($("#uniform-radMobile span").attr("class") != "" && $("#uniform-radMobile span").attr("class") != null) {
                if (!mobile($("#mobile").val())) {
                    return;
                }
            }
            if ($("#uniform-radCardNo span").attr("class") != "" && $("#uniform-radCardNo span").attr("class") != null) {
                if (!cardNo($("#cardNo").val())) {
                    return;
                }
            }
            getFeePostData = {
                mallID: $("#mallID").val(),
                parkID: $("#parkID").val(),
                plateNo: $("#plateNo").val(),
                cardNo: $("#cardNo").val(),
                mobile: $("#mobile").val(),
            };
            getOnlineFee();
        });

        $("#divMessage").on('click', '#btnOK', function () {
            $("#divList1").html("");
            $("#plateNo").val("");
            $("#cardNo").val("");
            $("#mobile").val("");
            $("#uniform-radCardNo span").attr("class", "");
            $("#uniform-radMobile span").attr("class", "");
            $("#mobile").attr("readonly", "readonly");
            $("#cardNo").attr("readonly", "readonly");
        });

        //跳过会员权益
        $("#divMessage").on('click', '#btnSkip', function () {
            $("#cardNo").val("");
            $("#mobile").val("");
            $("#uniform-radCardNo span").attr("class", "");
            $("#uniform-radMobile span").attr("class", "");
            $("#mobile").attr("readonly", "readonly");
            $("#cardNo").attr("readonly", "readonly");
            getFeePostData = {
                mallID: $("#mallID").val(),
                parkID: $("#parkID").val(),
                plateNo: $("#plateNo").val(),
                cardNo: "",
                mobile: "",
            };
            getOnlineFee();
        });

        //车牌,会员权益 重新查询(on动态绑定)
        $("#divMessage").on('click', '#btnConfirm', function () {
            var plateNo = $("#plateNo").val();
            if ($("#resetPlateNo").length > 0) {
                if (!verfyPlateNo($("#resetPlateNo").val())) {
                    return;
                }
                plateNo = $("#resetPlateNo").val()
            }
            if ($("#radioMobile:checked").val() != null) {
                if (!mobile($("#_mobile").val())) {
                    return;
                }
            }
            if ($("#radioCardNo:checked").val() != null) {
                if (!cardNo($("#_cardNo").val())) {
                    return;
                }
            }
            getFeePostData = {
                mallID: $("#mallID").val(),
                parkID: $("#parkID").val(),
                plateNo: plateNo,
                cardNo: $("#_cardNo").val(),
                mobile: $("#_mobile").val(),
            };
            getOnlineFee();
        });

        //radio
        $("#radCardNo").click(function () {
            $("#cardNo").removeAttr("readonly");
            $("#cardNo").focus();
            $("#mobile").attr("readonly", "readonly");
            $("#mobile").val("");
        });
        $("#radMobile").click(function () {
            $("#mobile").removeAttr("readonly");
            $("#mobile").focus();
            $("#cardNo").attr("readonly", "readonly");
            $("#cardNo").val("");
        });
        $("#divMessage").on('click', '#radioCardNo', function () {
            $("#radioMobile").removeAttr("checked");
            $("#_cardNo").removeAttr("readonly");
            $("#_cardNo").focus();
            $("#_mobile").attr("readonly", "readonly");
            $("#_mobile").val("");

            $("#uniform-radCardNo span").attr("class", "checked");
            $("#uniform-radMobile span").attr("class", "");
            $("#cardNo").removeAttr("readonly");
            $("#mobile").attr("readonly", "readonly");
            $("#mobile").val("");
        });
        $("#divMessage").on('click', '#radioMobile', function () {
            $("#radioCardNo").removeAttr("checked");
            $("#_mobile").removeAttr("readonly");
            $("#_mobile").focus();
            $("#_cardNo").attr("readonly", "readonly");
            $("#_cardNo").val("");

            $("#uniform-radMobile span").attr("class", "checked");
            $("#uniform-radCardNo span").attr("class", "");
            $("#mobile").removeAttr("readonly");
            $("#cardNo").attr("readonly", "readonly");
            $("#cardNo").val("");
        });

        //input 字节限制
        $("#plateNo").keyup(function () {
            if ($(this).val().length > 8) {
                $(this).val($(this).val().substring(0, 8));
            }
        });
        $("#divMessage").on('keyup', '#resetPlateNo', function () {
            if ($(this).val().length > 8) {
                $(this).val($(this).val().substring(0, 8));
            }
        });
    }

    //提交
    var submit = function () {
        var pageContent = $('#divList1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/Payment"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        showMessage(0, res);
                    } else {
                        showMessage(1, res);
                    }
                } else {

                }
            },
            error: function (res) {
            }
        });
    }

    //获取缴费信息
    var getOnlineFee = function () {
        var pageContent = $('#divList1');
        App.blockUI(pageContent, false);


        $.ajax({
            type: "POST",
            data: getFeePostData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/PaymentServiceView"),
            success: function (res) {
                App.unblockUI(pageContent);
                //车牌号未找到
                if (res.code == 1110) {
                    showErrorInfo($("#plateNo").val(), "车牌号 未找到");
                    return false;
                }
                    //无会员权益
                else if (res.code == 403) {
                    showErrorInfo2($("#cardNo").val(), $("#mobile").val(), "会员卡号/手机号 未找到");
                    return false;
                }
                else {
                    $("#divConfirm").modal('hide');
                    if (res != null && res != "") {
                        // $('#divList1').html(res);
                        const mockData = {
                            parkFeeDetails: res.d.ParkFeeDetails,
                        };

                        // 表格模板
                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'divList1',
                            templateId: 'payment-service-view-template',
                            data: mockData,
                        });

                    } else {
                        $('#divList1').html("<h3 style='text-align:center;'>暂无查询结果</h3>");
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    return {
        init: function () {
            handle();
        },
        Payment: Payment,
    };
}();