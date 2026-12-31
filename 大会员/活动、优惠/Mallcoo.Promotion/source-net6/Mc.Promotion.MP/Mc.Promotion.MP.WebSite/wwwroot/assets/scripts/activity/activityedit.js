var Edit = function () {
    var form = $('#form');
    var isPromotion = false;//true优惠，false活动
    var isInitUpdate = false;
    var headPhotos = null;
    var draggedHeadPhoto = -1;

    var renderHeadPhotos = function () {
        if (!headPhotos) return;
        var photos = headPhotos.getPhotos();
        var container = $('#activityHeadPhotoList').empty();
        if (photos.length === 0) {
            container.append($('<div class="activity-head-photo"></div>')
                .append($('<img alt="活动头图" draggable="false" />').attr('src', App.FullDefaultSrc)));
        }
        photos.forEach(function (path, index) {
            var card = $('<div class="activity-head-photo" draggable="true"></div>').attr('data-index', index);
            var src = App.ImgBaseURL + '/' + App.img_folder + '/' + App.getNewImage(path, 500, 1);
            card.append($('<img alt="活动头图" draggable="false" />').attr('src', src));
            card.append($('<button type="button" class="activity-head-photo-delete" data-action="delete" aria-label="删除图片" title="删除"></button>')
                .append($('<i class="icon-trash" aria-hidden="true"></i>')));
            container.append(card);
        });
        $('#hi_Photo').val(headPhotos.getPhoto());
        var cover = headPhotos.getPhoto();
        $('#img_Photo').attr('src', cover
            ? App.ImgBaseURL + '/' + App.img_folder + '/' + App.getNewImage(cover, 500, 1)
            : App.FullDefaultSrc);
        $('#img_Photo').closest('.thumbnail').hide();
        $('#btn_RemovePhoto').hide();
    };

    var initHeadPhotoEditor = function () {
        headPhotos = new ActivityHeadPhotoList([], $('#hi_Photo').val());
        renderHeadPhotos();
        $('#IsSupportCarousel').on('change', function () {
            $('#headPhotoFrequency').toggle(this.checked);
        });
        $('#activityHeadPhotoList').on('click', 'button[data-action]', function () {
            var index = Number($(this).closest('.activity-head-photo').attr('data-index'));
            headPhotos.remove(index);
            renderHeadPhotos();
        }).on('dragstart', '.activity-head-photo[draggable="true"]', function (event) {
            draggedHeadPhoto = Number($(this).attr('data-index'));
            event.originalEvent.dataTransfer.setData('text/plain', String(draggedHeadPhoto));
            event.originalEvent.dataTransfer.effectAllowed = 'move';
        }).on('dragover', '.activity-head-photo[draggable="true"]', function (event) {
            event.preventDefault();
        }).on('drop', '.activity-head-photo[draggable="true"]', function (event) {
            event.preventDefault();
            headPhotos.move(draggedHeadPhoto, Number($(this).attr('data-index')));
            draggedHeadPhoto = -1;
            renderHeadPhotos();
        }).on('dragend', '.activity-head-photo', function () {
            draggedHeadPhoto = -1;
        });
    };

    var cycleSessionItems = [];
    var selShopIdList = []; //选择的商户集合
    var executeCount = 0;

    var photoWidthNum = Number($("#Hid_PhotoWidth").val());
    var PhotoHeightNum = Number($("#Hid_PhotoHeight").val());
    var MidPhotoForListWidthNum = Number($("#Hid_MidPhotoForListWidth").val());
    var MidPhotoForListHeightNum = Number($("#Hid_MidPhotoForListHeight").val());
    var remarkIndex = -1;
    var actFilterIndex = -1;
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
            url: Menu.$Domain_Port_Url+ "/Promotion/GetPromotionCategoryList/",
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
            url: Menu.$Domain_Port_Url + "/Promotion/GetMemberCard/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var tempHtml = "";
                    //去掉绑定手机号
                    //$("#div_MemberCard").append(" <label class=\"checkbox-inline\"><input type=\"checkbox\" name=\"IsBindMobile\" id=\"IsBindMobile\"/>绑定手机号</label><br/><label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");
                    //增加付费会员选择项
                    if (res.isHasVip && res.vipName != null && res.vipName != "null" && res.vipName != "") {
                        $("#div_MemberCard").append(" <label class=\"checkbox-inline\" style=\"margin-left:-20px\">报名限定：</label><label id=\"lblVipCard\" class=\"checkbox-inline\"><input type=\"checkbox\" name=\"ckVipMemberCard\" id=\"ckVipMemberCard\"/>" + res.vipName + "</label><br/><label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");
                       /* $("#div_MemberCard").append(" <label class=\"checkbox-inline\" style=\"margin-left:-20px\">报名限定：</label>");
                        $(res.cardLevels).each(function (index, item) {
                            tempHtml = "<label class=\"checkbox-inline\"><input type=\"checkbox\"  name=\"VipMemberCard\" value=\"" + item.ID + "\" title=\"" + item.CardLevelName + "\" />" + item.CardLevelName + "</lable>";
                            $("#div_MemberCard").append(tempHtml);
                        });
                        $("#div_MemberCard").append("  <br/><label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");*/
                    } else {
                        $("#div_MemberCard").append("<label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");
                        //$("#div_MemberCard").append("<div id=\"lblVipCard\" style=\"display:none\"><label class=\"checkbox-inline\" style=\"margin-left:-20px\">报名限定：</label><label class=\"checkbox-inline\"><input type=\"checkbox\" name=\"ckVipMemberCard\" id=\"ckVipMemberCard\"/>" + res.vipName + "</label><br/></div><label class=\"checkbox-inline\" style=\"margin-left:-20px\">限定会员等级：</label>");
                    }
                    //循环组装数据
                    $(res.data).each(function (index, item) {
                        tempHtml = "<label class=\"checkbox-inline\"><input type=\"checkbox\"  name=\"MemberCard\" value=\"" + item.ID + "\" title=\"" + item.Title + "\" cardlevel=\"" + item.CardLevel + "\" />" + item.Title + "</lable>";
                        $("#div_MemberCard").append(tempHtml);
                    });
                    //tempHtml = "<label class=\"checkbox-inline\"><input type=\"checkbox\"  id=\"ckVipMemberCard\" />付费会员</lable>";
                    //$("#div_MemberCard").append(tempHtml);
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

                        if (!((pw >= 160 && pw == ph) || (pw == 160 && ph == 200)))
                        {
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
                'autoCropWidth': 160,
                'autoCropHeight': 160,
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

                        if (pw < 37 || (pw * 23 != ph * 37)) {
                            window.alert("请上传宽、高 37:23，最小宽度 370 PX ，大小在4M 以内的图片。建议尺寸 370 PX * 230 PX。支持png/jpg/jpeg/gif格式，RGB模式");
                            return false;
                        }

                        $("#img_PhotoForList_mid").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_PhotoForList_mid").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });*/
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
                        *//*if (pw < 750 || (pw * 34 != ph * 75)) {
                            if (pw != 750 || ph != 448) {
                                window.alert("请上传尺寸 " + photoWidthNum + " PX * " + PhotoHeightNum+" PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");
                                return false;
                            }
                        }*//*
                        if (pw != photoWidthNum || ph != PhotoHeightNum) {
                            window.alert("请上传尺寸 " + photoWidthNum + " PX * " + PhotoHeightNum + " PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");
                            return false;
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
                    if (headPhotos) {
                        if (!headPhotos.add(App.img_folder + "/" + resJSON.filePath))
                            App.showTips("活动头图最多上传10张");
                        renderHeadPhotos();
                    }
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
        $('.up_PhotoWeiXinUploadifyRef').cropper({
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
                if (data.resJSON && data.key == "up_PhotoWeiXinUploadifyRef") {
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

        // 视频
        initVideo();

    };
    var initVideo = function () {
        GoodVideo.init($("#img_video"), "VideoUrl", {
            whType: 0,
            width: 0,
            height: 0,
            mb: 20,
            sugWidth: 0,
            sugHeight: 0,
            actTips:"视频封面图默认显示为活动头图"
        }, function (resJSON) {
            if (resJSON.fileSize > 20971520) {
                setImgVideoDefaultValue();
                window.alert("请上传20M以内的视频");
            } else {
                //$("#Video").val(resJSON.fullPath);
            }
        }, function () {
            setImgVideoDefaultValue();
        }, null, "请上传20M以内的视频");
    }
    
    var setImgVideoDefaultValue = function(){
        if (($("#img_video").find("video") != null && $("#img_video").find("video").length > 0)) {
            $("#img_video").find("video")[0].src = "";
        } else {
            GoodVideo.setVideoValue($("#img_video"), "")
        }
    }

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

    //获取当前已填写的会员优惠价数据
    var getExistingMemberPriceData = function() {
        var existingData = {};
        $(".member-price-item").each(function() {
            var $item = $(this);
            var memberId = $item.data('member-id');
            var memberType = $item.data('member-type');
            var memberKey = memberType + '_' + memberId;
            
            var payType = $("input[name='MPayType_" + memberKey + "']:checked").val();
            if (payType) {
                existingData[memberKey] = {
                    memberId: memberId,
                    memberType: memberType,
                    payType: payType,
                    totalAmount: $("input[name='MTotalAmount_" + memberKey + "']").val() || '0',
                    payAmount: $("input[name='MPayAmount_" + memberKey + "']").val() || '0',
                    deductionBonus: $("input[name='MDeductionBonus_" + memberKey + "']").val() || '0'
                };
            }
        });
        return existingData;
    };

    var calculateMemberBonus = function(memberKey) {
        var scaler = $("#hidBonusScaler").val();
        var amount = $("#hidAmountScaler").val();
        if (scaler == "" || scaler == 0 || amount == "" || amount == 0) {
            return;
        }

        var $totalAmount = $("input[name='MTotalAmount_" + memberKey + "']");
        var $payAmount = $("input[name='MPayAmount_" + memberKey + "']");
        var $deductionBonus = $("input[name='MDeductionBonus_" + memberKey + "']");

        var totalAmount = $totalAmount.val();
        var payAmount = $payAmount.val();
        
        var myReg = /^(?=.*[1-9])\d{0,5}(?:\.\d{1,2})?$/;
        if (totalAmount != "" && totalAmount != "0" && !myReg.test(totalAmount)) {
            return;
        }
        if (payAmount != "" && payAmount != "0" && !myReg.test(payAmount)) {
            return;
        }
        
        if (floatMul(totalAmount, 1) < floatMul(payAmount, 1)) {
            $payAmount.val(totalAmount);
            $deductionBonus.val(0);
            return;
        }

        //与报名需要费用(amountChange)保持一致的金额积分换算比例
        var surplusAmount = floatMul((floatMul(totalAmount, 100) - floatMul(payAmount, 100)), 0.01);
        if (floatMul(surplusAmount, 100) % floatMul(amount, 1) == 0) {
            $deductionBonus.val(parseInt(surplusAmount / amount) * scaler);
        } else {
            var multiple = parseInt(surplusAmount / amount);
            var pay_amount = floatMul((floatMul(totalAmount, 100) - floatMul(amount, multiple * 100)), 0.01);
            $payAmount.val(pay_amount);
            $deductionBonus.val(floatMul(multiple, scaler));
        }
    };

    var updateMemberPriceList = function() {
        var $container = $("#divMemberPrice");
        
        var existingData = getExistingMemberPriceData();

        if (!$("#Registration").is(":checked") || !$("#IsNeedFee").is(":checked") || !$("#IsOpenMemberPrice").is(":checked")) {
            $container.empty();
            return;
        }

        var selectedMembers = [];
        $("#div_MemberCard input[name='MemberCard']:checked, #div_MemberCard input[name='VipMemberCard']:checked").each(function() {
            var $this = $(this);
            selectedMembers.push({
                id: $this.val(),
                name: $this.parent().text(),
                type: $this.attr('name')
            });
        });

        if (selectedMembers.length === 0) {
            $container.empty();
            return;
        }

        var payTypeAllBonus = 1;
        var payTypeAllMoney = 2;
        var payTypeMixed = 3;

        $container.empty();

        $(selectedMembers).each(function(index, member) {
            var memberKey = member.type + '_' + member.id;
            var html = '<div class="member-price-item" data-member-id="' + member.id + '" data-member-type="' + member.type + '" style="margin-bottom: 15px; padding: 10px; border: 1px solid #ddd; border-radius: 4px;">';
            html += '<div class="checkbox-list">';
            html += '<div class="checkbox-inline" style="padding:0">';
            html += '<div class="radio-list">';
            html += '<label class="radio-inline" style="font-weight:bold;"><span>' + member.name + '</span></label>';
            html += '<label class="radio-inline"><input type="radio" name="MPayType_' + memberKey + '" value="' + payTypeAllBonus + '" />全积分</label>';
            html += '<label class="radio-inline"><input type="radio" name="MPayType_' + memberKey + '" value="' + payTypeAllMoney + '" />全金额</label>';
            html += '<label class="radio-inline"><input type="radio" name="MPayType_' + memberKey + '" value="' + payTypeMixed + '" />混合支付</label>';
            html += '</div></div></div>';
            html += '<div class="checkbox-list member-price-inputs" id="memberPriceInputs_' + memberKey + '" style="display:none;">';
            html += '<div class="checkbox-inline" style="padding:0">';
            html += '<div class="radio-list">';
            html += '<label class="radio-inline member-total-amount" style="display:none;">';
            html += '<span>总价:</span><input type="text" name="MTotalAmount_' + memberKey + '" style="width:90px;" placeholder="" class="form-control form-control-inline error-input-con"> 元';
            html += '</label>';
            html += '<label class="radio-inline member-pay-amount" style="display:none;">';
            html += '<span>需支付</span><input type="text" name="MPayAmount_' + memberKey + '" style="width:90px;" placeholder="" class="form-control form-control-inline error-input-con"> 元';
            html += '</label>';
            html += '<label class="radio-inline member-deduction-bonus" style="display:none;">';
            html += '<input type="text" name="MDeductionBonus_' + memberKey + '" style="width:100px;" placeholder="" class="form-control form-control-inline error-input-con" onkeyup="value = value.replace(/[^\\d]/g, \'\');value=value.length>6?value.substr(0,6):value;"> 积分';
            html += '</label>';
            html += '</div></div></div>';
            html += '</div>';
            $container.append(html);
            
            if (existingData[memberKey]) {
                var savedData = existingData[memberKey];
                var $radio = $("input[name='MPayType_" + memberKey + "'][value='" + savedData.payType + "']");
                if ($radio.length > 0) {
                    $radio.prop('checked', true);
                    var $inputsDiv = $("#memberPriceInputs_" + memberKey);
                    var $totalAmount = $inputsDiv.find('.member-total-amount');
                    var $payAmount = $inputsDiv.find('.member-pay-amount');
                    var $deductionBonus = $inputsDiv.find('.member-deduction-bonus');
                    var $deductionBonusInput = $deductionBonus.find('input');

                    $inputsDiv.show();

                    if (savedData.payType == '1') {
                        $totalAmount.hide();
                        $payAmount.hide();
                        $deductionBonus.show();
                        $deductionBonusInput.prop('readonly', false);
                    } else if (savedData.payType == '2') {
                        $totalAmount.hide();
                        $payAmount.show();
                        $deductionBonus.hide();
                    } else if (savedData.payType == '3') {
                        $totalAmount.show();
                        $payAmount.show();
                        $deductionBonus.show();
                        $deductionBonusInput.prop('readonly', true);
                    }
                    
                    $("input[name='MTotalAmount_" + memberKey + "']").val(savedData.totalAmount);
                    $("input[name='MPayAmount_" + memberKey + "']").val(savedData.payAmount);
                    $("input[name='MDeductionBonus_" + memberKey + "']").val(savedData.deductionBonus);
                }
            }
        });

        $container.find("input[type='radio'][name^='MPayType_']").change(function() {
            var radioName = $(this).attr('name');
            var memberKey = radioName.replace('MPayType_', '');
            var $inputsDiv = $("#memberPriceInputs_" + memberKey);
            var $totalAmount = $inputsDiv.find('.member-total-amount');
            var $payAmount = $inputsDiv.find('.member-pay-amount');
            var $deductionBonus = $inputsDiv.find('.member-deduction-bonus');
            var $deductionBonusInput = $deductionBonus.find('input');

            $inputsDiv.show();

            var val = $(this).val();
            if (val == '1') {
                $totalAmount.hide();
                $payAmount.hide();
                $deductionBonus.show();
                $deductionBonusInput.prop('readonly', false);
                $totalAmount.find('input').val('0');
                $payAmount.find('input').val('0');
            } else if (val == '2') {
                $totalAmount.hide();
                $payAmount.show();
                $deductionBonus.hide();
                $totalAmount.find('input').val('0');
                $deductionBonus.find('input').val('0');
            } else if (val == '3') {
                $totalAmount.show();
                $payAmount.show();
                $deductionBonus.show();
                $deductionBonusInput.prop('readonly', true);
                $totalAmount.find('input').val('0');
                $payAmount.find('input').val('0');
                $deductionBonus.find('input').val('0');

                var scaler = $("#hidBonusScaler").val();
                if (scaler == "" || scaler == 0) {
                    App.showTips("金额积分换算比例未配置，活动列表-》积分金额换算比例配置");
                }
            }
        });

        $container.find("input[name^='MTotalAmount_'], input[name^='MPayAmount_']").change(function() {
            var $item = $(this).closest('.member-price-item');
            var memberKey = $item.data('member-type') + '_' + $item.data('member-id');
            
            var payType = $("input[name='MPayType_" + memberKey + "']:checked").val();
            if (payType == '3') {
                calculateMemberBonus(memberKey);
            }
        });
    };


    var handleEdit = function (model) {
        ;
        isPromotion = $('#usedForType').val() == "Promotion";
        loadBtn();
        loadTime($("#txt_ActivityTime"), { startTime: $("#StartTime"), endTime: $("#EndTime") });  //活动时间控件初始化
        loadTime($("#txt_ShowTime"), { startTime: $("#ShowStartTime"), endTime: $("#ShowEndTime") });  //活动时间控件初始化
        loadTime($("#txt_SignTime"), { startTime: $("#SignStartTime"), endTime: $("#SignEndTime") });  //报名时间控件初始化
        loadTime($("#NoPassTime"), null);  //活动时间控件初始化
        loadTime($("#txtCycleSessionDateRange"), { startTime: $("#cycle_sessionStartTime"), endTime: $("#cycle_sessionEndTime") });  //报名时间控件初始化

        //加载活动分类
        LoadCategory();


        $("#cb_NotShowInList").change(function () {
            //$("#divIsOpenScope").hide();
            if ($(this).is(":checked")) {
                $("#isShowTimes").hide();
                $("#txt_ShowTime").val("");
                $("#ShowStartTime").val("");
                $("#ShowEndTime").val("");
               // $(".IsOpenScopeClass").hide();
            }
            else {
                //$(".IsOpenScopeClass").show();
                $("#isShowTimes").show();
               // $("#divIsOpenScope").show();
            }
            //doToggle("IsOpenScope", true);
            //$("#seller_ShopChoose").hide();
            //checkClick("ScopeType", 0);
            //$("#spShopCount").html(0);
            //Edit.selShopIdList = [];           
        });

        //初始化【限定会员等级】点击事件
        $("#Registration").change(function () {
            ShowOrHideMemberCard(this);

            if (!isInitUpdate) {
                $.uniform.update($("#div_MemberCard [name=MemberCard]").attr("checked", $("#Registration").is(":checked")));
            }

            if ($("#Registration").is(":checked") && $("#IsNeedFee").is(":checked")) {
                $("#IsNeedFeeWrapByMember").show();
            } else {
                $("#IsNeedFeeWrapByMember").hide();
                if ($("#IsOpenMemberPrice").is(":checked")) {
                    doToggle("IsOpenMemberPrice", false);
                    $("#divMemberPrice").hide();
                }
            }

            if (!$("#Registration").is(":checked")) {
                $("#ckVipMemberCard").prop('checked', false);
                $.uniform.update("#ckVipMemberCard");
               
            }

            updateMemberPriceList();

        });

        //隐藏会员卡
        $("#div_MemberCard").hide();

        $(document).on('change', "#div_MemberCard input[name='MemberCard'], #div_MemberCard input[name='VipMemberCard']", function() {
            if ($("#IsOpenMemberPrice").is(":checked") && $("#Registration").is(":checked") && $("#IsNeedFee").is(":checked")) {
                updateMemberPriceList();
            }
        });

        $("#IsOpenMemberPrice").change(function() {
            if ($(this).is(":checked")) {
                if (!$("#Registration").is(":checked") || !$("#IsNeedFee").is(":checked")) {
                    App.showTips("请先开启报名条件和报名需要费用");
                    $(this).prop('checked', false);
                    $.uniform.update(this);
                    return;
                }
                updateMemberPriceList();
                $("#divMemberPrice").show();
            } else {
                $("#divMemberPrice").hide();
            }
        });

        //报名表单设置
        $("#IsWriteRI").click(function () {
            //判断是否选中
            if ($("#IsWriteRI").is(":checked")) {
                $("#div_IsWriteRI").show();
                $("#IsOpenRealName").closest('.row').show();
            } else {
                $("#div_IsWriteRI").hide();
                $("#IsOpenRealName").closest('.row').hide();
                doChecked("cb_IsRegisterByPersonTime", false);
            }
        });
        //隐藏报名表单设置
        $("#div_IsWriteRI").hide();

        //初始化图片相关数据
        initImages();
        if (!isPromotion) initHeadPhotoEditor();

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
        $("#IsSupportRefund").closest('.row').hide();
        $("#IsRefundAudit").closest('.row').hide();
        $("#IsRefundStock").closest('.row').hide();
        $("#SignStartTime").closest('.row').hide();
        $("#Registration").closest('.row').hide();
        $("#IsHideSignCount").closest('.row').hide();
        $("#IsShowFullySession").closest('.row').hide();
        $("#IsJoinDiscount").closest('.row').hide();
        $("#div_discount").hide();
        $("#TotalCountLimit").closest('.row').hide();
        $("#IsDeductionBonus").closest('.row').hide();
        $("#IsWriteRI").closest('.row').hide();
        $("#IsOpenRealName").closest('.row').hide();
        $("#quan").hide();
        //多场次相关
        $("#divActSession").hide();
        $("#IsNeedFee").closest('.row').hide();
        $("#IsNeedFeeWrapByMember").hide();
        //验证结束时间
        var validateEndTime = function () {
            if ($('#EndTime').val() != "") {
                $('#EndTime').valid();
            }
        }


        $("#IsNeedSign").change(function () {
            var IsNeedSign = $("#IsNeedSign").is(":checked");
            $("#SignStartTime").closest('.row').hide();
            $("#IsJoinDiscount").closest('.row').hide();
            $("#div_discount").hide();
            $("#div_discount").closest('.row').hide();
            $("#Registration").closest('.row').hide();
            $("#IsHideSignCount").closest('.row').hide();
            $("#IsShowFullySession").closest('.row').hide();
            $("#TotalCountLimit").closest('.row').hide();
            $("#IsDeductionBonus").closest('.row').hide();
            $("#quan").hide();
            //$("#HaveCountLimit").closest('.row').hide();
            $("#IsAudit").closest('.row').hide();
            $("#IsSupportRefund").closest('.row').hide();
            $("#IsRefundAudit").closest('.row').hide();
            $("#IsRefundStock").closest('.row').hide();

            $("#IsWriteRI").closest('.row').hide();
            $("#IsAntiBrushing").closest('.row').hide();
            $("#IsOpenRealName").closest('.row').hide();

            //多场次相关
            $("#divActSession").hide();
            $("#IsNeedFee").closest('.row').hide();

            if (IsNeedSign) {
                $("#SignStartTime").closest('.row').show();
                $("#Registration").closest('.row').show();
                $("#IsHideSignCount").closest('.row').show();
                $("#IsShowFullySession").closest('.row').show();
                $("#TotalCountLimit").closest('.row').show();
                $("#IsDeductionBonus").closest('.row').show();
                $("#IsJoinDiscount").closest('.row').show();
                $("#quan").show();
                $("#IsSupportRefund").closest('.row').show();
                $("#IsAudit").closest('.row').show();                
                //$("#IsRefundAudit").closest('.row').show();
                $("#IsWriteRI").closest('.row').show();
                if ($("#IsShowIsAntiBrushing").val() == "1") {
                    $('#IsAntiBrushing').closest('.row').show();
                }

                //多场次相关
                $("#divActSession").show();
                $("#IsNeedFee").closest('.row').show();
                if ($("#IsNeedFee").is(":checked") && $("#Registration").is(":checked")) {
                    $("#IsNeedFeeWrapByMember").show();
                } else {
                    $("#IsNeedFeeWrapByMember").hide();
                }
            }
        });

        ///参与权益限制
        $("#IsJoinDiscount").change(function () {
            var isJoinDiscount = $("#IsJoinDiscount").is(":checked");
            if (isJoinDiscount) {
                $("#div_discount").show();
            } else {
                $("#div_discount").hide();
            }
        });

        $("#IsAudit").change(function () {
            var IsAudit = $("#IsAudit").is(":checked");
            $("#div_IsAudit").hide();
            if (IsAudit) {
                $("#div_IsAudit").show();
            }
            if ($("#isdisplay").val() == "1" && $("#hidIsNormal").val() == "1" && $("#hidIsVersion").val() == "0") {
                $("#IsAudit").attr("disabled", true);
                $("#IsAudit").parents(".make-switch").addClass("deactivate");
            }
            //else {
            //    $("#IsAudit").attr("disabled", false);
            //    $("#IsAudit").parents(".make-switch").removeClass("deactivate");
            //}
        });

        //报名支持退款
        $("#IsSupportRefund").change(function () {
            var IsSupportRefund = $("#IsSupportRefund").is(":checked");
            $("#div_IsSupportRefund").hide();
            $("#IsRefundAudit").closest('.row').hide();
            $("#IsRefundStock").closest('.row').hide();
            doToggle("IsRefundStock", false);
            if (IsSupportRefund) {
                $("#div_IsSupportRefund").show();
                $("#IsRefundAudit").closest('.row').show();
                $("#IsRefundStock").closest('.row').show();
            } else {
                doChecked("cb_Randomly", false);
                doChecked("cb_Condition", false);
                doChecked("cb_AutoRefund", false);
                $("#CountDownHour").val("");
            }
        });

        // 退款需要审核
        $("#IsRefundAudit").change(function () {
            var IsRefundAudit = $("#IsRefundAudit").is(":checked");
            $("#div_RefundAudit").hide();
            if (IsRefundAudit) {
                /*if (Number($("input[type='radio'][name='RefundDateType']:checked").val()) == 2) {
                    $("#div_RefundAudit").hide();
                    doChecked("cb_IsAutomaticAudit", false);
                } else {
                    $("#div_RefundAudit").show();
                }*/

                //doToggle("cb_AutoRefund", false);
                //$("#divAutoRefund").hide();
                if ($("#cb_Condition").is(":checked")) {
                    $("#div_RefundAudit").show();
                } else {
                    $("#div_RefundAudit").hide();
                    //doChecked("cb_IsAutomaticAudit", false);
                }
            } else {
                if ($("#IsSupportRefund").is(":checked")) {
                   // $("#divAutoRefund").show();
                }
            }
        });

        //报名表单设置选项
        $("#IsWriteRI").change(function () {
            if ($(this).is(":checked")) {
                $("#isWriteRIInfo").show();
                $("#IsOpenRealName").closest('.row').show();
            } else {
                $("#isWriteRIInfo").hide();
                doChecked("cb_IsRegisterByPersonTime", false);
                doChecked("IsOpenRealName", false);
                $("#IsOpenRealName").change();
                $("#IsOpenRealName").closest('.row').hide();
            }
        });

        //实名认证
        $("#IsOpenRealName").change(function () {
            
            //判断是否选中
            if ($("#IsOpenRealName").is(":checked")) {
                $("#div_IsOpenRealName").show();
                $("#div_IsOpenRealName").show()
            } else
                $("#div_IsOpenRealName").hide();
        });

        $("#btnSignFieldSet").click(function () {
            window.open(Menu.$Domain_Port_Url+ "/Promotion/PromotionSignFieldList?mallID=" + $("#MallID").val() + "&groupID=1");
        })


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
        $("#spanTips_Photo").html("请上传尺寸 " + photoWidthNum + " PX * " + PhotoHeightNum +" PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");

        //tips = MpTools.getUploadPhotoTips(1, 160, 160, 4);
        $("#spanTips_PhotoForList").html("请上传宽、高 1:1，最小宽度 160 PX ，大小在4M 以内的图片。建议尺寸 160 PX * 160 PX。支持png/jpg/jpeg/gif格式，RGB模式。");

        // tips = MpTools.getUploadPhotoTips(1, 370, 230, 4);
        //$("#spanTips_PhotoForList_mid").html("请上传宽、高 37:23，最小宽度 370 PX ，大小在4M 以内的图片。建议尺寸 370 PX * 230 PX。支持png/jpg/jpeg/gif格式，RGB模式。");
        $("#spanTips_PhotoForList_mid").html("请上传尺寸 " + MidPhotoForListWidthNum + " PX * " + MidPhotoForListHeightNum +" PX。支持png/jpg/jpeg/gif格式，RGB模式。 ");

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


        //-----------------多场次相关--------------//

        //支付方式
        initPayType();
        //场次
        initSession();
        //导入场次
        initImportSession();

        // 退款截止日期修改
        $("input[type='radio'][name='RefundDateType']").change(function () {
            if (this.value == 1) {
                if ($("#IsRefundAudit").is(":checked")) {
                    $("#div_RefundAudit").show();
                } else {
                    $("#div_RefundAudit").hide();
                }
                $("#CountDownHour").attr("readOnly", false);
            } else {
                $("#CountDownHour").val("");
                $("#CountDownHour").attr("readOnly", true);
                doChecked("cb_IsAutomaticAudit", false);
                $("#div_RefundAudit").hide();
            }
        });

    }


    //初始时间控件
    var loadTime = function (d, options) {
        var cdate = new Date();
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
                "startDate": new Date(cdate.toDateString())// "2017-02-01 12:34:56",
            });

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
                    '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()+" 23:59:59"],
                    '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 23:59:59"],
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
                "startDate": new Date(cdate.toDateString()),// '2018-02-20 00:00:00',
                "endDate": cdate.setHours(23, 59, 59, 0)//"2017-02-21 00:00:00"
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

    var loadDateRange = function (d, options) {

        $(d).daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
            "startDate": new Date(),
            "endDate": new Date(),
        });

        if (options == null || options == undefined) {
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        } else {
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD'));
                $(options.endTime).val(picker.endDate.format('YYYY-MM-DD'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
                $(options.startTime).val('');
                $(options.endTime).val('');
            });
        }
    }

    var loadDate = function (d, options) {

        $(d).daterangepicker({
            "showDropdowns": true,
            "singleDatePicker": true,
            "autoUpdateInput": false,
            "locale": {
                "format": "YYYY-MM-DD"
            },
            "startDate": new Date(),
        });

        if (options == null || options == undefined) {
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        } else {
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD'));
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD'));
            });

            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
                $(options.startTime).val('');
            });
        }
    }

    var loadHour = function (d) {
        $(d).timepicker({
            showMeridian: false,
            minuteStep: 1,
            secondStep: 1
        });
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
               /* if ($("#IsOpenScope").is(":checked") && $("input[type='radio'][name='ScopeType']:checked").val() == 2 && Edit.selShopIdList.length < 1) {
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
                    compareEndTime: typeName + "结束时间不能早于开始时间"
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
        }, typeName + "结束时间不能早于开始时间");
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
            App.showTips(typeMsg + "结束时间必须晚于" + typeMsg + "开始时间");
            return false;
        }

        //优惠的会员等级
        if (isPromotion && $("#limitType1").is(":checked") && $("input[name='MemberCard']:checked").length == 0 && !$("#IsBindMobile").is(":checked")) {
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
        var _txtArticleVal = "";
        if ($("#txtArticle").xheditor() == false) {
            _txtArticleVal = window.filterXSSVal($("#txtArticle").val());
        } else {
            _txtArticleVal = window.filterXSSVal($("#txtArticle").xheditor().getSource());
        }
        if (_txtArticleVal == "") {
            App.showTips("活动详情不能为空");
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
            if ($("input[type='radio'][name='SessionType']:checked").val() == null) {
                App.showTips("请选择场次");
                return false;
            }
            var starttime = $("#SignStartTime").val();// + " " + inputmaskHMS($("#SignStartTime_HH").val());
            var endtime = $("#SignEndTime").val();// + " " + inputmaskHMS($("#SignEndTime_HH").val());
            if (!App.compareDateTime(endtime, starttime)) {
                App.showTips("报名结束时间必须晚于报名开始时间");
                return false;
            }

            var actstarttime = $("#StartTime").val();// + " " + inputmaskHMS($("#StartTime_HH").val());
            var actendtime = $("#EndTime").val();// + " " + inputmaskHMS($("#EndTime_HH").val());
            //if (starttime != actstarttime) {
            //    if (!App.compareDateTime(starttime, actstarttime)) {
            //        App.showTips("报名开始时间必须大于等于活动开始时间");
            //        return false;
            //    }
            //}
            if (!App.compareDateTime(actendtime, endtime)) {
                App.showTips("报名结束时间必须早于活动结束时间");
                return false;
            }


            //判断是否选择了会员等级
            if ($("#Registration").is(":checked") && $("input[name='MemberCard']:checked").length == 0 && !$("#IsBindMobile").is(":checked") && $("input[name='ckVipMemberCard']:checked").length == 0) {
                App.showTips("请选择报名条件");
                return false;
            }

            //判断报名审核时间
            if ($("#IsAudit").is(":checked") && $("input[name='NoPassTimeRadio']:checked").val() == "1" && ($("#NoPassTime").val() == "" || $("#NoPassTime_HH").val() == "")) {
                App.showTips("请设置自动不通过时间");
                return false;
            }
            if ($("#IsAudit").is(":checked") && $("input[name='NoPassTimeRadio']:checked").val() == "1") {
                var nopasstime = $("#NoPassTime").val();// + " " + inputmaskHMS($("#NoPassTime_HH").val());
                if (!App.compareDateTime(nopasstime, endtime)) {
                    App.showTips("自动不通过时间必须晚于报名结束时间");
                    return false;
                }
                if (App.compareDateTime(nopasstime, actendtime)) {
                    App.showTips("自动不通过时间不能晚于活动结束时间");
                    return false;
                }
            }
            if ($("#IsAudit").is(":checked") && $("input[name='NoPassTimeRadio']:checked").val() == "0") {
                var nopasstime = actstarttime;
                if (!App.compareDateTime(nopasstime, endtime)) {
                    App.showTips("自动不通过时间必须晚于报名结束时间，建议手动设置");
                    return false;
                }
                if (App.compareDateTime(nopasstime, actendtime)) {
                    App.showTips("自动不通过时间不能晚于活动结束时间，建议手动设置");
                    return false;
                }
            }

            if (!isPromotion) {//活动只能添加一条

                var isGrop = $('input[name="CouponSysType"]:checked ').val();
                if (isGrop == "2") {
                    var d = getGroupCoupinData();
                    if (d.length <= 0) {
                        alert("至少添加一条券");
                        return false;
                    }
                    if (d.length > 1) {
                        alert("只能添加一条入场券");
                        return false;
                    }
                }
                else {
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


            //费用
            if (!checkPayType()) {
                return false;
            }

            //会员优惠价：报名条件、报名需要费用、会员优惠价均开启时，至少填写一个会员的会员优惠价
            if ($("#Registration").is(":checked") && $("#IsNeedFee").is(":checked") && $("#IsOpenMemberPrice").is(":checked")) {
                var hasMemberPrice = false;
                var memberPriceValid = true;
                var invalidMemberName = "";
                $(".member-price-item").each(function () {
                    var $item = $(this);
                    var memberKey = $item.data('member-type') + '_' + $item.data('member-id');
                    var memberName = $item.find('label.radio-inline:first span').text().trim();
                    var payType = $("input[name='MPayType_" + memberKey + "']:checked").val();
                    if (payType) {
                        hasMemberPrice = true;
                        var totalAmount = $("input[name='MTotalAmount_" + memberKey + "']").val();
                        var payAmount = $("input[name='MPayAmount_" + memberKey + "']").val();
                        var deductionBonus = $("input[name='MDeductionBonus_" + memberKey + "']").val();
                        //全积分：扣减积分必填且为正整数
                        if (payType == '1' && !myint(deductionBonus)) {
                            memberPriceValid = false;
                            invalidMemberName = memberName;
                            return false;
                        }
                        //全金额：需支付金额必填且格式正确
                        if (payType == '2' && (!myMoney(payAmount) || payAmount == '0')) {
                            memberPriceValid = false;
                            invalidMemberName = memberName;
                            return false;
                        }
                        //混合支付：总金额、需支付金额必填且格式正确
                        if (payType == '3' && (!myMoney(totalAmount) || totalAmount == '0' || !myMoney(payAmount) || payAmount == '0')) {
                            memberPriceValid = false;
                            invalidMemberName = memberName;
                            return false;
                        }
                    }
                });
                if (!hasMemberPrice) {
                    App.showTips("请设置会员优惠价，且至少填写一个会员的会员优惠价");
                    return false;
                }
                if (!memberPriceValid) {
                    App.showTips("请填写会员【" + invalidMemberName + "】的会员优惠价");
                    return false;
                }
            }

            //可用量判断
            //if (!checkTotalCount(Edit.arryRewardPlan[0])) {
            //    return false;
            //}

            //单场次
            if (!checkActSession()) {
                return false;
            }
            //多场次
            if (!checkMultiActSession()) {
                return false;
            }

            //周期场次
            if (!checkCycleSession()) {
                return false;
            }

            if (!isPromotion) {
               /* // 活动
                if ($("#IsSupportRefund").is(":checked")) {
                    var rdoPayType = $("input[type='radio'][name='RefundDateType']:checked").val();
                    if (rdoPayType == undefined) {
                        App.showTips("请选择退款截止日期");
                        return false;
                    }
                }
                if ($("#IsSupportRefund").is(":checked") && $("input[type='radio'][name='RefundDateType']:checked").val()=="1" && $("#CountDownHour").val() == "") {
                    App.showTips("请填写退款截止日期");
                    return false;
                }*/
                if ($("#IsSupportRefund").is(":checked") && !$("#cb_Randomly").is(":checked") && !$("#cb_Condition").is(":checked") && !$("#cb_AutoRefund").is(":checked")) {
                    App.showTips("请选择报名支持退款条件");
                    return false;
                }
                if ($("#IsSupportRefund").is(":checked") && $("#cb_Randomly").is(":checked") && $("#cb_Condition").is(":checked")) {
                    if ($("#CountDownHour").val() == "" || Number($("#CountDownHour").val()) < 1) {
                        App.showTips("请输入退款截止日期--场次结束前时间");
                        return false;
                    }
                }
                /*if ($("#cb_AutoRefund").is(":checked") && $("#IsRefundAudit").is(":checked")) {
                    App.showTips("退款需要审核时，无法选择过期退");
                    return false;
                }*/

            }
        }
    }

    //验证券输入
    var validateCoupon = function () {
        var isGrop = $('input[name="CouponSysType"]:checked ').val();
        if (isGrop == "2") {
            var d = getGroupCoupinData();
            if (d.length <= 0) {
                alert("至少添加一条券");
                return false;
            }

            for (var i = 0; i < d.length; i++) {
                if (isNaN(d[i].UseNumber)) {
                    alert("请输入大于0的正整数");
                    return false;
                }
                if (d[i].UseNumber == 0 || !Tools.isPositiveNum(d[i].UseNumber)) {
                    alert("请输入大于0的正整数");
                    return false;
                }

                return true;
            }
            return false;
        } else {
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
                url: Menu.$Domain_Port_Url + "/Promotion/GetById/",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        $("#div_HD_ID").show();
                        $("#lbl_ID").text(ID);
                        /*
                         * 格式化时间格式
                         */
                        debugger
                       // res.data.StartTime = Tools.DateFormat(res.data.StartTime);
                        //res.data.EndTime = Tools.DateFormat(res.data.EndTime);
                        res.data.StartTime = res.data.StartTime.replace(/\\/g, "-");
                        res.data.EndTime = res.data.EndTime.replace(/\\/g, "-");
                        if (isPromotion == false && res.data.IsNeedSign) {
                            /*res.data.SignStartTime = Tools.DateFormat(res.data.SignStartTime);
                            res.data.SignEndTime = Tools.DateFormat(res.data.SignEndTime);*/
                            res.data.SignStartTime = res.data.SignStartTime.replace(/\\/g, "-");
                            res.data.SignEndTime = res.data.SignEndTime.replace(/\\/g, "-");
                        }

                        if ($("#IsShowIsAntiBrushing").val() == "1") {
                            //IsAntiBrushing
                            $('#IsAntiBrushing').closest('.row').show();
                            doToggle("IsAntiBrushing", res.data.IsAntiBrushing);
                        } else {
                            doToggle("IsAntiBrushing", false);
                            $('#IsAntiBrushing').closest('.row').hide();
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
                        if (res.data.NotShowInList) {
                           /* $("#divIsOpenScope").hide();
                            $(".IsOpenScopeClass").hide();
                            doToggle("IsOpenScope", true);
                            checkClick("ScopeType", 0);
                            $("#seller_ShopChoose").hide();*/
                        } else {
                            if ($("#hidIsCopy").val() == "true") {
                               /* doToggle("IsOpenScope", true);
                                checkClick("ScopeType", 0);
                                $("#seller_ShopChoose").hide();
                                $(".IsOpenScopeClass").show();*/
                            } else {
                                /*doToggle("IsOpenScope", res.data.IsOpenScope);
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
                                }*/
                            }
                        }
                        //头图
                        if (res.data.Photo != null && res.data.Photo != "") {
                            $("#img_Photo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(res.data.Photo, 500, 1));
                            $('#hi_Photo').val(res.data.Photo);
                        }
                        if (headPhotos) {
                            headPhotos = new ActivityHeadPhotoList(res.data.Photos, res.data.Photo);
                            doToggle('IsSupportCarousel', res.data.IsSupportCarousel === true);
                            $('#IsSupportCarousel').trigger('change');
                            $('#CarouselFrequency').val(res.data.CarouselFrequency || 3);
                            renderHeadPhotos();
                        }
                        GoodVideo.setVideoValue($("#img_video"), res.data.VideoUrl);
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
                            doToggle("IsJoinDiscount", res.data.IsJoinDiscount ? true : false);
                            ;
                            $("#IsNeedSign").change();
                            $("#IsJoinDiscount").change();

                            if (!res.data.IsNeedSign && !isCopy) {
                                //活动不允许由不需报名改成需报名
                                $("#IsNeedSign").attr("disabled", true);
                                $("#IsNeedSign").parents(".make-switch").addClass("deactivate");
                            }
                            //会员等级限制
                            var tp = res.data.IsNeedCardType || res.data.IsIncludeVipCard || res.data.IsBindMobile ? true : false;
                            doToggle("Registration", tp);
                            $("#Registration").change();
                            if (tp == false) {
                                $("#div_MemberCard").hide();
                            }
                            // 隐藏活动报名
                            var isHideSignCount = res.data.IsHideSignCount ? true : false;
                            doToggle("IsHideSignCount", isHideSignCount)

                            var isShowFullySession = res.data.IsShowFullySession ? true : false;
                            doToggle("IsShowFullySession", isShowFullySession)
                            //循环赋值会员卡等级
                            $(res.data.MallCardTypeIDList).each(function (index, item) {
                                $("input[name='MemberCard']:checkbox[value='" + item + "']").attr('checked', 'true');
                            });
                            $.uniform.update($("#div_MemberCard input[name='MemberCard']"));

                            /* 判断付费会员是否选中 */
                            if ($("#Registration").is(":checked") == true) {
                                /*-------------判断活动是否有vip会员------------*/
                                if (res.data.IsIncludeVipCard) {
                                    $("#lblVipCard").show();
                                    if ($("#hidIsCopy").val() != "true") {
                                        $("#ckVipMemberCard").attr('checked', 'true');
                                        $.uniform.update($("#ckVipMemberCard"));
                                    }
                                }
                                /*-------------判断活动是否有vip会员------------*/
                            }

                            doToggle("IsAudit", res.data.IsAudit);
                            $("#IsAudit").change();
                            //if ((($("#isdisplay").val() == "1" && $("#hidIsVersion").val() == "0")) || ($("#isdisplay").val() == "1" && $("#hidIsNormal").val() == "1" && $("#hidIsVersion").val() == "1")) {
                            if ($("#isdisplay").val() == "1" && ($("#hidIsVersion").val() == "0" || ($("#hidIsNormal").val() == "1" && $("#hidIsVersion").val() == "1"))) {
                                $("#IsAudit").attr("disabled", true);
                                //$("#IsAudit").parents(".checker").addClass("disabled");
                                $("#IsAudit").parents(".make-switch").addClass("deactivate");
                            }
                            doToggle("IsSupportRefund", (res.data.IsSupportRefund || res.data.IsAutoExpiredRefund));
                            //if (res.data.IsNeedFee) {

                            //    if (res.data.IsSupportRefund) {

                            //    }
                            //}
                            if (res.data.IsSupportRefund || res.data.IsAutoExpiredRefund) {
                                $("#IsRefundAudit").closest('.row').show();
                                $("#IsRefundStock").closest('.row').show();
                                $("#div_IsSupportRefund").show();
                            }
                            if (res.data.IsRefundAudit) {
                               /* $("#divAutoRefund").hide();*/
                            }
                            $("#CountDownHour").val(res.data.CountDownHour > 0 ? res.data.CountDownHour : "");
                            doToggle("IsRefundAudit", res.data.IsRefundAudit);
                            doToggle("IsRefundStock", res.data.IsRefundStock);
                            if (res.data.IsRefundAudit) {
                                doChecked("cb_IsAutomaticAudit", res.data.IsAutomaticAudit);
                                if (res.data.RefundDateType == 2) {
                                    $("#div_RefundAudit").hide();
                                }
                            }

                            //设置报名表单设置
                            doChecked("IsWriteRI", res.data.IsWriteRI);
                            doChecked("IsOpenRealName", res.data.IsOpenRealName);
                            doChecked("cb_IsRegisterByPersonTime", res.data.IsRegisterByPersonTime);
                            //
                            
                            checkClick("MultiSessionType", res.data.MultiSessionType);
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
                            $.uniform.update($("#div_MemberCard input[name='MemberCard']"));
                        }
                        /*-------------END 优惠的会员领取限制-------------*/

                        if ($("#txtArticle").xheditor() == false) {
                            $("#txtArticle").val(res.data.Article);
                        } else {
                            $("#txtArticle").xheditor().setSource(res.data.Article);
                        }



                         /*----------------BEGIN 多场次------------------*/
                         editPayType(res.data);
                         editSession(res.data);

                         //报名开始不允许编辑场次信息
                         changeActSessionAble(1);
                         changeCycleSessionAble(1)
                         editMultiActSession();
                         if ($("#isdisplay").val() == "1") {
                             $("#IsSupportRefund").attr("disabled", true);
                             $("#IsSupportRefund").parents(".make-switch").addClass("deactivate");
                         }
                         /*----------------END 多场次------------------*/
                         if (res.data.IsMultiSession && res.data.SessionType == 2 && res.data.MultiSessionType==1 && $("#hidIsCopy").val() == "false") {
                             $("#IsNeedSign").attr("disabled", true);
                             $("#IsNeedSign").parents(".make-switch").addClass("deactivate");
                         }
                         
                          //加载会员优惠价数据（需要在会员卡选中后执行）
                          if (res.data.IsOpenMemberPrice && res.data.MemberPriceList && res.data.MemberPriceList.length > 0) {
                              setTimeout(function() {
                                  loadMemberPriceData(res.data.MemberPriceList);
                              }, 1200);
                          }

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

            //doToggle("IsOpenScope", true);
            //checkClick("ScopeType", 0);
            //$("#seller_ShopChoose").hide();
            //$(".IsOpenScopeClass").show();
        }
    };

    /*验证正整数*/
    var myint = function (value) {
        var reg = /^[1-9]\d*$/;
        return reg.test(value);
    };

    /*验证正整数*/
    var myMoney = function (value) {
        var reg = /^([1-9](\d+)?(\.\d{1,2})?$)|(^0$)|(^\d\.\d{1,2}$)/;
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
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        if (validateExt() == false || validateRegist() == false || validateCoupon() == false) {
            $("#btn_Save").removeAttr("disabled").text("保存");
            return false;
        }
        if (form.validate().form()) {
            //多场次循环周期活动修改保存时提示：需更新活动状态新场次信息才能生效
            if (!isCopy && $("#ID").val() > 0
                && sessionType == 2
                && $("input[type='radio'][name='MultiSessionType']:checked").val() == "1") {
                $("#divCycleSessionUpdateTip").modal('show');
                $("#btnCycleSessionUpdateConfirm").unbind("click").bind("click", function () {
                    doPostData();
                });
                return;
            }
            doPostData();
        }
    };

    var doPostData = function () {

        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        var actSession = {};

        if (validateExt() == false || validateRegist() == false || validateCoupon() == false) {
            $("#btn_Save").removeAttr("disabled").text("保存");
            return false;
        }

        if (form.validate().form()) {

            //禁用保存按钮
            $("#btn_Save").attr("disabled", "disabled").text("数据提交中...");

            //券信息或积分
            var rewardPlanData = "";

            var isGrop = $('input[name="CouponSysType"]:checked ').val();

            if (isGrop == "2") {
                rewardPlanData = JSON.stringify(getGroupCoupinData());
            } else {
                rewardPlanData = JSON.stringify(Edit.arryRewardPlan);
            }

            //获取场次相关数据
            $("#DeductionBonus").removeAttr("disabled");

            changeCycleSessionAble(0);
            changeActSessionAble(0);//单场次
            changePayTypeAble(0);//报名费用

            var PromotionData = form.serializeObject();//jQuery.toObj("#form :input");
            if (headPhotos) {
                PromotionData.Photos = headPhotos.getPhotos();
                if (PromotionData.Photos.length === 0) {
                    App.showTips("请至少上传一张活动头图");
                    $("#btn_Save").removeAttr("disabled").text("保存");
                    return;
                }
                if (PromotionData.Photos.length > 10) {
                    App.showTips("活动头图最多上传10张");
                    $("#btn_Save").removeAttr("disabled").text("保存");
                    return;
                }
                PromotionData.Photo = headPhotos.getPhoto();
                PromotionData.IsSupportCarousel = $('#IsSupportCarousel').is(':checked');
                PromotionData.CarouselFrequency = Number($('#CarouselFrequency').val());
            }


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
            //PromotionData.IsOpenScope = $("#IsOpenScope").is(":checked");
            //if (PromotionData.IsOpenScope) {
            //    PromotionData.ScopeType = $("input[type='radio'][name='ScopeType']:checked").val();
            //    if (PromotionData.ScopeType == 2) {
            //        if (Edit.selShopIdList.length < 1) {
            //            $("#btn_Save").removeAttr("disabled").text("保存");
            //            App.showTips("请选择适用范围的适用商户");
            //            return false;
            //        }
            //        PromotionData.ShopIDList = Edit.selShopIdList;

            //    } else {
            //        PromotionData.ShopIDList = [];
            //    }
            //} else {
            //    PromotionData.ScopeType = 0;
            //    PromotionData.ShopIDList = [];
            //}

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
            PromotionData.IsNeedSign = $("#IsNeedSign").is(":checked");
            //是否需要报名
            if (PromotionData.IsNeedSign) {
                //是否限定会员等级
                PromotionData.IsNeedCardType = $("input[name='MemberCard']:checked").length > 0 ? true : false;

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

                //报名表单设置
                var wriArr = [];
                PromotionData.IsWriteRI = $("#IsWriteRI").is(":checked");
                PromotionData.IsOpenRealName = $("#IsOpenRealName").is(":checked");
                PromotionData.IsRegisterByPersonTime = $("#cb_IsRegisterByPersonTime").is(":checked");
                if (PromotionData.IsWriteRI) {
                    $("#isWriteRIInfo table tbody tr").each(function () {
                        wriArr.push({ ID: $(this).data("id"), Desc: $(this).data("desc"), Icon: $(this).attr("data-icon"), IsMust: $(this).find("td select").val() == 1 ? true : false });
                    })
                }
                //是否绑定手机号
                PromotionData.IsBindMobile = $("#Registration").is(":checked") ? $("#IsBindMobile").is(":checked") : false;
                //是否包含付费会员
                PromotionData.IsIncludeVipCard = false;
                PromotionData.VipCardTypeIDList = [];
                PromotionData.VipCardTypeName = "";
                if ($("#Registration").is(":checked")) {
                    PromotionData.IsIncludeVipCard = $("#ckVipMemberCard").is(":checked");
                }
            }
            else {
                PromotionData.SessionType = 0;
                PromotionData.MultiSessionType = 0;
                PromotionData.SignStartTime = "";
                PromotionData.SignEndTime = "";
                PromotionData.IsNeedCardType = false;
                PromotionData.NoPassTime = "";
                PromotionData.IsDeductionBonus = false;
                PromotionData.IsWriteRI = false;
                PromotionData.IsOpenRealName = false;
                PromotionData.IsBindMobile = false;
                PromotionData.IsIncludeVipCard = false;
                PromotionData.VipCardTypeIDList = [];
                PromotionData.VipCardTypeName = "";
                PromotionData.IsAudit = false;
                PromotionData.IsHideSignCount = false;
                PromotionData.IsShowFullySession = false;
                PromotionData.IsAntiBrushing = false;
            }
            PromotionData.MallCardTypeIDList = [];
            PromotionData.MallCardTypeName = "";
            PromotionData.IsHideSignCount = $("#IsHideSignCount").is(":checked");
            PromotionData.IsShowFullySession = $("#IsShowFullySession").is(":checked");
            $($("input[name='MemberCard']:checked")).each(function () {
                PromotionData.MallCardTypeIDList.push($(this).val());
                PromotionData.MallCardTypeName += $(this).attr("title") + ",";
            });
            if (!isPromotion && PromotionData.IsNeedSign) {//活动和 限定会员等级
                if ($("input[name='MemberCard']:checked").length == $("input[name='MemberCard']").length) {
                    PromotionData.IsAllCardType = true;
                } else {
                    PromotionData.IsAllCardType = false;
                }
            }
            /*-------------END 报名数据-------------*/


            //活动详情

            //var strArticle = encodeURIComponent($("#txtArticle").xheditor().getSource());

            var strArticle = "";
            if ($("#txtArticle").xheditor() == false) {
                strArticle = encodeURIComponent(window.filterXSSVal($("#txtArticle").val()));
            } else {
                strArticle = encodeURIComponent(window.filterXSSVal($("#txtArticle").xheditor().getSource()));
            }

            /****************获取分享信息********************/
            //PromotionData.CanWeixinShare = $("#CanWeixinShare").is(":checked");
            //可分享且勾选了配置个性信息
            PromotionData.WeixinRelay = {};
            PromotionData.WeixinRelay.Photo = $("#hi_WeiXinPhoto").val();
            PromotionData.WeixinRelay.Title = $("#weiXinTitle").val();
            PromotionData.WeixinRelay.Content = $("#weiXinContent").val();


            PromotionData.AppletRelay = {};
            PromotionData.AppletRelay.Photo = $("#hi_AppletPhoto").val();
            PromotionData.AppletRelay.Title = $("#appletTitle").val();
            PromotionData.AppletRelay.Content = $("#appletContent").val();


            if (couponCofnigSys == 2) {
                var isGrop = $('input[name="CouponSysType"]:checked ').val();
                PromotionData.CouponSysType = isGrop;
            }
            else {
                PromotionData.CouponSysType = $("#CouponSysType").val();
            }

            /*-------------BEGIN 多场次相关-------------*/
            var totalCount = 0;

            PromotionData.SessionType = sessionType;
            PromotionData.IsNeedFee = $("#IsNeedFee").is(":checked");
            PromotionData.IsHideFeeTip = false;
            if (!PromotionData.IsNeedFee) {
                PromotionData.IsHideFeeTip = $("#cb_IsHideFeeTip").is(":checked");
            }
            PromotionData.IsSupportRefund = $("#IsSupportRefund").is(":checked");
            PromotionData.IsRefundAudit = $("#IsRefundAudit").is(":checked");
            PromotionData.IsRefundStock = $("#IsRefundStock").is(":checked");
            PromotionData.IsAutomaticAudit = false; 
            PromotionData.RefundDateType =0;
            PromotionData.CountDownHour = 0;
            PromotionData.IsSignCycleLimit = false;
            PromotionData.CycleLimitType = 0;
            PromotionData.CycleSessionLimit = 0;
            PromotionData.CyclePersionLimit = 0;

            if (PromotionData.IsNeedSign) {                
                if (sessionType == "1") {//单场次
                    actSession = getActSession(PromotionData);

                    if (Number($("#TotalCount").val()) - Number($("#hidDCCTotalCount").val()) > Number(Edit.arryRewardPlan[0].Available)) {
                        App.showTips("券可用量不足，请重新选择或减少场次名额");
                        return false;
                    }
                } else if (sessionType == "2") {//多场次
                    PromotionData.MultiSessionType = $("input[type='radio'][name='MultiSessionType']:checked").val();
                    if (PromotionData.MultiSessionType == undefined) {
                        PromotionData.MultiSessionType = 0;
                    }
                    if (PromotionData.MultiSessionType == 0) {
                        if (Number($("#hidOperateCount").val()) > Number(Edit.arryRewardPlan[0].Available)) {
                            App.showTips("券可用量不足，请重新选择或减少场次名额");
                            return false;
                        }
                    } else {
                        if (Number($("#hidCycleTotalOperateQuantity").val()) > Number(Edit.arryRewardPlan[0].Available)) {
                            App.showTips("券可用量不足，请重新选择或减少场次名额");
                            return false;
                        }
                    }
                    PromotionData.IsSignCycleLimit = false;
                    PromotionData.CycleLimitType = 0;
                    PromotionData.CycleSessionLimit = 0;
                    PromotionData.CyclePersionLimit = 0;

                    PromotionData.IsSignLimit = $("#checkIsSignLimit").is(":checked");
                    if (PromotionData.IsSignLimit) {
                        PromotionData.SignLimitCount = $("#txtSignLimitCount").val();
                        PromotionData.SingleSignCount = $("#txtSingleSignCount").val();
                        PromotionData.IsSignCycleLimit = $("#IsSignCycleLimit").is(":checked");
                        if ($("#IsSignCycleLimit").is(":checked")) {
                            PromotionData.CycleLimitType = $("#CycleLimitType").val();
                            PromotionData.CycleSessionLimit = $("#txtCycleSessionLimit").val();
                            PromotionData.CyclePersionLimit = $("#txtCyclePersionLimit").val();
                            PromotionData.DayCycleSessionLimit = $("#txtDayCycleSessionLimit").val() == "" ? 0 : $("#txtDayCycleSessionLimit").val();
                            PromotionData.DayCyclePersionLimit = $("#txtDayCyclePersionLimit").val() == "" ? 0 : $("#txtDayCyclePersionLimit").val();
                        }
                    } 
                    
                } else {//周期场次
                    actSession = getCycleActSession(PromotionData);

                    if (Number($("#cycle_TotalCount").val()) - Number($("#cycle_hidDCCTotalCount").val()) > Number(Edit.arryRewardPlan[0].Available)) {
                        App.showTips("券可用量不足，请重新选择或减少场次名额");
                        return false;
                    }
                }
                
                //if (!checkTotalCount(Edit.arryRewardPlan[0])) {
                //    return false;
                //}

                //支付相关
                var payType = $("input[type='radio'][name='PayType']:checked").val();
                PromotionData.PayType = payType;

                if (PromotionData.IsNeedFee) {

                    if (payType == 1) {
                        PromotionData.TotalAmount = 0;
                        PromotionData.PayAmount = 0;
                        PromotionData.DeductionBonus = $("#DeductionBonus").val();
                        PromotionData.IsDeductionBonus = true;
                    }
                    else if (payType == 2) {
                        PromotionData.TotalAmount = $("#PayAmount").val();
                        PromotionData.PayAmount = $("#PayAmount").val();
                        PromotionData.DeductionBonus = 0;
                    }
                    else if (payType == 3) {
                        PromotionData.TotalAmount = $("#TotalAmount").val();
                        PromotionData.PayAmount = $("#PayAmount").val();
                        PromotionData.DeductionBonus = $("#DeductionBonus").val();
                        //
                        if (scaler == "" || scaler == 0) {
                            App.showTips("金额积分换算比例未配置，活动列表-》积分金额换算比例配置");
                            return false;
                        }
                    }                   

                } else {

                    //$("#IsSupportRefund").closest('.row').hide();
                    //$("#IsRefundAudit").closest('.row').hide();
                    //PromotionData.IsSupportRefund = false;
                    //PromotionData.IsRefundAudit = false;
                    PromotionData.PayType = 0;//免费
                    PromotionData.TotalAmount = 0;
                    PromotionData.PayAmount = 0;
                    PromotionData.DeductionBonus = 0;
                }


                $("#IsSupportRefund").closest('.row').show();
                $("#IsRefundAudit").closest('.row').show();
                $("#IsRefundStock").closest('.row').show();
                // 是否支持退款
                //if (PromotionData.IsSupportRefund) {
                //    PromotionData.RefundDateType = $("input[type='radio'][name='RefundDateType']:checked").val();
                //    if (PromotionData.RefundDateType == 1) {
                //        if ($("#CountDownHour").val() == "") {
                //            PromotionData.CountDownHour = 0;
                //        } else {
                //            PromotionData.CountDownHour = $("#CountDownHour").val();
                //        }
                //    }
                //    // 退款是否需要审核
                //    if (PromotionData.IsRefundAudit) {
                //        PromotionData.IsAutomaticAudit = $("#cb_IsAutomaticAudit").is(":checked");
                //    }
                //}
                PromotionData.IsAutoExpiredRefund = false;
                if ($("#IsSupportRefund").is(":checked")) {
                    PromotionData.IsAutoExpiredRefund = $("#cb_AutoRefund").is(":checked");

                }
                if (PromotionData.IsSupportRefund) {
                    if (PromotionData.IsRefundAudit) {
                        PromotionData.IsAutomaticAudit = $("#cb_IsAutomaticAudit").is(":checked");
                    }
                } else {
                    PromotionData.IsRefundAudit = false;
                }
                if ($("#IsSupportRefund").is(":checked") && ($("#cb_Randomly").is(":checked") || $("#cb_Condition").is(":checked"))) {
                    PromotionData.IsSupportRefund = true;
                    if ($("#cb_Condition").is(":checked")) {
                        if ($("#CountDownHour").val() == "") {
                            App.showTips("请输入退款截止日期-场次结束前的时间");
                            return false;
                        }
                        PromotionData.RefundDateType = 1;
                        PromotionData.CountDownHour = $("#CountDownHour").val();
                    } else {
                        PromotionData.RefundDateType = 2;
                    }
                } else {
                    PromotionData.IsSupportRefund = false;
                }
                

                totalCount = sessionType == "2" ? $("#hidTotalCount").val() : actSession.TotalCount;
            }
            /*-------------END 多场次相关-------------*/
            // 是否打开参与权益配置
            PromotionData.IsJoinDiscount = $("#IsJoinDiscount").is(":checked");
            // 权益配置的数据
            PromotionData.CommpageID = $("#Hid_CommpageID").val();

            //会员优惠价开关
            PromotionData.IsOpenMemberPrice = $("#IsOpenMemberPrice").is(":checked");

            PromotionData.IsAntiBrushing = $("#IsAntiBrushing").is(":checked");
            PromotionData.IsEnableSliderVerification = false;
            PromotionData.VideoUrl = ($("#img_video").find("video") != null && $("#img_video").find("video").length > 0) ? $("#img_video").find("video")[0].src : "";
            if (PromotionData.VideoUrl.toLowerCase().indexOf("activity") > -1) {
                PromotionData.VideoUrl = "";
            }
            var cyecleSessionStr = "";
            PromotionData.TimeStamp = 0;
            if (PromotionData.SessionType == 2 && PromotionData.MultiSessionType == 1) {
                //如果是多场次的循环周期
                cyecleSessionStr = JSON.parse(Edit.cycleSessionItems);
                PromotionData.TimeStamp = $("#txtCycleTimeSpamp").val() == "" ? "7" : $("#txtCycleTimeSpamp").val();
            }
            //标签
            var labelItem = getRemarkData();
            if(labelItem != null && labelItem.length> 0){
                PromotionData.SpecialTagList = labelItem;
            }

            //活动筛选标签
            var actFilterItem = getActFilterData();
            if (actFilterItem != null && actFilterItem.length > 0) {
                PromotionData.ActFilterList = actFilterItem;
            } else {
                PromotionData.ActFilterList = [];
            }

            //用户身份：仅指定商场显示该控件，未显示时不提交该字段以保留已配置的身份
            if ($("#UserIdentityList").length) {
                PromotionData.UserIdentityList = $("#UserIdentityList").val() || [];
            }

            //会员优惠价数据
            var memberPriceList = [];
            if ($("#IsOpenMemberPrice").is(":checked")) {
                $(".member-price-item").each(function() {
                    var $item = $(this);
                    var memberId = $item.data('member-id');
                    var memberType = $item.data('member-type');
                    var memberKey = memberType + '_' + memberId;
                    var payType = $("input[name='MPayType_" + memberKey + "']:checked").val();
                    
                    if (payType) {
                        var memberPrice = {
                            MemberID: memberId,
                            MemberName: $item.find('label.radio-inline:first span').text().trim(),
                            MemberType: memberType,
                            PayType: parseInt(payType),
                            TotalAmount: parseFloat($("input[name='MTotalAmount_" + memberKey + "']").val()) || 0,
                            PayAmount: parseFloat($("input[name='MPayAmount_" + memberKey + "']").val()) || 0,
                            DeductionBonus: parseInt($("input[name='MDeductionBonus_" + memberKey + "']").val()) || 0
                        };
                        memberPriceList.push(memberPrice);
                    }
                });
            }
            
            var postDataObj = {
                postData: encodeURIComponent(JSON.stringify(PromotionData)),
                isCopy: isCopy,
                rewardPlanData: encodeURIComponent(rewardPlanData),
                strArticle: strArticle,
                pact: PromotionData.Pact,
                wxContent: PromotionData.WeixinRelay.Content,
                wxTitle: PromotionData.WeixinRelay.Title,
                signFieldData: encodeURIComponent(JSON.stringify(wriArr)),
                actSessionData: encodeURIComponent(JSON.stringify(actSession)),
                flagId: PromotionData.FlagID,
                totalCount: totalCount,
                cycleSessionItems: cyecleSessionStr,
                mallID: Tools.GetParam("mallid"),
                labelItems: labelItem,
                memberPriceList: encodeURIComponent(JSON.stringify(memberPriceList))
            }



            var isEdit = $("#ID").val() > 0;
            var confirmString = isEdit ? "修改成功。" : "新增成功。";
            $.ajax({
                type: "Post",
                data: postDataObj,
                url: Menu.$Domain_Port_Url + "/Activity/DoActivityEdit/",
                success: function (res) {

                    //判断是否获取成功
                    if (res.success) {
                        //还原保存按钮
                        $("#btn_Save").removeAttr("disabled").text("保存");

                        App.showTips(confirmString + res.err);
                        if (res.err == "") {
                            setTimeout(function () {
                                window.location.href = Menu.$Domain_Port_Url+ '/Promotion/ActivityList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                            }, 2000);
                        }
                    } else {

                        //if (!isEdit) {//新增的时候出错跳转列表
                        //    var ss = "";
                        //    ss = "该活动已冻结";
                        //    App.showTips(res.err + ss);
                        //    setTimeout(function () {
                        //        window.location.href = '/Promotion/ActivityList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                        //    }, 2000);
                        //} else
                        //{
                            //还原保存按钮
                            $("#btn_Save").removeAttr("disabled").text("保存");
                            App.showTips(res.err);
                        //}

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



    /*-------------BEGIN 券信息处理-------------*/
    var formRewardPlan = $('#formRewardPlan');
    var arryRewardPlan = new Array();

    // 获取标签
    var getRemarkData = function () {
        var dataArray = [];

        if ($("#tbRemark tbody tr").length > 0) {
            $("#tbRemark tbody tr").each(function (i) {
                var info = {};
                info.Title = $(this).find("td[data-name='Text']").text();
                info.Sort = $(this).find("td[data-name='Order']").text()==""?"0":$(this).find("td[data-name='Order']").text();
                dataArray.push(info);
            });
        }

        return dataArray;
    }

    // 获取活动筛选标签
    var getActFilterData = function () {
        var dataArray = [];

        if ($("#tbActFilter tbody tr").length > 0) {
            $("#tbActFilter tbody tr").each(function (i) {
                var info = {};
                info.Title = $(this).find("td[data-name='Text']").text();
                info.Sort = $(this).find("td[data-name='Order']").text()==""?"0":$(this).find("td[data-name='Order']").text();
                dataArray.push(info);
            });
        }

        return dataArray;
    }

    //请求卡券页面
    var GetCouponView = function (mallid) {

        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        var link = isPromotion ? "" : "&type=7&platformsToShow=1";//场次券
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid + link,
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

            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: groupCouponSite + "ChoiceCoupon/List?mallid=" + $("#MallID").val(),// + link,
                success: function (res) {
                    ;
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

            var sortNum = $("#SortNum").val();
            var trdata = {};

            var selectedRewardId = $("input[name='rewardPlanRadios']:checked")[0].id;
            if (selectedRewardId == "cardVoucherRadio") {

                var selectedCoupon = confirmOn();
                if (selectedCoupon == "" || selectedCoupon.ID == undefined) {
                    //提示
                    //App.showTips('请选择需要投放的券!');
                    return false;
                }
                trdata.ID = 0;
                trdata.RewardType = 2;
                trdata.SortNum = sortNum;
                trdata.CardVoucherTypeName = selectedCoupon.TypeName;
                trdata.CardVoucherTypeID = selectedCoupon.Type;
                trdata.CardVoucherID = selectedCoupon.ID;
                trdata.CardVoucherNo = selectedCoupon.RuleNo;
                trdata.RewardTitle = selectedCoupon.Name;
                trdata.CoverImage = selectedCoupon.CoverImage;
                trdata.Inventory = selectedCoupon.StoreCount;
                trdata.Available = selectedCoupon.StoreOverCount;
                trdata.IsEDMaxGetInfinite = true;
                trdata.IsEPMaxGetInfinite = true;
            }

            if (!checkTotalCount(trdata)) {
                return false;
            }

            addContentTr(trdata, sortNum);

            $('#divShowReward').modal('hide');
        }
    }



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
    var addContentTr = function (item, sortNum) {
        var rewardPlan = {};
        if (sortNum == 0) {
            rewardPlan.ID = 0;
            item.SortNum = rewardPlan.SortNum = planSortNum;
            rewardPlan.CardVoucherID = item.CardVoucherID;
            rewardPlan.RewardType = item.RewardType;
            rewardPlan.CardVoucherTypeID = item.CardVoucherTypeID;
            rewardPlan.RewardTitle = item.RewardTitle;
            rewardPlan.Available = item.Available;
            rewardPlan.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
            rewardPlan.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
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
                    rp.RewardType = item.RewardType;
                    rp.CardVoucherTypeID = item.CardVoucherTypeID;
                    rp.RewardTitle = item.RewardTitle;
                    rp.CardVoucherID = item.CardVoucherID;
                    rp.Available = item.Available;
                    rp.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
                    rp.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;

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
        trHtml += "<td><span data-name='Inventory'>" + item.Inventory + "</span></td>";
        trHtml += "<td><span data-name='Available' id='Available_" + item.SortNum + "'>" + item.Available + "</span></td>";

        if (!isPromotion) {
            trHtml += "<td>--</td>";
        }
        //优惠增加

        //if (item.Provide == "商家") {
        //    var jsStr = 'Edit.showShopList("' + item.ProvideShopList + '")';
        //    trHtml += "<td><a class='btn btn-xs green' data-sort=" + item.SortNum + " onclick='" + jsStr + "'><i class='icon-reorder icon-white'></i>" + item.Provide + "</a></td>";
        //}
        //else if (item.Provide == "商场") {
        //    trHtml += "<td><span data-name='Provide'>" + item.Provide + "</span></td>";
        //}

        trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editContent(this)' style='display:none'><i class='icon-edit icon-white'></i>编辑</a><a class='btn btn-xs default black' onclick='Edit.delContent(this)'><i class='icon-trash'></i>删除</a></td>";

        if (sortNum == 0) {
            trHtml += "</tr>";
            $("#tblContent tbody").append(trHtml);
        }
        else {
            editetr.html(trHtml);
        }

        $("#trEmptyData").remove();
    }

    //编辑奖励计划
    var editTr = null;
    var editContent = function (elem) {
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


    var setFirstImg = function (photo) {
        if (photo) {
            return App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(photo, 50, 1);
        }
        else {
            return "";
        }

    }

    var initValidateCoupon = function () {

        //初始化验证方法
        Edit.arryRewardPlan = arpArr;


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
            url: Menu.$Domain_Port_Url + "/Promotion/GetWriteRIIInfo",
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

    }
    //下移
    var writeRISortItemDown = function (t) {
        var tr = $(t).parents("tr");
        tr.insertAfter(tr.next());
        setItemState();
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

    /*************************************************活动***************************************************/

    var groupCoupon = ' <thead>   <tr>   <th>券名称</th>    <th>投放量</th>   <th>剩余量</th>   <th>操作</th>   </tr>  </thead>  <tbody>    <tr id="trEmptyData">    <td colspan="4" style="text-align: center;">暂无数据</td>   </tr>  </tbody>';
    var mallCoupon = ' <thead> <tr> <th>券编号</th> <th>券名称</th> <th>库存</th> <th>可用</th> <th>投放量</th> <th>剩余量</th> <th style="display:none">每日上限</th> <th style="display:none">每日剩余</th> <th style="display:none">每人至多领取</th> <th style="display:none">开启每人无限领取</th> <th style="display:none">开启每日无限领取</th> <th>发放方</th> <th>支持口令验证</th> <th>券状态</th> <th>操作</th> </tr> </thead> <tbody> <tr id="trEmptyData"> <td colspan="16" style="text-align: center;">暂无数据</td> </tr> </tbody>';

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


    //删除奖励计划（TR）
    var delContent2 = function (elem) {
        if (confirm("确认要删除该记录？")) {

            $(elem).parents("tr").remove();
            if ($("#tblContent tbody tr").length == 0) {
                $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='4' style='text-align: center;'>暂无数据</td></tr>");
            }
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
    var groupCouponTr = function (data) {
        return ' <tr> <td data-CardVoucherID="' + data.ID + '"  data-id="0"  data-Type="' + data.Type + '"  >' + data.Name + '</td> '
            + '<td><div class="form-group"><input maxlength="8" type="text" style="  width:120px; " class="form-control"  name="UseNumber" value="0"  onblur="Edit.inputRewardChage(this);"  />  <span class="help-block"></span> </div> </td> </td>'  // 投放量
            + ' <td   > <div  class="shengyu">0 </div> </td>'  //剩余量
            + ' <td>  <a class="btn btn-xs default black" onclick="Edit.delContent2(this)"><i class="icon-trash"></i>删除</a> </td> </tr>';
    }

    var getGroupCoupinData = function () {
        var data = [];
        $("#tblContent tbody tr:not(#trEmptyData)").each(function (k, v) {

            var rewardPlan = {
                ID: $(v).find("td").eq(0).data("id"),
                CardVoucherID: $(v).find("td").eq(0).data("cardvoucherid"),
                CardVoucherTypeID: $(v).find("td").eq(0).data("type"),// 券类型id
                RewardTitle: $(v).find("td").eq(0).text(),
                StartDay: "0",
                EndDay: "0",
                UseNumber: $(v).find("td").eq(1).find("input[name='UseNumber']").val(),// 投放量
                IsEPMaxGetInfinite: false,
                IsEDMaxGetInfinite: true,
                BalanceUseNumber: 0,// /// 剩余投放量
                Available: 0,   /// 可用
                PerDayLimite: 0,        /// 每日上限
                PerLimit: 1,        /// 每人至多领取量
                RewardType: 2,// 奖励类型  2 为券奖励
                BalancePerDayLimite: 0, /// 每日剩余上限
                GetLimit: 1,
            };
            data.push(rewardPlan);

        });

        return data;

    }

    var formEditeReward2 = $("#formEditeReward2");

    var activityValidate = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        formEditeReward2.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

                txt_UpdateStoreCount: {
                    required: true,
                    integer: true,
                    maxlength: 9
                },
            },
            messages: {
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

    }

    var updateEditeRewardShow = function (_this, id, name, useNum) {

        var targ = _this;
        $("#div_UpdateStoreCount2").modal('show');
        var tds = "<td>" + id + "</td><td>" + name + "</td><td>" + useNum + "</td>";
        $("#txt_UpdateStoreCount2").val("0")
        $("#UpdateStoreCountTr").html(tds);

        $("#btnConfirm2").unbind().on("click", function () {

            if (formEditeReward2.validate().form()) {

                var val = $("#txt_UpdateStoreCount2").val();

                var radio = $("#formEditeReward2").find("input[name='inlineRadioOptions']:checked").val();
                var targer = _this;
                var name = $(targer).find("input").attr("name");

                var tr = $(targer).parent().parent().parent();
                var v = 0;
                if (radio == 1) {
                    v = (val * 1) + ($(targer).text() * 1);
                }
                else {
                    v = ($(targer).text() * 1) - (val * 1);
                }

                switch (name) {
                    case "UseNumber"://剩余投放量
                        var useNumber = $(tr).find("td input[name='UseNumber']")
                        if (v <= 0) {
                            App.showTips("剩余投放量不能小于0");
                            return;
                        }
                        $(tr).find("td input[name='UseNumber']").val(v);
                        $(targer).find("._txt").text(v);
                        $(tr).find(".shengyu").text(v);
                        break;
                }

                $('#div_UpdateStoreCount2').modal('hide');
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
            default:

        }

    }

    var inputYz = function (_this) {
        ;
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

    //-----------------BEGIN 多场次相关-----------------//

    //支付方式(div_DeductionBonus)
    var initPayType = function () {

        //隐藏报名扣减积分，显示报名提示文案
        $("#divPayType").hide();
        $("#divIsHideFeeTip").show();

        $("#IsNeedFee").change(function () {
            //判断是否选中
            if ($("#IsNeedFee").is(":checked")) {
                $("#divPayType").show();
                $("#divIsHideFeeTip").hide();
                if ($("#Registration").is(":checked")) {
                    $("#IsNeedFeeWrapByMember").show();
                    if ($("#IsOpenMemberPrice").is(":checked")) {
                        updateMemberPriceList();
                    }
                }
                else
                    $("#IsNeedFeeWrapByMember").hide();
                //$("#IsSupportRefund").closest('.row').show();
            } else {
                $("#divPayType").hide();
                $("#divIsHideFeeTip").show();
                $("#IsNeedFeeWrapByMember").hide();
                //关闭报名费用时，同时关闭会员优惠价
                if ($("#IsOpenMemberPrice").is(":checked")) {
                   /* $("#IsOpenMemberPrice").prop('checked', false);
                    $.uniform.update("#IsOpenMemberPrice");*/
                    doToggle("IsOpenMemberPrice", false);
                    $("#divMemberPrice").hide();
                }
                //$("#IsSupportRefund").closest('.row').hide();
            }
        });

        $("input[type='radio'][name='PayType']").change(function () {

            $("#divMoneyBonus").show();

            //判断是否选中
            if (this.value == 1) {

                $("#divTotalAmount").hide();
                $("#divPayAmount").hide();
                $("#divDeductionBonus").show();
                $("#DeductionBonus").attr("disabled", false);
                $("#TotalAmount").val("0");
                $("#PayAmount").val("0");

                $("#spanTotalAmount").hide();
                $("#spanPayAmount").hide();
            }
            else if (this.value == 2) {
                $("#divTotalAmount").hide();
                $("#divPayAmount").show();
                $("#divDeductionBonus").hide();
                $("#TotalAmount").val("0");
                $("#DeductionBonus").val("0");

                $("#spanTotalAmount").hide();
                $("#spanPayAmount").hide();
            }
            else if (this.value == 3) {

                $("#divTotalAmount").show();
                $("#divPayAmount").show();
                $("#divDeductionBonus").show();
                $("#DeductionBonus").attr("disabled", true);
                $("#TotalAmount").val("0");
                $("#PayAmount").val("0");
                $("#DeductionBonus").val("0");

                $("#spanTotalAmount").show();
                $("#spanPayAmount").show();

                if (scaler == "" || scaler == 0) {
                    App.showTips("金额积分换算比例未配置，活动列表-》积分金额换算比例配置");
                    return false;
                }
            }

        });


        $("#TotalAmount,#PayAmount").change(function () {
            calcuteBonus();
        });

    }

    var editPayType = function (promData) {
        doToggle("IsNeedFee", promData.IsNeedFee);
        $("#IsNeedFee").change();

        $("#divMoneyBonus").show();

        if (promData.PayType == 1) {
            $("#divTotalAmount").hide();
            $("#divPayAmount").hide();
            $("#divDeductionBonus").show();
            $("#DeductionBonus").attr("disabled", false);
            $("#TotalAmount").val("0");
            $("#PayAmount").val("0");

            $("#spanTotalAmount").hide();
            $("#spanPayAmount").hide();
        }
        else if (promData.PayType == 2) {
            $("#divTotalAmount").hide();
            $("#divPayAmount").show();
            $("#divDeductionBonus").hide();
            $("#DeductionBonus").val("0");

            $("#spanTotalAmount").hide();
            $("#spanPayAmount").hide();
        }
        else if (promData.PayType == 3) {
            $("#divTotalAmount").show();
            $("#divPayAmount").show();
            $("#divDeductionBonus").show();
            $("#DeductionBonus").attr("disabled", true);

            $("#spanTotalAmount").show();
            $("#spanPayAmount").show();
        }

        //初始化会员优惠价
        if (promData.IsOpenMemberPrice) {
            doToggle("IsOpenMemberPrice", true);
            
            //显示会员优惠价区域
            if (promData.IsNeedSign && promData.IsNeedFee) {
                $("#IsNeedFeeWrapByMember").show();
            }
        } else {
            doToggle("IsOpenMemberPrice", false);
        }

        changePayTypeAble(1);
    }
    
    var loadMemberPriceData = function(memberPriceData) {
        if (memberPriceData && memberPriceData.length > 0) {
            updateMemberPriceList();
            setTimeout(function() {
                $(memberPriceData).each(function(index, item) {
                    var memberKey = item.MemberType + '_' + item.MemberID;
                    var $radio = $("input[name='MPayType_" + memberKey + "'][value='" + item.PayType + "']");
                    if ($radio.length > 0) {
                        $radio.prop('checked', true).trigger('change');
                    }
                    $("input[name='MTotalAmount_" + memberKey + "']").val(item.TotalAmount);
                    $("input[name='MPayAmount_" + memberKey + "']").val(item.PayAmount);
                    $("input[name='MDeductionBonus_" + memberKey + "']").val(item.DeductionBonus);
                });
            }, 100);
        }
    };

    var checkPayType = function () {
        var isNeedFee = $("#IsNeedFee").is(":checked");
        if (isNeedFee) {

            //金额&积分
            var rdoPayType = $("input[type='radio'][name='PayType']:checked").val();
            if (rdoPayType == undefined) {
                App.showTips("请选择报名需要费用");
                return false;
            }
            if ((rdoPayType == 1 || rdoPayType == 3) && !myint($("#DeductionBonus").val())) {
                App.showTips("扣减积分必须为正整数");
                return false;
            }
            if (rdoPayType == 3 && !myMoney($("#TotalAmount").val())) {
                App.showTips("总金额格式错误");
                return false;
            }
            if ((rdoPayType == 2 || rdoPayType == 3) && !myMoney($("#PayAmount").val())) {
                App.showTips("需支付金额格式错误");
                return false;
            }
            if ((rdoPayType == 2 || rdoPayType == 3) && $("#PayAmount").val() == 0) {
                App.showTips("请填写需支付金额");
                return false;
            }
        }

        return true;
    }

    //单场次-信息
    var changePayTypeAble = function (type) {
        var isDisplay = $("#isdisplay").val() == "1";//报名已开始
        ;
        if (type == 0) {
            $("#TotalAmount").removeAttr("disabled");
            $("#PayAmount").removeAttr("disabled");
            $("#DeductionBonus").removeAttr("disabled");

            $("input[type='radio'][name='PayType']").removeAttr("disabled");
        }
        if (type == 1 && isDisplay && (($("#hidIsNormal").val() == "1" && $("#hidIsVersion").val() == "1") || ($("#hidIsVersion").val() == "0"))) {
            $("#TotalAmount").attr("disabled", true);
            $("#PayAmount").attr("disabled", true);
            $("#DeductionBonus").attr("disabled", true);

            $("input[type='radio'][name='PayType']").attr("disabled", true);
            //
            $("#IsNeedFee").attr("disabled", true);
            $("#IsNeedFee").parents(".make-switch").addClass("deactivate");
        }
    }


    //金额&积分换算比例
    var scaler = $("#hidBonusScaler").val();
    var amount = $("#hidAmountScaler").val();
    var calcuteBonus = function () {
        var payType = $("input[type='radio'][name='PayType']:checked").val();
        if (payType == 3) {
            var totalAmount = $("#TotalAmount").val();
            var payAmount = $("#PayAmount").val();
            var myReg = /^(?=.*[1-9])\d{0,5}(?:\.\d{1,2})?$/;
            if (totalAmount != "" && totalAmount != "0" && !myReg.test(totalAmount)) {
                App.showTips("总金额格式错误");
                //$("#TotalAmount").val(0);
                return;
            }
            if (payAmount != "" && payAmount != "0" && !myReg.test(payAmount)) {
                App.showTips("需支付金额格式错误");
                //$("#PayAmount").val(0);
                return;
            }
            if (floatMul(totalAmount, 1) < floatMul(payAmount, 1)) {
                $("#PayAmount").val(totalAmount);
                $("#DeductionBonus").val(0);
            } else {
                amountChange(totalAmount, payAmount);
            }
            /*var deductionBonus = floatMul((floatMul(totalAmount, 100) - floatMul(payAmount, 100)), scaler);

            $("#DeductionBonus").val(deductionBonus);*/
        }
    }
    //总价或需支付变动
    var amountChange = function (totalAmount, payAmount) {
        //得到剩余
        var surplusAmount = floatMul((floatMul(totalAmount, 100) - floatMul(payAmount, 100)),0.01);
        if (floatMul(surplusAmount, 100) % floatMul(amount,1) == 0) {
            // 刚好是倍数
            $("#DeductionBonus").val(parseInt(surplusAmount / amount) * scaler);
        } else {
            var multiple = parseInt(surplusAmount / amount);
            var pay_amount = floatMul((floatMul(totalAmount, 100) - floatMul(amount, multiple * 100)), 0.01);
            $("#PayAmount").val(pay_amount);
            $("#DeductionBonus").val(floatMul(multiple,scaler));
        }
    }

    //解决两个数相乘精度丢失问题
    var floatMul = function (a, b) {
        var c = 0,
            d = a.toString(),
            e = b.toString();
        try {
            c += d.split(".")[1].length;
        } catch (f) { }
        try {
            c += e.split(".")[1].length;
        } catch (f) { }
        return Number(d.replace(".", "")) * Number(e.replace(".", "")) / Math.pow(10, c);
    }

    //单场次&多场次切换
    var checkTotalCount = function (coupon) {
        //券可用量判断
        if ($("#IsNeedSign").is(":checked")) {
            var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
            var total = $("#TotalCount").val();
            if (sessionType == "1" || sessionType == "3") {
                total = $("#hidDCCTotalCount").val();
            } else {
                var selValue = $("input[type='radio'][name='MultiSessionType']:checked").val();
                if (selValue == "1") {
                    total = $("#hidCycleTotalCount").val();
                }
            }
            if (Number(total) > Number(coupon.Available)) {
                App.showTips("券可投放库存不足，请重新选择或减少场次名额");
                return false;
            }
        }

        return true;
    }


    var initSession = function () {
        
        $("#divCycleSession").show();
        $("#divSingleSeassion").hide();
        $("#divMutiSeassion").hide();
        $(".mutiSession").hide();
        $("#divSessionList").hide();
        $("#divIsSignLimit").hide();

        loadDate($("#txtSessionDateRange"), { startTime: $("#SessionStartDate") });  //场次时间控件初始化 , endTime: $("#SessionEndDate") 
        loadHour("#divSingleSeassion .js-type");//场次时间和入场时间

        //场次切换
        $("input[type='radio'][name='SessionType']").change(function () {
            $(".cycleMutiSession").hide();
            doToggle("IsSignCycleLimit", false);
            $("#divSignLimitCountCycle").hide();
            $("#divIsSignLimitCycle").hide();
            if (this.value == "3") {
                $("#divCycleSession").show();
                $("#divSingleSeassion").hide();
                $("#divMutiSeassion").hide();
                $(".mutiSession").hide();
                $("#divSessionList").hide();
                $("#divIsSignLimit").hide();
                doToggle("checkIsSignLimit", false);
            }
            else if (this.value == "1") {
                $("#divCycleSession").hide();
                $("#divSingleSeassion").show();
                $("#divMutiSeassion").hide();
                $(".mutiSession").hide();
                $("#divSessionList").hide();
                $("#divIsSignLimit").hide();
                doToggle("checkIsSignLimit", false);
            }
            else if (this.value == "2") {
                $("#divCycleSession").hide();
                $("#divSingleSeassion").hide();
                $("#divMutiSeassion").show();
                $(".mutiSession").show();
                $("#divSessionList").show();
                $("#divIsSignLimit").show();
                if ($("#checkIsSignLimit").is(":checked")) {
                    $("#divIsSignLimitCycle").show();
                }
                loadSession(1);
                checkClick("MultiSessionType", 0);
            }
        });

        //新增、编辑、导入场次
        $("#btnAddSession").click(function () {
            showSession();
        });
        //多场次 周期循环
        $("#btnAddDayCycleSession").click(function () {
            showCycleSession();
        });

        $("#btnImportSession").click(function () {
            importSession();
        });

        $("#btnClearSession").click(function () {
            clearSession();
        });

        $("#checkIsSignLimit").change(function () {
            doToggle("IsSignCycleLimit", false);
            var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
            if ($("#checkIsSignLimit").is(":checked")) {
                $("#divSignLimitCount").show();
                $("#divSigCount").show();
                if (sessionType == "2" && $("input[type='radio'][name='MultiSessionType']:checked").val() == "1") {
                    //if (sessionType == "2") {
                    doToggle("IsSignCycleLimit", false);
                    $("#divIsSignLimitCycle").show();
                } else {
                    doToggle("IsSignCycleLimit", false);
                    $("#divIsSignLimitCycle").show();
                }
                $("#divSignLimitCountCycle").hide();
            } else {
                $("#divSignLimitCount").hide();
                $("#divSigCount").hide();
                $("#divIsSignLimitCycle").hide();
                $("#divSignLimitCountCycle").hide();
            }
        });
        $("#IsSignCycleLimit").change(function () {
            if ($("#IsSignCycleLimit").is(":checked")) {
                $("#divSignLimitCountCycle").show();
            } else {
                $("#txtCycleSessionLimit").val("");
                $("#txtCyclePersionLimit").val("");
                $("#txtDayCycleSessionLimit").val("");
                $("#txtDayCyclePersionLimit").val("");
                $("#divSignLimitCountCycle").hide();
            }
        });
        //多场次场次信息变更
        $("input[type='radio'][name='MultiSessionType']").change(function () {
            $("#divIsSignLimitCycle").hide();
            var selValue = $("input[type='radio'][name='MultiSessionType']:checked").val();
            if ($("#checkIsSignLimit").is(":checked")) {
                $("#divIsSignLimitCycle").show();
            }
            if (selValue == "1") {
                var pid = $('#ID').val();
                var flagId = $("#FlagID").val();
                $("#divMutiSeassion").hide();
                $("#divSessionList").hide();
                /*if ($("#checkIsSignLimit").is(":checked")) {
                    $("#divIsSignLimitCycle").show();
                }*/
                loadCycleSessionData(pid, flagId);

                $(".cycleMutiSession").show();
            } else {
                doToggle("IsSignCycleLimit", false);
                $("#divSignLimitCountCycle").hide();
                $(".cycleMutiSession").hide();
                $("#divMutiSeassion").show();
                $("#divSessionList").show();
            }
        });

    }

    var editSession = function (promData) {
        if (isCopy == false) {
            $("input[type='radio'][name='SessionType']").change();
            //编辑不允许切换“是否为多场次”
            if (promData.ID > 0) {
                $("input[type='radio'][name='SessionType']").attr("disabled", true);

                $("input[type='radio'][name='MultiSessionType']").attr("disabled", true);
            }
            $(".cycleMutiSession").hide();
            $("#divSessionList").hide();
            if (promData.SessionType == 2) {
                $(".mutiSession").show();
                $("#divCycleSession").hide();
                $("#divSingleSeassion").hide();
                if (promData.MultiSessionType != 1) {
                    $("#divMutiSeassion").show();
                    $("#divSessionList").show();
                } else {
                    $("#divMutiSeassion").hide();
                    $(".cycleMutiSession").show();
                    checkClick("MultiSessionType", 1);
                    loadCycleSessionData(promData.ID, "");
                }

                $("#divIsSignLimit").show();
                doToggle("checkIsSignLimit", promData.IsSignLimit);
                if (promData.IsSignLimit) {
                    $("#divSignLimitCount").show();
                    $("#txtSignLimitCount").val(promData.SignLimitCount);
                    $("#divSigCount").show();
                    $("#txtSingleSignCount").val(promData.SingleSignCount);

                    $("#divIsSignLimitCycle").show();
                    doToggle("IsSignCycleLimit", promData.IsSignCycleLimit);
                    if (promData.IsSignCycleLimit) {
                        $("#CycleLimitType").val(promData.CycleLimitType)
                        $("#txtCycleSessionLimit").val(promData.CycleSessionLimit)
                        $("#txtCyclePersionLimit").val(promData.CyclePersionLimit)
                        $("#txtDayCycleSessionLimit").val(promData.DayCycleSessionLimit == 0 ? "" : promData.DayCycleSessionLimit)
                        $("#txtDayCyclePersionLimit").val(promData.DayCyclePersionLimit == 0 ? "" : promData.DayCyclePersionLimit)
                        $("#divSignLimitCountCycle").show();
                    }
                }
                if (promData.MultiSessionType != 1) {
                    loadSession(1);
                }
            } else if (promData.SessionType == 1) {
                $("#divCycleSession").hide();
                $("#divSingleSeassion").show();
                $("#divMutiSeassion").hide();
                $(".mutiSession").hide();
                $("#divSessionList").hide();
                $("#divIsSignLimit").hide();
                $("#divIsSignLimitCycle").hide();
            } else {
                $("#divCycleSession").show();
                $("#divSingleSeassion").hide();
                $("#divMutiSeassion").hide();
                $(".mutiSession").hide();
                $("#divSessionList").hide();
                $("#divIsSignLimit").hide();
                $("#divIsSignLimitCycle").hide();
            }
        }
    }


    //单场次-信息
    var changeActSessionAble = function (type) {
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        var isDisplay = $("#isdisplay").val() == "1";//报名已开始

        if (sessionType == "1") {
            if (type == 0) {
                $("#txtSessionDateRange").removeAttr("disabled");
                $("#SessionStartTime").removeAttr("disabled");
                $("#SessionEndTime").removeAttr("disabled");
                $("#EnterStartTime").removeAttr("disabled");
                $("#EnterEndTime").removeAttr("disabled");
            }
            if (type == 1 && isDisplay) {
                $("#txtSessionDateRange").attr("disabled", true);
                $("#SessionStartTime").attr("disabled", true);
                $("#SessionEndTime").attr("disabled", true);
                $("#EnterStartTime").attr("disabled", true);
                $("#EnterEndTime").attr("disabled", true);
            }
        }
    }

    //周期场次-切换enable
    var changeCycleSessionAble = function (type) {
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        var isDisplay = $("#isdisplay").val() == "1";//报名已开始

        if (sessionType == "3") {
            if (type == 0) {
                $("#txtCycleSessionDateRange").removeAttr("disabled");
            }
            if (type == 1 && isDisplay) {
                $("#txtCycleSessionDateRange").attr("disabled", true);
            }
        }
    }
    //周期场次-基本验证
    var checkCycleSession = function () {
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        if (sessionType == "3") {
            if ($("#txtCycleSessionDateRange").val() == "") {
                App.showTips("请选择场次日期");
                return false;
            }
            var totalCount = $("#cycle_TotalCount").val();
            if (totalCount == "") {
                App.showTips("请填写场次名额");
                return false;
            }
            if (!myint(totalCount) || totalCount <= 0) {
                App.showTips("场次名额填写错误，应为大于0的整数");
                return false;
            }
            //变更量与可用库存比较
            var coupon = Edit.arryRewardPlan[0];
            if (coupon != null) {
                if (Number($("#cycle_TotalCount").val()) - Number($("#cycle_hidDCCTotalCount").val()) > Number(coupon.Available)) {
                    App.showTips("券可用量不足，请重新选择或减少场次名额");
                    return false;
                }
            }
        }

        return true;
    }

    //周期场次-获取
    var getCycleActSession = function (formData) {
        var actSession = {
            ID: formData.SessionID,
            MallID: formData.MallID,
            MallName: formData.MallName,
            PromotionID: formData.ID,
            PromotionName: formData.Name,
            FlagID: formData.FlagID,
            SessionType: 3,
            SessionStartDate: new Date(formData.cycle_SessionStartTime).format("yyyy-MM-dd"),
            SessionEndDate: new Date(formData.cycle_SessionEndTime).format("yyyy-MM-dd"),
            SessionStartTime: formData.cycle_SessionStartTime,
            SessionEndTime: formData.cycle_SessionEndTime,
            EnterStartTime: formData.cycle_SessionStartTime,
            EnterEndTime: formData.cycle_SessionEndTime,
            TotalCount: formData.cycle_TotalCount,
        }

        return actSession;
    }

    //单场次-基本验证
    var checkActSession = function () {
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        if (sessionType == "1") {

            var sessionDate = $("#SessionStartDate").val();
            var sessionStartTime = $("#SessionStartTime").val();
            var sessionEndTime = $("#SessionEndTime").val();
            var enterStartTime = $("#EnterStartTime").val();
            var enterEndTime = $("#EnterEndTime").val();
            var surfix = ":00";

            if ($("#txtSessionDateRange").val() == "") {
                App.showTips("请选择场次日期");
                return false;
            }
            if (sessionStartTime == "") {
                App.showTips("请选择场次开始时间");
                return false;
            }
            if (sessionEndTime == "") {
                App.showTips("请选择场次结束时间");
                return false;
            }
            if (enterStartTime == "") {
                App.showTips("请选择入场开始时间");
                return false;
            }
            if (enterEndTime == "") {
                App.showTips("请选择入场结束时间");
                return false;
            }

            if (sessionStartTime == sessionEndTime) {
                App.showTips("场次结束时间和开始时间不能相同");
                return false;
            }
            if (enterStartTime == enterEndTime) {
                App.showTips("入场结束时间和开始时间不能相同");
                return false;
            }
            if (enterEndTime == sessionEndTime) {
                App.showTips("入场结束时间和场次结束时间不能相同");
                return false;
            }

            if (App.compareDateTime(sessionDate + " " + sessionStartTime + surfix, sessionDate + " " + sessionEndTime + surfix)) {

                App.showTips("场次结束时间不能早于场次开始时间");
                return false;
            }
            if (App.compareDateTime(sessionDate + " " + enterStartTime + surfix, sessionDate + " " + enterEndTime + surfix)) {
                App.showTips("入场结束时间不能早于入场开始时间");
                return false;
            }
            if (App.compareDateTime(sessionDate + " " + enterEndTime + surfix, sessionDate + " " + sessionEndTime + surfix)) {
                App.showTips("入场结束时间不能晚于场次结束时间");
                return false;
            }
            if (App.compareDateTime(sessionDate + " " + enterStartTime + surfix, sessionDate + " " + sessionStartTime + surfix)) {
                App.showTips("入场开始时间不能晚于场次开始时间");
                return false;
            }

            var totalCount = $("#TotalCount").val();
            if (totalCount == "") {
                App.showTips("请填写场次名额");
                return false;
            }
            if (!myint(totalCount) || totalCount <= 0) {
                App.showTips("场次名额填写错误，应为大于0的整数");
                return false;
            }
            //变更量与可用库存比较
            var coupon = Edit.arryRewardPlan[0];
            if (coupon != null) {
                if (Number($("#TotalCount").val()) - Number($("#hidDCCTotalCount").val()) > Number(coupon.Available)) {
                    App.showTips("券可用量不足，请重新选择或减少场次名额");
                    return false;
                }
            }
        }

        return true;
    }

    //单场次-获取
    var getActSession = function (formData) {

        formData.SessionEndDate = formData.SessionStartDate;

        var actSession = {
            ID: formData.SessionID,
            MallID: formData.MallID,
            MallName: formData.MallName,
            PromotionID: formData.ID,
            PromotionName: formData.Name,
            FlagID: formData.FlagID,
            IsMultiSession: false,
            SessionType: 1,
            SessionStartDate: formData.SessionStartDate,
            SessionEndDate: formData.SessionEndDate,
            SessionStartTime: formData.SessionStartDate + " " + formData.SessionStartTime,
            SessionEndTime: formData.SessionEndDate + " " + formData.SessionEndTime,
            EnterStartTime: formData.SessionStartDate + " " + formData.EnterStartTime,
            EnterEndTime: formData.SessionEndDate + " " + formData.EnterEndTime,
            TotalCount: formData.TotalCount,
        }

        return actSession;
    }

    //多场次
    var getMultiActSession = function (promData, sessionData) {
        var actSession = {
            ID: sessionData.SessionID,

            MallID: promData.MallID,
            MallName: promData.MallName,
            Name: promData.Name,
            //PromotionID: promData.ID,
            //PromotionName: promData.Name,
            FlagID: promData.FlagID,
            IsMultiSession: true,
            SessionType: 2,
            SessionStartDate: sessionData.SessionDate,
            SessionEndDate: sessionData.SessionDate,
            SessionStartTime: sessionData.SessionDate + " " + sessionData.SessionStartTime,
            SessionEndTime: sessionData.SessionDate + " " + sessionData.SessionEndTime,
            EnterStartTime: sessionData.SessionDate + " " + sessionData.EnterStartTime,
            EnterEndTime: sessionData.SessionDate + " " + sessionData.EnterEndTime,
            TotalCount: sessionData.TotalCount,
        }

        return actSession;
    }

    //多场次-基本验证
    var checkMultiActSession = function () {
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        if (sessionType == "2") {
            if ($("input[type='radio'][name='MultiSessionType']:checked").val() == "1") {
                if (Edit.cycleSessionItems.length < 1) {
                    App.showTips("请添加场次信息");
                    return false;
                }
                if (Number($("#hidCycleTotalOperateQuantity").val()) > Number(Edit.arryRewardPlan[0].Available)) {
                    alert("券可用量不足，请重新选择或减少场次名额");
                    return false;
                }
            } else {
                if ($("#tdEmpty").attr("isEmpty")) {
                    App.showTips("请添加场次信息");
                    return false;
                }
                //多场次名额变更对比
                if (Number($("#hidOperateCount").val()) > Number(Edit.arryRewardPlan[0].Available)) {
                    alert("券可用量不足，请重新选择或减少场次名额");
                    return false;
                }
            }
        }
        if ($("#checkIsSignLimit").is(":checked")) {
            var SignLimitCount = parseInt($("#txtSignLimitCount").val());
            if (!(SignLimitCount > 0)) {
                alert("用户最多可报名次数需大于0");
                return false;
            }

            if (SignLimitCount > 999) {
                alert("用户最多可报名次数不能大于999");
                return false;
            }
            //var hidSessionCount = $("#hidSessionCount").val();
            //if (!(SignLimitCount <= hidSessionCount)) {
            //    alert("用户最多可报名次数不能大于总场次数");
            //    return false;
            //}
            var SingleSignCount = $("#txtSingleSignCount").val();
            if (SingleSignCount != "") {
                if (parseInt(SingleSignCount) > 99) {
                    alert("单个场次最多可报名次数不能大于99");
                    return false;
                }
                if (parseInt(SingleSignCount) > SignLimitCount) {
                    alert("单个场次最多可报名次数不能大于用户最多可报名次数");
                    return false;
                }
            }

            if ($("#IsSignCycleLimit").is(":checked")) {
                if ($("#txtCycleSessionLimit").val() == "") {
                    alert("周期报名次数限制最多可报名场次不能为空");
                    return false;
                }
                if ($("#txtCyclePersionLimit").val() == "") {
                    alert("周期报名次数限制最多可报名人次不能为空");
                    return false;
                }
                if (parseInt($("#txtCycleSessionLimit").val()) == 0) {
                    alert("周期报名次数限制最多可报名场次必须大于0");
                    return false;
                }
                if (parseInt($("#txtCyclePersionLimit").val()) == 0) {
                    alert("周期报名次数限制最多可报名人次必须大于0");
                    return false;
                }

                if ($("#txtDayCycleSessionLimit").val() == "" && $("#txtDayCyclePersionLimit").val() != "") {
                    alert("周期报名次数限制单日最多可报名场次不能为空");
                    return false;
                }
                if ($("#txtDayCyclePersionLimit").val() == "" && $("#txtDayCycleSessionLimit").val() != "") {
                    alert("周期报名次数限制单日最多可报名人次不能为空");
                    return false;
                }
                if (parseInt($("#txtDayCycleSessionLimit").val()) == 0) {
                    alert("周期报名次数限制单日最多可报名场次必须大于0");
                    return false;
                }
                if (parseInt($("#txtDayCyclePersionLimit").val()) == 0) {
                    alert("周期报名次数限制单日最多可报名人次必须大于0");
                    return false;
                }
            }

        }

        return true;
    }

    var editMultiActSession = function () {
        var isDisplay = $("#isdisplay").val() == "1";
        var sessionType = $("input[type='radio'][name='SessionType']:checked").val();
        if (sessionType == "2" && isDisplay) {
            $("#btnClearSession").hide();
        }

        return true;
    }


    //加载列表
    var loadSession = function (pageIndex) {

        var pid = $('#ID').val();
        var flagId = $("#FlagID").val();

        if (isCopy) {
            pid = 0;
        }

        loadSessionData(pid, flagId, pageIndex);
    }

    var actSessionTotalCount = 0
    var loadSessionData = function (pid, flagId, pageIndex) {
        $("#divSessionList").show();

        $.ajax({
            type: "POST",
            data: {
                pid: pid,
                mallid: $("#MallID").val(),
                flagId: flagId,
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize,
                jsFunc: "Edit.loadSession",
            },
            url: Menu.$Domain_Port_Url + "/Activity/SessionListView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#divSessionListData").html(res);

                    actSessionTotalCount = $("#hidTotalCount").val();
                    //$("#labTotalCount").html(total);
                    if (Edit.arryRewardPlan[0] != null) {
                        Edit.arryRewardPlan[0].UseNumber = actSessionTotalCount;
                    }
                }
            },
            error: function (res) {
                $("#divSessionListData").html("数据请求失败！");
            }
        });
    }

    var loadCycleSessionData = function (pid, flagId) {
        $("#divCycleSessionList").show();
        if ($("#hidIsCopy").val() == "true") {
            $("#divCycleSessionList").html("");
        } else {
            $.ajax({
                type: "POST",
                data: {
                    pid: pid,
                    mallid: $("#MallID").val(),
                    flagId: flagId
                },
                url: Menu.$Domain_Port_Url + "/Activity/CycleSessionList",
                success: function (res) {
                    if (res != null && res != "") {
                        $("#divCycleSessionList").html(res);
                        Edit.cycleSessionItems = $("#hidCycleSessionItems").val();
                        $("#spDelUseCycleSession").html($("#hidDelCycleUseCount").val());
                        if (flagId == "") {
                            $("#labTotalCount").html($("#hidCycleSumTotalCount").val()); 
                        }
                    }
                },
                error: function (res) {

                }
            });
        }
    }


    //新增场次
    var validateSession = function (fm) {
        var error = $('.alert-danger', fm);
        var success = $('.alert-success', fm);

        fm.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                SessionDate: {
                    required: true,
                },
                SessionStartTime: {
                    required: true,
                },
                SessionEndTime: {
                    required: true,
                    compareSessionEndTime: true,
                    compareSessionEndTimeEqual: true,
                },
                EnterStartTime: {
                    required: true,
                    compareToSessionStartTime: true,
                },
                EnterEndTime: {
                    required: true,
                    compareEnterEndTime: true,
                    compareEnterEndTimeEqual: true,
                    compareToSessionEndTime: true,
                    compareToSessionEndTimeEqual: true,
                },
                TotalCount: {
                    required: true,
                }
            },
            messages: {
                SessionDate: {
                    required: "请填写日期",
                },
                SessionStartTime: {
                    required: "请填写场次开始时间",

                },
                SessionEndTime: {
                    required: "请填写场次结束时间",
                    compareSessionEndTime: "场次结束时间不能早于开始时间",
                    compareSessionEndTimeEqual: "场次结束时间和开始时间不能相同",
                },
                EnterStartTime: {
                    required: "请填写入场开始时间",
                    compareToSessionStartTime: "入场开始时间不能晚于场次开始时间",
                },
                EnterEndTime: {
                    required: "请填写入场结束时间",
                    compareEnterEndTime: "入场结束时间不能早于开始时间",
                    compareEnterEndTimeEqual: "入场结束时间和开始时间不能相同",
                    compareToSessionEndTime: "入场结束时间不能晚于场次结束时间",
                    compareToSessionEndTimeEqual: "入场结束时间和场次结束时间不能相同"
                },
                TotalCount: {
                    required: "请填场次名额",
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

        var sessionDate = $("#SessionDate").val() + " ";
        var surfix = ":00";


        jQuery.validator.addMethod("compareSessionEndTimeEqual", function (value, element) {
            return !($("#SessionStartTime1").val() == $("#SessionEndTime1").val());
        }, "场次结束时间和开始时间不能相同");

        jQuery.validator.addMethod("compareEnterEndTimeEqual", function (value, element) {
            return !($("#EnterStartTime1").val() == $("#EnterEndTime1").val());
        }, "入场结束时间和开始时间不能相同");

        jQuery.validator.addMethod("compareToSessionEndTimeEqual", function (value, element) {
            return !($("#EnterEndTime1").val() == $("#SessionEndTime1").val());
        }, "入场结束时间和场次结束时间不能相同");

        jQuery.validator.addMethod("compareSessionEndTime", function (value, element) {
            return !App.compareDateTime(sessionDate + $("#SessionStartTime1").val() + surfix, sessionDate + $("#SessionEndTime1").val() + surfix);
        }, "场次结束时间不能早于场次开始时间");

        jQuery.validator.addMethod("compareEnterEndTime", function (value, element) {
            return !App.compareDateTime(sessionDate + $("#EnterStartTime1").val() + surfix, sessionDate + $("#EnterEndTime1").val() + surfix);
        }, "入场结束时间不能早于入场开始时间");

        jQuery.validator.addMethod("compareToSessionEndTime", function (value, element) {
            return !App.compareDateTime(sessionDate + $("#EnterEndTime1").val() + surfix, sessionDate + $("#SessionEndTime1").val() + surfix);
        }, "入场结束时间不能晚于场次结束时间");

        jQuery.validator.addMethod("compareToSessionStartTime", function (value, element) {
            return !App.compareDateTime(sessionDate + $("#EnterStartTime1").val() + surfix, sessionDate + $("#SessionStartTime1").val() + surfix);
        }, "入场开始时间不能晚于场次开始时间");

    }

    var showSession = function () {

        var html = new EJS({ text: $("#activitySessionTmp").text() }).render({ Data: 0 });
        $("#activitySessionHtml").html(html);

        validateSession($("#formSession"));

        loadDate($("#txtSessionDate"), { startTime: $("#SessionDate") });  //场次时间控件初始化
        loadHour("#formSession .js-type");//场次时间和入场时间

        //清空时间
        $("#formSession .js-type").val("");

        $("#div_EditSession").modal('show');
    }

    var showCycleSession = function () {
        var html = new EJS({ text: $("#activityCycleSessionTmp").text() }).render({ Data: 0 });
        $("#activityCycleSessionHtml").html(html);
        loadHour("#formCycleSession .js-type");//场次时间和入场时间

        $("#btnAddCycleSession").removeAttr("disabled");
        //清空时间
        $("#formCycleSession .js-type").val("");

        $("#div_EditCycleSession").modal('show');
    }

    var getWeekName = function (weekId) {
        var name = "";
        switch (weekId) {
            case 1:
                name = "周一";
                break;
            case 2:
                name = "周二";
                break;
            case 3:
                name = "周三";
                break;
            case 4:
                name = "周四";
                break;
            case 5:
                name = "周五";
                break;
            case 6:
                name = "周六";
                break;
            default:
                name = "周日";
                break;
        }
        return name;
    }
    var getWeekIdStr = function (weekArr) {
        var name = "";
        weekArr.forEach(function (item, index) {
            name = name + "-" + item;
        });
        if (name.indexOf("-")) {
            name = name.substr(1);
        }
        return name;
    }

    var saveCycleSession = function () {
        $("#btnAddCycleSession").attr("disabled", true);
        var weekList = [];
        var weekNameList = '';
        $($("input[name='PartTimeList']:checked")).each(function (index, item) {
            weekList.push(Number($(this).val()));
            if (weekNameList == '') {
                weekNameList = getWeekName(Number($(this).val()));
            } else {
                weekNameList = weekNameList+"、"+ getWeekName(Number($(this).val()));
            }
        });
        if (weekList.length < 1) {
            App.showTips("请选择周期--星期几");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        var cycleSessionID = $("#hidCycleSessionID").val();
        if (cycleSessionID == "") {
            cycleSessionID = 0;
        }
        var weekStr = getWeekIdStr(weekList);        
        var sessionCycleStartTime1 = $("#SessionCycleStartTime1").val();
        if (sessionCycleStartTime1 != "") {
            sessionCycleStartTime1 = changeHourTime(sessionCycleStartTime1);
        }
        var sessionCycleEndTime1 = $("#SessionCycleEndTime1").val();
        if (sessionCycleEndTime1 != "") {
            sessionCycleEndTime1 = changeHourTime(sessionCycleEndTime1);
        }
        var enterCycleStartTime1 = $("#EnterCycleStartTime1").val();
        if (enterCycleStartTime1 != "") {
            enterCycleStartTime1 = changeHourTime(enterCycleStartTime1);
        }
        var enterCycleEndTime1 = $("#EnterCycleEndTime1").val();
        if (enterCycleEndTime1 != "") {
            enterCycleEndTime1 = changeHourTime(enterCycleEndTime1);
        }

        if (sessionCycleStartTime1 == "") {
            App.showTips("场次时间--开始时间不能为空");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (sessionCycleEndTime1 == "") {
            App.showTips("场次时间--结束时间不能为空");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (sessionCycleStartTime1 >= sessionCycleEndTime1) {
            App.showTips("场次时间--开始时间不能晚于结束时间");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (enterCycleStartTime1 == "") {
            App.showTips("入场时间--开始时间不能为空");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (enterCycleEndTime1 == "") {
            App.showTips("入场时间--结束时间不能为空");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (enterCycleStartTime1 >= enterCycleEndTime1) {
            App.showTips("入场时间--开始时间不能晚于结束时间");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (enterCycleStartTime1 > sessionCycleStartTime1) {
            App.showTips("入场开始时间不能晚于场次开始时间");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        if (enterCycleEndTime1 >= sessionCycleEndTime1) {
            App.showTips("入场结束时间不能晚于场次结束时间");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        var singleCount = $("#TotalCycleCount1").val();
        if (singleCount == "" || Number(singleCount) < 1) {
            App.showTips("请输入单场次名额");
            $("#btnAddCycleSession").attr("disabled", false);
            return false;
        }
        var totalCount = $("#TotalCycleCount2").val();
        if (totalCount == "" || Number(totalCount) < 1) {
            App.showTips("请输入总名额");
            $("#btnAddCycleSession").removeAttr("disabled");
            return false;
        }
        if (Number(totalCount) < Number(singleCount)) {
            App.showTips("总名额需大于单场次名额");
            $("#btnAddCycleSession").removeAttr("disabled");
            return false;
        }
      /*  if (cycleSessionList.length > 0) {
            //是否存在相同周期
            var isHasSameWeek = false;
            cycleSessionList.forEach(function (item, index) {

            });
        }*/
        var cycleSessionModel = {
            WeekNameList : weekNameList,
            SessionID: cycleSessionID,
            WeekIdList: weekList,
            WeekIdStr: weekStr,
            SessionStartTime: sessionCycleStartTime1,
            SessionEndTime: sessionCycleEndTime1,
            EnterStartTime: enterCycleStartTime1,
            EnterEndTime: enterCycleEndTime1,
            SingleCount: singleCount,
            OperateSingleCount: 0,
            TotalCount: totalCount,
            TotalRemaindCount: totalCount,
            OperateTotalCount: 0,
            IsDelete: false,
            CycleName: $("#txtCycleName").val()
        };
        var postData = {
            cycleSessionModel: cycleSessionModel,
            cycleSessionItems: JSON.parse(Edit.cycleSessionItems)
        }
        // 转换数据
        $.ajax({
            type: "POST",
            data: postData,
            url: Menu.$Domain_Port_Url + "/ActivityCycle/AddCycleSession",
            success: function (res) {
                $("#div_EditCycleSession").modal('hide');
                $("#divCycleSessionList").html(res);
                Edit.cycleSessionItems = $("#hidCycleSessionItems").val();
            },
            error: function (res) {

            }
        });

    }

    var changeHourTime = function (hourMinute) {
        var hourMinuteArr = hourMinute.split(':');
        if (hourMinuteArr.length == 2) {
            if (hourMinuteArr[0].length == 1 && Number(hourMinuteArr[0]) < 10) {
                hourMinute = '0' + hourMinuteArr[0] + ':' + hourMinuteArr[1];
            }
        }
        return hourMinute;
    }
    var delCycleSession = function (parentCycleActID, sessionID, actCycleID) {
        if (confirm("确认要删除该记录？")) {
        var postData = {
            parentCycleID: parentCycleActID,
            sessionID: sessionID,
            actCycleID: actCycleID,
            cycleSessionItems: JSON.parse(Edit.cycleSessionItems)
        }
        // 转换数据
        $.ajax({
            type: "POST",
            data: postData,
            url: Menu.$Domain_Port_Url + "/ActivityCycle/DelCycleSession",
            success: function (res) {
                $("#divCycleSessionList").html(res);
                Edit.cycleSessionItems = $("#hidCycleSessionItems").val();
            },
            error: function (res) {

            }
        });
        }
    }
    var showCycleEditeSession = function (parentCycleActID, sessionID, actCycleID, totalCount, cycleRemaindCount, isSingle) {
        $("#spCycleTitle").html(isSingle?"更改单场次名额":"更改总名额");
        $("#hidSingleParentCycleActID").val(parentCycleActID);
        $("#hidCycleTotalRemaindCount").val(cycleRemaindCount);
        $("#hidSingleSessionID").val(sessionID);
        $("#hidSingleActCycleID").val(actCycleID);
        $("#hidSingleTotalCount").val(totalCount);
        $("#hidIsSingle").val(isSingle ? 1 : 0);
        $("#txt_UpdateSingleCount").val("");
        $("#btnCycleConfirm").removeAttr("disabled");
        $('#div_UpdateCycleSingle').modal('show');
    };
    // 展示名称
    var showCycleSessionNameDiv = function (parentCycleActID, sessionID, actCycleID) {
        $("#hidSingleParentCycleActID").val(parentCycleActID);
        $("#hidSingleSessionID").val(sessionID);
        $("#hidSingleActCycleID").val(actCycleID);
        $("#btnSaveSessionName").removeAttr("disabled");
        $('#div_EditSessionName').modal('show');
    };
    var editCycleSessionName = function () {
        $("#btnSaveSessionName").attr("disabled", true);
        if ($("#txt_EditSessionName").val() == "") {
            App.showTips("请输入场次名称");
            $("#btnSaveSessionName").removeAttr("disabled");
            return false;
        }
        var postData = {
            parentCycleID: $("#hidSingleParentCycleActID").val(),
            sessionID: $("#hidSingleSessionID").val(),
            actCycleID: $("#hidSingleActCycleID").val(),
            cycleName: $("#txt_EditSessionName").val(),
            cycleSessionItems: JSON.parse(Edit.cycleSessionItems)
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: Menu.$Domain_Port_Url + "/ActivityCycle/EditCycleSessionName",
            success: function (res) {
                $('#div_EditSessionName').modal('hide');
                $("#divCycleSessionList").html(res);
                Edit.cycleSessionItems = $("#hidCycleSessionItems").val();
            },
            error: function (res) {
                $("#btnSaveSessionName").removeAttr("disabled");
                $('#div_EditSessionName').modal('hide');
            }
        });

    };
    /// 编辑数据
    var editCycleSession = function () {
        $("#btnCycleConfirm").attr("disabled", true);
        var operateCountTxt = $("#txt_UpdateSingleCount").val();
        if (operateCountTxt == "" || Number(operateCountTxt) < 1) {
            App.showTips("请输入操作名额");
            $("#btnCycleConfirm").removeAttr("disabled");
            return false;
        }
        var operateCount = Number(operateCountTxt);
        var isOperateTotal = false;
        var opType = $("#div_UpdateCycleSingle").find("input[name='inlineSingleRadioOptions']:checked").val()
        if (Number($("#hidIsSingle").val()) == 0) {
            isOperateTotal = true;
            if (Number(opType) == 2 && Number($("#hidCycleTotalRemaindCount").val()) < operateCount) {
                var showTips = "减少的总场次名额[" + operateCount + "]不能大于剩余未分配总名额[" + $("#hidCycleTotalRemaindCount").val() + "]";
                App.showTips(showTips);
                $("#btnCycleConfirm").removeAttr("disabled");
                return false;
            }
            if (Number(opType) == 2) { 
                operateCount = 0 - operateCount;
            }
            var operateQuantity = $("#hidCycleTotalOperateQuantity").val() == "" ? 0 : Number($("#hidCycleTotalOperateQuantity").val());
            operateQuantity = operateQuantity + operateCount;
            $("#hidCycleTotalOperateQuantity").val(operateQuantity);
        } else {
            var tips = "减少名额不能大于" + (isOperateTotal ? "场次总名额" : "单场次名额");
            if (Number(opType) == 2) {
                if (Number($("#hidSingleTotalCount").val()) <= operateCount) {
                    App.showTips(tips);
                    $("#btnCycleConfirm").removeAttr("disabled");
                    return false;
                }
                operateCount = 0 - operateCount;
            }
        }
        
        var postData = {
            parentCycleID: $("#hidSingleParentCycleActID").val(),
            sessionID: $("#hidSingleSessionID").val(),
            actCycleID: $("#hidSingleActCycleID").val(),
            isOperateTotal: isOperateTotal,
            operateCount: operateCount,
            cycleSessionItems: JSON.parse(Edit.cycleSessionItems)
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: Menu.$Domain_Port_Url + "/ActivityCycle/EditSingleCycleSession",
            success: function (res) {
                $('#div_UpdateCycleSingle').modal('hide');
                $("#divCycleSessionList").html(res);
                Edit.cycleSessionItems = $("#hidCycleSessionItems").val();
            },
            error: function (res) {
                $("#btnCycleConfirm").removeAttr("disabled");
                $('#div_UpdateCycleSingle').modal('hide');
            }
        });

    }
    var saveSession = function () {
        var formSession = $("#formSession");
        if (formSession.validate().form()) {

            var promJson = form.serializeObject();
            promJson.Name = $("#SessionName").val();
            var sessionJson = formSession.serializeObject();           
            var actSession = getMultiActSession(promJson, sessionJson);
            var actSessionJson = encodeURIComponent(JSON.stringify(actSession));

            //判断可用量
            if (Edit.arryRewardPlan[0] != null) {
                var available = Edit.arryRewardPlan[0].Available;//可用量
                //var useNumber = Edit.arryRewardPlan[0].UseNumber;//投放量
                //还未投放的本次共操作的数量
                var opeareCount = $("#hidOperateCount").val();//到本次为止的变更数量之和
                if (opeareCount == "") {
                    opeareCount = "0";
                }
                //if (Number(useNumber) + Number(actSession.TotalCount) > Number(available)) {
                if (Number(opeareCount) + Number(actSession.TotalCount) > Number(available)) {
                    App.showTips("券可投放库存不足，请增加券投放量或减少场次名额");
                    return false;
                }
            }

            var pid = $('#ID').val();
            if (isCopy) {
                pid = 0;
            }

            var postData = {
                mallid: $("#MallID").val(),
                pid: pid,
                flagId: $("#FlagID").val(),
                postData: actSessionJson,
                signStartTime: $("#SignStartTime").val()
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: Menu.$Domain_Port_Url + "/Activity/AddSession",
                success: function (res) {
                    if (res.Code == 200) {
                        $("#div_EditSession").modal('hide');
                        loadSession(1);
                    }
                    else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {

                }
            });
        }
    }


    //导入场次
    var importSession = function () {

        $("#div_UploadSession").modal('show');
    }

    var initImportSession = function () {

        var pid = $('#ID').val();
        if (isCopy) {
            pid = 0;
        }

        var postData = {
            pid: pid,
            mallid: $("#MallID").val(),
            flagId: $("#FlagID").val(),
            signStartTime: $("#SignStartTime").val()
        }

        uploadFile({
            fileID: "fileUploadSession", btnText: "批量导入",
            formData: postData,
            uploadUrl: "/a/hui/Activity/ImportSession",
            onComplete: function (file, data) {
                if (data != null) {
                    var res = JSON.parse(data);
                    if (res.Code == 200) {
                        App.showTips("数据导入成功");
                        $("#div_UploadSession").modal('hide');
                    }
                    else {
                        alert("上传失败：\n" + res.msg);
                    }
                }
                loadSession(1);
            }
        });
    }

    var uploadFile = function (options) {
        if (App.getBrowserVersion() < 10) {
            alert("你的浏览器版本太低");
        }
        else {
            if (options.uploadUrl == "") {
                alert("上传处理地址不能为空")
            }
            var _uploadify = $('#' + options.fileID).uploadifive({
                'fileTypeExts': ' *.xls; *.xlsx' || options.fileTypeExts,
                'auto': true,
                'multi': false || options.multi,
                'buttonText': '上传' || options.btnText,
                'buttonClass': 'button-size' || options.btnClass,//自定义样式
                'width': 56 || options.btnW,
                'height': 25 || options.btnH,
                'queueID': '' || options.queueID,
                'removeCompleted': true,
                'formData': null || options.formData,// { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': '' || options.uploadUrl,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[3].info);
                    }
                },
                'onUploadComplete': options.onComplete
            });
        }
    }


    //删除场次
    var deleteSession = function (id) {
        if (confirm("确认要删除本场次？")) {
            $.ajax({
                type: "POST",
                data: { id: id, mallID: Tools.GetParam("mallID") },
                url: Menu.$Domain_Port_Url + "/Activity/DeleteSession",
                success: function (res) {
                    if (res.Code == 200) {

                        App.showTips("删除成功");
                        loadSession(1);
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    App.showTips("删除失败");
                }
            });
        }
    }
    var deleteSessionBatch = function () {        
        var checkedList = $("table#tabSession tbody tr td input[type='checkbox'][name='item']:checked");
        if (checkedList.length == 0) {
            App.showTips("请选择需要删除的场次");
        } else {
            $("#divEnabledDel").modal('show');
            $("#btnEnabledDel").unbind("click").bind("click", (function () {
                var dataIdString = "";
                for (var i = 0; i < checkedList.length; i++) {
                    if (i != 0) {
                        dataIdString += ",";
                    }
                    dataIdString += $(checkedList[i]).val();
                }
                if (dataIdString) {
                    $.ajax({
                        type: "POST",
                        data: { ids: dataIdString, mallID: Tools.GetParam("mallID") },
                        url: Menu.$Domain_Port_Url + "/Activity/DelSessionBatch",
                        success: function (res) {
                            if (res.Code == 200) {
                                App.showTips("删除成功");
                                loadSession(1);
                            } else {
                                App.showTips(res.err);
                            }
                        },
                        error: function (res) {
                            App.showTips("删除失败");
                        }
                    });
                }
            }));            
        }
       
    }

    //清空场次
    var clearSession = function () {
        if (confirm("确认要清空所有场次？")) {
            var postData = {
                mallid: $("#MallID").val(),
                pid: $("#ID").val(),
                flagId: $("#FlagID").val()
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: Menu.$Domain_Port_Url + "/Activity/ClearSession",
                success: function (res) {
                    if (res.Code == 200) {
                        App.showTips("清空成功");
                    }
                    loadSession(1);
                },
                error: function (res) {
                    App.showTips("删除失败");
                    loadSession(1);
                }
            });
        }
    };
    var checkAll = function (obj) {
        $("table#tabSession tbody tr td input[type='checkbox'][name='item']").prop('checked', $(obj).prop('checked'));

        $("table#tabSession tbody tr td input[type='checkbox'][name='item']").click(function () {
            initCheckBoxAction(this);
        });
    }
    var initCheckBoxAction = function (checkbox) {
        var tbody = $(checkbox).parent().parent().parent();
        var size = $(tbody).find("tr td input[type='checkbox'][name='item']").size();
        var checkedSize = $(tbody).find("tr td input[type='checkbox'][name='item']:checked").size();
        var checkboxAll = $(tbody).parent().find("thead tr th input[type='checkbox'][name='all']");
        if (size == checkedSize) {
            $(checkboxAll).prop("checked", true);
        }
        else {
            $(checkboxAll).prop("checked", false);
        }
    }

    //编辑场次库存
    var formEditeSession = $("#formEditeSession");

    //validate
    var initValidateFormEdit = function () {
        var error = $('.alert-danger', formEditeSession);
        var success = $('.alert-success', formEditeSession);

        formEditeSession.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                txt_UpdateStoreCount: {
                    required: true,
                    integer: true,
                    maxlength: 9
                },

            },
            messages: {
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

    }

    //show
    var editSid = 0;
    var editTotalCount = 0;
    var showEditeSession = function (sid, totalCount) {

        editSid = sid;
        editTotalCount = totalCount;

        initValidateFormEdit();

        $("#txt_UpdateStoreCount").val("");

        $('#div_UpdateStoreCount').modal('show');
    };

    //doEdit
    var editeSession = function () {
        if (formEditeSession.validate().form()) {
            var num = $("#txt_UpdateStoreCount").val();

            if (Edit.arryRewardPlan[0] != null) {
                var available = Edit.arryRewardPlan[0].Available;//可用量
                var useNumber = Edit.arryRewardPlan[0].UseNumber;//投放量
                //减少
                if ($("#rdoDecrease").is(":checked")) {

                    if (Number(editTotalCount) - Number(num) <= 0) {
                        App.showTips("场次名额不能0");
                        return false;
                    }
                    num = -num;
                }
                else//增加
                {
                    if (useNumber == undefined) {
                        useNumber = 0;
                    }

                    //还未投放的本次共操作的数量
                    var opeareCount = $("#hidOperateCount").val();//到本次为止的变更数量之和

                    //if (Number(useNumber) + Number(num) > Number(available)) {
                    if (Number(opeareCount) + Number(num) > Number(available)) {
                        App.showTips("券可投放库存不足，请增加券投放量或减少场次名额");
                        return false;
                    }
                }
            } else {
                //券新增时
                if ($("#rdoDecrease").is(":checked")) {
                    if (Number(editTotalCount) - Number(num) <= 0) {
                        App.showTips("场次名额不能0");
                        return false;
                    }
                    num = -num;
                }
                else//增加
                {
                    if (useNumber == undefined) {
                        useNumber = 0;
                    }
                    if (Number(useNumber) + Number(num) > Number(available)) {
                        App.showTips("券可投放库存不足，请增加券投放量或减少场次名额");
                        return false;
                    }
                }
            }

            var postData = {
                sid: editSid,
                num: num
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: Menu.$Domain_Port_Url + "/Activity/EditSession",
                success: function (res) {
                    loadSession(1);
                },
                error: function (res) {
                    App.showTips("编辑失败");
                    loadSession(1);
                }
            });

            $('#div_UpdateStoreCount').modal('hide');
        }
    };


    //-----------------END 多场次相关-----------------//


    //单场次场次名额变更
    var quotaChange = function () {
        //获取当前选择的券可用数量
        if (!Edit.arryRewardPlan || Edit.arryRewardPlan.length == 0) {
            return;
        }
        var availableNumber = Edit.arryRewardPlan[0].Available;
        //获取修改前的数量
        var beforeNumber = $("#hidDCCTotalCount").val();
        //获取修改后的数量
        var afterNumber = $("#TotalCount").val();
        //计算增加数量
        var changeNumber = Number(afterNumber) - Number(beforeNumber);
        if (Number(changeNumber) > Number(availableNumber)) {
            App.showTips("名额变更量不能大于券可用数量[数据还原]");
            $("#TotalCount").val(beforeNumber);
            $("#TotalCount").focus();
            $("#TotalCount").select();
        }
    };

    //周期场次名额变更
    var cycle_quotaChange = function () {
        //获取当前选择的券可用数量
        if (!Edit.arryRewardPlan || Edit.arryRewardPlan.length == 0) {
            return;
        }
        var availableNumber = Edit.arryRewardPlan[0].Available;
        //获取修改前的数量
        var beforeNumber = $("#cycle_hidDCCTotalCount").val();
        //获取修改后的数量
        var afterNumber = $("#cycle_TotalCount").val();
        //计算增加数量
        var changeNumber = Number(afterNumber) - Number(beforeNumber);
        if (Number(changeNumber) > Number(availableNumber)) {
            App.showTips("名额变更量不能大于券可用数量[数据还原]");
            $("#cycle_TotalCount").val(beforeNumber);
            $("#cycle_TotalCount").focus();
            $("#cycle_TotalCount").select();
        }
    };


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
                if (titledata && titledata.BusiTypeName != "" && titledata.SceneName != "") {
                    $("#hxCoreTitle2").html(`<span style="color: rgb(48, 48, 48); font-weight: bold;">${titledata.BusiTypeName} ${titledata.SceneName}</span> <text style="font-weight: normal;color: rgb(96, 98, 102);">${($("#hidIsCopy").val()=="true" || $("#ID").val() == "0") ? "" : $("#ID").val() || ""}</text>`)
                }
                this.dialogSelectPayVisible = false;
                var res = e.data.fromSource.resResult;
                if (res.m == 1) {
                    var commpageID = res.d.ID;
                    $("#Hid_CommpageID").val(commpageID);
                    $("#divShowCore").modal('hide');
                    var framUrl = $("#Hid_Commpage").val() + "?mallID=" + $("#MallID").val() + "&SceneID=" + $("#Hid_Commpage_SceneID").val() + "&BusiType=" + $("#Hid_Commpage_BusiType_Activity").val() + "&ID=" + commpageID;
                    if ($("#ID").val() != "" && $("#ID").val() != "0") {
                        framUrl += "&BusinessID=" + $("#ID").val();
                    }
                    $("#iframeActivityCore").attr("src", framUrl);
                }
            }
            if (type == "mp-paypoststart") {
                //this.isConfirmDisabled = true;
                ;
                //保存按钮禁用
                $("#btnCoreConfirm").prop("disabled", false);
            }
            if (type == "mp-paypostend") {
                ;
                //this.isConfirmDisabled = false;
                // 保存按钮启用
                $("#btnCoreConfirm").prop("disabled", true);
            }
        });
    };
    //向弹框内部要信息
    var confirmPayHandle = function () {
        document.getElementById("iframeActivityCore").contentWindow.postMessage(
            {
                type: "mp-wantmessage"
            },
            "*"
        );
    };

    //var getShopMessage = function () {
    //    window.addEventListener('message', (e) => {
    //        let { type, fromSource, operationType } = e.data;
    //        debugger
    //        if (type == 'mp-shopmessage') {
    //            if (operationType == 'confirm') {
    //                Edit.executeCount++;
    //                Edit.selShopIdList = fromSource;
    //                $("#spShopCount").html(fromSource.length);
    //            } else if (operationType == 'cancel') {
    //                // 取消关闭弹窗即可
    //            } else if (operationType == 'delete') {
    //                // 清除之前选中数据
    //                Edit.selShopIdList = [];
    //                $("#spShopCount").html(0);
    //        }
    //            $("#divShowSelShop").modal('hide');
    //        }
    //    })
    //};

    //var initSelectShop = function (data) {
    //    $("#iframeActivityShopSel").attr("src", Menu.$SiteDomain_MP + "a/commpage/shop?mallId=" + $("#MallID").val() +"&status=1");
    //    $($("#iframeActivityShopSel")).off("load").on("load", function () {
    //        document.getElementById("iframeActivityShopSel").contentWindow.postMessage(
    //            {
    //                type: 'mp-pagemessage',
    //                fromSource: {
    //                    searchData: data,
    //                },
    //            },
    //            '*'
    //        )
    //    });

    //    $("#divShowSelShop").modal('show');

    //}

    var PlusLabel = function () {
        if ($("#tbRemark tbody tr").length >= 10) {
            App.showTips("最多添加10个标签");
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

    //活动筛选标签-添加
    var PlusActFilter = function () {
        if ($("#tbActFilter tbody tr").length >= 10) {
            App.showTips("最多添加10个活动筛选标签");
            return;
        }
        $('#ActFilterTitle').val("");//文字
        $('#ActFilterSort').val("");//排序
        $("#div_PluhActFilter").modal('show');
        actFilterIndex = -1;
    };
    //活动筛选标签-新增或编辑
    var doAddOrEditActFilter = function () {
        if (actFilterIndex > -1) {
            $("#tbActFilter tbody tr").eq(actFilterIndex).find('td[data-name="Text"]').text($('#ActFilterTitle').val());
            $("#tbActFilter tbody tr").eq(actFilterIndex).find('td[data-name="Order"]').text($('#ActFilterSort').val());
        } else {
            var trHtml = "";
            trHtml = "<tr>";
            trHtml += "<td data-name='Text'>" + $('#ActFilterTitle').val() + "</td>";//文字
            trHtml += "<td data-name='Order'>" + $('#ActFilterSort').val() + "</td>";//排序
            trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editActFilter(this)'><i class='icon-edit'></i>编辑</a>";
            trHtml += " <a class='btn btn-xs btn-danger' onclick='Edit.delActFilter(this)'><i class='icon-trash'></i>删除</a></td>";
            trHtml += "</tr>";
            $("#tbActFilter tbody").append(trHtml);
        }
        $("#div_PluhActFilter").modal('hide');
    };
    //活动筛选标签-编辑
    var editActFilter = function (elem) {
        var text = $(elem).parents("tr").find('td[data-name="Text"]').text();
        var order = $(elem).parents("tr").find('td[data-name="Order"]').text();
        $('#ActFilterTitle').val(text);//文字
        $('#ActFilterSort').val(order);//排序

        $('#div_PluhActFilter').modal('show');
        actFilterIndex = $(elem).parents("tr").index();
    };
    //活动筛选标签-删除
    var delActFilter = function (elem) {
        if (confirm("确认要删除该记录？")) {
            $(elem).parents("tr").remove();
        }
    }
    //选择demo弹框
    var demoBtnClick = function () {

    }

    return {
        init: function (model) {
            if ($("#UserIdentityList").length) {
                $("#UserIdentityList").select2({ placeholder: "请选择用户身份" });
            }
            
            handleEdit(model);
            Edit.cycleSessionItems = cycleItems;
            getPayMessage();

            $("#MallCoupon").change(function () {
                couponChange(this);
            });

            $("#GroupCoupon").change(function () {
                couponChange(this);
            });
            //随意退复选框变更
            $("#cb_Randomly").change(function () {
                $("#CountDownHour").val("");
                $("#CountDownHour").attr("readonly", true);
                if ($("#cb_Randomly").is(":checked")) {
                    $("#divCondition").show();
                } else {
                    doChecked("cb_Condition", false);
                    $("#divCondition").hide();
                }
            });
            //退款截止日期变更
            $("#cb_Condition").change(function () {
                if ($("#cb_Condition").is(":checked")) {
                    $("#CountDownHour").attr("readonly", false);
                    if ($("#IsRefundAudit").is(":checked")) {
                        $("#div_RefundAudit").show();
                    }
                } else {
                    $("#div_RefundAudit").hide();
                    doChecked("cb_IsAutomaticAudit", false);
                    $("#CountDownHour").val("");
                    $("#CountDownHour").attr("readonly", true);
                }
            });

            //$(".make-switch").bootstrapSwitch();
            //$("#IsOpenScope").change(function () {
            //    $("#seller_ShopChoose").hide();
            //    if ($("#IsOpenScope").is(":checked")) {
            //        checkClick("ScopeType", 0);
            //        $(".IsOpenScopeClass").show();
            //        $("#spShopCount").html(0);
            //        Edit.selShopIdList = [];
            //    } else {
            //        checkClick("ScopeType", 0);
            //        $(".IsOpenScopeClass").hide();
            //    }
            //});
            ////适用范围变更
            //$("input[type='radio'][name='ScopeType']").change(function () {
            //    if (this.value == "2") {
            //        $("#seller_ShopChoose").show();
            //    } else {
            //        $("#spShopCount").html(0);
            //        Edit.selShopIdList = [];
            //        $("#seller_ShopChoose").hide();
            //    }
            //});
            ////选择商户
            //getShopMessage();
            //$("#seller_ShopChoose").click(function () {
            //    initSelectShop(Edit.selShopIdList);
            //});

            $("#btnAddLabel").click(function () {
                PlusLabel();
            });
            //活动筛选标签-添加
            if ($("#btnAddActFilter").length > 0) {
                $("#btnAddActFilter").click(function () {
                    PlusActFilter();
                });
            }
            // 展示
            $("#btn_demoPhoto").click(function () {
                $("#div_demoPhoto").modal('show');
            });
            // 关闭弹框
            $("#closeDemoPhoto").click(function () {
                $("#div_demoPhoto").modal('hide');
            });
            //确定选择
            $("#confirmDemoPhoto").click(function () {
                const radios = [...document.querySelectorAll('.demo_photo_checkbox') || []]
                const res = radios.filter((item) => item.checked)
                if (res.length > 0) {
                    console.dir(res[0])
                    const img = document.querySelector('#img_Photo')
                    img.src = res[0].value
                    $("#hi_Photo").val(res[0].dataset.value1);
                    if (headPhotos) {
                        if (!headPhotos.add(res[0].dataset.value1))
                            App.showTips("活动头图最多上传10张");
                        renderHeadPhotos();
                    }
                }
                // 关闭弹窗
                $("#div_demoPhoto").modal('hide');
            });



        },
        inputRewardChage: inputRewardChage,
        doAddContent2: doAddContent2,
        delContent2: delContent2,
        //券信息
        addContent: addContent,
        delContent: delContent,
        doAddContent: doAddContent,
        editContent: editContent,
        arryRewardPlan: arryRewardPlan,
        // 接优惠核心
        addCoreContent: addCoreContent,
        getPayMessage: getPayMessage,
        confirmPayHandle: confirmPayHandle,
        //getMessage: getMessage,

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

        saveSession: saveSession,
        saveCycleSession: saveCycleSession,
        delCycleSession: delCycleSession,
        importSession: importSession,
        deleteSession: deleteSession,
        loadSession: loadSession,
        showEditeSession: showEditeSession,
        editeSession: editeSession,
        quotaChange: quotaChange,
        cycle_quotaChange: cycle_quotaChange,
        selShopIdList: selShopIdList,
        executeCount: executeCount,        
        cycleSessionItems: cycleSessionItems,
        showCycleEditeSession: showCycleEditeSession,
        doAddOrEditRemark: doAddOrEditRemark,
        editRemark: editRemark,
        delRemark: delRemark,
        doAddOrEditActFilter: doAddOrEditActFilter,
        editActFilter: editActFilter,
        delActFilter: delActFilter,
        editCycleSession: editCycleSession,
        checkAll: checkAll,
        initCheckBoxAction: initCheckBoxAction,
        deleteSessionBatch: deleteSessionBatch,
        showCycleSessionNameDiv: showCycleSessionNameDiv,
        editCycleSessionName: editCycleSessionName
    };

}();
//时间格式化函数
Date.prototype.format = function (fmt) {
    var o = {
        "M+": this.getMonth() + 1,                 //月份 
        "d+": this.getDate(),                    //日 
        "h+": this.getHours(),                   //小时 
        "m+": this.getMinutes(),                 //分 
        "s+": this.getSeconds(),                 //秒 
        "q+": Math.floor((this.getMonth() + 3) / 3), //季度 
        "S": this.getMilliseconds()             //毫秒 
    };
    if (/(y+)/.test(fmt)) {
        fmt = fmt.replace(RegExp.$1, (this.getFullYear() + "").substr(4 - RegExp.$1.length));
    }
    for (var k in o) {
        if (new RegExp("(" + k + ")").test(fmt)) {
            fmt = fmt.replace(RegExp.$1, (RegExp.$1.length == 1) ? (o[k]) : (("00" + o[k]).substr(("" + o[k]).length)));
        }
    }
    return fmt;
}
