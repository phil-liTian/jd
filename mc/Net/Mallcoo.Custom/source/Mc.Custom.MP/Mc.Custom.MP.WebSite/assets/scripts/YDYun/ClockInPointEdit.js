var Edit = function () {

    var handleForm = function () {
        $("#btnSave").click(function () {
            // 保存
            var data = $("#formInfo").serializeObject();

            if (data.PresentExp <= 0) {
                App.showTips("赠送积分需大于零");
                return false;
            }
            if (data.Description == "") {
                App.showTips("请输入打卡成功描述");
                return false;
            }
            if (data.ReDescription == "") {
                App.showTips("请输入重复打卡描述");
                return false;
            }
            data.Description = window.filterXSSVal(data.Description);
            data.ReDescription = window.filterXSSVal(data.ReDescription);
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            var postData = {
                postData: JSON.stringify(data)
            };

            $.ajax({
                url: "/YDYun/SaveClockInPoint",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            setTimeout(function () { window.location.href = "/YDYun/ClockInList?mallID=" + $("#MallID").val() + "&groupID=6"; }, 500);
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        });
    }
    var Preview = function (oid) {
        $("#divShow_mobilebox").modal("show").find(".mp-inner").html($("#" + oid).val());
    }

    var xhEditor = function () {
        //初始化
        $('#Description').xheditor({
            tools: 'skin1',
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        $('#ReDescription').xheditor({
            tools: 'skin1',
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }


    var handleUploadify = function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的礼品图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 690) {
                            window.alert("请上传宽度为690px的图片");
                            return false;
                        }
                        if (ph != 240) {
                            window.alert("请上传宽度为240px的图片");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#ADImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var delPhoto = function () {
        $("#imgLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#ADImage").val("");
    }
    return {
        init: function () {
            handleUploadify();
            handleForm();
            xhEditor();

        },
        Preview: Preview,
        delPhoto: delPhoto

    };
}();