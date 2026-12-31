var EditArticle = function () {

    var defaultData = {
        categoryId: categoryId, //初始值在页面上
        subCategoryId: subcategoryId  //初始值在页面上
    }

    var form = $('#formInfo');

    var handleBasicInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            Category: {
                required: true
            },
            Title: {
                required: true,
            },
            //Summary: {
            //    required: true,
            //},
            Photo: {
                required: true
            },
            Content: {
                required: true,
                checkImg: true,
            },
            Rank: {
                required: true,
                number: true,
                maxlength: 6
            }
        };

        var messageList = {
            Category: {
                required: "请选择一级分类"
            },
            Title: {
                required: "请填写标题",

            },
            //Summary: {
            //    required: "请填写内容概要",

            //},
            Photo: {
                required: "请上传列表页图片"
            },
            Content: {
                required: "请填写正文",
                checkImg: "请上传图片，不要直接粘贴图片",
            },
            Rank: {
                required: "请填写排序权重",
                number: "请填写数字",
                maxlength: "超出了范围"
            }
        };

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: ruleList,
            messages: messageList,
            onfocusout: false,
            onkeyup: false,
            onclick: false,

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
            },
            showErrors: function (errorMap, errorList) {
                if (errorList.length > 0) {
                    App.showTips(errorList[0]["message"]);
                }
                return false;
            }
        });

        $("#btnPublish").click(function () {
            saveArticle(1);//保存发表
        });

        $("#btnDraf").click(function () {
            saveArticle(0);//保存草稿
        });

        $("#Category").change(function () {
            getSubCategory($("#MallID").val(), $(this).val());
        });

        $("#btnPreview").click(function () {
            $("#PreviewModal").modal("show");
        });

        jQuery.validator.addMethod('checkImg', function (value, element) { return !(/(src="data:image\/)/gi.test(value)); }, '请上传图片，不要直接粘贴图片');//!false
    }

    var saveArticle = function (status) {
        if (form.validate().form()) {

            //验证
            if (validateExt() == false) {
                return false;
            }

            var data = form.serializeObject();
            data.CategoryID = $("#Category").val();
            data.CategoryName = $("#Category option:selected").text();
            data.SubCategoryID = $("#SubCategory").val();
            data.SubCategoryName = $("#SubCategory").val() ? $("#SubCategory option:selected").text() : "";
            data.Content = escape(data.Content);
            data.Status = status;
            if ($("#cb_PhotoSmall").is(":checked") == false) {
                data.PhotoSmall = "";
            }
            if ($("#cb_PhotoMiddle").is(":checked") == false) {
                data.PhotoMiddle = "";
            }

            data.IsNotDisplayBottom = !data.IsDisplayBottom;
            data.IsNotDisplayPublishTime = !data.IsDisplayPublishTime;

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                postData: JSON.stringify(data)
            };


            $.ajax({
                url: "/Article/Article/SaveArticle",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            setTimeout(function () { window.location.href = "/Article/Article/Edit?mallID=" + $("#MallID").val() + "&articleId=" + res.aid + "&groupID=7"; }, 500);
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

    var reloadCategory = function () {

        $("#Category").html("");
        $("#SubCategory").html("<option value=''>待选择</option>");
        $.ajax({
            url: "/Article/ArticleCategory/GetSubCategory",
            type: "POST",
            data: { mallId: $("#MallID").val(), parentId: 0 },
            success: function (res) {
                if (res.success && res.data.length > 0) {
                    $("#Category").append("<option value=''>待选择</option>");

                    $.each(res.data, function (index, item) {
                        if (item.ID == defaultData.categoryId) { //主要处理编辑时：刷新分类仍然选中待编辑的一级分类
                            $("#Category").append("<option selected value='" + item.ID + "'>" + item.Title + "</option>");
                            getSubCategory($("#MallID").val(), item.ID);
                        }
                        else {
                            $("#Category").append("<option value='" + item.ID + "'>" + item.Title + "</option>");
                        }
                    });
                } else {
                    $("#Category").append("<option value=''>待选择</option>");
                }
            },
            error: function () {
                App.showTips("获取一级分类列表失败");
            }
        });
    }

    var getSubCategory = function (mallId, parentId) {

        $("#SubCategory").html("");

        if (!parentId) {   //选择的一级分类是 "待选择"
            $("#SubCategory").append("<option value=''>待选择</option>");
        }
        else {
            $.ajax({
                url: "/Article/ArticleCategory/GetSubCategory",
                type: "POST",
                data: { mallId: mallId, parentId: parentId },
                success: function (res) {
                    $("#SubCategory").append("<option value=''>待选择</option>");
                    if (res.success && res.data.length > 0) {
                        $.each(res.data, function (index, item) {
                            if (item.ID == defaultData.subCategoryId) { //主要处理编辑时：刷新分类仍然选中待编辑的二级分类
                                $("#SubCategory").append("<option selected value='" + item.ID + "'>" + item.Title + "</option>");
                            } else {
                                $("#SubCategory").append("<option value='" + item.ID + "'>" + item.Title + "</option>");
                            }
                        });
                    }
                },
                error: function () {
                    App.showTips("获取二级分类列表失败");
                }
            });
        }
    }

    ////大图
    //var handleUploadify = function () {
    //    App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
    //        if (arguments[3] != null && arguments[2] != null) {
    //            var resJSON = eval('(' + arguments[3] + ')');
    //            if (resJSON.err == '') {
    //                var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
    //                App.imgLoad(upUrl, function (pw, ph) {
    //                    if (pw != 750 || ph != 380) { App.showTips("图片尺寸不符"); return; }
    //                    $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
    //                    $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
    //                });
    //            }
    //            else {
    //                window.alert(resJSON.err);
    //            }
    //        }
    //    });
    //}

    var delPhoto = function () {
        $("#imgLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Photo").val("");
    }

    var initImages = function () {
        //PhotoSmall
        if ($("#hi_PhotoSmall").val() != "") {
            var psmall = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage($("#hi_PhotoSmall").val(), 500, 1);
            $("#img_PhotoSmall").attr("defaultsrc", psmall).attr("src", psmall);
            $("#div_PhotoSmall").show();

            doChecked("cb_PhotoSmall", true);
        }
        else {
            $("#img_PhotoSmall").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        }
        //PhotoMiddle
        if ($("#hi_PhotoMiddle").val() != "") {
            var msmall = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage($("#hi_PhotoMiddle").val(), 500, 1);
            $("#img_PhotoMiddle").attr("defaultsrc", msmall).attr("src", msmall);
            $("#div_PhotoMiddle").show();

            doChecked("cb_PhotoMiddle", true);
        }
        else {
            $("#img_PhotoMiddle").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        }

        //初始化图片上传控件
        App.uploadifive("up_PhotoSmall", "上传", 56, 25, "div_QueueForUploadifyPhotoSmall", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 160 || ph != 160) { App.showTips("请上传160PX*160PX的图片"); return false; }
                        $("#img_PhotoSmall").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_PhotoSmall").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //初始化图片上传控件
        App.uploadifive("up_PhotoMiddle", "上传", 56, 25, "div_QueueForUploadifyPhotoMiddle", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 370 || ph != 230) { App.showTips("请上传370PX*230PX的图片"); return false; }
                        $("#img_PhotoMiddle").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#hi_PhotoMiddle").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //大图
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph != 380) { App.showTips("请上传750PX*380PX的图片"); return false; }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("sharePictureUploadify", "上传", 56, 25, "divQueueForUploadifySharePicture", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 300 || ph != 300) { App.showTips("请上传300PX*300PX的图片"); return false; }
                        $("#imgSharePicture").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#sharePicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#sharePicture').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //初始列表图删除
        $('#btn_RemovePhotoSmall').click(function () {
            $("#img_PhotoSmall").attr("src", App.FullDefaultSrc);
            $("#hi_PhotoSmall").val('');
        });
        //初始列表图删除
        $('#btn_RemovePhotoMiddle').click(function () {
            $("#img_PhotoMiddle").attr("src", App.FullDefaultSrc);
            $("#hi_PhotoMiddle").val('');
        });
        $('#btnRemoveSharePicture').click(function () {
            $("#imgSharePicture").attr("src", App.FullDefaultSrc);
            $("#sharePicture").val('');
        });

        //显示与隐藏列表小图设置
        $("#cb_PhotoSmall").click(function () {
            if (this.checked) {
                $("#div_PhotoSmall").show();
            } else {
                $("#div_PhotoSmall").hide();
            }
        });
        //显示与隐藏列表中图设置
        $("#cb_PhotoMiddle").click(function () {
            if (this.checked) {
                $("#div_PhotoMiddle").show();
            } else {
                $("#div_PhotoMiddle").hide();
            }
        });
        //加载tab1 
        $("#tab1").click(function () {
            showTab(1);
        });
        //加载tab2
        $("#tab2").click(function () {
            showTab(2);
        });
    }

    var validateExt = function () {

        //判断是否上传列表小图
        if ($('#cb_PhotoSmall').is(":checked") == true && $("#img_PhotoSmall").attr("src") == App.FullDefaultSrc) {
            App.showTips("请上传列表小图");
            return false;
        }
        //判断是否上传列表中图
        if ($('#cb_PhotoMiddle').is(":checked") == true && $("#img_PhotoMiddle").attr("src") == App.FullDefaultSrc) {
            App.showTips("请上传列表中图");
            return false;
        }
    }

    //操作多选框
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    }

    //加载tab
    var showTab = function (type) {
        if (!form.validate().form()) { return false; }
        if (type == 1) {
            $('#tab1').closest("li").addClass('active');
            $('#tab2').closest("li").removeClass('active');
            $("#tab_1").show();
            $('#tab_2').hide();
        } else {
            $('#tab1').closest("li").removeClass('active');
            $('#tab2').closest("li").addClass('active');
            $("#tab_1").hide();
            $('#tab_2').show();
        }
        return false;
    }

    return {
        init: function () {
            handleBasicInfo();
            //handleUploadify();
            initImages();

            $("#refresh").click(function () {
                reloadCategory();
            })
            $('#Content').xheditor({
                tools: 'skin1',
                cleanPaste: 2,
                inlineScript: false,
                internalScript: false,
                linkTag: false,
                onPaste: function (res) {
                    res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                    return res;
                },
                loadCSS: "//mpres-bms.cmsk1979.com/libs/xheditor/1.1.14/xheditorResetSet.css",
                upImgUrl: "!//mem-mpres.shenyejituan.com/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            });
        },
        delPhoto: delPhoto,
        showTab: showTab,
    }
}();
