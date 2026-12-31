var Edit = function () {
    var form = $('#form');

    var isPromotion = false;//true优惠，false活动
    var isInitUpdate = false;
    var selShopIdList = [];
    var photoWidthNum = Number($("#Hid_PhotoWidth").val());
    var PhotoHeightNum = Number($("#Hid_PhotoHeight").val());
    var MidPhotoForListWidthNum = Number($("#Hid_MidPhotoForListWidth").val());
    var MidPhotoForListHeightNum = Number($("#Hid_MidPhotoForListHeight").val());

    //是否已经加载过会员卡数据
    var isLoadMemberCard = false;
    //临时分类集合
    var CategoryList = {};
    //加载活动分类
    var LoadCategory = function () {
        var PostData = {};
        PostData.mallID = $("#MallID").val();
        PostData.usedForType = $('#usedForType').val();
        $.ajax({
            type: "POST",
            data: PostData,
            async: false,
            url: "/Promotion/GetPromotionCategoryList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "<option></option>";
                    //取得活动分类数据
                    CategoryList = res.data;
                    //是否禁用一级分类
                    var isDisabled = false;
                    var option = "";
                    //循环组装数据
                    $(CategoryList).each(function (index, item) {
                        //先取得一级分类
                        if (item.Level == 1) {

                            //循环遍历集合判断一级分类下是否存在二级分类
                            $(CategoryList).each(function (index1, item1) {
                                if (item1.ParentID == item.ID) {
                                    isDisabled = false;
                                    option += "<option class=\"optionchild\" value=\"" + item1.ID + "\">" + item1.Name + "</option>";
                                }
                            });

                            //判断是否禁用一级分类
                            if (isDisabled) {
                                html += "<option class=\"optiongroup\" disabled value=\"" + item.ID + "\">" + item.Name + "</option>";
                            } else {
                                html += "<option class=\"optiongroup\" value=\"" + item.ID + "\">" + item.Name + "</option>";
                            }

                            html += option;
                            option = "";
                            isDisabled = false;
                        }
                    });
                    $("#SubCategoryID").append(html);
                    $('#SubCategoryID').select2({
                        placeholder: "选择一个分类"//需要一个<option></option>才会起效
                        //allowClear: true
                    });

                } else {
                    App.showTips("获取分类列表失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取分类列表失败；" + res.responseText);
            }
        });
    };
    //加载会员卡数据
    var LoadMemberCard = function (isAsync) {
        var PostData = {};
        PostData.mallID = Tools.GetParam("mallID");
        $.ajax({
            type: "Post",
            data: PostData,
            async: isAsync,
            url: "/Promotion/GetMemberCard/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var tempHtml = "";
                    //$("#div_MemberCard").append(" <label class=\"checkbox-inline\"><input type=\"checkbox\" name=\"IsBindMobile\" id=\"IsBindMobile\"/>绑定手机号</label><br/><label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");
                    if (res.isHasVip) {
                        $("#div_MemberCard").append(" <label class=\"checkbox-inline\" style=\"margin-left:-20px\">领取限定：</label>");
                        $(res.cardLevels).each(function (index, item) {
                            tempHtml = "<label class=\"checkbox-inline\"><input type=\"checkbox\"  name=\"ckVipMemberCard\" value=\"" + item.ID + "\" title=\"" + item.CardLevelName + "\" cardlevel=\"" + item.ID + "\" />" + item.CardLevelName + "</lable>";
                            $("#div_MemberCard").append(tempHtml);
                        });
                        $("#div_MemberCard").append("<br/><label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");
                    } else {
                        tempHtml="<div id=\"lblVipCard\" style=\"display:none\"><label class=\"checkbox-inline\" style=\"margin-left:-20px\">领取限定：</label>";
                        $(res.cardLevels).each(function (index, item) {
                            tempHtml += "<label class=\"checkbox-inline\"><input type=\"checkbox\"  name=\"ckVipMemberCard\" value=\"" + item.ID + "\" title=\"" + item.CardLevelName + "\" cardlevel=\"" + item.ID + "\" />" + item.CardLevelName + "</lable>";
                            //$("#div_MemberCard").append(tempHtml);
                        });
                        tempHtml += "<br/></div> <label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>";
                        $("#div_MemberCard").append(tempHtml);
                    }
                    //循环组装数据
                    $(res.data).each(function (index, item) {
                        tempHtml = "<label class=\"checkbox-inline\"><input type=\"checkbox\"  name=\"MemberCard\" value=\"" + item.ID + "\" title=\"" + item.Title + "\" cardlevel=\"" + item.CardLevel + "\" />" + item.Title + "</lable>";
                        $("#div_MemberCard").append(tempHtml);
                    });
                    $("#div_MemberCard").show();
                    isLoadMemberCard = true;
                } else {
                    App.showTips("获取会员卡失败，" + res.err);
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取会员卡失败，" + res);
            }
        });
    };
    //显示和隐藏会员卡
    var ShowOrHideMemberCard = function (t) {
        //判断是否选中
        if (t.checked && !isLoadMemberCard) {
            //加载会员卡数据
            LoadMemberCard(false);
        } else if (t.checked && isLoadMemberCard) {
            //显示会员卡
            $("#div_MemberCard").show();
        } else if (!t.checked) {
            //隐藏会员卡
            $("#div_MemberCard").hide();
        }
    };


    //初始化图片相关数据
    var initImages = function () {
        $("#img_PhotoForList").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#img_PhotoForList_mid").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#img_Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#img_WeiXinPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        $("#img_AppletPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        //初始化详情图片上传控件
        /*MpTools.uploadifiveCustom("up_PhotoForList", "上传", 56, 25, "div_QueueForUploadifyForList", App.img_folder, App.UpLoadType.File, 4, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {

                        if (pw < 160 || pw != ph) {
                            window.alert("请上传宽、高 1:1，最小宽度 160 PX ，大小在4M 以内的图片。建议尺寸 160 PX * 160 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
                            return false;
                        }

                        $("#img_PhotoForList").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_PhotoForList").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        $('.up_PhotoForListUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [1, 1],
                'autoCropWidth': 400,
                'autoCropHeight': 400,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_PhotoForListUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_PhotoForList").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_PhotoForList").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        //初始化详情图片上传控件
        /*MpTools.uploadifiveCustom("up_PhotoForList_mid", "上传", 56, 25, "div_QueueForUploadifyForList_mid", App.img_folder, App.UpLoadType.File, 4, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 370 || ph != 230) {
                        //    var tips = MpTools.getUploadPhotoTips(1, 370, 230, 4, true);
                        //    window.alert(tips);
                        //    return false;
                        //}
                        if (pw < 37 || (pw * 23 != ph * 37)) {
                            window.alert("请上传宽、高 37:23，最小宽度 370 PX ，大小在4M 以内的图片。建议尺寸 370 PX * 230 PX。支持png/jpg/jpeg/gif格式，RGB模式");
                            return false;
                        }
                        //if ((ph * 37) != (pw * 23)) {
                        //    window.alert("请上传宽、高 37:23 的图片");
                        //    return false;
                        //}

                        $("#img_PhotoForList_mid").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_PhotoForList_mid").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        // 列表中图
        $('.up_PhotoForList_midUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [MidPhotoForListWidthNum, MidPhotoForListHeightNum],
                'autoCropWidth': MidPhotoForListWidthNum,
                'autoCropHeight': MidPhotoForListHeightNum,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_PhotoForList_midUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_PhotoForList_mid").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_PhotoForList_mid").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        //初始化头图上传控件
        /*MpTools.uploadifiveCustom("up_Photo", "上传", 56, 25, "div_QueueForUploadify", App.img_folder, App.UpLoadType.File, 4, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 750 || ph != 340) {
                        //    var tips = MpTools.getUploadPhotoTips(1, 750, 340, 4, true);
                        //    window.alert(tips);
                        //    return false;
                        //}

                        //if (pw < 750) {
                        //    window.alert("图片最小宽度为 750 PX");
                        //    return false;
                        //}
                        //if ((ph * 75) != (pw * 34)) {
                        //    window.alert("请上传宽、高 75:34 的图片");
                        //    return false;
                        //}

                        if (pw < 750 || (pw * 34 != ph * 75)) {
                            if (pw != 750 && ph != 448) {
                                window.alert("请上传宽、高 75:34，最小宽度 750 PX ，大小在4M 以内的图片。建议尺寸 750 PX * 340 PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");
                                return false;
                            }
                        }

                        $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        $('.up_PhotoUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [photoWidthNum, PhotoHeightNum],
                'autoCropWidth': photoWidthNum,
                'autoCropHeight': PhotoHeightNum,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_PhotoUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_Photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        //初始化微信分享图片
        /*App.uploadifive("up_PhotoWeiXin", "上传", 56, 25, "div_QueueForUploadWeiXin", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 300 || ph != 300) {
                            var tips = MpTools.getUploadPhotoTips(1, 300, 300, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#img_WeiXinPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#hi_WeiXinPhoto").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
        // 分享
        $('.img_WeiXinPhotoUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [1, 1],
                'autoCropWidth': 300,
                'autoCropHeight': 300,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "img_WeiXinPhotoUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_WeiXinPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_WeiXinPhoto").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });

        // 小程序分享
        $('.up_PhotoAppletUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [5, 4],
                'autoCropWidth': 500,
                'autoCropHeight': 400,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_PhotoAppletUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_AppletPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_AppletPhoto").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        //初始化报名表单图标图片
        App.uploadifive("up_WRIIcon", "上传", 56, 25, "div_QueueForUploadWRIIcon", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 32 || ph != 32) {
                            var tips = MpTools.getUploadPhotoTips(1, 32, 32, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#img_WRIIcon").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 32, 1));
                        $("#hi_WRIIcon").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //初始列表图删除
        $('#btn_RemovePhotoForList').click(function () {
            $("#img_PhotoForList").attr("src", App.FullDefaultSrc);
            $("#hi_PhotoForList").val('');
        });
        //初始列表图删除
        $('#btn_RemovePhotoForList_mid').click(function () {
            $("#img_PhotoForList_mid").attr("src", App.FullDefaultSrc);
            $("#hi_PhotoForList_mid").val('');
        });

        //初始化头图删除
        $('#btn_RemovePhoto').click(function () {
            $("#img_Photo").attr("src", App.FullDefaultSrc);
            $("#hi_Photo").val('');
        });
        //初始化微信图片删除
        $('#btn_RemoveWeixinPhoto').click(function () {
            $("#img_WeiXinPhoto").attr("src", App.FullDefaultSrc);
            $("#hi_WeiXinPhoto").val('');
        });
        //初始化小程序图片删除
        $('#btn_RemoveAppletPhoto').click(function () {
            $("#img_AppletPhoto").attr("src", App.FullDefaultSrc);
            $("#hi_AppletPhoto").val('');
        });
        //显示与隐藏列表小图设置
        $("#cb_SetPictures").click(function () {
            if (this.checked) {
                $("#div_PhotoForList").show();
            } else {
                $("#div_PhotoForList").hide();
            }
        });
        //显示与隐藏列表中图设置
        $("#cb_SetPictures_mid").click(function () {
            if (this.checked) {
                $("#div_PhotoForList_mid").show();
            } else {
                $("#div_PhotoForList_mid").hide();
            }
        });




        //初始化活动详情图片上传
        App.uploadifive("file_GraphicDescImgUrl", "上传", 56, 25, "div_GraphicDescImgUrl", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 710 || ph != 340) {
                            window.alert("请上传710像素*340像素的图片");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        //显示图片
                        $("#img_GraphicDescImgUrl").attr("src", src).show();
                        //隐藏上传按钮
                        $("#uploadifive-file_GraphicDescImgUrl").hide();
                        GraphicDescImgUrl = App.img_folder + "/" + resJSON.filePath;
                        //绑定图文上传后修改按钮操作事件
                        $("#div_GDA_Img").find("tt").show().click(function () {
                            GraphicDescUploadUpdate();
                        });
                        $("#div_GDA_Img").find("button").hide();
                    });
                }
                else {
                    window.alert(resJSON.err);
                    //ShowError(resJSON.err);
                }
            }
        });

        $("#uploadifive-file_GraphicDescImgUrl").addClass("cv");



    };


    //图文介绍图片地址临时存放
    var GraphicDescImgUrl = null;
    //临时存储图文介绍集合
    var GraphicDescList = [];
    //临时存储需修改的图文介绍详情
    var GraphicDesc = {};
    //图文介绍ID
    var GraphicDescListID = 'div_GraphicDescList_';

    //显示图文介绍新增
    var ShowGraphicDescAdd = function () {
        if (GraphicDescList.length >= 10) {
            window.alert("最多只能新增10个图文介绍");
            return;
        }
        $("#div_ShowGraphicDescAdd").hide();
        $("#div_GraphicDescAdd").show();
    };
    //隐藏图文介绍新增
    var HideGraphicDescAdd = function () {
        $("#div_ShowGraphicDescAdd").show();
        $("#div_GraphicDescAdd").hide();
        $("#img_GraphicDescImgUrl").attr("src", null).hide();
        //显示上传按钮
        $("#uploadifive-file_GraphicDescImgUrl").show();
        $("#txt_GraphicDescDesc").val(null);
        $("#div_GDA_Img").find("tt").hide();
        GraphicDescImgUrl = null;
        GraphicDesc = {};
        //解绑图文介绍保存按钮所有事件
        $("#btn_GraphicDescSave").unbind();
        //初始化图文介绍保存按钮
        $("#btn_GraphicDescSave").click(function () {
            GraphicDescAdd(null);
        });
    };
    //新增图文介绍
    var GraphicDescAdd = function (graphicDesc, isEdit) {
        var GraphicDesc = {};
        if (graphicDesc != null && isEdit) {
            //临时ID
            GraphicDesc._ID = graphicDesc._ID;
            GraphicDesc.ImgUrl = graphicDesc.ImgUrl;
            GraphicDesc._ImgUrl = graphicDesc._ImgUrl;
            GraphicDesc.Desc = graphicDesc.Desc;
        } else {
            if (GraphicDescImgUrl == null || GraphicDescImgUrl == "") {
                window.alert("请先上传图片");
                return;
            }
            if ($("#txt_GraphicDescDesc").val().getBytesLength() > 200) {
                window.alert("介绍最多只能输入100个汉字或200个字母");
                return;
            }

            //临时ID
            GraphicDesc._ID = GraphicDescList.length + 1;
            GraphicDesc.ImgUrl = GraphicDescImgUrl;
            GraphicDesc._ImgUrl = $("#img_GraphicDescImgUrl").attr('src');
            GraphicDesc.Desc = $("#txt_GraphicDescDesc").val().trim();
        }


        //克隆模板
        var html = $("#div_GraphicDescListTemplate").clone();
        html.attr('id', GraphicDescListID + GraphicDesc._ID);
        html.removeClass('Hide');
        html.find('img').attr('src', GraphicDesc._ImgUrl);
        html.find('span').text(GraphicDesc.Desc);
        html.find('i').click(function () {
            GraphicDescDelete(GraphicDesc._ID)
        });
        html.find('tt').click(function () {
            GraphicDescShowUpdate(GraphicDesc._ID)
        });

        //新增到临时图文介绍集合
        GraphicDescList.push(GraphicDesc);
        //加载到页面
        $("#div_GraphicDescList").append(html);
        HideGraphicDescAdd();
    };
    //删除图文介绍
    var GraphicDescDelete = function (_id) {
        if (_id > 0 && confirm("您确定要删除吗？")) {
            var list = [];
            $(GraphicDescList).each(function (index, item) {
                if (_id != item._ID) {
                    list.push(item);
                }
            });
            GraphicDescList = list;
            $("#" + GraphicDescListID + _id).remove();
        }
    };
    //显示修改图文介绍
    var GraphicDescShowUpdate = function (_id) {
        if (_id > 0) {
            $(GraphicDescList).each(function (index, item) {
                if (_id == item._ID) {
                    GraphicDesc = item;
                }
            });

            ShowGraphicDescAdd();
            //隐藏上传按钮
            $("#uploadifive-file_GraphicDescImgUrl").hide();
            //加载并显示上传后显示的图片
            $("#img_GraphicDescImgUrl").attr('src', GraphicDesc._ImgUrl).show();
            //加载图文介绍
            $("#txt_GraphicDescDesc").val(GraphicDesc.Desc);
            //显示图文上传后修改按钮
            $("#div_GDA_Img").find("tt").show();
            //绑定图文上传后修改按钮操作事件
            $("#div_GDA_Img").find("tt").click(function () {
                GraphicDescUploadUpdate();
            });

            //解绑图文介绍保存按钮所有事件
            $("#btn_GraphicDescSave").unbind();
            //初始化图文介绍保存按钮
            $("#btn_GraphicDescSave").click(function () {
                GraphicDescUpdate();
            });
        }
    };
    //修改图文介绍
    var GraphicDescUpdate = function () {
        if (GraphicDescImgUrl != null && GraphicDescImgUrl != "") {
            GraphicDesc.ImgUrl = GraphicDescImgUrl;
        }
        if ($("#txt_GraphicDescDesc").val().getBytesLength() > 200) {
            window.alert("介绍最多只能输入100个汉字或200个字母");
            return;
        }
        GraphicDesc._ImgUrl = $("#img_GraphicDescImgUrl").attr('src');
        GraphicDesc.Desc = $("#txt_GraphicDescDesc").val().trim();
        $("#" + GraphicDescListID + GraphicDesc._ID).find('img').attr('src', GraphicDesc._ImgUrl);
        $("#" + GraphicDescListID + GraphicDesc._ID).find('span').text(GraphicDesc.Desc);
        var list = [];
        $(GraphicDescList).each(function (index, item) {
            if (GraphicDesc._ID == item._ID) {
                item = GraphicDesc;
            }
            list.push(item);
        });
        GraphicDescList = list;
        HideGraphicDescAdd();
    };
    //修改时上传取消
    var GraphicDescUploadCancel = function () {
        //隐藏上传取消按钮
        $("#div_GDA_Img").find("button").hide();
        //显示上传后图片修改按钮
        $("#div_GDA_Img").find("tt").show();
        //隐藏上传按钮
        $("#uploadifive-file_GraphicDescImgUrl").hide();
        //显示需要修改的图片
        $("#img_GraphicDescImgUrl").show();
    };
    var GraphicDescUploadUpdate = function () {
        //显示上传取消按钮
        $("#div_GDA_Img").find("button").show();
        //显示上传按钮
        $("#uploadifive-file_GraphicDescImgUrl").show();
        //隐藏需要修改的图片
        $("#img_GraphicDescImgUrl").hide();
        //隐藏图文上传后修改按钮
        $("#div_GDA_Img").find("tt").hide();
    };


    //开关按钮操作
    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };

    //操作多选框
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    }

    //单选 选中第几个
    var checkClick = function (name, selectIndex) {
        var length = $("input[name='" + name + "']").length;
        if (length > selectIndex) {
            for (var i = 0; i < length; i++) {
                if (i == selectIndex) {
                    $($("input[name='" + name + "']")[i]).attr("checked", true);
                    $($("input[name='" + name + "']")[i]).parent('span').addClass("checked");
                } else {
                    $($("input[name='" + name + "']")[i]).parent('span').removeClass("checked");
                }
            }
        }
    }

    var handleEdit = function (model) {
        isPromotion = $('#usedForType').val() == "Promotion";
        loadBtn();
        loadTime($("#txt_ActivityTime"), { startTime: $("#StartTime"), endTime: $("#EndTime") });  //活动时间控件初始化
        loadTime($("#txt_ShowTime"), { startTime: $("#ShowStartTime"), endTime: $("#ShowEndTime") });  //活动时间控件初始化
        loadTime($("#txt_SignTime"), { startTime: $("#SignStartTime"), endTime: $("#SignEndTime") });  //报名时间控件初始化
        loadTime($("#NoPassTime"), null);  //活动时间控件初始化


        //加载活动分类
        LoadCategory();



        //初始化【日期控件】
        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    language: 'cn'
        //});

        //$(".date-picker").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    clearBtn: true,
        //    language: 'cn'
        //});

        //Inputmask("hh:mm:ss").mask($(".inputmask"));


        $("#cb_NotShowInList").change(function () {
            if ($(this).is(":checked")) {
                $("#isShowTimes").hide();
                $("#txt_ShowTime").val("");
                $("#ShowStartTime").val("");
                $("#ShowEndTime").val("");
            }
            else {
                $("#isShowTimes").show();
            }

        });

        //初始化【限定会员等级】点击事件
        $("#Registration").change(function () {
            ShowOrHideMemberCard(this);

            if (!isInitUpdate) {
                $.uniform.update($("#div_MemberCard [name=MemberCard]").attr("checked", $("#Registration").is(":checked")));
            }

            //console.log($("#div_MemberCard").find("input[name='MemberCard']:checked").length);
            //if ($("#IsNeedCardType").is("checked") && $("#div_MemberCard").find("input[name='MemberCard']:checked").length == 0) {
            //    $("input[name='MemberCard']").each(function () {
            //        //$(this).attr("checked", true);
            //        console.log($(this));
            //    })
            //}
        });
        //隐藏会员卡
        $("#div_MemberCard").hide();
        //初始化【报名扣减积分】点击事件
        $("#IsDeductionBonus").change(function () {
            //判断是否选中
            if ($("#IsDeductionBonus").is(":checked")) {
                $("#div_DeductionBonus").show();
            } else
                $("#div_DeductionBonus").hide();
        });
        //隐藏报名扣减积分
        $("#div_DeductionBonus").hide();

        //报名表单设置
        $("#IsWriteRI").click(function () {
            //判断是否选中
            if ($("#IsWriteRI").is(":checked")) {
                $("#div_IsWriteRI").show();
            } else
                $("#div_IsWriteRI").hide();
        });
        //隐藏报名表单设置
        $("#div_IsWriteRI").hide();

        //初始化图片相关数据
        initImages();

        //优惠领取限制
        if ($("#limitType1").length > 0) {
            $("#limitType1").click(function () {
                ShowOrHideMemberCard(this);
            });
        }

        window.ShowGraphicDescAdd = ShowGraphicDescAdd;


        //初始化图文介绍保存按钮
        $("#btn_GraphicDescSave").click(function () {
            GraphicDescAdd(null);
        });
        //初始化图文介绍取消按钮
        $("#btn_GraphicDescCancel").click(function () {
            HideGraphicDescAdd();
        });
        //初始化修改上传图片取消按钮
        $("#div_GDA_Img").find('button').click(function () {
            GraphicDescUploadCancel();
        });

        //报名
        $("#IsAudit").closest('.row').hide();
        $("#SignStartTime").closest('.row').hide();
        $("#Registration").closest('.row').hide();
        $("#TotalCountLimit").closest('.row').hide();
        $("#IsDeductionBonus").closest('.row').hide();
        $("#IsWriteRI").closest('.row').hide();
        $("#quan").hide();
        //$("#HaveCountLimit").closest('.row').hide();

        //初始化隐藏分享转发信息和分享奖励
        //$("#divCanWeixinShare").hide();
        //$("#divCustomShareContent").hide();

        //验证结束时间
        var validateEndTime = function () {
            if ($('#EndTime').val() != "") {
                $('#EndTime').valid();
            }
        }


        //$('#StartTime').change(function () {
        //    //展示时间左区间往前一天
        //    var converted = Date.parse($('#StartTime').val());
        //    var myDate = new Date(converted);
        //    //myDate = new Date(myDate - (86400000 * 1));
        //    myDate.setDate(myDate.getDate() - 1)
        //    myDate.setHours(0);
        //    myDate.setMinutes(0);

        //    validateEndTime();
        //});
        //$('#StartTime').blur(function () {
        //    validateEndTime();
        //});
        //$('#EndTime').change(function () {
        //    //展示时间右区间往后一天
        //    var converted = Date.parse($('#EndTime').val());
        //    var myDate = new Date(converted);
        //    //myDate = new Date(myDate + (86400000 * 1)); //奇怪：减生效，加不生效
        //    myDate.setDate(myDate.getDate() + 1)
        //    myDate.setHours(23);
        //    myDate.setMinutes(59);

        //    //console.log('EndTimechange');
        //    validateEndTime();
        //});

        $("#IsNeedSign").change(function () {
            var IsNeedSign = $("#IsNeedSign").is(":checked");
            $("#SignStartTime").closest('.row').hide();
            $("#Registration").closest('.row').hide();
            $("#TotalCountLimit").closest('.row').hide();
            $("#IsDeductionBonus").closest('.row').hide();
            $("#quan").hide();
            //$("#HaveCountLimit").closest('.row').hide();
            $("#IsAudit").closest('.row').hide();
            $("#IsWriteRI").closest('.row').hide();

            if (IsNeedSign) {
                $("#SignStartTime").closest('.row').show();
                $("#Registration").closest('.row').show();
                $("#TotalCountLimit").closest('.row').show();
                $("#IsDeductionBonus").closest('.row').show();
                $("#quan").show();
                //$("#HaveCountLimit").closest('.row').show();
                $("#IsAudit").closest('.row').show();
                $("#IsWriteRI").closest('.row').show();
            }
        });
        //$("#HaveCountLimit").change(function () {
        //    var HaveCountLimit = $("#HaveCountLimit").is(":checked");
        //    $("#TotalCountLimit").hide();
        //    if (HaveCountLimit) {
        //        $("#TotalCountLimit").show();
        //    }
        //});
        $("#IsAudit").change(function () {
            var IsAudit = $("#IsAudit").is(":checked");
            $("#div_IsAudit").hide();
            if (IsAudit) {
                $("#div_IsAudit").show();
                //$.uniform.update($("input[name='NoPassTimeRadio']:eq(0)").attr("checked", true));
                //$.uniform.update($("input[name='NoPassTimeRadio']:eq(1)").attr("checked", false));
            }
            if ($("#isdisplay").val() == "1") {
                $("#IsAudit").attr("disabled", true);
                //$("#IsAudit").parents(".checker").addClass("disabled");
                $("#IsAudit").parents(".make-switch").addClass("deactivate")
            }
        });

        //报名表单设置选项
        $("#IsWriteRI").change(function () {
            if ($(this).is(":checked")) {
                $("#isWriteRIInfo").show();
            } else {
                $("#isWriteRIInfo").hide();
            }
        })

        $("#btnSignFieldSet").click(function () {
            window.open("/Promotion/PromotionSignFieldList?mallID=" + $("#MallID").val() + "&groupID=1");
        })

        //$("#CanWeixinShare").change(function () {
        //    var CanWeixinShare = $("#CanWeixinShare").is(":checked");
        //    if (CanWeixinShare) {
        //        $("#divCanWeixinShare").show();
        //    }
        //    else {
        //        $("#divCanWeixinShare").hide();
        //    }
        //});
        //$("#IsCustomShareContent").change(function () {
        //    var IsCustomShareContent = $("#IsCustomShareContent").is(":checked");
        //    if (IsCustomShareContent) {
        //        $("#divCustomShareContent").show();
        //    }
        //    else {
        //        $("#divCustomShareContent").hide();
        //    }
        //});

        //var showTab = function (tab) {
        //    if (tab == 1) {
        //        $('#btn_Next').show();
        //        $("#btn_Last").hide();
        //        $("#btn_Save").hide();
        //    }
        //    else if (tab == 2) {//2
        //        $('#btn_Next').show();
        //        $("#btn_Last").show();
        //        $("#btn_Save").hide();
        //    } else {
        //        $('#btn_Next').hide();
        //        $("#btn_Last").show();
        //        $("#btn_Save").show();
        //    }
        //};

        ////if (isPromotion) {
        //$('#btn_Next').show();
        //$("#btn_Last").hide();
        //$("#btn_Save").hide();
        ////}

        //$("#tab1").click(function () {
        //    showTab(1);
        //});
        //$("#tab2").click(function () {
        //    if (validateExt() == false) {
        //    } else {
        //        $('#tab2').tab('show');
        //        showTab(2);
        //    }
        //});
        //$("#tab3").click(function () {
        //    if (validateExt() == false) {
        //    } else {
        //        if (validateRegist() == false) {
        //        } else {
        //            if (validateCoupon() == false) {
        //            } else {
        //                $('#tab3').tab('show');
        //                showTab(3);
        //            }
        //        }
        //    }
        //});

        //$("#btn_Next").click(function () {
        //    if ($("#tab1").parent().hasClass("active")) {//tab1
        //        if (validateExt() == false) {
        //            return;
        //        }
        //        if (form.validate().form()) {
        //            $('#tab2').click();
        //        }
        //    } else if ($("#tab2").parent().hasClass("active")) {//tab2
        //        if (validateExt() == false) {
        //            return;
        //        }
        //        if (validateRegist() == false) {
        //            return;
        //        }
        //        if (validateCoupon() == false) {
        //            return;
        //        }
        //        if ($("#IsWriteRI").is(":checked") && $("#isWriteRIInfo table tbody tr").length == 0) {
        //            App.showTips("报名表单设置为空");
        //            return;
        //        }
        //        if (form.validate().form()) {
        //            $('#tab3').click();
        //        }
        //    }
        //});
        //$("#btn_Last").click(function () {
        //    if ($("#tab2").parent().hasClass("active")) {//tab2
        //        $('#tab1').click();
        //    } else if ($("#tab3").parent().hasClass("active")) {//tab3
        //        $('#tab2').click();
        //    }
        //});


        //$("#btn_Save").click(function () {
        //    postData()
        //});

        $("#cb_IsGetLimit").change(function () {
            if ($("#cb_IsGetLimit").is(":checked") == true) {
                $("#limitType1").closest(".row").show();
                $("#limitType1").parent().addClass("checked");
                $("#limitType1").attr("checked", true);
                $("#limitType1").click();
                //$("#div_MemberCard").attr("display", "none");
            }
            else {
                $("#limitType1").closest(".row").hide();
                $("#limitType1").parent().removeClass("checked");
                $("#limitType1").attr("checked", false);
                $("input[type='checkbox'][name='MemberCard']").removeAttr("checked");
            }
            $.uniform.update($("#div_MemberCard [name=MemberCard]").attr("checked", $("#limitType1").is(":checked")));
        });
        $("#limitType1").click(function () {
            $("#div_MemberCard").show();

            $("#RegisterTimeStart").closest(".input-group").hide();
            $(".memberLimitLabel").hide();
        });
        $("#limitType2").click(function () {
            $("#div_MemberCard").hide();

            $("#RegisterTimeStart").closest(".input-group").show();
            $(".memberLimitLabel").show();
        });

        //初始化验证
        initValidate();

        //初始化修改数据
        initUpdate();

        //初始化券信息验证
        initValidateCoupon();

        //分类刷新
        $("#cateRefresh").click(function () {
            $("#SubCategoryID").children().remove();
            //加载活动分类
            LoadCategory();
        })


        //上传图片文案
        //   var tips = MpTools.getUploadPhotoTips(1, 750, 340, 4);
        //$("#spanTips_Photo").html("请上传宽、高 75:34，最小宽度 750 PX ，大小在4M 以内的图片。建议尺寸 750 PX * 340 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
        $("#spanTips_Photo").html("请上传尺寸 " + photoWidthNum + " PX * " + PhotoHeightNum + " PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");

        //tips = MpTools.getUploadPhotoTips(1, 160, 160, 4);
        $("#spanTips_PhotoForList").html("请上传宽、高 1:1，最小宽度 160 PX ，大小在4M 以内的图片。建议尺寸 400 PX * 400 PX。支持png/jpg/jpeg/gif格式，RGB模式。");

        // tips = MpTools.getUploadPhotoTips(1, 370, 230, 4);
        //$("#spanTips_PhotoForList_mid").html("请上传宽、高 37:23，最小宽度 370 PX ，大小在4M 以内的图片。建议尺寸 370 PX * 230 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
        $("#spanTips_PhotoForList_mid").html("请上传尺寸 " + MidPhotoForListWidthNum + " PX * " + MidPhotoForListHeightNum + " PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");

        var tips = MpTools.getUploadPhotoTips(1, 300, 300, 4);
        $("#spanTips_Share").html(tips);
        $("#spanTips_appletShare").html("图片尺寸:500*400；图片格式支持：PNG、JPG、JPEG；最大支持4M");

        initWriteRIIInfo();

        //var clip = new ZeroClipboard($("#btnCopyUrl"));
        //// 当触发copy事件时，设置用于复制的文本数据
        //clip.on("copy", function (e) {
        //    e.clipboardData.setData("text/plain", $("#txtLinkUrl").val());
        //    alert("复制成功");
        //});

        $("#btnCopyUrl").click(function () {
            $("#txtLinkUrl").select();
            document.execCommand("Copy");
            alert("复制成功");
        });


    }

    //初始时间控件
    var loadTime = function (d, options) {
        if (options == null || options == undefined) {
            $(d).daterangepicker({
                "timePicker": true,
                "singleDatePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date()// "2017-02-01 12:34:56",
            }
                //, function(start, end, label) {
                //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
                //}
            );

            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        }
        else {
            $(d).daterangepicker({
                "ranges": {
                    '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                    '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                    '后7天': [moment().format('YYYY-MM-DD'), moment().add(7, 'days').format('YYYY-MM-DD')],
                    '后30天': [moment().format('YYYY-MM-DD'), moment().add(30, 'days').format('YYYY-MM-DD')],
                    '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
                    '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth()],
                },
                "timePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "direction": "ltr timeBtnRight",
                    "customRangeLabel": "自定义",
                    "separator": "~",
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date(),// '2018-02-20 00:00:00',
                "endDate": new Date()//"2017-02-21 00:00:00"
            });
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.endTime).val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
                $(options.startTime).val('');
                $(options.endTime).val('');
            });
        }
    }


    //初始化 保存，下一步， tab 事件
    var loadBtn = function () {
        showTab(1);
        $("#tab1").click(function () { showTab(1); });
        $("#tab2").click(function () {
            if (validateExt() == false) {
            } else {
                showTab(2);
            }
        });
        $("#tab3").click(function () {
            if (validateExt() == false) {
            } else {
                if (validateRegist() == false) {
                } else {
                    if (validateCoupon() == false) {
                    } else {
                        showTab(3);
                    }
                }
            }
        });

        $("#btn_Next").click(function () {

            if ($("#tab1").hasClass("active") && !$("#tab2").hasClass("active") && !$("#tab3").hasClass("active"))//tab1
            {
                if (validateExt() == false) {
                    return;
                }
                /*if ($("#IsOpenScope").is(":checked") && $("input[type='radio'][name='ScopeType']:checked").val() == 2 && Edit.selShopIdList.length < 1) {
                    App.showTips("请选择适用范围的适用商户");
                    return false;
                }*/
                if (form.validate().form()) {
                    $('#tab2').click();
                }
            }
            else if ($("#tab1").hasClass("active") && $("#tab2").hasClass("active") && !$("#tab3").hasClass("active"))//tab2
            {

                if (validateExt() == false) {
                    return;
                }
                if (validateRegist() == false) {
                    return;
                }
                if (validateCoupon() == false) {
                    return;
                }
                if ($("#IsWriteRI").is(":checked") && $("#isWriteRIInfo table tbody tr").length == 0) {
                    App.showTips("报名表单设置为空");
                    return;
                }
                if (form.validate().form()) {
                    $('#tab3').click();
                }
            }

        });
        $("#btn_Last").click(function () {
            if ($("#tab1").hasClass("active") && $("#tab2").hasClass("active") && !$("#tab3").hasClass("active")) {//tab2
                $('#tab1').click();
            } else if ($("#tab1").hasClass("active") && $("#tab2").hasClass("active") && $("#tab3").hasClass("active")) {//tab2
                $('#tab2').click();
            }
        });


        $("#btn_Save").click(function () {
            postData()
        });
    }

    //上一步下一步保存按钮
    var showTab = function (tab) {
        if (tab == 1) {
            $('#btn_Next').show();
            $("#btn_Last").hide();
            $("#btn_Save").hide();

            $("#tab_1").show();
            $("#tab_2").hide();
            $("#tab_3").hide();

            $('#tab1').addClass('active');
            $('#tab2').removeClass('active');
            $('#tab3').removeClass('active');

        }
        else if (tab == 2) {//2
            $('#btn_Next').show();
            $("#btn_Last").show();
            $("#btn_Save").hide();

            $("#tab_1").hide();
            $("#tab_2").show();
            $("#tab_3").hide();

            $('#tab1').addClass('active');
            $('#tab2').addClass('active');
            $('#tab3').removeClass('active');

        } else {
            $('#btn_Next').hide();
            $("#btn_Last").show();
            $("#btn_Save").show();

            $("#tab_1").hide();
            $("#tab_2").hide();
            $("#tab_3").show();

            $('#tab1').addClass('active');
            $('#tab2').addClass('active');
            $('#tab3').addClass('active');
        }
    };



    //初始化验证
    var initValidate = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var typeName = "活动";
        var IsReqStartEndTime = true;
        if (isPromotion) {
            typeName = "优惠";
            //IsReqStartEndTime = false;
        }

        form.validate({
            errorElement: 'span', //default input error message container
            //errorPlacement: function (error, element) {  //element是录入数据的对象  
            //    //若是时间控件的文本框，则显示在其父级容器div的下面，否则直接显示在其文本框下面
            //    if (element.attr("readonly") == "readonly") {
            //        error.appendTo(element.parent().parent());
            //    }
            //    else {
            //        error.appendTo(element.parent());
            //    }
            //},
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 50,
                },
                SubTitle: {
                    maxlength: 18,
                },
                StartTime: {
                    required: IsReqStartEndTime,
                    compareEndTime2: true
                },
                EndTime: {
                    required: IsReqStartEndTime,
                    compareEndTime: true
                },
                ShareCount: {
                    digits: true,
                },
                ShareBonus: {
                    digits: true,
                },
                MaxShareBonus: {
                    digits: true,
                },
                Rank: {
                    digits: true
                },
            },

            messages: {
                Name: {
                    required: "请输入活动名称",
                    maxlength: "50个字以内",
                },
                SubTitle: {
                    maxlength: "18个字以内",
                },
                StartTime: {
                    required: "请选择" + typeName + "开始时间",
                    compareEndTime2: ""
                },
                EndTime: {
                    required: "请选择" + typeName + "结束时间",
                    compareEndTime: typeName + "结束时间不能小于开始时间"
                },
                ShareCount: {
                    digits: "请输入正整数",
                },
                ShareBonus: {
                    digits: "请输入正整数",
                },
                MaxShareBonus: {
                    digits: "请输入正整数",
                },
                Rank: {
                    digits: "请输入不小于0的整数"
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            },
            //出错信息显示区域
            errorPlacement: function (error, element) {
                error.insertAfter(element);
            }
        });

        jQuery.validator.addMethod("compareEndTime", function (value, element) {
            return !App.compareDateTime($("#StartTime").val(), $("#EndTime").val());
        }, typeName + "结束时间不能小于开始时间");
        jQuery.validator.addMethod("compareEndTime2", function (value, element) {
            return !App.compareDateTime($("#StartTime").val(), $("#EndTime").val());
        }, "");
    }

    //验证输入
    var validateExt = function () {
        var typeMsg = isPromotion ? "优惠" : "活动";

        //判断活动名称字符长度是否正确
        if ($("#Name").val().length < 1 || $("#Name").val().length > 50) {
            App.showTips(typeMsg + "名称必须在1~50个字符以内");
            return false;
        }

        //活动分类
        if ($("#SubCategoryID").val() == null || $("#SubCategoryID").val() == "") {
            App.showTips("请选择分类");
            return false;
        }

        //活动时间
        var starttime = $("#StartTime").val();// + " " + inputmaskHMS($("#StartTime_HH").val());
        var endtime = $("#EndTime").val();// + " " + inputmaskHMS($("#EndTime_HH").val());
        if (!App.compareDateTime(endtime, starttime)) {
            App.showTips(typeMsg + "结束时间必须大于" + typeMsg + "开始时间");
            return false;
        }

        //优惠的会员等级
        if (isPromotion && $("#limitType1").is(":checked") && $("input[name='MemberCard']:checked").length == 0 && !$("#IsBindMobile").is(":checked") && $("input[name='ckVipMemberCard']:checked").length == 0) {
            App.showTips("未选择领取条件！");
            return false;
        }
        //优惠的会员开卡时间
        if (isPromotion && $("#limitType2").is(":checked") && ($("#RegisterTimeStart").val() == "" || $("#RegisterTimeEnd").val() == "")) {
            App.showTips("未填写领取限制的会员开卡时间！");
            return false;
        }


        //判断是否上传头图
        if ($("#img_Photo").attr("src") == App.FullDefaultSrc) {
            App.showTips("请上传头图");
            return false;
        }

        //判断是否上传列表小图
        if ($('#cb_SetPictures').is(":checked") == true && $("#img_PhotoForList").attr("src") == App.FullDefaultSrc) {
            App.showTips("请上传列表小图");
            return false;
        }
        //判断是否上传列表中图
        if ($('#cb_SetPictures_mid').is(":checked") == true && $("#img_PhotoForList_mid").attr("src") == App.FullDefaultSrc) {
            App.showTips("请上传列表中图");
            return false;
        }

        //活动详情
        //if (GraphicDescList.length == 0) {
        //    if ($('#usedForType').val() == "Promotion") {
        //        App.showTips("优惠详情不能为空");
        //    } else {
        //        App.showTips("活动详情不能为空");
        //    }
        //    return false;
        //}
        var _txtArticleVal = "";
        if ($("#txtArticle").xheditor() == false) {
            _txtArticleVal = $("#txtArticle").val();
        } else {
            _txtArticleVal = $("#txtArticle").xheditor().getSource();
        }

        if (_txtArticleVal == "") {
            if (isPromotion) {
                App.showTips("优惠详情不能为空");
            } else {
                App.showTips("活动详情不能为空");
            }
            return false;
        }

        //活动规则必填且500字以内
        if ($('#Pact').val().length == 0) {
            App.showTips(typeMsg + "规则不能为空");
            return false;
        }
        if ($('#Pact').val().length > 500) {
            App.showTips(typeMsg + "规则在500字以内");
            return false;
        }

        return true;
    }
    //验证报名设置
    var validateRegist = function () {
        var IsNeedSign = $("#IsNeedSign").is(":checked");
        if (IsNeedSign) {//需要报名
            //报名时间
            if ($("#SignStartTime").val() == "" || $("#SignEndTime").val() == "") {
                App.showTips("请选择报名时间");
                return false;
            }

            var starttime = $("#SignStartTime").val();// + " " + inputmaskHMS($("#SignStartTime_HH").val());
            var endtime = $("#SignEndTime").val();// + " " + inputmaskHMS($("#SignEndTime_HH").val());
            if (!App.compareDateTime(endtime, starttime)) {
                App.showTips("报名结束时间必须大于报名开始时间");
                return false;
            }

            var actstarttime = $("#StartTime").val();// + " " + inputmaskHMS($("#StartTime_HH").val());
            var actendtime = $("#EndTime").val();// + " " + inputmaskHMS($("#EndTime_HH").val());
            if (!App.compareDateTime(actendtime, endtime)) {
                App.showTips("报名结束时间必须小于活动结束时间");
                return false;
            }


            //判断是否选择了会员等级
            if ($("#Registration").is(":checked") && $("input[name='MemberCard']:checked").length == 0 && !$("#IsBindMobile").is(":checked")) {
                App.showTips("请选择报名条件");
                return false;
            }

            //判断扣减积分是否为正整数
            if ($("#IsDeductionBonus").is(":checked") && !myint($("#DeductionBonus").val())) {
                App.showTips("扣减积分必须为正整数");
                return false;
            }

            ////判断是否输入可参加人数上限
            //if ($("#HaveCountLimit").is(":checked") && $("#TotalCountLimit").val() == "") {
            //    App.showTips("请设置可参加人数上限");
            //    return false;
            //}
            ////判断可参加人数上限是否为正整数
            //if ($("#HaveCountLimit").is(":checked") && !myint($("#TotalCountLimit").val())) {
            //    App.showTips("可参加人数上限必须为正整数");
            //    return false;
            //}

            //判断报名审核时间
            if ($("#IsAudit").is(":checked") && $("input[name='NoPassTimeRadio']:checked").val() == "1" && ($("#NoPassTime").val() == "" || $("#NoPassTime_HH").val() == "")) {
                App.showTips("请设置自动不通过时间");
                return false;
            }
            if ($("#IsAudit").is(":checked") && $("input[name='NoPassTimeRadio']:checked").val() == "1") {
                var nopasstime = $("#NoPassTime").val();// + " " + inputmaskHMS($("#NoPassTime_HH").val());
                if (!App.compareDateTime(nopasstime, endtime)) {
                    App.showTips("自动不通过时间必须大于报名结束时间");
                    return false;
                }
                if (App.compareDateTime(nopasstime, actendtime)) {
                    App.showTips("自动不通过时间不能大于活动结束时间");
                    return false;
                }
            }
            if ($("#IsAudit").is(":checked") && $("input[name='NoPassTimeRadio']:checked").val() == "0") {
                var nopasstime = actstarttime;
                if (!App.compareDateTime(nopasstime, endtime)) {
                    App.showTips("自动不通过时间必须大于报名结束时间，建议手动设置");
                    return false;
                }
                if (App.compareDateTime(nopasstime, actendtime)) {
                    App.showTips("自动不通过时间不能大于活动结束时间，建议手动设置");
                    return false;
                }
            }

            if (!isPromotion) {//活动只能添加一条
                if (Edit.arryRewardPlan.length > 1) {
                    alert("只能添加一条入场券");
                    return false;
                }
                else if (Edit.arryRewardPlan.length == 0) {
                    alert("请添加一条入场券");
                    return false;
                }
            }
        }
    }

    //验证券输入
    var validateCoupon = function () {

        var isGrop = $('input[name="CouponSysType"]:checked ').val();
        if (isGrop == "2") {
            var d = getGroupCoupinData();
            if (isPromotion) {
                if ($("#cb_IsGetLimit").is(":checked") == true && d.length == 0) {
                    alert("至少添加一条券");
                    return false;
                }
            }

            var iData = $("#tblContent tbody tr:not(#trEmptyData)")

            for (var i = 0; i < iData.length; i++) {
                var v = iData[i];
                if (inputYz($(v).find("td").eq(3).find("input[name='UseNumber']"))) {
                    var msg = $(v).parent().find(".help-block");
                    var thisTd = $(v).parent().parent();
                    $(thisTd).removeClass("has-error");
                    $(msg).text("");
                }
                else {
                    return false;
                }
                if (inputYz($(v).find("td").eq(5).find("input[name='PerDayLimite']"))) {
                    var msg = $(v).parent().find(".help-block");
                    var thisTd = $(v).parent().parent();
                    $(thisTd).removeClass("has-error");
                    $(msg).text("");
                }
                else {
                    return false;
                }
                if (inputYz($(v).find("td").eq(7).find("input[name='PerLimit']"))) {
                    var msg = $(v).parent().find(".help-block");
                    var thisTd = $(v).parent().parent();
                    $(thisTd).removeClass("has-error");
                    $(msg).text("");
                }
                else {

                    return false;
                }
                //if (inputYz($(v).find("td").eq(7).find("input[name='EPEDMaxGet']"))) {
                //    var msg = $(v).parent().find(".help-block");
                //    var thisTd = $(v).parent().parent();
                //    $(thisTd).removeClass("has-error");
                //    $(msg).text("");
                //}
                //else {

                //    return false;
                //}

            };


            for (var i = 0; i < d.length; i++) {
                if (d[i].UseNumber == 0) {
                    alert("投放量必须大于0");
                    return false;
                }
            }
            //   return false;
            return true;
        }
        else {

            if (isPromotion) {
                if ($("#cb_IsGetLimit").is(":checked") == true) {
                    if (Edit.arryRewardPlan.length == 0) {
                        alert("至少添加一条券");
                        return false;
                    }
                }
            }
            var rowNum = $('#tblContent tr').length - 1;//首行是表头
            if (rowNum > 0) {
                var tmp;
                for (i = 1; i <= rowNum; i++) {
                    //验证投放量
                    tmp = $("input#UseNumber_" + i);
                    if (tmp.length > 0 && tmp.valid() == false) {
                        return false;
                    }
                    //验证每日上限
                    tmp = $("input#PerDayLimite_" + i);
                    if (tmp.length > 0 && tmp.valid() == false) {
                        return false;
                    }
                    //验证每人至多领取
                    tmp = $("input#PerLimit_" + i);
                    if (tmp.length > 0 && tmp.valid() == false) {
                        return false;
                    }
                    //验证每人每日至多领取
                    //tmp = $("input#EPEDMaxGet_" + i);
                    //if (tmp.length >= 0 && tmp.valid() == false) {
                    //    return false;
                    //}
                }
            }
            return true;

        }



    };

    //初始化活动修改相关数据
    var initUpdate = function () {
        //判断是否需要初始化
        var ID = $('#ID').val();
        if (ID != null && ID > 0) {
            isInitUpdate = true;

            //加载会员卡数据
            LoadMemberCard(false);

            $.ajax({
                type: "Post",
                data: { Id: ID },
                url: "/Promotion/GetById/",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        $("#div_HD_ID").show();
                        $("#lbl_ID").text(ID);
                        /*
                         * 格式化时间格式
                         */
                        res.data.StartTime = Tools.DateFormat(res.data.StartTime);
                        res.data.EndTime = Tools.DateFormat(res.data.EndTime);
                        if (isPromotion == false) {
                            res.data.SignStartTime = Tools.DateFormat(res.data.SignStartTime);
                            res.data.SignEndTime = Tools.DateFormat(res.data.SignEndTime);
                        }


                        //res.data.IsCustomShareContent = res.data.CanWeixinShare == true && res.data.WeixinRelay != null ? true : false;
                        //初始化基本信息
                        //$("#form").form('load', res.data);
                        //设置活动分类
                        if (res.data.SubCategoryID != 0) {
                            $("#SubCategoryID").data('select2').val(["" + res.data.SubCategoryID + ""])
                        } else {
                            $("#SubCategoryID").data('select2').val(["" + res.data.CategoryID + ""])
                        }
                        
                        doToggle("IsSupportShare", res.data.IsSupportShare);
                       /* if ($("#hidIsCopy").val() == "true") {
                            doToggle("IsOpenScope", true);
                            checkClick("ScopeType", 0);
                            $("#seller_ShopChoose").hide();
                            $(".IsOpenScopeClass").show();
                        } else {
                            doToggle("IsOpenScope", res.data.IsOpenScope);
                            if (res.data.IsOpenScope) {
                                $("#seller_ShopChoose").hide();
                                $(".IsOpenScopeClass").show();
                                if (res.data.ScopeType == 1) {
                                    checkClick("ScopeType", 0);
                                } else {
                                    $("#spShopCount").html(0);
                                    if (res.data.ShopIDList != undefined && res.data.ShopIDList.length > 0) {
                                        $("#spShopCount").html(res.data.ShopIDList.length);
                                        Edit.selShopIdList = res.data.ShopIDList;
                                    } else {
                                        Edit.selShopIdList = [];
                                    }
                                    checkClick("ScopeType", 1);
                                    $("#seller_ShopChoose").show();
                                }
                            }
                        }*/

                        //头图
                        if (res.data.Photo != null && res.data.Photo != "") {
                            $("#img_Photo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(res.data.Photo, 500, 1));
                            $('#hi_Photo').val(res.data.Photo);
                        }
                        //列图
                        if (res.data.PhotoForList != null && res.data.PhotoForList != "") {
                            $("#img_PhotoForList").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(res.data.PhotoForList, 500, 1));
                            doChecked("cb_SetPictures", true);
                            $('#hi_PhotoForList').val(res.data.PhotoForList);
                        }
                        //列图
                        if (res.data.MidPhotoForList != null && res.data.MidPhotoForList != "") {
                            $("#img_PhotoForList_mid").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(res.data.MidPhotoForList, 500, 1));
                            doChecked("cb_SetPictures_mid", true);
                            $('#hi_PhotoForList_mid').val(res.data.MidPhotoForList);
                        }
                        //微信分享图片
                        if (res.data.WeixinRelay != null && res.data.WeixinRelay.Photo != null && res.data.WeixinRelay.Photo != "") {
                            $("#img_WeiXinPhoto").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(res.data.WeixinRelay.Photo, 300, 1));
                            $("#hi_WeiXinPhoto").val(res.data.WeixinRelay.Photo);
                        }
                        //小程序分享图片
                        if (res.data.AppletRelay != null && res.data.AppletRelay.Photo != null && res.data.AppletRelay.Photo != "") {
                            $("#img_AppletPhoto").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(res.data.AppletRelay.Photo, 300, 1));
                            $("#hi_AppletPhoto").val(res.data.AppletRelay.Photo);
                        }

                        /*-------------BEGIN 报名-------------*/
                        if (isPromotion == false) {
                            //需要报名
                            doToggle("IsNeedSign", res.data.IsNeedSign);
                            $("#IsNeedSign").change();

                            //会员等级限制
                            var tp = res.data.IsNeedCardType || res.data.IsBindMobile ? true : false;
                            doToggle("Registration", tp);
                            $("#Registration").change();
                            if (tp == false) {
                                $("#div_MemberCard").hide();
                            }
                            //循环赋值会员卡等级
                            $(res.data.MallCardTypeIDList).each(function (index, item) {
                                $("input[name='MemberCard']:checkbox[value='" + item + "']").attr('checked', 'true');
                            });
                            //循环赋值VIP会员卡等级
                            $(res.data.VipCardTypeIDList).each(function (index, item) {
                                $("input[name='ckVipMemberCard']:checkbox[value='" + item + "']").attr('checked', 'true');
                            });

                            //设置上限
                            //doChecked("HaveCountLimit", res.data.TotalCountLimit == null ? false : true);
                            //设置报名是否需要审核

                            //if (isCopy) {
                            //    doToggle("IsAudit", false);
                            //}
                            //else {
                            doToggle("IsAudit", res.data.IsAudit);
                            //}

                            $("#IsAudit").change();
                            if ($("#isdisplay").val() == "1") {
                                $("#IsAudit").attr("disabled", true);
                                $("#IsAudit").parents(".checker").addClass("disabled");
                            }
                            //设置扣减积分
                            doToggle("IsDeductionBonus", res.data.IsDeductionBonus);
                            $("#IsDeductionBonus").change();
                            //设置报名表单设置
                            doChecked("IsWriteRI", res.data.IsWriteRI);

                        }
                        //设置绑定手机号
                        if (res.data.IsBindMobile) {
                            $("input[name='IsBindMobile']").attr('checked', 'true');
                        }
                        /*-------------END 报名-------------*/

                        /*-------------BEGIN 优惠的会员领取限制-------------*/
                        if (isPromotion) {
                            //循环赋值会员卡等级
                            $(res.data.MemberLimit.MallCardTypeIDList).each(function (index, item) {
                                $("input[name='MemberCard']:checkbox[value='" + item + "']").attr('checked', 'true');
                            });
                            //循环赋值VIP会员卡等级
                            $(res.data.VipCardTypeIDList).each(function (index, item) {
                                $("input[name='ckVipMemberCard']:checkbox[value='" + item + "']").attr('checked', 'true');
                            });
                            if (res.data.IsIncludeVipCard) {
                                var vips = document.getElementsByName("ckVipMemberCard");
                                for (var i = 0; i < vips.length; i++) {
                                    vips[i].checked = true;

                                }
                                //$("#ckVipMemberCard").attr('checked', 'true');
                                $("#lblVipCard").show();
                            }

                        }
                        /*-------------END 优惠的会员领取限制-------------*/


                        //$("#txtArticle").xheditor().setSource(res.data.Article);
                        if ($("#txtArticle").xheditor() == false) {
                            $("#txtArticle").val(res.data.Article);
                        } else {
                            $("#txtArticle").xheditor().setSource(res.data.Article);
                        }

                        //加载图文介绍
                        //var i = 1;
                        //GraphicDescList = res.data.ArticleList; 下面的GraphicDescAdd会将每个item push到GraphicDescList
                        //$(res.data.ArticleList).each(function (index, item) {
                        //    var graphicDesc = {};
                        //    graphicDesc._ID = i;
                        //    graphicDesc.ImgUrl = item.ImgUrl;
                        //    graphicDesc._ImgUrl = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.ImgUrl, 900, 1);
                        //    graphicDesc.Desc = item.Desc;
                        //    GraphicDescAdd(graphicDesc,true);
                        //    i++;
                        //});

                        //分享标题
                        //可否分享
                        //doChecked("CanWeixinShare", res.data.CanWeixinShare);
                        //是否个性化分享信息
                        //doChecked("IsCustomShareContent", res.data.IsCustomShareContent);
                        //是否限制最多分享获得积分
                        //doChecked("HasMaxShareBonus", res.data.MaxShareBonus == null ? false : true);

                    } else {
                        App.showTips("网络异常，活动数据获取失败");
                    }

                    isInitUpdate = false;
                },
                error: function (res) {
                    App.showTips("网络异常，活动数据获取失败");

                    isInitUpdate = false;
                }
            });
        } else {
            doToggle("IsSupportShare", true);
           /* doToggle("IsOpenScope", true);
            checkClick("ScopeType", 0);
            $("#seller_ShopChoose").hide();
            $(".IsOpenScopeClass").show();*/
        }
    };

    /*验证正整数*/
    var myint = function (value) {
        var reg = /^[1-9]\d*$/;
        return reg.test(value);
    };

    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    //编辑活动
    var postData = function () {
        if (isPromotion) {
            if (validateExt() == false || validateCoupon() == false) {
                $("#btn_Save").removeAttr("disabled").text("保存");
                return false;
            }
        } else {
            if (validateExt() == false || validateRegist() == false || validateCoupon() == false) {
                $("#btn_Save").removeAttr("disabled").text("保存");
                return false;
            }
        }
        //转发标题
        //if ($("#weiXinTitle").val().length > 20) {
        //    App.showTips("转发标题必须在20个字符以内");
        //    return false;
        //}



        if (form.validate().form()) {

            //禁用保存按钮
            $("#btn_Save").attr("disabled", "disabled").text("数据提交中...");

            //券信息或积分
            var rewardPlanData = "";
            //if (Edit.arryRewardPlan.length > 0) {
            //    rewardPlanData = JSON.stringify(Edit.arryRewardPlan);
            //}
            //if (isPromotion) {
            //    if (Edit.arryRewardPlan.length > 0) {
            //        rewardPlanData = JSON.stringify(Edit.arryRewardPlan);
            //        if (rewardPlanData == "") {
            //            alert("请至少添加一条奖励计划");
            //            $("#btn_Save").removeAttr("disabled").text("保存");
            //            return false;
            //        }
            //    }
            //    else {
            //        alert("请至少添加一条奖励计划");
            //        $("#btn_Save").removeAttr("disabled").text("保存");
            //        return false;
            //    }
            //}
            var isGrop = $('input[name="CouponSysType"]:checked ').val();

            if (isGrop == "2") {
                rewardPlanData = JSON.stringify(getGroupCoupinData());
            } else {
                for (var i = 0; i < Edit.arryRewardPlan.length; i++) {
                    if (Edit.arryRewardPlan[i].EPEDMaxGet == "") {
                        Edit.arryRewardPlan[i].EPEDMaxGet = 0;
                    }
                }
                rewardPlanData = JSON.stringify(Edit.arryRewardPlan);
            }





            //获取活动相关数据
            var PromotionData = form.serializeObject();//jQuery.toObj("#form :input");

            //bugFix 当权重没填的时候，赋值默认值，防止序列化报错
            if (!PromotionData.Rank) {
                PromotionData.Rank = 0;
            }

            //时间处理
            PromotionData.StartTime = PromotionData.StartTime;// + " " + inputmaskHMS(PromotionData.StartTime_HH);
            PromotionData.EndTime = PromotionData.EndTime;// + " " + inputmaskHMS(PromotionData.EndTime_HH);
            if (!isPromotion) {
                PromotionData.SignStartTime = PromotionData.SignStartTime;// + " " + inputmaskHMS(PromotionData.SignStartTime_HH);
                PromotionData.SignEndTime = PromotionData.SignEndTime;// + " " + inputmaskHMS(PromotionData.SignEndTime_HH);
            }

            //是否在列表中展示
            PromotionData.NotShowInList = $("#cb_NotShowInList").is(":checked");
            //是否支持分享
            PromotionData.IsSupportShare = $("#IsSupportShare").is(":checked");
            // 适用范围
            /*PromotionData.IsOpenScope = $("#IsOpenScope").is(":checked");
            if (PromotionData.IsOpenScope) {
                PromotionData.ScopeType = $("input[type='radio'][name='ScopeType']:checked").val();
                if (PromotionData.ScopeType == 2) {
                    if (Edit.selShopIdList.length < 1) {
                        $("#btn_Save").removeAttr("disabled").text("保存");
                        App.showTips("请选择适用范围的适用商户");
                        return false;
                    }
                    PromotionData.ShopIDList = Edit.selShopIdList;
                } else {
                    PromotionData.ShopIDList = [];
                }
            } else {
                PromotionData.ScopeType = 0;
                PromotionData.ShopIDList = [];
            }*/

            //是否展示券库存
            PromotionData.IsShowLeftCouponCount = $("#cb_IsShowLeftCouponCount").is(":checked");

            //列表小图PhotoForList
            if ($("#cb_SetPictures").is(":checked") == false) {
                PromotionData.PhotoForList = "";
            }
            //列表中图PhotoForList
            if ($("#cb_SetPictures_mid").is(":checked") == false) {
                PromotionData.MidPhotoForList = "";
            }

            //获取一级二级分类数据
            //循环遍历集合判定用户选择的是一级分类还是二级分类
            var isOne = false;
            $(CategoryList).each(function (index, item) {
                if (item.ID == PromotionData.SubCategoryID && item.Level == 1) {
                    isOne = true;
                    PromotionData.CategoryID = item.ID;
                    PromotionData.CategoryName = item.Name;
                    PromotionData.SubCategoryID = 0;
                } else if (item.ID == PromotionData.SubCategoryID) {
                    PromotionData.SubCategoryName = item.Name;
                    PromotionData.CategoryID = item.ParentID;
                }
            });
            if (!isOne) {
                //取得自定义活动【一级分类名称】
                $(CategoryList).each(function (index, item) {
                    if (item.ID == PromotionData.CategoryID) {
                        PromotionData.CategoryName = item.Name;
                    }
                });
            }


            /*-------------BEGIN 报名数据-------------*/
            if (isPromotion == false) {
                PromotionData.IsNeedSign = $("#IsNeedSign").is(":checked");
                //是否需要报名
                if (PromotionData.IsNeedSign) {
                    //是否限定会员等级
                    PromotionData.IsNeedCardType = $("input[name='MemberCard']:checked").length > 0 ? true : false;

                    //设置人数上限
                    //PromotionData.HaveCountLimit = $("#HaveCountLimit").is(":checked");
                    //if (PromotionData.HaveCountLimit) {
                    //    PromotionData.TotalCountLimit = $("#TotalCountLimit").val();
                    //}
                    //else {
                    //    PromotionData.TotalCountLimit = null;
                    //}
                    //设置报名是否审核
                    PromotionData.IsAudit = $("#IsAudit").is(":checked");
                    if (PromotionData.IsAudit) {
                        if ($("input[name='NoPassTimeRadio']:checked").val() == "1") {
                            PromotionData.NoPassTime = $("#NoPassTime").val();// + " " + inputmaskHMS($("#NoPassTime_HH").val());
                        } else {//活动开始时间
                            PromotionData.NoPassTime = $("#StartTime").val();// + " " + inputmaskHMS($("#StartTime_HH").val());
                        }
                    }
                    else {
                        PromotionData.NoPassTime = null;
                    }
                    //报名扣减积分
                    PromotionData.IsDeductionBonus = $("#IsDeductionBonus").is(":checked");
                    if (PromotionData.IsDeductionBonus) {
                        PromotionData.DeductionBonus = $("#DeductionBonus").val();
                    }
                    //报名表单设置
                    var wriArr = [];
                    PromotionData.IsWriteRI = $("#IsWriteRI").is(":checked");
                    if (PromotionData.IsWriteRI) {
                        $("#isWriteRIInfo table tbody tr").each(function () {
                            wriArr.push({ ID: $(this).data("id"), Desc: $(this).data("desc"), Icon: $(this).attr("data-icon"), IsMust: $(this).find("td select").val() == 1 ? true : false });
                        })
                    }
                    //是否绑定手机号
                    PromotionData.IsBindMobile = $("#Registration").is(":checked") ? $("#IsBindMobile").is(":checked") : false;
                    //PromotionData.IsIncludeVipCard = $("#Registration").is(":checked") ? $("#ckVipMemberCard").is(":checked") : false;
                    PromotionData.IsIncludeVipCard = false;
                }
                else {
                    PromotionData.SignStartTime = "";
                    PromotionData.SignEndTime = "";
                    // PromotionData.SignStartTime_HH = "";
                    // PromotionData.SignEndTime_HH = "";
                    PromotionData.IsNeedCardType = false;
                    //PromotionData.TotalCountLimit = "";
                    PromotionData.NoPassTime = "";
                    //PromotionData.NoPassTime_HH = "";
                    PromotionData.IsDeductionBonus = false;
                    PromotionData.IsWriteRI = false;
                    PromotionData.IsBindMobile = false;
                }
                //获取限定的会员等级
                PromotionData.MallCardTypeIDList = [];
                PromotionData.MallCardTypeName = "";
                $($("input[name='MemberCard']:checked")).each(function () {
                    PromotionData.MallCardTypeIDList.push($(this).val());
                    PromotionData.MallCardTypeName += $(this).attr("title") + ",";
                });
                //获取限定的VIP会员等级
                PromotionData.VipCardTypeIDList = [];
                PromotionData.VipCardTypeName = "";
                $($("input[name='ckVipMemberCard']:checked")).each(function () {
                    PromotionData.VipCardTypeIDList.push($(this).val());
                    PromotionData.VipCardTypeName += $(this).attr("title") + ",";
                });
                if (!isPromotion && PromotionData.IsNeedSign) {//活动和 限定会员等级
                    if ($("input[name='MemberCard']:checked").length == $("input[name='MemberCard']").length) {
                        PromotionData.IsAllCardType = true;
                    } else {
                        PromotionData.IsAllCardType = false;
                    }
                }
            }
            /*-------------END 报名数据-------------*/


            //活动详情
            //PromotionData.ArticleList = GraphicDescList;
            //PromotionData.Article = $("#txtArticle").xheditor().getSource();
            //var strArticle = encodeURIComponent($("#txtArticle").xheditor().getSource());

            var strArticle = "";
            if ($("#txtArticle").xheditor() == false) {
                strArticle = encodeURIComponent(window.filterXSSVal($("#txtArticle").val()));
            } else {
                strArticle = encodeURIComponent(window.filterXSSVal($("#txtArticle").xheditor().getSource()));
            }

            //PromotionData.Pact = encodeURIComponent($("#Pact").xheditor().getSource());
            /****************获取分享信息********************/
            //PromotionData.CanWeixinShare = $("#CanWeixinShare").is(":checked");
            //可分享且勾选了配置个性信息
            //if (PromotionData.CanWeixinShare && $("#IsCustomShareContent").is(":checked")) {
            PromotionData.WeixinRelay = {};
            PromotionData.WeixinRelay.Photo = $("#hi_WeiXinPhoto").val();
            PromotionData.WeixinRelay.Title = $("#weiXinTitle").val();
            PromotionData.WeixinRelay.Content = $("#weiXinContent").val();

            PromotionData.AppletRelay = {};
            PromotionData.AppletRelay.Photo = $("#hi_AppletPhoto").val();
            PromotionData.AppletRelay.Title = $("#appletTitle").val();
            PromotionData.AppletRelay.Content = $("#appletContent").val();
            //}
            //分享奖励
            //不可分享时
            //if (PromotionData.CanWeixinShare == false) {
            //    PromotionData.ShareCount = "";
            //    PromotionData.ShareBonus = "";
            //    PromotionData.MaxShareBonus = "";
            //}
            //没有选中分最多获得积分时
            //if ($('#HasMaxShareBonus').is(":checked")==false) {
            //    PromotionData.MaxShareBonus = "";
            //}


            /*-------------BEGIN 会员领取限制（优惠）-------------*/
            if (isPromotion) {
                PromotionData.MemberLimit = {};
                PromotionData.MemberLimit.IsGetLimit = $("#cb_IsGetLimit").is(":checked");
                PromotionData.IsBindMobile = $("#IsBindMobile").is(":checked");
                //PromotionData.IsIncludeVipCard = $("#ckVipMemberCard").is(":checked") ? true : false;
                PromotionData.IsIncludeVipCard = false;
                if (PromotionData.MemberLimit.IsGetLimit == true) {
                    PromotionData.MemberLimit.LimitType = 0;
                    //限制类型
                    if ($("#limitType1").is(":checked") == true) {
                        PromotionData.MemberLimit.LimitType = 1;
                        //会员等级
                        PromotionData.MemberLimit.MallCardTypeIDList = [];
                        PromotionData.MemberLimit.MallCardTypeName = "";
                        $($("input[name='MemberCard']:checked")).each(function () {
                            PromotionData.MemberLimit.MallCardTypeIDList.push($(this).val());
                            PromotionData.MemberLimit.MallCardTypeName += $(this).attr("title") + ",";
                        });
                        //获取限定的VIP会员等级
                        PromotionData.VipCardTypeIDList = [];
                        PromotionData.VipCardTypeName = "";
                        $($("input[name='ckVipMemberCard']:checked")).each(function () {
                            PromotionData.VipCardTypeIDList.push($(this).val());
                            PromotionData.VipCardTypeName += $(this).attr("title") + ",";
                        });
                        PromotionData.IsNeedCardType = $("input[name='MemberCard']:checked").length > 0 ? true : false;
                    }
                    else if ($("#limitType2").is(":checked") == true) {
                        PromotionData.MemberLimit.LimitType = 2;
                        //开卡时间
                        PromotionData.MemberLimit.RegisterTimeStart = $("#RegisterTimeStart").val();
                        PromotionData.MemberLimit.RegisterTimeEnd = $("#RegisterTimeEnd").val();
                    }
                }
                if (PromotionData.MemberLimit.IsGetLimit) {//优惠和 限定会员等级
                    if ($("input[name='MemberCard']:checked").length == $("input[name='MemberCard']").length) {
                        PromotionData.IsAllCardType = true;
                    } else {
                        PromotionData.IsAllCardType = false;
                    }
                }
            }
            /*-------------END 会员领取限制-------------*/


            if (couponCofnigSys == 2) {
                var isGrop = $('input[name="CouponSysType"]:checked ').val();
                PromotionData.CouponSysType = isGrop;
            }
            else {
                PromotionData.CouponSysType = $("#CouponSysType").val();
            }

            //判断是否是拷贝新增
            if ($("#hidCopy").val() == "1") {
                PromotionData.ID = 0;
            }
            if (isPromotion) {
                // 进入此处是优惠
                PromotionData.CommpageID = $("#Hid_CommpageID").val();
            }
            //var postData = {};
            //postData.promotionDataStr = JSON.stringify(PromotionData);
            var isEdit = $("#ID").val() > 0;
            var confirmString = isEdit ? "修改成功。" : "新增成功。";
            var labelItem = getRemarkData();
            var postDataObj = {
                postData: encodeURIComponent(JSON.stringify(PromotionData)),
                isCopy: isCopy,
                rewardPlanData: encodeURIComponent(rewardPlanData),
                strArticle: strArticle,
                pact: PromotionData.Pact,
                wxContent: PromotionData.WeixinRelay.Content,
                signFieldData: encodeURIComponent(JSON.stringify(wriArr)),
                wxTitle: PromotionData.WeixinRelay.Title,
                mallID: Tools.GetParam("mallid"),
                labelItems: labelItem
            }
            $.ajax({
                type: "Post",
                data: postDataObj, // "postData=" + encodeURIComponent(JSON.stringify(PromotionData)) + "&isCopy=" + isCopy + "&rewardPlanData=" + encodeURIComponent(rewardPlanData) + "&strArticle=" + strArticle + "&pact=" + PromotionData.Pact + "&wxContent=" + PromotionData.WeixinRelay.Content + "&signFieldData=" + encodeURIComponent(JSON.stringify(wriArr)) + "&wxTitle=" + PromotionData.WeixinRelay.Title,
                url: "/Promotion/DoMallPromEdit/",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        //还原保存按钮
                        $("#btn_Save").removeAttr("disabled").text("保存");
                        //if (confirm(confirmString)) {
                        //    window.location.href = 'mallpromlist?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                        //} else {
                        //    window.location.href = 'mallpromlist?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                        //}
                        App.showTips(confirmString + res.err);
                        if (res.err == "") {
                            setTimeout(function () {
                                if (isPromotion) {
                                    window.location.href = '/Promotion/MallPromList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                }
                                else {
                                    window.location.href = '/Promotion/ActivityList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                }
                            }, 2000);
                        } else {
                            // 设置优惠失败时，也跳转列表
                            if (res.isGoToList) {
                                setTimeout(function () {
                                    if (isPromotion) {
                                        window.location.href = '/Promotion/MallPromList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                    }
                                    else {
                                        window.location.href = '/Promotion/ActivityList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                    }
                                }, 2000);
                            }
                        }
                    } else {
                        if (!isEdit) {//新增的时候出错跳转列表
                            var ss = "";
                            if (isPromotion) {
                                ss = "该优惠已冻结";
                            } else {
                                ss = "该活动已冻结";
                            }
                            App.showTips(res.err + ss);
                            setTimeout(function () {
                                if (isPromotion) {
                                    window.location.href = '/Promotion/MallPromList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                }
                                else {
                                    window.location.href = '/Promotion/ActivityList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                }
                            }, 2000);
                        } else {
                            //还原保存按钮
                            $("#btn_Save").removeAttr("disabled").text("保存");
                            App.showTips(res.err);
                        }

                    }
                },
                error: function (res) {
                    //还原保存按钮
                    $("#btn_Save").removeAttr("disabled").text("保存");
                    if (isEdit) {
                        App.showTips("网络异常，修改失败");
                    }
                    else {
                        App.showTips("网络异常，新增失败");
                    }
                }
            });
        }
    };

    // 获取标签
    var getRemarkData = function () {
        var dataArray = [];

        if ($("#tbRemark tbody tr").length > 0) {
            $("#tbRemark tbody tr").each(function (i) {
                var info = {};
                info.Title = $(this).find("td[data-name='Text']").text();
                info.Sort = $(this).find("td[data-name='Order']").text();
                dataArray.push(info);
            });
        }

        return dataArray;
    }

    /*-------------BEGIN 券信息处理-------------*/
    var formRewardPlan = $('#formRewardPlan');
    var formEditeReward = $("#formEditeReward");
    var arryRewardPlan = new Array();


    //请求卡券页面
    var GetCouponView = function (mallid) {
        ruleIdCheckedArray = [];
        Edit.arryRewardPlan.forEach(function (coupon, index) {
            if ($.inArray(coupon.CardVoucherID, ruleIdCheckedArray) < 0) {
                ruleIdCheckedArray.push(coupon.CardVoucherID);
            }
        });
        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        var link = isPromotion ? "" : "&type=3";
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/ListMultiple?mallid=" + mallid + link,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    //弹出新增奖励计划窗口
    var addContent = function () {


        if (!isPromotion && $("#tblContent tbody tr").length == 1 && $("#tblContent tbody tr td").html() != "暂无数据") {
            alert("已存在一张入场券");
            return;
        }
        var isGrop = $('input[name="CouponSysType"]:checked ').val();
        if (isGrop == "2") {
            var pageContent = $('#GroupContent');
            App.blockUI(pageContent, false);

            $("#hxTitle2").html("新增领取内容");
            // var link = isPromotion ? "" : "&type=3";
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                //crossDomain: true,
                //data: postData,
                url: groupCouponSite + "ChoiceCoupon/List?mallid=" + $("#MallID").val(),// + link,
                success: function (res) {
                    $("#GroupContent").html(res);
                    App.unblockUI(pageContent);

                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });

            $('#divShowReward2').modal('show');
            $('#divShowReward2').on('hidden.bs.modal', function (e) {
                // do something...
                $("#GroupContent").html('');
            })
        }
        else {

            clearText();
            $("#hxTitle").html("新增领取内容");
            GetCouponView($("#MallID").val());
            $('#divShowReward').on('hidden.bs.modal', function (e) {
                // do something...
                $('#divShowCardVoucher').html('');
            })
            $('#divShowReward').modal('show');

            //$('#divShowReward').css("z-index", "10");
            formRewardPlan.validate().resetForm();


        }


    }

    //保存新增的奖励计划
    var doAddContent = function () {


        if (formRewardPlan.validate().form()) {

            var startDay = '';//$("#StartDay").val();
            var endDay = '';//$("#EndDay").val();
            var sortNum = $("#SortNum").val();

            var trdata = {};
            var selectedRewardId = $("input[name='rewardPlanRadios']:checked")[0].id;
            if (selectedRewardId == "cardVoucherRadio") {

                var selectedCouponList = confirmOn();
                if (selectedCouponList.length > 50) {
                    App.showTips("最多添加50种券");
                    return false;
                }
                if (selectedCouponList != null && selectedCouponList.length > 0) {
                    selectedCouponList.forEach(function (selectedCoupon,index ) {
                        trdata = {};
                        trdata.ID = 0;
                        trdata.RewardType = 2;
                        //trdata.StartDay = startDay;
                        //trdata.EndDay = endDay;
                        trdata.SortNum = sortNum;
                        trdata.CardVoucherTypeName = selectedCoupon.TypeName;
                        trdata.CardVoucherTypeID = selectedCoupon.Type;
                        trdata.CardVoucherID = selectedCoupon.ID;
                        trdata.CardVoucherNo = selectedCoupon.RuleNo;
                        trdata.RewardTitle = selectedCoupon.Name;
                        trdata.CoverImage = selectedCoupon.CoverImage;
                        trdata.Inventory = selectedCoupon.StoreCount;
                        trdata.Available = selectedCoupon.StoreOverCount;
                        trdata.UseNumber = 0;
                        trdata.BalanceUseNumber = 0;
                        trdata.PerDayLimite = 0;
                        trdata.BalancePerDayLimite = 0;
                        trdata.PerLimit = 0;
                        trdata.EPEDMaxGet = 0;
                        if (isPromotion) {
                            trdata.IsEDMaxGetInfinite = "false";
                        } else {
                            trdata.IsEDMaxGetInfinite = "true";
                        }
                        trdata.IsEPMaxGetInfinite = "false";
                        trdata.Provide = selectedCoupon.MallOrShopName;
                        trdata.IsSupportPassword = selectedCoupon.IsPwdForVerify ? "是" : "否";
                        trdata.CardVoucherStatus = selectedCoupon.StatuName;
                        var shopStr = "";
                        debugger
                        selectedCoupon.JoinShopList.forEach(function (shop) {
                            shopStr += shop.Name + "、";
                        });

                        if (shopStr != undefined && shopStr != "") {
                            shopStr = shopStr.substring(0, shopStr.length - 1);
                        }

                        trdata.ProvideShopList = shopStr;
                        if (Edit.arryRewardPlan.length > 0) {

                        }
                        var isContactCVRID = false;
                        if (Edit.arryRewardPlan.length > 0) {
                            Edit.arryRewardPlan.forEach(function (item, index) {
                                if (item.CardVoucherID == trdata.CardVoucherID) {
                                    isContactCVRID = true;
                                }
                            });
                        }
                        /*if (Edit.arryRewardPlan.length >= 50) {
                            App.showTips("最多添加50种券");
                            return false;
                        }
                        for (var i = 0; i < Edit.arryRewardPlan.length; i++) {
                            if (trdata.CardVoucherID == Edit.arryRewardPlan[i].CardVoucherID) {
                                App.showTips("已存在相同的券");
                                return false;
                            }
                        }*/
                        if (!isContactCVRID) {
                            addContentTr(trdata, startDay, endDay, sortNum);
                        }

                    });
                }
            }
            /*else if (selectedRewardId == "bonusRadio") {

                var points = $("#Points").val();
                var getLimit = $("#GetLimit").val();

                trdata.ID = 0;
                trdata.RewardType = 1;
                //trdata.StartDay = startDay;
                //trdata.EndDay = endDay;
                trdata.SortNum = sortNum;
                trdata.CardVoucherTypeName = "积分";
                trdata.CardVoucherTypeID = 0;
                trdata.CardVoucherID = 0;
                trdata.CardVoucherNo = 0;
                trdata.RewardTitle = points;
                trdata.CoverImage = "";
                trdata.Inventory = "";
                trdata.Available = "";
                trdata.UseNumber = 0;
                trdata.BalanceUseNumber = 0;
                trdata.PerDayLimite = 0;
                trdata.BalancePerDayLimite = 0;
                trdata.PerLimit = getLimit;
                trdata.Provide = "商场";
                trdata.IsSupportPassword = "";
                trdata.CardVoucherStatus = "";
                trdata.ProvideShopList = "";
            }
            if (Edit.arryRewardPlan.length >= 50) {
                App.showTips("最多添加50种券");
                return false;
            }
            for (var i = 0; i < Edit.arryRewardPlan.length; i++) {
                if (trdata.CardVoucherID == Edit.arryRewardPlan[i].CardVoucherID) {
                    App.showTips("已存在相同的券");
                    return false;
                }
            }

            addContentTr(trdata, startDay, endDay, sortNum);*/

            $('#divShowReward').modal('hide');

        }
    }


    var doAddContent2 = function () {
        var yinlidata = yinLi_ConfirmOn()

        var oldData = getGroupCoupinData();
        for (var i = 0; i < oldData.length; i++) {
            if (oldData[i].CardVoucherID == yinlidata.ID) {
                alert("已有相同券");

                return;
            }
        }


        var tr = groupCouponTr(yinlidata);

        $("#tblContent tbody").append(tr);
        $("#trEmptyData").remove();
        $('#divShowReward2').modal('hide');


    }




    var currentUpdateElement;

    var uptypeLimite;
    //打开编辑券投放量窗口
    var showdivEditeReward = function (thisele, uptype, ruleNo, name, storeCount, storeOverGount) {

        currentUpdateElement = $(thisele);
        uptypeLimite = uptype;

        $("#td_RuleNo").html(ruleNo);
        $("#td_Name").html(decodeURIComponent(name));
        $("#td_StoreCount").html(storeCount);
        $("#td_StoreOverGount").html(storeOverGount);
        $("#ChangeNum").val("");
        $("#txt_UpdateStoreCount").val("");
        $('#div_UpdateStoreCount').modal('show');
    };
    //更改数量
    var updateEditeReward = function () {
        if (formEditeReward.validate().form()) {

            var sortindex = currentUpdateElement.attr("data-sort");

            if ($("#inlineRadio3").is(":checked")) {
                $("#ChangeNum").val($("#txt_UpdateStoreCount").val());
            }
            else {
                $("#ChangeNum").val(-$("#txt_UpdateStoreCount").val());
            }
            var chnageNumber = $("#ChangeNum").val();
            for (var i = 0; i < Edit.arryRewardPlan.length; i++) {
                if (Edit.arryRewardPlan[i].SortNum == sortindex) {

                    var num = 0;
                    //剩余投放量
                    if (uptypeLimite == 0) {
                        var changenum = Number(Edit.arryRewardPlan[i].BalanceUseNumber) + Number(chnageNumber);
                        if (changenum < 0) {
                            App.showTips("剩余投放量不能小于0");
                            break;
                            num = Edit.arryRewardPlan[i].BalanceUseNumber;
                        }
                        else {
                            var usernumbertemp = Number(Edit.arryRewardPlan[i].UseNumber) + Number(chnageNumber);
                            if (Number(chnageNumber) > Number(Edit.arryRewardPlan[i].Available)) {
                                App.showTips("新增投放量不能大于可用券数量");
                                break;
                            } else {
                                if (usernumbertemp.toString().length > 9) {
                                    App.showTips("投放量长度不能大于9位");
                                    break;
                                } else {
                                    num = Edit.arryRewardPlan[i].BalanceUseNumber = changenum;
                                    Edit.arryRewardPlan[i].UseNumber = usernumbertemp;
                                    $("#UseNumber_" + sortindex).html(usernumbertemp);
                                    Edit.arryRewardPlan[i].Available = Number(Edit.arryRewardPlan[i].Available) - Number(chnageNumber);
                                    $("#Available_" + sortindex).html(Edit.arryRewardPlan[i].Available);
                                }
                            }

                        }
                    }
                    //每日上限
                    else if (uptypeLimite == 1) {
                        var changenum = Number(Edit.arryRewardPlan[i].PerDayLimite) + Number(chnageNumber);
                        if (changenum < 1) {
                            App.showTips("每日上限不能小于1");
                            num = Edit.arryRewardPlan[i].PerDayLimite;
                        }
                        else {
                            num = Edit.arryRewardPlan[i].PerDayLimite = changenum;
                        }
                    }
                    //每人至多领取
                    else if (uptypeLimite == 2) {
                        var changenum = Number(Edit.arryRewardPlan[i].PerLimit) + Number(chnageNumber);
                        if (changenum < 1) {
                            App.showTips("每人至多领取量不能小于1");
                            num = Edit.arryRewardPlan[i].PerLimit;
                        }
                        else {
                            num = Edit.arryRewardPlan[i].PerLimit = changenum;
                        }
                    }
                    //每人每日至多领取
                    else if (uptypeLimite == 3) {
                        if (Edit.arryRewardPlan[i].EPEDMaxGet == "") {
                            Edit.arryRewardPlan[i].EPEDMaxGet = 0;
                        }
                        var changenum = Number(Edit.arryRewardPlan[i].EPEDMaxGet) + Number(chnageNumber);
                        if (changenum < 0) {
                            App.showTips("每人每日至多领取量不能小于0");
                            num = Edit.arryRewardPlan[i].EPEDMaxGet;
                        }
                        else {
                            num = Edit.arryRewardPlan[i].EPEDMaxGet = changenum;
                        }
                    }

                    currentUpdateElement.html("<i class='icon-edit icon-white'></i>" + num);
                    break;
                }
            }

            $('#div_UpdateStoreCount').modal('hide');

        }
    };





    var showShopList = function (shoplistStr) {
        var html = "";
        for (var i = 0; i < Math.ceil(shoplistStr.length / 30); i++) {
            if (1 == Math.ceil(shoplistStr.length / 30)) {
                html += shoplistStr.substr(i * 30, 30);
            } else {
                html += shoplistStr.substr(i * 30, 30) + "<br />";
            }
        }

        App.showTips(html);
    }

    //清除弹出文本框内容
    var clearText = function () {
        //券积分重置
        $("#cardVoucherRadio").click();
        $("#divShowBonus").hide();
        $("#divShowCardVoucher").show();
        //$("#StartDay").val("");
        //$("#EndDay").val("");
        $("#SortNum").val(0);
        $("#Points").val("");
        $("#GetLimit").val("");

    }

    var setValidate = function (rewardtype) {
        //积分验证
        if (rewardtype == "bonus") {

            $('#Points').rules("add", { required: true, digits: true, messages: { required: "请输入积分" } });
            $('#GetLimit').rules("add", { required: true, digits: true, messages: { required: "请输入领取份数" } })
        }
        //券验证
        else if (rewardtype == "cardvoucher") {

            $('#Points').rules("remove");
            $('#GetLimit').rules("remove");
        }
    }

    //添加奖励计划（TR）
    var addContentTr = function (item, startDay, endDay, sortNum) {
        var rewardPlan = {};
        if (sortNum == 0) {
            rewardPlan.ID = 0;
            item.SortNum = rewardPlan.SortNum = planSortNum;
            //rewardPlan.StartDay = startDay;
            //rewardPlan.EndDay = endDay;
            rewardPlan.CardVoucherID = item.CardVoucherID;
            rewardPlan.Available = item.Available;
            rewardPlan.UseNumber = 0;
            rewardPlan.BalanceUseNumber = 0;
            rewardPlan.PerDayLimite = 0;
            rewardPlan.PerLimit = 0;
            rewardPlan.EPEDMaxGet = 0;
            rewardPlan.IsEPMaxGetInfinite = "false";
            if (isPromotion) {
                rewardPlan.IsEDMaxGetInfinite = "false";
            } else {
                rewardPlan.IsEDMaxGetInfinite = "true";
            }
            rewardPlan.CardVoucherTypeID = item.CardVoucherTypeID;
            rewardPlan.RewardType = item.RewardType;
            rewardPlan.BalancePerDayLimite = 0;
            rewardPlan.RewardTitle = item.RewardTitle;
            //有效
            Edit.arryRewardPlan.push(rewardPlan);
            planSortNum = planSortNum + 1;
        }
        else {
            Edit.arryRewardPlan.forEach(function (rp, i) {
                if (rp.SortNum == sortNum) {
                    if (rp.CardVoucherID != item.CardVoucherID) {
                        rp.ID = 0;
                    }
                    //rp.StartDay = startDay;
                    //rp.EndDay = endDay;
                    rp.Available = item.Available;
                    rp.CardVoucherID = item.CardVoucherID;
                    rp.UseNumber = 0;
                    rp.BalanceUseNumber = 0;
                    rp.PerDayLimite = 0;
                    rp.PerLimit = 0;
                    rp.EPEDMaxGet = 0;
                    rp.IsEPMaxGetInfinite = "false";
                    if (isPromotion) {
                        rp.IsEDMaxGetInfinite = "false";
                    } else {
                        rp.IsEDMaxGetInfinite = "true";
                    }
                    rp.CardVoucherTypeID = item.CardVoucherTypeID;
                    rp.RewardType = item.RewardType;
                    rp.BalancePerDayLimite = 0;
                    rp.RewardTitle = item.RewardTitle;
                    rewardPlan = rp;
                }
            })
        }
        var trHtml = "";
        var editetr;
        if (sortNum == 0) {
            trHtml = "<tr>";
        }
        else {
            editetr = $("input[data-name='SortNum'][ value=" + sortNum + "]").parents("tr");
            editetr.html("");
        }
        if (isPromotion) {
            trHtml += "<td> <input data-name='SortNum' type='hidden' value='" + item.SortNum + "' /> <input data-name='ID' type='hidden' value='" + item.ID + "' /> <input data-name='RewardType' type='hidden' value=" + item.RewardType + " /> <span data-name='CardVoucherTypeName'>" + item.CardVoucherTypeName + "</span></td>";
        }
        if (isPromotion) {
            trHtml += "<td><input data-name='CardVoucherTypeID' type='hidden' value=" + item.CardVoucherTypeID + " /> <input data-name='CardVoucherID' type='hidden' value=" + item.CardVoucherID + " /> <span data-name='CardVoucherNo'>" + item.CardVoucherNo + "</span></td>";
        } else {
            trHtml += "<td><input data-name='SortNum' type='hidden' value='" + item.SortNum + "' /> <input data-name='ID' type='hidden' value='" + item.ID + "' /> <input data-name='RewardType' type='hidden' value=" + item.RewardType + " /> <input data-name='CardVoucherTypeID' type='hidden' value=" + item.CardVoucherTypeID + " /> <input data-name='CardVoucherID' type='hidden' value=" + item.CardVoucherID + " /> <span data-name='CardVoucherNo'>" + item.CardVoucherNo + "</span></td>";
        }

        trHtml += "<td><span data-name='RewardTitle'>" + item.RewardTitle + "</span></td>";
        //if (isPromotion) {
        //    trHtml += "<td> <img src='" + setFirstImg(item.CoverImage) + "'/><span data-name='CoverImage' style='display: none;'>" + item.CoverImage + "</span></td>";

        //}
        trHtml += "<td><span data-name='Inventory'>" + item.Inventory + "</span></td>";
        trHtml += "<td><span data-name='Available' id='Available_" + item.SortNum + "'>" + item.Available + "</span></td>";
        trHtml += "<td><div class='form-group'><input data-name='UseNumber' id='UseNumber_" + item.SortNum + "' name='UseNumber_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.UseNumber + "'></div></td>";
        //if ($("#IsNew").val() == 2) {
        trHtml += "<td><span id='BalanceUseNumber_" + item.SortNum + "' data-name='BalanceUseNumber'>" + item.BalanceUseNumber + "</span></td>";
        //}


        if (isPromotion) {
            var _itemEPEDMaxGet = item.EPEDMaxGet == 0 ? "" : item.EPEDMaxGet;
            trHtml += "<td><div class='form-group'><input data-name='PerDayLimite' id='PerDayLimite_" + item.SortNum + "' name='PerDayLimite_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.PerDayLimite + "'></div></td>";
            trHtml += "<td><span id='BalancePerDayLimite_" + item.SortNum + "'data-name='BalancePerDayLimite'>" + item.BalancePerDayLimite + "</span></td>";
            trHtml += "<td><div class='form-group'><input data-name='PerLimit' id='PerLimit_" + item.SortNum + "' name='PerLimit_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.PerLimit + "'></div></td>";
            trHtml += "<td><div class='form-group'><input placeholder='填0或不填代表不限制' data-name='EPEDMaxGet' id='EPEDMaxGet_" + item.SortNum + "' name='EPEDMaxGet_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + _itemEPEDMaxGet + "'></div></td>";
            trHtml += "<td style='display:none'><select data-name='IsEPMaxGetInfinite' name='IsEPMaxGetInfinite_" + item.SortNum + "' id='IsEPMaxGetInfinite_" + item.SortNum + "' class='form-control'><option value='true'>是</option><option value='false' selected>否</option></select></td>";
            trHtml += "<td style='display:none'><select data-name='IsEDMaxGetInfinite' name='IsEDMaxGetInfinite_" + item.SortNum + "' id='IsEDMaxGetInfinite_" + item.SortNum + "' class='form-control'><option value='true'>是</option><option value='false' selected>否</option></select></td>";
        } else {
            trHtml += "<td style='display:none'><div class='form-group'><input data-name='PerDayLimite' id='PerDayLimite_" + item.SortNum + "' name='PerDayLimite_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.PerDayLimite + "'></div></td>";
            trHtml += "<td style='display:none'><span id='BalancePerDayLimite_" + item.SortNum + "'data-name='BalancePerDayLimite'>" + item.BalancePerDayLimite + "</span></td>";
            trHtml += "<td style='display:none'><div class='form-group'><input data-name='PerLimit' id='PerLimit_" + item.SortNum + "' name='PerLimit_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='1'></div></td>";
            trHtml += "<td style='display:none'><div class='form-group'><input data-name='EPEDMaxGet' id='EPEDMaxGet_" + item.SortNum + "' name='EPEDMaxGet_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + _itemEPEDMaxGet + "'></div></td>";
            trHtml += "<td style='display:none'><select data-name='IsEPMaxGetInfinite' name='IsEPMaxGetInfinite_" + item.SortNum + "' id='IsEPMaxGetInfinite_" + item.SortNum + "' class='form-control'><option value='true'>是</option><option value='false' selected>否</option></select></td>";
            trHtml += "<td style='display:none'><select data-name='IsEDMaxGetInfinite' name='IsEDMaxGetInfinite_" + item.SortNum + "' id='IsEDMaxGetInfinite_" + item.SortNum + "' class='form-control'><option value='true' selected>是</option><option value='false'>否</option></select></td>";
        }

        //if ($("#IsNew").val() == 2) {
        //trHtml += "<td><span  id='BalancePerDayLimite_" + item.SortNum + "'data-name='BalancePerDayLimite'>" + item.BalancePerDayLimite + "</span></td>";
        //}
        //trHtml += "<td><span data-name='PerLimit'>" + item.PerLimit + "</span></td>";   
        if (item.Provide == "商家") {
            var jsStr = 'Edit.showShopList("' + item.ProvideShopList + '")';
            trHtml += "<td><a class='btn btn-xs green' data-sort=" + item.SortNum + " onclick='" + jsStr + "'><i class='icon-reorder icon-white'></i>" + item.Provide + "</a></td>";
        }
        else if (item.Provide == "商场") {
            trHtml += "<td><span data-name='Provide'>" + item.Provide + "</span></td>";
        }
        trHtml += "<td><span data-name='IsSupportPassword'>" + item.IsSupportPassword + "</span></td>";
        //trHtml += "<td><span data-name='CardVoucherStatus'>" + item.CardVoucherStatus + "</span></td>";
        // }
        trHtml += "<td><span data-name='CardVoucherStatus'>" + item.CardVoucherStatus + "</span></td>";
        trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editContent(this)' style='display:none'><i class='icon-edit icon-white'></i>编辑</a><a class='btn btn-xs default black' onclick='Edit.delContent(this)'><i class='icon-trash'></i>删除</a></td>";

        if (sortNum == 0) {
            trHtml += "</tr>";
            $("#tblContent tbody").append(trHtml);
        }
        else {
            editetr.html(trHtml);
        }

        $("#trEmptyData").remove();

        //卡券奖励
        //var selectedRewardId = $("input[name='rewardPlanRadios']:checked")[0].id;
        //if (selectedRewardId == "cardVoucherRadio") {
        console.log(item.Available);
        $("#UseNumber_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, max: item.Available, maxlength: 9, dataTriggerUseNumber: rewardPlan, messages: { required: "请输入本次投放量", max: "投放量不能大于可用券数量", maxlength: "最多输入9位", digits: "请输入数字", min: "投放量不能小于1" } });
        $("#PerLimit_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, maxlength: 9, dataTriggerPerLimit: rewardPlan, messages: { required: "每人最多领取数量", digits: "请输入数字", min: "领取数量不能小于1", maxlength: "最多输入9位" } });

        if (isPromotion) {
            $("#EPEDMaxGet_" + item.SortNum).rules("add", { digits: true, min: 0, maxlength: 9, dataTriggerEPEDMaxGet: rewardPlan, messages: { digits: "请输入数字", min: "领取数量不能小于0", maxlength: "最多输入9位" } });
            $("#PerDayLimite_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, maxlength: 9, dataTriggerPerDayLimite: rewardPlan, messages: { required: "请输入每日上限", digits: "请输入数字", min: "每日上限不能小于1", maxlength: "最多输入9位" } });

        }
        //if (isPromotion) {
        //    $("#PerLimit_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerPerLimit: rewardPlan, messages: { required: "每人最多领取数量", digits: "请输入数字", min: "领取数量不能小于1" } });
        //    $("#PerDayLimite_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerPerDayLimite: rewardPlan, messages: { required: "每日最多领取数量", digits: "请输入数字", min: "领取数量不能小于1" } });
        //    $("#IsEPMaxGetInfinite_" + item.SortNum).rules("add", { dataTriggerIsEPMaxGetInfinite: rewardPlan, messages: {} });
        //    $("#IsEDMaxGetInfinite_" + item.SortNum).rules("add", { dataTriggerIsEDMaxGetInfinite: rewardPlan, messages: {} });
        //} else {
        //    $("#PerLimit_" + item.SortNum).rules("add", { dataTriggerPerLimit: rewardPlan, messages: { } });
        //    $("#PerDayLimite_" + item.SortNum).rules("add", { dataTriggerPerDayLimite: rewardPlan, messages: { } });
        //    $("#IsEPMaxGetInfinite_" + item.SortNum).rules("add", { dataTriggerIsEPMaxGetInfinite: rewardPlan, messages: {} });
        //    $("#IsEDMaxGetInfinite_" + item.SortNum).rules("add", { dataTriggerIsEDMaxGetInfinite: rewardPlan, messages: {} });
        //}
    }

    //编辑奖励计划
    var editTr = null;
    var editContent = function (elem) {
        clearText();
        $("#hxTitle").html("编辑领取内容");
        editTr = $(elem).parents("tr");

        var rewardPlan = {
            startDay: $(editTr).find('input[data-name="StartDay"]').val(),
            endDay: $(editTr).find('input[data-name="EndDay"]').val(),
            RewardType: $(editTr).find('input[data-name="RewardType"]').val(),
            SortNum: $(editTr).find('input[data-name="SortNum"]').val(),
            RewardTitle: $(editTr).find('span[data-name="RewardTitle"]').text(),
            PerLimit: $(editTr).find('span[data-name="PerLimit"]').text(),
            EPEDMaxGet: $(editTr).find('span[data-name="EPEDMaxGet"]').text() == "" ? 0 : $(editTr).find('span[data-name="EPEDMaxGet"]').text(),
        };

        //$("#StartDay").val(rewardPlan.startDay);
        //$("#EndDay").val(rewardPlan.endDay);
        $("#SortNum").val(rewardPlan.SortNum);

        //奖励积分
        if (rewardPlan.RewardType == 1) {
            $("#bonusRadio").click();
            $("#Points").val(rewardPlan.RewardTitle);
            $("#GetLimit").val(rewardPlan.PerLimit);
        }
        //券奖励
        if (rewardPlan.RewardType == 2) {
            $("#cardVoucherRadio").click();
            GetCouponView($("#MallID").val());
        }

        $('#divShowReward').modal('show');
    }

    //删除奖励计划（TR）
    var delContent = function (elem) {
        if (confirm("确认要删除该记录？")) {
            isEditContent = 1;
            $(elem).parents("tr").remove();

            if ($("#tblContent tbody tr").length == 0) {
                $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='16' style='text-align: center;'>暂无数据</td></tr>");
            }
            editTr = $(elem).parents("tr");

            var sortNum = $(editTr).find('input[data-name="SortNum"]').val();

            //数据数据集合中该条数据
            Edit.arryRewardPlan.forEach(function (rp, i) {
                if (rp.SortNum == sortNum) {
                    Edit.arryRewardPlan.splice(i, 1);//从数组中删除元素
                }
            })
        }
    }



    //删除奖励计划（TR）
    var delContent2 = function (elem) {
        if (confirm("确认要删除该记录？")) {

            $(elem).parents("tr").remove();
            if ($("#tblContent tbody tr").length == 0) {
                $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='9' style='text-align: center;'>暂无数据</td></tr>");
            }
        }
    }



    //获取奖励计划
    var getContentInfo = function () {
        var resultStr = "";
        $("#tblContent tbody tr").each(function (i, tr) {
            var rewardPlan = {
                ID: $(tr).find('span[data-name="ID"]').text(),
                StartDay: $(tr).find('span[data-name="StartDay"]').text(),
                EndDay: $(tr).find('span[data-name="EndDay"]').text(),
                CardVoucherID: $(tr).find('span[data-name="CardVoucherID"]').text(),
                UseNumber: $(tr).find('input[data-name="UseNumber"]').val(),
                PerDayLimite: $(tr).find('input[data-name="PerDayLimite"]').val(),
                CardVoucherTypeID: $(tr).find('span[data-name="CardVoucherTypeID"]').text(),
                PerLimit: $(tr).find('input[data-name="PerLimit"]').val(),
                EPEDMaxGet: $(tr).find('input[data-name="EPEDMaxGet"]').val() == "" ? 0 : $(tr).find('input[data-name="EPEDMaxGet"]').val(),
                IsEPMaxGetInfinite: $(tr).find('select[data-name="IsEPMaxGetInfinite"]').val(),
                IsEDMaxGetInfinite: $(tr).find('select[data-name="IsEDMaxGetInfinite"]').val(),
            };

            //有效
            Edit.arryRewardPlan.push(rewardPlan);
        });

        if (arrry.length > 0) {
            resultStr = JSON.stringify(arrry);
        }
        else {
            resultStr = "";
            alert("请至少添加一条奖励计划");
            return false;
        }

        return resultStr;
    }

    var setFirstImg = function (photo) {
        if (photo) {
            return App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(photo, 50, 1);
        }
        else {
            return "";
        }

    }


    var initValidateCoupon = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        formRewardPlan.validate({
            errorElement: 'span', //default input error message container
            //errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                StartDay: {
                    required: true,
                    digits: true,
                    //compareTime: true
                },
                EndDay: {
                    required: true,
                    digits: true,
                    //compareTime: $("#StartDay").val()
                },
            },
            messages: {
                StartDay: {
                    required: "请填写起始天数",
                    digits: "请输入数字",
                    //compareTime: "起始天数需小于"
                },
                EndDay: {
                    required: "请填写结束天数",
                    digits: "请输入数字",
                    //compareTime: "结束天数需大于其起始天数"
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }


        });

        formEditeReward.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //ChangeNum: {
                //    required: true,
                //    integer:true,
                //    //compareTime: true
                //},
                txt_UpdateStoreCount: {
                    required: true,
                    integer: true,
                    maxlength: 9
                },

            },
            messages: {
                //ChangeNum: {
                //    required: "请填更改数量",
                //    integer: "请输入非0的调整量",
                //    //compareTime: "起始天数需小于"
                //},
                txt_UpdateStoreCount: {
                    required: "请填更改数量",
                    integer: "请输入非0的调整量",
                    maxlength: "最多输入9位"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }


        });


        formEditeRewardPromotion();

        //拓展验证方法
        jQuery.validator.addMethod("compareTime", function (value, element, params) {

            return !App.compareDateTime(params, value);
        }, "生效时间不能小于最晚时间");

        //拓展验证方法
        jQuery.validator.addMethod("dataTriggerUseNumber", function (value, element, params) {
            params.UseNumber = value;

            if ($("#BalanceUseNumber_" + params.SortNum)) {
                $("#BalanceUseNumber_" + params.SortNum).html(value);
                params.BalanceUseNumber = value;
            }
            return true;
        }, "");
        //拓展验证方法
        jQuery.validator.addMethod("dataTriggerPerDayLimite", function (value, element, params) {
            params.PerDayLimite = value;

            //if ($("#BalancePerDayLimite_" + params.SortNum)) {
            //    $("#BalancePerDayLimite_" + params.SortNum).html(value);
            //    params.BalancePerDayLimite = value;
            //}
            return true;
        }, "");

        jQuery.validator.addMethod("dataTriggerPerLimit", function (value, element, params) {
            params.PerLimit = value;

            //if ($("#BalancePerLimit_" + params.PerLimit)) {
            //    $("#BalancePerLimit_" + params.PerLimit).html(value);
            //    params.PerLimit = value;
            //}
            return true;
        }, "");

        jQuery.validator.addMethod("dataTriggerEPEDMaxGet", function (value, element, params) {
            params.EPEDMaxGet = value;

            //if ($("#BalancePerLimit_" + params.PerLimit)) {
            //    $("#BalancePerLimit_" + params.PerLimit).html(value);
            //    params.PerLimit = value;
            //}
            return true;
        }, "");

        jQuery.validator.addMethod("dataTriggerIsEPMaxGetInfinite", function (value, element, params) {
            params.IsEPMaxGetInfinite = value;
            return true;
        }, "");

        jQuery.validator.addMethod("dataTriggerIsEDMaxGetInfinite", function (value, element, params) {
            params.IsEDMaxGetInfinite = value;
            return true;
        }, "");

        jQuery.validator.addMethod("integer", function (value, element, params) {
            params.PerLimit = value;

            var integer = /^-?[1-9]\d*$/;
            if (integer.test(value)) {
                return true;
            }
            else {
                return false;
            }
            return true;
        }, "请输入整数");

        //初始化验证方法
        Edit.arryRewardPlan = arpArr;

        //for (var i = 0; i < Edit.arryRewardPlan.length; i++) {
        //    $("#UseNumber_" + Edit.arryRewardPlan[i].SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerUseNumber: Edit.arryRewardPlan[i], messages: { required: "请输入本次投放量", digits: "请输入数字", min: "投放量不能小于1" } });
        //    if (isPromotion) {
        //        $("#PerDayLimite_" + Edit.arryRewardPlan[i].SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerPerDayLimite: Edit.arryRewardPlan[i], messages: { required: "每日最多领取数量", digits: "请输入数字", min: "领取数量不能小于1" } });
        //        $("#PerLimit_" + Edit.arryRewardPlan[i].SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerPerLimit: Edit.arryRewardPlan[i], messages: { required: "每人最多领取数量", digits: "请输入数字", min: "领取数量不能小于1" } });
        //        $("#IsEPMaxGetInfinite_" + Edit.arryRewardPlan[i].SortNum).rules("add", { dataTriggerIsEPMaxGetInfinite: Edit.arryRewardPlan[i], messages: {} });
        //        $("#IsEDMaxGetInfinite_" + Edit.arryRewardPlan[i].SortNum).rules("add", { dataTriggerIsEDMaxGetInfinite: Edit.arryRewardPlan[i], messages: {} });
        //    } else {
        //        $("#PerDayLimite_" + Edit.arryRewardPlan[i].SortNum).rules("add", { dataTriggerPerDayLimite: Edit.arryRewardPlan[i], messages: { } });
        //        $("#PerLimit_" + Edit.arryRewardPlan[i].SortNum).rules("add", { dataTriggerPerLimit: Edit.arryRewardPlan[i], messages: { } });
        //        $("#IsEPMaxGetInfinite_" + Edit.arryRewardPlan[i].SortNum).rules("add", { dataTriggerIsEPMaxGetInfinite: Edit.arryRewardPlan[i], messages: {} });
        //        $("#IsEDMaxGetInfinite_" + Edit.arryRewardPlan[i].SortNum).rules("add", { dataTriggerIsEDMaxGetInfinite: Edit.arryRewardPlan[i], messages: {} });
        //    }
        // }

        $('#txtArticle').xheditor({
            tools: 'skin1',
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
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });

        //预览
        $(".mobilePreview a").click(function () {
            $("#divShow_mobilebox").modal("show").find(".mp-inner").html(window.filterXSSVal($("#" + $(this).attr('data-id') + "").val()));
        });
    }
    /*-------------END 券信息处理-------------*/


    //报名表单设置

    //初始化
    var initWriteRIIInfo = function () {
        var data = "";
        if (pSingleFieldList != null && pSingleFieldList.length > 0) {
            for (var i in pSingleFieldList) {
                data += writeRIIInfo(pSingleFieldList[i].ID, pSingleFieldList[i].Desc, pSingleFieldList[i].Icon, pSingleFieldList[i].IsMust, pSingleFieldList[i].Type);
            }
            $("#isWriteRIInfo table tbody").append(data);
            $("#isWriteRIInfo table tbody tr").first().find(".icon-arrow-up").parent().attr("disabled", "disabled");
            $("#isWriteRIInfo table tbody tr").last().find(".icon-arrow-down").parent().attr("disabled", "disabled");
        }
    }
    //报名字段
    var showWriteRIIInfo = function () {
        $("#div_writeRIIInfo").modal("show");

        var defaultIds = []; //默认选中0, 2, 3, 4
        if ($("#isWriteRIInfo table tbody tr").length > 0) {
            $("#isWriteRIInfo table tbody tr").each(function () {
                defaultIds.push($(this).data("id"));
            })
        }
        var defaultCustomIds = []; //默认选中
        if ($("#isWriteRIInfo table tbody tr").length > 0) {
            $("#isWriteRIInfo table tbody tr").each(function () {
                defaultCustomIds.push($(this).data("id"));
            })
        }

        $.ajax({
            type: "POST",
            data: { mallID: $("#MallID").val() },
            url: "/Promotion/GetWriteRIIInfo",
            success: function (res) {
                //res = d;
                if (res != null && res != "" && res.d != null) {
                    var data1 = "";
                    for (var i in res.d) {
                        if (defaultCustomIds.length > 0) {
                            if ($.inArray(res.d[i].ID, defaultCustomIds) > -1) {
                                data1 += "<label title=\"" + res.d[i].Desc + "\"><input type=\"checkbox\" checked name=\"ckb_wriField\" data-id=\"" + res.d[i].ID + "\" data-icon=\"" + res.d[i].Icon + "\" data-field-type=\"" + res.d[i].Type + "\">" + res.d[i].Desc + "</label>";
                            }
                            else {
                                data1 += "<label title=\"" + res.d[i].Desc + "\"><input type=\"checkbox\" name=\"ckb_wriField\" data-id=\"" + res.d[i].ID + "\" data-icon=\"" + res.d[i].Icon + "\" data-field-type=\"" + res.d[i].Type + "\">" + res.d[i].Desc + "</label>";
                            }
                        }
                        else {
                            if (res.d[i].IsChecked) {
                                data1 += "<label title=\"" + res.d[i].Desc + "\"><input type=\"checkbox\" checked name=\"ckb_wriField\" data-id=\"" + res.d[i].ID + "\" data-icon=\"" + res.d[i].Icon + "\" data-field-type=\"" + res.d[i].Type + "\">" + res.d[i].Desc + "</label>";
                            }
                            else {
                                data1 += "<label title=\"" + res.d[i].Desc + "\"><input type=\"checkbox\" name=\"ckb_wriField\" data-id=\"" + res.d[i].ID + "\" data-icon=\"" + res.d[i].Icon + "\" data-field-type=\"" + res.d[i].Type + "\">" + res.d[i].Desc + "</label>";
                            }
                        }
                    }
                    $("#div_wriFields").html(data1);
                }
            },
            error: function (res) { }
        });
    }
    //选择报名表单字段
    var chooseWriteRIIInfo = function () {
        var r = true;
        var arr = [];
        var data = "";
        //$("input[name='ckb_wriField']:checked").each(function () {
        $("input[name='ckb_wriField']").each(function () {
            if ($(this).is(":checked")) {
                var txt = $(this).parent(0).text();
                if (arr.indexOf(txt) > -1) {
                    alert("“" + txt + "”不能选多个");
                    r = false;
                    return;
                }
                arr.push(txt);
                if (checkRepeat($(this).data("id"))) {
                    data += writeRIIInfo($(this).data("id"), txt, $(this).attr("data-icon"), true, $(this).data("field-type"));
                }
            }
            else {
                removeNoCheck($(this).data("id"));
            }
        })
        if (r) {
            $("#isWriteRIInfo table tbody").append(data);
            setItemState();
            $("#div_writeRIIInfo").modal("hide");
        }
    }
    //验证不能重复选择
    var checkRepeat = function (id) {
        var i = true;
        $("#isWriteRIInfo table tbody tr").each(function () {
            if ($(this).data("id") == id) {
                i = false;
                return;
            }
        })
        return i;
    }
    //验删除未选择的
    var removeNoCheck = function (id) {
        $("#isWriteRIInfo table tbody tr").each(function () {
            if ($(this).data("id") == id) {
                $(this).remove();
                return;
            }
        })
    }
    //填充表格
    var writeRIIInfo = function (id, desc, icon, ismust, fieldType) {
        var data = "";
        data += "<tr data-id=\"" + id + "\" data-desc=\"" + desc + "\" data-icon=\"" + icon + "\" data-field-type=\"" + fieldType + "\">";
        data += "<td>" + desc + "</td>";
        //if (fieldType == "5" || fieldType == "10") {
        //    data += "<td></td>";
        //} else {
        //    data += "<td><a href=\"javascript:void(0)\" onclick=\"Edit.showIconModal(this)\"><img src=\"" + App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(icon, 32, 1) + "\" alt=\"\" width=\"30\" height=\"30\"></a></td>";
        //}
        if (!ismust)
            data += "<td><div class=\"col-md-6\"><select name=\"wriRequired\" class=\"form-control\"><option value=\"1\">是</option><option value=\"0\" selected>否</option></select></div></td>";
        else
            data += "<td><div class=\"col-md-6\"><select name=\"wriRequired\" class=\"form-control\"><option value=\"1\">是</option><option value=\"0\">否</option></select></div></td>";
        data += "<td><a href=\"javascript:void(0)\" class=\"btn default btn-xs purple\" onclick=\"Edit.writeRISortItemUp(this)\"><i class=\"icon-arrow-up\"></i></a>" +
            "<a href=\"javascript:void(0)\" class=\"btn default btn-xs purple\" onclick=\"Edit.writeRISortItemDown(this)\"><i class=\"icon-arrow-down\"></i></a></td>";
        data += "<td><a href=\"javascript:void(0)\" class=\"btn default btn-xs purple\" onclick=\"Edit.writeRIDelItem(this)\"><i class=\"icon-remove\"></i>删除</a></td></tr>";
        return data;
    }
    //上移
    var writeRISortItemUp = function (t) {
        var tr = $(t).parents("tr");
        tr.insertBefore(tr.prev());
        setItemState();
        //$("#isWriteRIInfo table tbody tr").find(".icon-arrow-up").parent().removeAttr("disabled");
        //$("#isWriteRIInfo table tbody tr").find(".icon-arrow-down").parent().removeAttr("disabled");
        //$("#isWriteRIInfo table tbody tr").first().find(".icon-arrow-up").parent().attr("disabled", "disabled");
        //$("#isWriteRIInfo table tbody tr").last().find(".icon-arrow-down").parent().attr("disabled", "disabled");
    }
    //下移
    var writeRISortItemDown = function (t) {
        var tr = $(t).parents("tr");
        tr.insertAfter(tr.next());
        setItemState();
        //$("#isWriteRIInfo table tbody tr").find(".icon-arrow-up").parent().removeAttr("disabled");
        //$("#isWriteRIInfo table tbody tr").find(".icon-arrow-down").parent().removeAttr("disabled");
        //$("#isWriteRIInfo table tbody tr").first().find(".icon-arrow-up").parent().attr("disabled", "disabled");
        //$("#isWriteRIInfo table tbody tr").last().find(".icon-arrow-down").parent().attr("disabled", "disabled");
    }
    //删除
    var writeRIDelItem = function (t) {
        $(t).parents("tr").remove();
        setItemState();
    }
    //设置箭头状态
    var setItemState = function () {
        $("#isWriteRIInfo table tbody tr").find(".icon-arrow-up").parent().removeAttr("disabled");
        $("#isWriteRIInfo table tbody tr").find(".icon-arrow-down").parent().removeAttr("disabled");
        $("#isWriteRIInfo table tbody tr").first().find(".icon-arrow-up").parent().attr("disabled", "disabled");
        $("#isWriteRIInfo table tbody tr").last().find(".icon-arrow-down").parent().attr("disabled", "disabled");
    }
    //修改图标弹出
    var rindex = 0;
    var showIconModal = function (t) {
        $("#div_writeRIIIcon").modal("show");
        var src = $(t).find("img").attr("src");
        if (src != "") {
            $("#img_WRIIcon").attr("src", src);
            $("#hi_WRIIcon").val($(t).parents("tr").attr("data-icon"));
        }
        rindex = $(t).parents("tr").index();
    }
    //修改图标
    var changeIcon = function () {
        var src = $("#img_WRIIcon").attr("src");
        $("#isWriteRIInfo table tbody tr").eq(rindex).find("img").attr("src", src);
        $("#isWriteRIInfo table tbody tr").eq(rindex).attr("data-icon", $("#hi_WRIIcon").val());
        $("#div_writeRIIIcon").modal("hide");
    }

    var groupCoupon = '<thead>   <tr> <th>ID</th><th>种类</th><th>券名称</th><th>投放量</th><th>剩余量</th><th>每日上限</th><th>今日剩余</th><th>每人最多领取</th><th>操作</th></tr></thead> <tbody> <tr id="trEmptyData"> <td colspan="9" style="text-align: center;">暂无数据</td> </tr> </tbody> ';
    var mallCoupon = '<thead> <tr> <th>种类</th> <th>券编号</th> <th>券名称</th> <th>库存</th> <th>可用</th> <th>投放量</th> <th>剩余量</th> <th>每日上限</th> <th>今日剩余 <span class="tooltips" data-placement="bottom" data-original-title="1.今日剩余=每日上限-今日已领</br> 2.每日上限调整后可能导致今日剩余变为负数的情况，这不会影响第二天的库存发放。"><img src="/assets/img/help.png" alt="" /></span> </th> <th>每人至多领取</th> <th style="display:none">开启每人无限领取</th> <th style="display:none">开启每日无限领取</th> <th>发放方</th> <th>支持口令验证</th> <th>券状态</th> <th>操作</th> </tr> </thead> <tbody> <tr id="trEmptyData"> <td colspan="16" style="text-align: center;">暂无数据</td> </tr> </tbody> ';


    var groupCouponTr = function (data) {
        return ' <tr> <td data-CardVoucherID="' + data.ID + '"  data-id="0" data-Type="' + data.Type + '"   data-StartDay="' + data.FixedDateBegin + '"   data-EndDay="' + data.FixedDateEnd + '"   >' + data.ID + '</td> '
            + ' <td   >' + data.TypeName + '</td>'
            + ' <td   >' + data.Name + '</td>'
            + '<td> <div class="form-group"><input maxlength="8" type="text" style="  width:120px; " class="form-control"  name="UseNumber" value="0"  onblur="Edit.inputRewardChage(this);"  />  <span class="help-block"></span> </div> </td>'  // 投放量
            + '<td> <div  class="shengyu">0 </div> </td>'  //剩余量
            + '<td> <div  class="form-group"><input maxlength="8" type="text"  style="  width:120px; " class="form-control"  name="PerDayLimite" value="0" onblur="Edit.inputRewardChage(this);"   /> <span class="help-block"></span>  </div> </td>'//每日上限
            + '<td> 0 </td>'//今日剩余
            //    + '<td> <div  class="form-group"><input type="text" class="form-control"  style="  width:120px; "  name="BalancePerDayLimite" onblur="Edit.inputRewardChage(this);"  value="0"  /> <span class="help-block"></span>  </div> </td>'//今日剩余
            + '<td> <div  class="form-group"><input type="text"  maxlength="8" class="form-control" name="PerLimit"  style="  width:120px; " value="0" onblur="Edit.inputRewardChage(this);"   />  <span class="help-block"></span></div><input type="text" style="display: none;" class="form-control" name="EPEDMaxGet" value="1"/>< /td>' // 每人最多+默认的每人每日[只有猫酷券存在]
            + ' <td>  <a class="btn btn-xs default black" onclick="Edit.delContent2(this)"><i class="icon-trash"></i>删除</a> </td> </tr>';
    }

    var couponChange = function (_this) {

        var val = $(_this).val();
        var Ischecked = $(_this).is(':checked');
        if (val == "2" && Ischecked)// 集团
        {
            $("#tblContent").html("");
            $("#tblContent").html(groupCoupon);
        }
        else {
            $("#tblContent").html("");
            $("#tblContent").html(mallCoupon);
        }

    }

    var formEditeReward2 = $("#formEditeReward2");

    //编辑投放数量
    var updateEditeRewardShow = function (_this, id, name, useNum) {

        var targer = _this;
        var tds = "<td>" + id + "</td><td>" + name + "</td><td>" + useNum + "</td>";
        $("#div_UpdateStoreCount2").modal('show');
        $("#txt_UpdateStoreCount2").val("0")

        $("#UpdateStoreCountTr").html(tds);
        $("#btnConfirm2").unbind().on("click", function () {
            var val = $("#txt_UpdateStoreCount2").val();

            var radio = $("#formEditeReward2").find("input[name='inlineRadioOptions']:checked").val();

            var name = $(targer).find("input").attr("name");

            var tr = $(targer).parent().parent();
            //var v = 0;
            //if (radio == 1) {
            //    v = (val * 1) + ($(targer).text() * 1);
            //}
            //else {
            //    v = ($(targer).text() * 1)-(val * 1);
            //}

            switch (name) {
                case "BalanceUseNumber"://剩余投放量

                    var useNumber = $(tr).find("td input[name='UseNumber']")
                    var useN = 0;
                    var shengyu = 0;
                    if (radio == 1) {
                        useN = (val * 1) + (useNumber.val() * 1);
                        shengyu = ($(targer).find("._txt").text() * 1) + (val * 1);
                    }
                    else {
                        useN = (useNumber.val() * 1) - (val * 1);
                        shengyu = ($(targer).find("._txt").text() * 1) - (val * 1);
                    }
                    if (useN <= 0 || shengyu <= 0) {
                        App.showTips("剩余投放量不能小于0");
                        return;
                    }

                    $(targer).find("._txt").text(shengyu);
                    $(targer).find("input[name='BalanceUseNumber']").val(shengyu)

                    $(useNumber).val(useN);
                    $(useNumber).parent().find("._txt").text(useN);
                    break;
                case "PerDayLimite":  //每日上线

                    var v = 0;
                    if (radio == 1) {
                        v = (val * 1) + ($(targer).text() * 1);
                    }
                    else {
                        v = ($(targer).text() * 1) - (val * 1);
                    }

                    if (v <= 0) {
                        App.showTips("每日上限不能小于0");
                        return;
                    }
                    $(targer).find("._txt").text(v);
                    $(tr).find("td input[name='PerDayLimite']").val(v);
                    break;
                case "PerLimit": //每人最多
                    var v = 0;
                    if (radio == 1) {
                        v = (val * 1) + ($(targer).text() * 1);
                    }
                    else {
                        v = ($(targer).text() * 1) - (val * 1);
                    }

                    if (v <= 0) {
                        App.showTips("每人最多领取不能小于0");
                        return;
                    }
                    $(targer).find("._txt").text(v);
                    $(tr).find("td input[name='PerLimit']").val(v);
                    break;
                default:
            }

            $('#div_UpdateStoreCount2').modal('hide');
        })


    }


    var formEditeRewardPromotion = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);


        formEditeReward2.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

                txt_UpdateStoreCount2: {
                    required: true,
                    integer: true,
                    maxlength: 9
                },
            },
            messages: {
                txt_UpdateStoreCount2: {
                    required: "请填更改数量",
                    integer: "请输入非0的调整量",
                    maxlength: "最多输入9位"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }


        });

    }
    var inputRewardChage = function (_this) {

        var name = $(_this).attr("name");
        var val = $(_this).val();
        var msg = $(_this).parent().find(".help-block");
        var tr = $(_this).parent().parent().parent();
        var thisTd = $(_this).parent().parent();

        if ($(msg).length > 1) {
            $(msg).eq(0).remove();
        }



        if (isNaN(val)) {

            $(thisTd).addClass("has-error");
            $(msg).text("请输入有效数字");
            return;
        }
        else {
            $(thisTd).removeClass("has-error");
            $(msg).text("");
        }
        if (Number(val) <= 0 || !Tools.isPositiveNum(val)) {
            $(thisTd).addClass("has-error");
            $(msg).text("请输入大于0的正整数");
            return;
        }
        else {
            $(thisTd).removeClass("has-error");
            $(msg).text("");
        }

        switch (name) {
            case "UseNumber":// 投放量
                $(tr).find(".shengyu").text(val);
                break;
            case "PerDayLimite"://每日上限
                break;
            case "BalancePerDayLimite":  //今日剩余
                break;
            case "PerLimit": //每人最多
                break;
            default:
        }

    }

    var getGroupCoupinData = function () {
        var data = [];
        $("#tblContent tbody tr:not(#trEmptyData)").each(function (k, v) {

            var rewardPlan = {
                ID: $(v).find("td").eq(0).data("id"),
                CardVoucherID: $(v).find("td").eq(0).data("cardvoucherid"),
                CardVoucherTypeID: $(v).find("td").eq(0).data("type"),// 券类型id
                RewardTitle: $(v).find("td").eq(2).text(),
                StartDay: "0", //$(v).find("td").eq(0).data("startday"),
                EndDay: "0",// $(v).find("td").eq(0).data("endday"),
                UseNumber: $(v).find("td").eq(3).find("input[name='UseNumber']").val(),// 投放量
                PerDayLimite: $(v).find("td").eq(5).find("input[name='PerDayLimite']").val(),// //每日上限
                PerLimit: $(v).find("td").eq(7).find("input[name='PerLimit']").val(),// // 每人最多
                EPEDMaxGet: 0,// $(v).find("td").eq(8).find("input[name='EPEDMaxGet']").val() == undefined ? 0 : $(v).find("td").eq(8).find("input[name='EPEDMaxGet']").val(),// // 每人每日最多
                IsEPMaxGetInfinite: false,
                IsEDMaxGetInfinite: false,
                RewardType: 2,// 奖励类型  2 为券奖励

            };
            data.push(rewardPlan);

        });

        return data;

    }



    var inputYz = function (_this) {
        var name = $(_this).attr("name");
        var val = $(_this).val();
        var msg = $(_this).parent().find(".help-block");
        var tr = $(_this).parent().parent().parent();
        var thisTd = $(_this).parent().parent();
        if (isNaN(val)) {
            if ($(msg).text() == "") {
                $(thisTd).addClass("has-error");
                $(msg).text("请输入有效数字");
            }
            return false;
        }

        if (Number(val) <= 0 || !Tools.isPositiveNum(val)) {
            $(thisTd).addClass("has-error");
            if ($(msg).text() == "") {
                $(msg).text("请输入大于0的正整数");
            }
            return false;
        }

        return true;

    }

    // 显示优惠核心配置
    var addCoreContent = function () {
        $("#divShowCore").modal('show');
    };
    //监听弹框内部发送表单填写的信息
    var getPayMessage = function () {
        window.addEventListener("message", e => {
            //let { type } = e.data;
            let { type, fromSource } = e.data;
            if (type == "mp-paymessage") {
                let { resResult, titledata } = fromSource
                let id = resResult?.d?.ID || null
                if (titledata && titledata.BusiTypeName != "" && titledata.SceneName!="") {
                    $("#hxCoreTitle2").html(`<span style="color: rgb(48, 48, 48); font-weight: bold;">${titledata.BusiTypeName} ${titledata.SceneName}</span> <text style="font-weight: normal;color: rgb(96, 98, 102);">${($("#hidCopy").val()=="1" || $("#ID").val() == "0") ? "" : $("#ID").val() || ""}</text>`)
                }
                this.dialogSelectPayVisible = false;  
                var res = e.data.fromSource.resResult;
                if (res.m == 1) {
                    var commpageID = res.d.ID;
                    $("#Hid_CommpageID").val(commpageID);
                    $("#divShowCore").modal('hide');
                    var framUrl = $("#Hid_Commpage").val() + "?mallID=" + $("#MallID").val() + "&SceneID=" + $("#Hid_Commpage_SceneID").val() + "&BusiType=" + $("#Hid_Commpage_BusiType").val() + "&ID=" + commpageID;
                    if ($("#ID").val() != "" && $("#ID").val() != "0") {
                        framUrl += "&BusinessID=" + $("#ID").val();
                    }
                    $("#iframeCore").attr("src", framUrl);
                }
            }
            if (type == "mp-paypoststart") {
                //this.isConfirmDisabled = true;
                //保存按钮禁用
                $("#btnCoreConfirm").prop("disabled", false);
            }
            if (type == "mp-paypostend") {
                //this.isConfirmDisabled = false;
                // 保存按钮启用
            }
        });
    };
    //向弹框内部要信息
    var confirmPayHandle = function () {
        document.getElementById("iframeCore").contentWindow.postMessage(
            {
                type: "mp-wantmessage"
            },
            "*"
        );
    };
    // 
    var getMessage = function () {
        window.addEventListener("message", e => {
            this.dialogSelectInfoVisible = false;
            let { type, fromSource } = e.data;
            if (type == "mp-shopmessage") {
                console.log(fromSource, "fromSon2");
            }
        });
    };

   /* var getShopMessage = function () {
        window.addEventListener('message', (e) => {
            let { type, fromSource, operationType } = e.data;
            debugger
            if (type == 'mp-shopmessage') {
                if (operationType == 'confirm') {
                    Edit.executeCount++;
                    Edit.selShopIdList = fromSource;
                    $("#spShopCount").html(fromSource.length);
                } else if (operationType == 'cancel') {
                    // 取消关闭弹窗即可
                } else if (operationType == 'delete') {
                    // 清除之前选中数据
                    Edit.selShopIdList = [];
                    $("#spShopCount").html(0);
                }
                $("#divShowSelShop").modal('hide');
            }
        })
    };

    var initSelectShop = function (data) {
        $("#iframeActivityShopSel").attr("src", Menu.$SiteDomain_MP + "a/commpage/shop?mallId=" + $("#MallID").val() + "&status=1");
        $($("#iframeActivityShopSel")).off("load").on("load", function () {
            document.getElementById("iframeActivityShopSel").contentWindow.postMessage(
                {
                    type: 'mp-pagemessage',
                    fromSource: {
                        searchData: data,
                    },
                },
                '*'
            )
        });

        $("#divShowSelShop").modal('show');

    }*/

    var PlusLabel = function () {
        if ($("#tbRemark tbody tr").length >= 3) {
            App.showTips("最多添加3个标签");
            return;
        }
        $('#LabelTitle').val("");//文字
        $('#LabelSort').val("");//排序
        $("#div_PluhLabel").modal('show');
        remarkIndex = -1;
    };
    // 新增或编辑标签
    var doAddOrEditRemark = function () {
        if (remarkIndex > -1) {
            $("#tbRemark tbody tr").eq(remarkIndex).find('td[data-name="Text"]').text($('#LabelTitle').val());
            $("#tbRemark tbody tr").eq(remarkIndex).find('td[data-name="Order"]').text($('#LabelSort').val());
        } else {
            var trHtml = "";
            trHtml = "<tr>";
            trHtml += "<td data-name='Text'>" + $('#LabelTitle').val() + "</td>";//文字
            trHtml += "<td data-name='Order'>" + $('#LabelSort').val() + "</td>";//排序
            trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editRemark(this)'><i class='icon-edit'></i>编辑</a>";
            trHtml += " <a class='btn btn-xs btn-danger' onclick='Edit.delRemark(this)'><i class='icon-trash'></i>删除</a></td>";
            trHtml += "</tr>";
            $("#tbRemark tbody").append(trHtml);
        }
        $("#div_PluhLabel").modal('hide');

    };
    //编辑
    var editRemark = function (elem) {

        var text = $(elem).parents("tr").find('td[data-name="Text"]').text();
        var order = $(elem).parents("tr").find('td[data-name="Order"]').text();
        $('#LabelTitle').val(text);//文字
        $('#LabelSort').val(order);//排序

        $('#div_PluhLabel').modal('show');
        remarkIndex = $(elem).parents("tr").index();
    }
    // 删除
    var delRemark = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();
        }
    }

    return {
        //main function to initiate the module
        init: function (model) {
            handleEdit(model);
            getPayMessage()
            //暂时隐掉分享
            //$(".weixin_share").hide();

            $("#MallCoupon").change(function () {
                couponChange(this);
            });

            $("#GroupCoupon").change(function () {
                couponChange(this);
            });
            //divShowCore
            //$(".make-switch").bootstrapSwitch();

            //适用范围变更
         /*   $("#IsOpenScope").change(function () {
                $("#seller_ShopChoose").hide();
                if ($("#IsOpenScope").is(":checked")) {
                    checkClick("ScopeType", 0);
                    $(".IsOpenScopeClass").show();
                    $("#spShopCount").html(0);
                    Edit.selShopIdList = [];
                } else {
                    checkClick("ScopeType", 0);
                    $(".IsOpenScopeClass").hide();
                }
            });
            $("input[type='radio'][name='ScopeType']").change(function () {
                if (this.value == "2") {
                    $("#seller_ShopChoose").show();
                } else {
                    $("#spShopCount").html(0);
                    Edit.selShopIdList = [];
                    $("#seller_ShopChoose").hide();
                }
            });
            //选择商户
            getShopMessage();
            $("#seller_ShopChoose").click(function () {
                initSelectShop(Edit.selShopIdList);
            });*/

            $("#btnAddLabel").click(function () {
                PlusLabel();
            });
        },
        doAddContent2: doAddContent2,
        updateEditeRewardShow: updateEditeRewardShow,
        inputRewardChage: inputRewardChage,
        // 优惠核心
        addCoreContent: addCoreContent,
        getPayMessage: getPayMessage,
        confirmPayHandle: confirmPayHandle,
        getMessage: getMessage,
        //券信息
        addContent: addContent,
        delContent: delContent,
        delContent2: delContent2,
        doAddContent: doAddContent,
        editContent: editContent,
        arryRewardPlan: arryRewardPlan,
        showdivEditeReward: showdivEditeReward,
        updateEditeReward: updateEditeReward,
        setFirstImg: setFirstImg,
        showShopList: showShopList,
        showWriteRIIInfo: showWriteRIIInfo,
        chooseWriteRIIInfo: chooseWriteRIIInfo,
        writeRISortItemUp: writeRISortItemUp,
        writeRISortItemDown: writeRISortItemDown,
        writeRIDelItem: writeRIDelItem,
        showIconModal: showIconModal,
        changeIcon: changeIcon,
        removeNoCheck: removeNoCheck,
        selShopIdList: selShopIdList,
        doAddOrEditRemark: doAddOrEditRemark,
        editRemark: editRemark,
        delRemark: delRemark,
    };

}();