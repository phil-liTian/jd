
var Edit = function () {
    var showInfo = function (readonly) {
        $("#form .form-body input[type=text],textarea").each(function () {
            var oldValue = $(this).attr("old-value") || "";
            $(this).attr("value", oldValue);

            $(this).attr("readonly", readonly);
        });
    };

    $("#btnEditInfo").click(function () {
        showInfo(false);

        if ($("#ID").val() > 0) {
            $("#AppID").attr("readonly", true);
            $("#MiniApplicationID").attr("readonly", true);
        }

        $("#btnShowOK").hide();
        $("#btnCancel").show();
        $("#btnOK").show();
        $("#divShowInfo").modal('show');
    });

    $("#btnShowInfo").click(function () {
        showInfo(true);

        $("#btnShowOK").show();
        $("#btnCancel").hide();
        $("#btnOK").hide();
        $("#divShowInfo").modal('show');
    });

    $("#btnOK").click(function () {
        var postData = $("#form").serializeObject();
        console.log(postData);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/YunShanFuAppConfig/DoEdit",
            success: function (res) {
                if (res.success) {
                    App.showTips("保存成功", 2000, function () {
                        location.reload();
                    });
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips(res.err);
            }
        });
    });


    $("#btnClear").click(function () {
        if (!confirm("确定清除？"))
            return;

        var postData = {
            mallID: $("#MallID").val(),
            ID: $("#ID").val(),
            AppID: $("#OriginAppID").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/YunShanFuAppConfig/DoDel",
            success: function (res) {
                if (res.success) {
                    App.showTips("清除成功", 2000, function () {
                        location.reload();
                    });
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips(res.err);
            }
        });
    });

    var doEdit = function () {
        var postData = $("#form").serializeObject();

        var appTypes = [];
        $("#cbAppTypes input:checkbox:checked").each(function () {
            appTypes.push(parseInt($(this).val()));
        });
        $("#cbAppTypes2 input:checkbox:checked").each(function () {
            appTypes.push(parseInt($(this).val()));
        });
        postData.AppTypes = appTypes;

        $.ajax({
            type: "POST",
            url: "/YunShanFuAppConfig/DoEdit",
            dataType: 'json',
            data: postData,
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                    if (res.success) {
                        window.location.href = "/YunShanFuAppConfig/Index";
                    }
                });
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        })
    }

    var handleEdit = function () {
        $("#btnSave").click(function () {
            doEdit();
        });

    };

    return {
        init: function () {
            handleEdit();
        },
    }
}();