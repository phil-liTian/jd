var InvoiceVerify = function () {

    //活动验证
    var doVerify = function () {

        if ($("#VCode").val() == "") {
            App.showTips("请输入验证码!");
            $("#VCode").focus();
        }
        else {

            postData = {
                mallID: $("#MallID").val(),
                vcode: $("#VCode").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/DoInvoiceVerify"),
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            showSuccessInfo(res);
                            $("#VCode").focus();
                            $("#VCode").val("");
                        } else {
                            App.showTips(res.err, 2500);
                            $("#VCode").focus();
                            $("#VCode").val("");
                        }
                    }
                },
                error: function (res) {
                    App.showTips("验证失败，请重试!", 2500);
                    $("#VCode").focus();
                    $("#VCode").val("");
                }
            });
        }
    }

    //验证成功后弹出
    var showSuccessInfo = function (res) {
        var invoice = res.invoice;
        var msg = "<p>验证成功！</p>";

        msg += "<p>验证码：" + invoice.VCode + "</p>";
        msg += "<p>停车费：" + invoice.Price + "</p>";
        msg += "<p>车牌号：" + invoice.PlateNo + "</p>";
        msg += "<p>停车位编号：" + invoice.ParkingNum + "</p>";
        msg += "<p>停车场名称：" + invoice.ParkName + "</p>";

        $("#divMsg").html(msg);
        $('#divConfirm').modal('show');
    }

    var handleEdit = function () {

        //验证相关
        $('#VCode').focus();

        $('html').click(function () {
            $('#VCode').focus();
            $('#divConfirm').modal('hide');
        });

        $('html').keydown(function () {
            $('#VCode').focus();
            $('#divConfirm').modal('hide');
        });

        $('#VCode').keypress(function (e) {
            if (e.which == 13) {
                doVerify();
            }
        });

        $('#btnSave').click(function () {
            doVerify();
        });

    }

    return {
        init: function () {
            handleEdit();
        },
        showSuccessInfo: showSuccessInfo
    };

}();