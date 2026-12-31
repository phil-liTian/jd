var PlateNoConfig = function () {

    var saveConfig = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            bindCarNumber: $("#bindNum").val(),
            numberLimited: $("#NumberLimited").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManage/PlateNoConfigEdit"),
            success: function (res) {
                if (res.success) {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/PlateNoManage/PlateNoView" + location.search);
                    });
                } else {
                    App.showTips(String.format('保存失败:{0}'), res.err);
                }

            },
            error: function (res) {
                App.showTips('保存失败，请重试!');
            }
        });
    }

    var handle = function () {
        $("#btnSave").click(function () {
            saveConfig();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
        },

        saveConfig: saveConfig,
        //,showModal: showModal
    };

}();