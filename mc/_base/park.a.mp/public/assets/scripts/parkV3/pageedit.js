var pageEdit = (function () {

    //加载上传图片信息(logo)
    var handleLogo = function () {
        var folder = "mc";
        App.uploadifive("ButtonIconUploadify_logo", "上传", 56, 25, "divQueueForUploadify_logo", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        console.log(pw, ph);
                        if (pw != 750 || ph != 340) {
                            alert("您上传的图片为" + pw + "px*" + ph + "px，请上传750px*340px图片");
                        }
                        else {
                            $("#imgButtonIcon_logo").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                            $("#ButtonIcon_logo").val(folder + "/" + resJSON.filePath);
                        }
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    };

    // 富文本编辑器初始化
    var InitTxtArticle = function () {
        $('#PayDesc').xheditor({
            tools: 'customize',
            width: '720px',
            height: '380px',
            loadCSS: Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!" + Menu.$SiteDomain_Res + "/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    };

    var handleEdit = function () {
        //log
        handleLogo();
        $('#btnRemoveButtonIcon_logo').click(function () {
            $("#imgButtonIcon_logo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
            $("#ButtonIcon_logo").val('');
        });

        // 保存数据
        $("#btnSave").click(function () {

        });

        // 取消数据
        $("#btnClear").click(function () {

        });
    };

    return {
        init: function () {
            handleEdit();
            InitTxtArticle();
        },
    };
})();