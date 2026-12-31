var Edit = function () {
    var _id = $("#ID").val();
    var _mallID = $("#MallID").val();



    var handleEdit = function () {
        handleUploadify();

        $("#btnSave").live('click', doEdit);
    }

    //处理上传
    var handleUploadify = function () {

        App.uploadifive("photoUploadify", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $('#SourceUrl').val(App.img_folder + "/" + resJSON.filePath);
                        $('#img_SourceUrl').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var doEdit = function () {
        var isPosting = true;
        $("#btnSave").attr("disabled", "disabled").text("数据提交中...");

        var postData = "ID=" + _id + "&MallID=" + _mallID
            + "&type=" + $("#Type").val()
            + "&Title=" + encodeURIComponent($("#Title").val())
            + "&SourceUrl=" + encodeURIComponent($("#SourceUrl").val());

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Weixin/WeixinMaterialDoEdit",
            success: function (res) {
                if (res.success) {
                    App.showTips("保存成功", 2000, function () {
                        parent.window.location.reload();
                    });
                }
                else {
                    App.showTips(res.err, 5000);
                }

                isPosting = false;
                $("#btnSave").removeAttr("disabled").text("保存");
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');

                isPosting = false;
                $("#btnSave").removeAttr("disabled").text("保存");
            }
        });
    }


    return {
        init: function () {
            handleEdit();
        },

    };
}();