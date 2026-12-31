var Edit = function () {
    var form = $('#formMedal');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var formData = form.serializeObject();

            if ($("#CardLevel").val() == "") {
                App.showTips("请选择所属等级");
                return false;
            }
            if ($("#Title").val() == "") {
                App.showTips("请填写权益标题");
                return false;
            }
            if ($("#Image").val() == "") {
                App.showTips("请上传权益图标");
                return false;
            }
            formData.IsShop = formData.IsShop == "on";

            var pageContent = $('form');
            App.blockUI(pageContent, false);


            var postData = {
                formData: JSON.stringify(formData),
                cardListStr: $("#CardList").val()
            };

            debugger;
            $.ajax({
                type: "POST",
                data: postData,
                url: "/XHJ/SaveRights",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/XHJ/MemberCardRights?mallID=" + $("#mallID").val() + "&groupID=6";
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    }
    var SwitchTab = function (target) {
        //var refId = $(target).attr("id");
        //var opid = "Div" + refId
        debugger;
        if ($(target).is(':checked')) {
            //$("div[data-name='" + opid + "']").show();
            $("#IsShop").val('on');
        }
        else {
            //$("div[data-name='" + opid + "']").hide();
            $("#IsShop").val('off');
        }
    }

    var ConfirmClose = function () {
        if (confirm("是否放弃编辑返回列表页？")) {
            location.href = "/XHJ/MemberCardRights?mallID=" + Menu.mallID + "&groupID=6";
        }
    }


    var handleEdit = function () {

        App.uploadifive("ListLogoUploadify", "上传", 56, 25, "divQueueForUploadifyListImg", App.img_folder, App.UpLoadType.File, function () {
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
                        $("#Image_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Image").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        $('#btnSave').click(function () {
           // postData();
            
            $.ajax({
                type: "POST",
                data: { mallID: Menu.mallID, cardLevel: $("#CardLevel").val(), id: $("#id").val()},
                url: "/XHJ/IsHasShopList",
                success: function (res) {
                    if (res.success) {
                        debugger;
                        if ($("#IsShop").is(':checked')) {
                            App.showTips("当前卡级已有商户礼遇，同一卡级只能存在一条商户礼遇!");
                            return false;
                        }
                        else {
                            postData();
                        }
                    }
                    else {
                        postData();
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });


        });
    }

    return {
        init: function () {
            handleEdit();
        },
        delPhoto: delPhoto,
        SwitchTab: SwitchTab,
        ConfirmClose: ConfirmClose,
    };
}();
