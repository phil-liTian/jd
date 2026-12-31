var MallConfig = function () {

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    var SaveConfig = function () {
        var form = $('#formInfo');
        if ($("#txtQrCodeDays").val() == "") {
            alert("请输入长效二维码有效天数");
            return;
        }

        if (Number($("#txtQrCodeDays").val()) > 30) {
            alert("长效二维码有效天数不能大于30天");
            return;
        }

        var pageContent = $('#divFoot');

        // 表单数据
        var formData = form.serializeObject();

        //如果选择的是小程序消息，则必须要选择小程序

        if (formData.NotifyType == 1) {
            if (!formData.MiniProgrameAppId || formData.MiniProgrameAppId == 0) {
                alert("未选择小程序！");
                return false;
            }
        }

        App.blockUI(pageContent, false);
        var rqData = {
            mallId: Menu.mallID,
            days: $("#txtQrCodeDays").val(),
            formData: encodeURIComponent(JSON.stringify(formData)),
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/catcoupon/CatCoupon/MallConfigPost",
            success: function (res) {
                if (res != null && res.Code == 1) {
                    alert("保存成功！");
                    window.location.href = Menu.sitePath + '/CatCoupon/List.html?__its=1&groupID=1&mallId=' + Menu.mallID;
                } else {
                    alert(res.reason);
                    App.unblockUI(pageContent);
                    return false;
                }
            },
            error: function (res) {
            }
        });
    }

    ///返回
    var backUrl = function () {
        window.location.href = Menu.sitePath + '/CatCoupon/List.html?__its=1&groupID=1&mallId=' + Menu.mallID;
    }

    //初始化页面的一些配置
    var initPage = function (callback) {

        var rqData = {
            mallId: Menu.mallID,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/catcoupon/catcoupon/mallconfig",
            success: function (res) {
                if (res != null && res.Code == 1 && res.Data) {
                    
                    var actionsContainer = document.getElementById('MallConfig-container');
                    var template = document.getElementById('MallConfig-template').innerHTML;
                    let { FileUrl, MiniFileUrl } = res.Data.MallConfig
                    if(FileUrl) FileUrl = Menu.GetImageUrl(FileUrl, 260, 206)
                    if(MiniFileUrl) MiniFileUrl = Menu.GetImageUrl(MiniFileUrl, 260, 206)
                    actionsContainer.innerHTML = nunjucks.renderString(template, {
                        mallConfig: res.Data.MallConfig,
                        configItem: res.Data.ConfiEntity,
                        wxMiniApps: res.Data.WxMiniApps,
                        FileUrl,
                        MiniFileUrl
                    });
                }
            },
            error: function (res) {
            },
            complete() {
                //选择消息类型
                $("input.radioNotifyType").click(function () {
                    if ($(this).val() == 1) {
                        $(".h5Div").hide();
                        $(".miniDiv").show();
                    } else {
                        $(".h5Div").show();
                        $(".miniDiv").hide();
                    }
                });

                $(".radioNotifyType:checked").click();

                callback && callback();
            }
        });
    }


    //加载上传图片信息738*410
    var handleUploadifyImgMaterial = function () {
        App.uploadifive("imgMaterialUploadify1", "更换素材", 56, 25, "divQueueForUploadifyMaterial1", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 520 || ph != 416) {
                            ShowError('图片尺寸不符!');
                            return;
                        }
                        $("#imgMaterial1").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#fileUrl1").val(App.img_folder + "/" + resJSON.filePath);
                        $('#fileUrl1').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        App.uploadifive("imgMaterialUploadify2", "更换素材", 56, 25, "divQueueForUploadifyMaterial2", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 80 || ph != 80) {
                            ShowError('图片尺寸不符!');
                            return;
                        }
                        $("#imgMaterial2").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#fileUrl2").val(App.img_folder + "/" + resJSON.filePath);
                        $('#fileUrl2').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }




    return {
        init: function () {
            
            initPage(() => {
                /* 保存 */
                $("#btn_Save").click(function () {
                    SaveConfig();
                });
                /* 返回 */
                $("#btn_Reset").click(function () {
                    backUrl();
                });

                ////删除素材
                //$('.btnRemoveMaterial').click(function () {
                //    debugger;
                //    $("#fileUrl").attr("src", $("#fileUrl").attr("defaultSrc"));
                //    $("#fileUrl").val('');
                //});
                //上传图片素材
                handleUploadifyImgMaterial();
                window.PositiveInteger = PositiveInteger;
            });

        }
    }
}();