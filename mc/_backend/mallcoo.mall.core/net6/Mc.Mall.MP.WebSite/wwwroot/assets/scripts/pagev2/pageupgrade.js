var PageUpGrade = function () {

    /* 升级提示 */
    var upGrade = function () {
        $("#btnSureUpGrade").attr("disabled", true);
        var postData = {
            MallID: $("#hidMallID").val()
        };
        $("#divUpGradeDiv").modal('hide');
        $("#divUpGradeTipsDiv").modal('show');
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/UpGrade",
            success: function (res) {
                $("#divUpGradeTipsDiv").modal('hide');
                if (res.success) {
                    App.showTips('升级成功！');
                    setTimeout(function () {
                        window.location.href = "/PageV2/PageList?mallId=" + $("#hidMallID").val() + "&groupID=7";
                    }, 2000)
                }
                else {
                    App.showTips('升级失败，请稍后重试！');
                    $("#btnCopyIndexPage").attr("disabled", false);
                }
            },
            error: function (res) {
                $("#divUpGradeTipsDiv").modal('hide');
                App.showTips('操作失败，请稍后重试！');
                $("#btnCopyIndexPage").attr("disabled", false);
            },
        });
    };

    /* 初始化  */
    var handForm = function () {

        $("#btnUpGrade").click(function () {
            $("#divUpGradeDiv").modal('show');
        })

        $("#btnSureUpGrade").click(function () {
            upGrade();
        })
    }

    return {
        init: function () {
            handForm();
        }
    }
}();