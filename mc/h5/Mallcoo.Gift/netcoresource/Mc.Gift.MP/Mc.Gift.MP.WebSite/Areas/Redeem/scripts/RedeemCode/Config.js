var config = function () {
    var form = $('#formInfo');
    var init = function () {
        //初始化上传图片
        App.uploadifive("PhotoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "gif" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG、GIF格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (ph < 320) {
                        //    window.alert("请上传最小宽度为320px的礼品图片");
                        //    return false;
                        //}
                        //if (pw / ph != 75 / 32) {
                        //    window.alert("请上传宽、高比为75:32的礼品图片");
                        //    return false;
                        //}
                        $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        xhEditor();
        $("#btnSave").click(function () {

            save();
        })
    }
    var copyPageUrl = function () {
        var Url2 = document.getElementById("PageUrl");//获取文本框id

        Url2.select(); // 选择对象用户定义的代码区域

        document.execCommand("Copy"); //原生copy方法执行浏览器复制命令

        alert("活动地址复制成功"); //弹窗
    }
    //初始化
    var xhEditor = function () {
        //初始化
        $('#ExchangeNotes').xheditor({
            tools: 'skin1',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }
    //删除图片
    var delPhoto = function () {
        $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultsrc"));
        $("#Photo").val("");
    }
    //保存
    var save = function () {
        App.blockUI(form, false);
        var data = form.serializeObject();
        var exchangeNotes = data.ExchangeNotes;
        delete data.ExchangeNotes;
        data.ExchangeRate = {};
        var postData = {
            Photo: data.Photo,
            ExchangeNotes: exchangeNotes,
            MallID: data.MallID,
            ID: data.ID
        };
        $.ajax({
            url: "/Redeem/RedeemCode/SaveConfig",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(form);
                if (res.success) {
                    App.showTips('操作成功', 1000, function () {
                        location.reload()
                    });
                }
                else {
                    App.showTips('操作失败');
                }
            },
            error: function () {
                App.unblockUI(form);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    return {
        init: init,
        copyPageUrl: copyPageUrl,
        delPhoto: delPhoto,
        save:save
    };
}();