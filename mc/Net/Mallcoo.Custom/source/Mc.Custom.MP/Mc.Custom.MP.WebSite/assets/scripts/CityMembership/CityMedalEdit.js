var Edit = function () {
    var form = $('#formInfo');


    var SwitchTab = function (target) {
        var refId = $(target).attr("id");
        var opid = "Div" + refId
        if ($(target).is(':checked')) {
            $("div[data-name='" + opid + "']").show();
        }
        else {
            $("div[data-name='" + opid + "']").hide();
        }
    }


    var Initial = function () {
        $('[data-toggle="tooltip"]').tooltip();

        //头图
        App.uploadifive("DImageUploadify", "上传", 56, 25, "divQueueForDImageUploadify", App.img_folder, App.UpLoadType.File, function () {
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
                        if (pw != ph) { App.showTips("请上传宽高为1:1的图片"); return false; }//160*160
                        $("#DImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#DImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //头图
        App.uploadifive("HImageUploadify", "上传", 56, 25, "divQueueForHImageUploadify", App.img_folder, App.UpLoadType.File, function () {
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
                        if (pw != ph) { App.showTips("请上传宽高为1:1的图片"); return false; }//160*160
                        $("#HImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#HImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        $("#btnPublish").click(function () {
            saveCityMedal();//保存发表
        });

    }

    var InitialForm2 = function () {
        //if ($("#Category").val() == "") {
        //    App.showTips("请选择一级分类");
        //    return false;
        //}
        //if ($("#SubCategory").val() == "") {
        //    App.showTips("请选择二级分类");
        //    return false;
        //}

        if ($("#Title").val() == "") {
            App.showTips("请填写勋章标题");
            return false;
        }

        if ($("#DImage").val() == "") {
            App.showTips("请上传勋章默认图片");
            return false;
        }

        if ($("#HImage").val() == "") {
            App.showTips("请上传勋章高亮图片");
            return false;
        }

        if ($("#CityMedalRefID").val() == "") {
            App.showTips("请输入城市勋章外部编号");
            return false;
        }

        var v_Rank = $("#Rank").val()
        if (v_Rank == "") {
            App.showTips("请填写排序权重");
            return false;
        }
        if (v_Rank.length > 6) {
            App.showTips("请填写排序权重");
            return false;
        }
        if (!Tools.CheckInt(v_Rank)) {
            App.showTips("请填写正整数字");
            return false;
        }

        return true;
    }

    var saveCityMedal = function (status) {

        //验证
        if (!InitialForm2()) {
            return false;
        }
        if (form.validate().form()) {

            var formData = form.serializeObject();

            // 奖励积分
            formData.IsJumpApplet = formData.IsJumpApplet == "on";
            if (formData.IsJumpApplet) {
                if ($("#AppID").val() == "") {
                    App.showTips("请填写第三方小程序APPID");
                    return false;
                }
                //if ($("#Path").val() == "") {
                //    App.showTips("请填写第三方小程序路径");
                //    return false;
                //}
                //if ($("#ExtraData").val() == "") {
                //    App.showTips("请填写第三方小程序参数");
                //    return false;
                //}
            }
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            //var postData = {
            //    postData: JSON.stringify(data)
            //};


            $.ajax({
                url: "/CityMembership/SaveCityMedal",
                type: "POST",
                data: formData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('保存成功', 1500, function () {
                            window.location.href = "/CityMembership/CityMedalList/?mallID=" + $("#MallID").val() + "&groupID=6";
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

        }

    }

    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    }

    var ConfirmClose = function () {
        location.href = "/CityMembership/CityMedalList?mallID=" + Menu.mallID + "&groupID=6";

    }


    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto,
        SwitchTab:SwitchTab,
        ConfirmClose: ConfirmClose,
    }
}();
