//滚动广告
function FPhoto(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var _PlatForm = $("#platForm").val();
    var _PageType = $("#pageType").val();
    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    function getCurPageItem() {
        return Edit.getCurPageItem();
    }
    var reflashLeft = function () {
        Edit.reflashLeft();
    };
    function updateWholeAttr(name, value) {

        var pageItem = getCurPageItem();
        var updated;
        $(pageItem.Attributes).each(function (index, item) {
            if (item.Name == name) {
                item.Value = value;
                updated = true;
                return;
            }
        });

        if (!updated && name) {
            if (!pageItem.Attributes) {
                pageItem.Attributes = [];
            }
            pageItem.Attributes.push({ Name: name, Value: value });
        }
    }
    var editPageItem = function () {
        $("#divFocusPhoto").find("#IsFillet").closest(".row").show();
        $("#divFocusPhoto").find("#IsStroke").closest(".row").show();
        $("#divFocusPhoto").find(".tmpl-margin-left").closest(".row").show();
        var pageItem = this.Data;
        //展现---
        $.uniform.update($("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").attr("checked", false));
        if (pageItem.FocusPhotoStyle) {
            $("#divFocusPhotoStyle [name=FocusPhotoStyle][value=" + pageItem.FocusPhotoStyle + "]").trigger("click")
            $.uniform.update($("#divFocusPhotoStyle [name=FocusPhotoStyle][value=" + pageItem.FocusPhotoStyle + "]").attr("checked", true));
        }
        $("#divVideoType").hide();
        if (pageItem.FocusPhotoStyle != 3) {
            if (pageItem.FocusPhotoStyle == 1) {
                initPhoto2(320);
            }
            else if (pageItem.FocusPhotoStyle == 2) {
                initPhoto2(440);
            }
            else if (pageItem.FocusPhotoStyle == 4) {
                initPhoto2(pageItem.DisplayHeight);
            }
            $("#videoSpan,#videoCover").closest(".row").show();
            pageItem.VideoType == 0 ? pageItem.VideoType = 2 : pageItem.VideoType;

            if (_PageType == 1 && _PlatForm == 11) {
                $("#FocusVideoDiv").hide();
                $("#FocusUploadVideo").show();

                if (pageItem.VideoType == 1) {
                    pageItem.VideoType == 2;
                    pageItem.FocusVideo = "";
                }
            } else {
                //$("#divVideoType").show();
                pageItem.VideoType == 2;
                if (pageItem.VideoType == 1) {
                    $("#FocusUploadVideo").hide();
                    $("#FocusVideoDiv").show();
                } else {
                    $("#FocusVideoDiv").hide();
                    $("#FocusUploadVideo").show();
                }
            }
            //$.uniform.update($("#divVideoType [name=FoucsVideoType]:checked").attr("checked", false));
            //$("#divVideoType [name=FoucsVideoType][value=" + pageItem.VideoType + "]").trigger("click");
            $.uniform.update($("#divVideoType [name=FoucsVideoType][value=" + pageItem.VideoType + "]").attr("checked", true));
        }
        var isBow = pageItem.IsBow || false;
        if ($("#IsBow").is(":checked") != isBow) {
            $("#IsBow").trigger("click")
        }
        if (isBow) {
            $("#divFocusPhoto").find("#IsFillet").closest(".row").hide();
            $("#divFocusPhoto").find("#IsStroke").closest(".row").hide();
            $("#divFocusPhoto").find(".tmpl-margin-left").closest(".row").hide();
        } else {
            $("#divFocusPhoto").find("#IsFillet").closest(".row").show();
            $("#divFocusPhoto").find("#IsStroke").closest(".row").show();
            $("#divFocusPhoto").find(".tmpl-margin-left").closest(".row").show();
        }
        if (pageItem.VideoType == 1) {
            $("#FocusVideoDiv").show();
            $("#FocusUploadVideo").hide();
        } else {
            $("#FocusVideoDiv").hide();
            $("#FocusUploadVideo").show();
        }



        $("#FocusVideo").val(pageItem.FocusVideo);
        $("#divFocusPhoto .tmpl-margin-left").val("0");
        if ($("#divFocusPhoto").find("#IsFillet").is(":checked")) {
            $("#divFocusPhoto").find("#IsFillet").trigger("click");
        }
        if ($("#divFocusPhoto").find("#IsStroke").is(":checked")) {
            $("#divFocusPhoto").find("#IsStroke").trigger("click");
        }
        //if (pageItem.PageType == 1 && pageItem.PlatForm == 11) {
        if (pageItem.Attributes != null) {
            for (var i = 0; i < pageItem.Attributes.length; i++) {
                var item = pageItem.Attributes[i];
                if (item.Name == "sub-border-radius") {
                    if ((item.Value != "") == (!$("#divFocusPhoto").find("#IsFillet").is(":checked"))) {
                        $("#divFocusPhoto").find("#IsFillet").trigger("click");
                    }
                } else if (item.Name == "sub-border") {
                    if ((item.Value != "") == (!$("#divFocusPhoto").find("#IsStroke").is(":checked"))) {
                        $("#divFocusPhoto").find("#IsStroke").trigger("click");
                    }
                } else if (item.Name == "padding-left") {
                    if (item.Value != "" && item.Value != null) {
                        $("#divFocusPhoto").find(".tmpl-margin-left").val(item.Value.replace("px", ""));
                    }
                }
            }

        }
        //}
        //else {
        //    $("#divFocusPhoto").find("#IsFillet").closest(".row").hide();
        //    $("#divFocusPhoto").find("#IsStroke").closest(".row").hide();
        //    $("#divFocusPhoto").find(".tmpl-margin-left").closest(".row").hide();
        //}
        GoodVideo.setVideoValue($("#focus_video"), pageItem.FocusVideo);
        GoodPhoto.setPhotoValue($("#focus_videocover"), { Photo: pageItem.VideoCover });
        //列表项
        Edit.reflashFuncItems();

    }



    //验证
    var valid = function () {
        var tips = "";
        var pageItem = this.Data;
        //样式
        if (!pageItem.FocusPhotoStyle) {
            tips = "请选择滚屏广告样式";
        }
        else if (pageItem.FocusPhotoStyle == 4 && !pageItem.DisplayHeight) {
            //高度
            tips = "请填写自定义滚屏高度";
        }
        
        //列表项
        if (pageItem.VideoType == 2) {

            if ((pageItem.FocusVideo != "" && pageItem.FocusVideo != null) && (pageItem.VideoCover == "" || pageItem.VideoCover == null)) {
                tips = "请添加滚屏视频封面";
            } else if ((pageItem.FocusVideo == "" || pageItem.FocusVideo == null) && (pageItem.VideoCover != "" && pageItem.VideoCover != null)) {
                tips = "请添加滚屏视频文件";
            }
        } 
        // 滚屏视频封面图片与视频都没有传
        if ((pageItem.FocusVideo == "" || pageItem.FocusVideo == null) && (pageItem.VideoCover == "" || pageItem.VideoCover == null)) {
            //列表项
            if (!pageItem.PhotoInfoList || pageItem.PhotoInfoList.length == 0) {
                tips = "请添加滚屏图片";
            }
        }


        if (tips) {
            App.showTips(tips);
            Edit.editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }

    var handle = function () {
        $("#divFocusPhotoStyle").change(function () {
            var focusPhoto = getCurPageItem();
            var focusPhotoStyle = $("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").val();
            if (focusPhoto.FocusPhotoStyle && focusPhotoStyle && focusPhoto.FocusPhotoStyle != focusPhotoStyle) {
                //原来有样式的情况下更换样式，确认则更换样式需重要上传图片
                var confirmOK;
                if (focusPhotoStyle == 3) {//全屏
                    confirmOK = confirm("更换样式原图片尺寸不可用，需要重新上传图片，确认更换吗？\n选择此样式时导航栏底部将改为透明以显示此组件。")
                }
                else {
                    confirmOK = confirm("更换样式原图片尺寸不可用，需要重新上传图片，确认更换吗？");
                }

                if (confirmOK) {
                    //清空图片
                    if (focusPhoto.PhotoInfoList && focusPhoto.PhotoInfoList.length > 0) {
                        $(focusPhoto.PhotoInfoList).each(function (index, item) {
                            item.Photo = "";
                        });
                    }
                    Edit.reflashFuncItems();
                    $("#divVideoType").hide();
                    if (focusPhotoStyle == 3) {

                        $("#videoSpan").closest(".row").hide();
                        $("#videoCover").closest(".row").hide();
                        $("#FocusVideo").val("");

                        focusPhoto.FocusVideo = "";
                        focusPhoto.VideoType = 2;
                        focusPhoto.VideoCover = "";
                        GoodPhoto.setPhotoValue($("#focus_videocover"), { Photo: "" });
                    } else {
                        $("#videoSpan,#videoCover").closest(".row").show();
                        var _PlatForm = $("#platForm").val();
                        var _PageType = $("#pageType").val();
                        if (_PageType == 1 && _PlatForm == 11) {
                            $("#FocusVideoDiv").hide();
                            $("#FocusUploadVideo").show();
                            focusPhoto.VideoType = 2;

                        } else {
                            $("#FocusVideoDiv").hide();
                            $("#FocusUploadVideo").show();

                            focusPhoto.VideoType = 2;
                        }
                        if (focusPhotoStyle == 1) {
                            initPhoto2(320);
                        } else if (focusPhotoStyle == 2) {
                            initPhoto2(440);
                        } else if (focusPhotoStyle == 4) {
                            initPhoto2(focusPhoto.DisplayHeight);
                        }
                    }
                    $.uniform.update($("#divVideoType [name=FoucsVideoType]:checked").attr("checked", false));
                    $("#divVideoType [name=FoucsVideoType][value=" + focusPhoto.VideoType + "]").trigger("click");
                    $.uniform.update($("#divVideoType [name=FoucsVideoType][value=" + focusPhoto.VideoType + "]").attr("checked", true));
                }
                else {//取消操作
                    MpTools.selectRadio("FocusPhotoStyle", focusPhoto.FocusPhotoStyle);
                    return;
                }
            }
            if (focusPhotoStyle == 3) {//全屏
                $("#IsBow").closest(".row").hide();
                if ($("#IsBow").is(":checked")) {
                    $("#IsBow").trigger("click")
                }
            }
            else {
                $("#IsBow").closest(".row").show();
            }

            if (focusPhotoStyle && (focusPhotoStyle != 4 || focusPhotoStyle == 4 && $("#DisplayHeight").val().length > 0)) {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", false);
            }
            else {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", true);
            }

            if (getIsChangeCurData()) {
                focusPhoto.FocusPhotoStyle = focusPhotoStyle;
                if (focusPhoto.FocusPhotoStyle == 1) {
                    focusPhoto.DisplayHeight = 320;
                }
                else if (focusPhoto.FocusPhotoStyle == 2) {
                    focusPhoto.DisplayHeight = 440;
                }
                else if (focusPhoto.FocusPhotoStyle == 3) {
                    focusPhoto.DisplayHeight = 1250;
                }
            }

            if (focusPhotoStyle == 4) {//自定义高度
                $("#DisplayHeight").closest(".row").show();
                $("#DisplayHeight").val(focusPhoto.DisplayHeight);
            }
            else {
                $("#DisplayHeight").closest(".row").hide();
            }

            reflashLeft();

            //刷新导航
            reflashLeft(5, true);
        });

        $("#DisplayHeight").keyup(function () {
            if ($("#DisplayHeight").val().length > 0) {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", false);
            }
            else {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", true);
            }

            var focusPhoto = getCurPageItem();
            focusPhoto.DisplayHeight = $("#DisplayHeight").val();
            if (focusPhoto.FocusPhotoStyle == 3) {
                initPhoto(focusPhoto.DisplayHeight);
            } else {
                initPhoto2(focusPhoto.DisplayHeight);
            }
            reflashLeft();
        });

        $("#IsBow").change(function () {
            var focusPhoto = getCurPageItem();
            focusPhoto.IsBow = $("#IsBow").is(":checked");
            //if (focusPhoto.PageType == 1 && focusPhoto.PlatForm == 11) {
            if (focusPhoto.IsBow) {
                $("#divFocusPhoto").find("#IsFillet").closest(".row").hide();
                $("#divFocusPhoto").find("#IsStroke").closest(".row").hide();
                $("#divFocusPhoto").find(".tmpl-margin-left").closest(".row").hide();
            } else {
                $("#divFocusPhoto").find("#IsFillet").closest(".row").show();
                $("#divFocusPhoto").find("#IsStroke").closest(".row").show();
                $("#divFocusPhoto").find(".tmpl-margin-left").closest(".row").show();
            }
            //}
            if ($("#IsFillet").is(":checked")) {
                $("#IsFillet").trigger("click")
            }
            if ($("#IsStroke").is(":checked")) {
                $("#IsStroke").trigger("click")
            }
            updateWholeAttr("sub-border-radius", "");
            updateWholeAttr("sub-border", "");
            updateWholeAttr("padding-left", "");
            updateWholeAttr("padding-right", "");
            reflashLeft();
        });

        $("#FocusVideo").change(function () {
            var focusPhoto = getCurPageItem();
            focusPhoto.FocusVideo = $("#FocusVideo").val();
        });

        $("#divVideoType").change(function (val) {
            var focusPhoto = getCurPageItem();
            var FoucsVideoType = $("#divVideoType [name=FoucsVideoType]:checked").val();
            focusPhoto.VideoType = FoucsVideoType;
            if (FoucsVideoType == 1) {
                $("#FocusVideoDiv").show();
                $("#FocusUploadVideo").hide();
                $("#videoCover").closest(".row").hide();
            } else {
                $("#FocusVideoDiv").hide();
                $("#FocusUploadVideo").show();
                var focusPhotoStyle = $("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").val();
                if (focusPhotoStyle != 3) {
                    $("#videoCover").closest(".row").show();
                }
            }
            focusPhoto.VideoCover = "";
            GoodVideo.setVideoValue($("#focus_video"), "");
            $("#FocusVideo").val("");
        });


        $("#helpMsg").mouseover(function () {
            $("#tipsDiv").css("display", "block");
        }).mouseout(function () {
            $("#tipsDiv").css("display", "none");
        });

        $("#divFocusPhoto .tmpl-sub-border-radius").live("change", function () {
            if (getIsChangeCurData()) {
                if ($("#divFocusPhoto .tmpl-sub-border-radius").is(":checked")) {
                    updateWholeAttr("sub-border-radius", "12px");
                } else {
                    updateWholeAttr("sub-border-radius", "");
                }
                reflashLeft();
            }
        });
        $("#divFocusPhoto .tmpl-sub-border").live("change", function () {
            if (getIsChangeCurData()) {
                if ($("#divFocusPhoto .tmpl-sub-border").is(":checked")) {
                    updateWholeAttr("sub-border", "1px solid #f2f2f2");
                } else {
                    updateWholeAttr("sub-border", "");
                }
                reflashLeft();
            }
        });

        $("#divFocusPhoto .tmpl-margin-left").live("change", function () {
            if (getIsChangeCurData()) {
                updateWholeAttr("padding-left", $(this).val() + "px");
                updateWholeAttr("padding-right", $(this).val() + "px");
                reflashLeft();
            }
        });
    }

    var init = function () {
        GoodVideo.init($("#focus_video"), "VideoUrl", {
            whType: 0,
            width: 0,
            height: 0,
            mb: 20,
            sugWidth: 0,
            sugHeight: 0
        }, function (resJSON) {
            chgFpVideo(resJSON.filePath);
        }, function () {

            chgFpVideo("");
        }, null, "请上传20M以内的视频");

        initPhoto2(320);

        handle();

    }
    var initPhoto = function (hight) {
        var type = hight == 0 ? 2 : 1;
        var str = hight == 0 ? "请上传750px,大小在1M以内的图片" : "请上传750px*" + hight + "px,大小在1M以内的图片";
        GoodPhoto.init($("#focus_videocover"), "VideoCoverUrl", {
            whType: type,
            width: 750,
            height: hight,
            mb: 1,
            sugWidth: 0,
            sugHeight: 0
        }, function (resJSON) {
            chgFpVideoCover(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgFpVideoCover("");
        }, null, str);
    };

    // 视频封面图片
    var initPhoto2 = function (hight) {
        var str = hight == 0 ? "请上传750px,大小在1M以内的图片":"建议尺寸750px*" + hight + "px，宽不大于1500px，大小在5M以内的图片。仅支持png/jpg/jpeg/gif格式";
        GoodPhoto.init($("#focus_videocover"), "VideoCoverUrl", {
            whType: 50,
            width: 1500,
            height: hight,
            mb: 5,
            sugWidth: 750,
            sugHeight: hight
        }, function (resJSON) {
            chgFpVideoCover(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgFpVideoCover("");
        }, null, str);
    };

    var chgFpVideo = function (val) {

        var pageItem = getCurPageItem();
        pageItem.FocusVideo = val;
    }
    var chgFpVideoCover = function (val) {
        var pageItem = getCurPageItem();

        pageItem.VideoCover = val;
    };
    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    FPhoto.prototype = new Super();
})();
var FPhotoInstance = new FPhoto();