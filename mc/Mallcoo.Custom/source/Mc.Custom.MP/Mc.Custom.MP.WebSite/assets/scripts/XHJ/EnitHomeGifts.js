var Edit = function () {
    let InitSwitchInput = function (selecter, onSwitchChange) {
        $(selecter).bootstrapSwitch({
            onSwitchChange: function (event, state) {
                $(this).data("val", state)
                onSwitchChange(event, state)
            }
        });
    }
    function ChangeSelect(then) {
        let val = $(then).val()
        if (val != 0) {
            selectGift(then)
        } else {
            $("[name='Points']").val(0)
        }
    }

    var typeChange = function (then) {
        ChangeSelect(then);
    }

    var handleForm = function () {
        App.uploadifive("imgActivityUploadify", "上传", 56, 25, "divActivityUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    if (fileType != "png" && fileType != "jpg") //png、jpg、jpeg
                    {
                        window.alert("请选择PNG/JPG格式的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "_330x330_0." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 330 || ph != 330) {
                            window.alert("请上传330*330的图片");
                            return false;
                        }
                        $("#imgActivityPicture").attr("src", upUrl);
                        $("#imgActivityPicture").data("srcdata", App.img_folder + "/" + resJSON.filePath);
                        $("#Img").val(App.img_folder + "/" + resJSON.filePath)
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        InitSwitchInput("#IsRedictUrl", function (event, state) {
            if (state) {
                $(".gotoUrl").removeClass("hide")
                $(".gotoMiniApp").addClass("hide")
            } else {
                $(".gotoUrl").addClass("hide")
                $(".gotoMiniApp").removeClass("hide")
            }
        })
        $("#btnSave").click(function () {
            Save()
        });





    }
    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }

    var validateData = function (postjson) {
        if (isNullOrEmpty(postjson.Type) && (postjson.Type != 1 || postjson.Type != 0)) {
            App.showTips('类型错误!');
            return false;
        }
        if (isNullOrEmpty(postjson.Title)) {
            App.showTips('标题不能为空');
            return false;
        }
        if (isNullOrEmpty(postjson.Img)) {
            App.showTips('图片不能为空!');
            return false;
        }
        if (postjson.IsRedictUrl == true) {
            if (isNullOrEmpty(postjson.Url)) {
                App.showTips('链接地址不能为空!');
                return false;
            }
        } else {
            if (isNullOrEmpty(postjson.AppId)) {
                App.showTips('小程序ID不能为空!');
                return false;
            }
            if (isNullOrEmpty(postjson.Path)) {
                App.showTips('小程序路径不能为空!');
                return false;
            }
        }
        if (isNullOrEmpty(postjson.weight)) {
            App.showTips('权重不能为空!');
            return false;
        }
        return true;
    }

    var Save = function (then) {

        var form = $('#formData');
        var formData = form.serializeObject();
        formData.IsRedictUrl = $("#IsRedictUrl").data("val")
        console.info(formData)
        if (validateData(formData)) {
                var pageContent = $('#list').closest('.portlet');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: formData,
                    url: "/XHJ/SaveHomeGifts",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success) {
                            App.showTips("保存成功", 500, function () {
                                location.href = "/XHJ/HomeGiftsIndex?mallID=" + Menu.mallID+"&groupID=6"
                            });
                        } else {
                            App.showTips(res.err);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试!');
                    }
                });
        }
    }

    var selectGift = function (obj) {
        $gift_inner = obj
        var pageContent = $(document);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Edit.siteDomain_Gift + "GiftPop/PopList?mallId=" + Menu.mallID,
            success: function (res) {
                $("#divShowGiftList").html(res);
                $("#divShowGift").modal("show")
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    var doSelectGift = function () {
        var selectGift = confirmGiftOn();
        if (!selectGift) {
            return
        }
        $("[name='Title']").val(selectGift.Name)
        let imgarry = []
        let image = "";
        if (isNullOrEmpty(selectGift.Thumbnail)) {
            imgarry = selectGift.Photo.split(".")
            image = selectGift.Photo
        }
        else {
            imgarry = selectGift.Thumbnail.split(".")
            image = selectGift.Thumbnail
        }
        $("#imgActivityPicture").attr("src", Edit.defaultImgBasePath + (imgarry[0].replace(/\//g, "").replace("sp_mall", "sp_mall/")) + "_330x330_0." + imgarry[1])
        $("#Img").val( image)
        $("[name='Points']").val(selectGift.Bonus)
        $("[name='Url']").val(Edit.giftUrl.replace("{giftid}", selectGift.ID))
        $('#IsRedictUrl').bootstrapSwitch('state', true)
        $("#divShowGift").modal('hide')
    }

    var hidderGift = function () {
        $($gift_inner).find("[value='0']").attr("selected", true)
        ChangeSelect($gift_inner)
        $("#divShowGift").modal('hide')
    }

    var ChangeGift = function (then) {
        if ($(then).parents("tr").find("select").val() == 1) {
            selectGift($(then).parents("tr").find("select"))
        }
    }



    return {
        init: function () {
            handleForm();
        },
        typeChange: typeChange,
        doSelectGift: doSelectGift,
        hidderGift: hidderGift,
        Save: Save,
        ChangeGift: ChangeGift
    };
}();