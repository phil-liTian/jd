var AddComment = function () {
    var form = $('#formComment');

    var falg = true;

    var Initial = function () {

        $("#ShopID").change(function () {

            if ($(this).val() > 0) {
                var $shopinfo = $("#ShopID").find("option:selected");

                $('#shopInfo').show();
                var logo = $shopinfo.data('logo');

                if (logo != null && logo != "") {
                    $("#ShopLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(logo, 100, 1));
                    $("#ShopLogo").data('src', logo);
                } else {
                    $("#ShopLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_100x1_3_0_0.jpg");
                }

            } else {
                $('#shopInfo').hide();
                $("#ShopLogo").data('url', "");
            }
        });


        App.uploadifive("sharePictureUploadify", "上传", 56, 25, "divQueueForUploadifySharePicture", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) {
                            window.alert("请上传方形比例的图片");
                            return false;
                        }
                        $("#UserAvatar_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#UserAvatar").val(App.img_folder + "/" + resJSON.filePath);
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

    var saveComment = function () {
        if ($("#ShopID").val() == 0) {
            App.showTips("请选择商户名称");
            return false;
        }
        if ($("#UserAvatar").val() == "") {
            App.showTips("请输入用户头像");
            return false;
        }
        if ($("#Content").val() == "") {
            App.showTips("请输入评论内容");
            return false;
        }

        var data = form.serializeObject();
        data.ShopName = $("#ShopID").find("option:selected").text();

        var postData = {
            postData: JSON.stringify(data)
        };

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            url: "/ShopComment/SaveComment",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('保存成功', 1500, function () {
                        setTimeout(function () {
                            window.location.href = "/ShopComment/List?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                            //location.href = "/ShopComment/AddComment?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');

                        }, 500);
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

    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto,
        saveComment: saveComment,

    };

}();