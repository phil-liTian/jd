
   $(document).delegate("#btnSave", "click", function () {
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
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ParkDemoInfoEdit"),
            success: function (res) {
                if (res) {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 2500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/ParkDemoInfoView" + location.search);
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


