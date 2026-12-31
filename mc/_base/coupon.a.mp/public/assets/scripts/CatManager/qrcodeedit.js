var QRCodeList = function () {

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    var QrCodeDaysSave = function () {

        if ($("#txtQrCodeDays").val() == "") {
            alert("请输入长效二维码有效天数");
            return;
        }

        if (Number($("#txtQrCodeDays").val()) > 30) {
            alert("长效二维码有效天数不能大于30天");
            return;
        }

        var pageContent = $('#divFoot');
        App.blockUI(pageContent, false);

        var rqData = {
            mallId: $("#hidMallID").val(),
            days: $("#txtQrCodeDays").val()
        };


        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CatSendVoucher/QrCodeDaysPost",
            success: function (res) {
                if (res != null && res != "") {
                    alert("保存成功！");
                    window.location.href = '/CatSendVoucher/List?__its=1&groupID=1&mallId=' + $("#hidMallID").val();
                } else {
                }
            },
            error: function (res) {
            }
        });
    }

    ///返回
    var backUrl=function()
    {
        window.location.href = '/CatSendVoucher/List?__its=1&groupID=1&mallId=' + $("#hidMallID").val();
    }

    return {
        init: function () {
            /* 保存 */
            $("#btn_Save").click(function () {
                QrCodeDaysSave();
            });
            /* 返回 */
            $("#btn_Reset").click(function () {
                backUrl();
            });
            window.PositiveInteger = PositiveInteger;
        }
    }
}();