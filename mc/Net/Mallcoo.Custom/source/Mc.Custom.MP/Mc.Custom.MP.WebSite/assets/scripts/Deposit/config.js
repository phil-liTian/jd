var Config = function () {
    var form = $('#formConfig');

    var Initial = function () {

        $("#TelType").change(function () {
            if ($(this).val() == 1) {
                $("#TelNumber").attr("style", "display:inline-block;display:none;");
                $("#PhoneNumber").show();
                $("#Code").val('');
                $("#CodeNumber").val('');
            } else {
                $("#TelNumber").attr("style", "display:inline-block;");
                $("#PhoneNumber").hide();
                $("#PhoneNumber").val('');
            }
        });

        $('#Description').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: '720px',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            height: '380px',
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        $('#Agreement').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: '720px',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            height: '380px',
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        App.uploadifive("sharePictureUploadify", "上传", 56, 25, "divQueueForUploadifySharePicture", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 710) {
                            window.alert("请上传宽度为710px的图片");
                            return false;
                        }
                        if (ph != 420) {
                            window.alert("请上传高度为420px的图片");
                            return false;
                        }
                        $("#CardImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#CardImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    };
    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    };
    var saveConfig = function (d) {
        var telType = $("#TelType").val();
        if(telType == 1){
            if ($("#PhoneNumber").val() == "") {
                App.showTips("请输入手机号码");
                return false;
            }
            if ($("#PhoneNumber").val().length != 11) {
                App.showTips("请输入11位手机号码");
                return false;
            }
        } else {
            if ($("#Code").val() == "" || $("#CodeNumber").val() == "") {
                App.showTips("请输入固定电话号码");
                return false;
            }
        }


        if ($("#Description").val() == "") {
            App.showTips("请输入储值卡使用说明");
            return false;
        }
        if ($("#Agreement").val() == "") {
            App.showTips("请输入储值卡开通协议");
            return false;
        }
        if ($("#CardImage").val() == "") {
            App.showTips("请上传卡样图片");
            return false;
        }

        var data = form.serializeObject();
        data.TelType = $("#TelType").val();
        data.Code = $("#Code").val();
        data.CodeNumber = $("#CodeNumber").val();
        data.PhoneNumber = $("#PhoneNumber").val();
        data.Notes = $("#Notes").val();
        data.CardImage = $("#CardImage").val();
        data.Description = window.filterXSSVal($("#Description").val());
        data.Agreement = window.filterXSSVal($("#Agreement").val());

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        var postData = {
            postData: JSON.stringify(data)
        };


        $.ajax({
            url: "/Deposit/SaveConfig",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                        if (status == 0) {
                            setTimeout(function () {
                                //window.location.href = "/Article/Edit?mallID=" + $("#MallID").val() + "&articleId=" + res.aid + "&_t=3&groupID=1";
                            }, 500);
                        }
                        else {
                           // window.location.href = "/Article/List/?mallID=" + $("#MallID").val() + "&groupID=1";
                        }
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


    };

    var reload = function () {
        window.location.reload();
    }

    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto,
        saveConfig: saveConfig,
        reload: reload,

    }
}();