
    $("#btnSave").click(function () {
        var postData = {
            mallID:$("#mallID").val(),
            parkingMinutes: $("#ParkingMinutes").val(),
            parkingTotalFee: $("#ParkingTotalFee").val(),
            timeConvertMoney: $("#TimeConvertMoney").val(),
            isSuccess: $("#Status").val(),
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Park/ParkDemoInfoEdit"),
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 2500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/park/ParkDemoInfoView" + location.search);
                    });
                }
                else {
                    App.showTips('保存失败，请重试!');
                }
            },
            error: function (res) {
            }
        });
    })


