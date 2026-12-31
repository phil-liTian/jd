var EditArticle = function () {
    var form = $('#formInfo');
    var defaultData = {
        categoryId: 0, //初始值在页面上
        subCategoryId: 0  //初始值在页面上
    }
    var Initial = function (catdata) {
        if(catdata) {
            defaultData = catdata
        }
        $('[data-toggle="tooltip"]').tooltip();

        $("#refresh").click(function () {
            reloadCategory();
        })

        $('#Content').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });
      
        $('.article-switch').bootstrapSwitch();

        $("#IsDisplayOnList").change(function () {
            if ($(this).is(':checked')) {
               // $(".isShow-IsDisplayOnList").show();
                $(this).val("1");
            }
            else {
                $(this).val("0");
             //   $(".isShow-IsDisplayOnList").hide();
            }
        });

        $("#IsOuterLink").change(function () {
            if ($(this).is(':checked')) {
                $(".yesOuterLink").show();
                $(".noOuterLink").hide();
                $(this).val("1");
            }
            else {
                $(this).val("0");
                $(".noOuterLink").show();
                $(".yesOuterLink").hide();
            }
        });

        $("#SetPictures").change(function () {
            if ($(this).is(':checked')) {
                $("#setPocturesShow").show();
            }
            else {
                $("#setPocturesShow").hide();
            }
        });

        $("#SetPictures_Middle").change(function () {
            if ($(this).is(':checked')) {
                $("#PhotoMiddleShow").show();
            }
            else {
                $("#PhotoMiddleShow").hide();
            }
        });

        $("#chkArticle").click(function () {
            IsDataChk(this);
        })
        $("#chkFree").click(function () {
            IsDataChk(this);
        })
      
        $("#btnPreview").click(function () {
            $("#PreviewModal").modal("show");
        });

        $("#Category").change(function () {
            getSubCategory($("#MallID").val(), $(this).val());
        });
        App.uploadifive("up_PhotoSmall", "上传", 56, 25, "div_QueueForUploadifyPhotoSmall", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 160 || ph != 160) { App.showTips("请上传160PX*160PX的图片"); return false; }
                        $("#PhotoSmall_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#PhotoSmall").val(App.img_folder + "/" + resJSON.filePath);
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
                        $("#PhotoMiddle_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#PhotoMiddle").val(App.img_folder + "/" + resJSON.filePath);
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
                        if (pw < 750) { App.showTips("请上传宽度不小于750PX的图片"); return false; }
                        $("#Photo_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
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
                        $("#SharePicture_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#SharePicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#sharePicture').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $("#btnPublish").click(function () {
            saveArticle(1);//保存发表
        });

        $("#btnDraf").click(function () {
            saveArticle(0);//保存草稿
        });

        if ($("#IsOuterLink").val() == "1") {
            $(".yesOuterLink").show();
            $(".noOuterLink").hide();
        }
        else {
            $(".noOuterLink").show();
            $(".yesOuterLink").hide();
        }
        // 保存草稿后刷新页面到最后一步
        var t = App.getURLParameter("_t");
        if (t == "3")
        {
            showTab(3);
        }
    }

    var InitialForm1 = function () {
        if ($("#Category").val() == "")
        {
            App.showTips("请选择一级分类");
            return false;
        }
        if ($("#Title").val() == "")
        {
            App.showTips("请填写标题");
            return false;
        }
        if ($("#Photo").val() == "") {
            App.showTips("请上传列表页图片");
            return false;
        }

        if ($("#SetPictures").is(":checked") && $("#PhotoSmall").val()=="") {
            App.showTips("请上传列表小图");
            return false;
        }
        if ($("#SetPictures_Middle").is(":checked") && $("#PhotoMiddle").val() == "") {
            App.showTips("请上传列表中图");
            return false;
        }




        var v_Rank= $("#Rank").val()
        if (v_Rank == "") {
            App.showTips("请填写排序权重");
            return false;
        }
        if (v_Rank.length > 6)
        {
            App.showTips("请填写排序权重");
            return false;
        }
        if (!Tools.CheckInt(v_Rank))
        {
            App.showTips("请填写整正数字");
            return false;
        }
        return true;
    }

    var InitialForm2 = function () {
        var is_v = $("#IsOuterLink").val();
        if (is_v == "1") {
            if ($("#OuterLinkUrl").val() == "") {
                App.showTips("请填写外部页面地址");
                return false;
            }
        }
        else {
            if ($("#Content").val() == "") {
                App.showTips("请填写正文内容");
                return false;
            }
        }

      


        return true;
    }

    var InitialForm3 = function () {
        return true;

    }

    var IsDataChk = function (d) {
        var chk = $(d).val();
        if (chk == "1") { //文章模式
            $("#chkArticle").parent().addClass("checked");
            $("#chkFree").parent().removeClass("checked");
            $("#ViewType").val("1");
           
            $(".showState").show();
        }
        if (chk == "2") {
            $("#chkFree").parent().addClass("checked");
            $("#chkArticle").parent().removeClass("checked");
            $("#ViewType").val("2");
          
            $(".showState").hide();

        }
    }

    //加载tab
    var showTab = function (type) {
      
        if (type == 1 ) {
            $('#tab1').addClass('active');
            $('#tab2').removeClass('active');
            $('#tab3').removeClass('active');

            $("#tab_1").show();
            $('#tab_2').hide();
            $('#tab_3').hide();
        }
        if (type == 2 && InitialForm1()) {
            $('#tab1').addClass('active');
            $('#tab2').addClass('active');
            $('#tab3').removeClass('active');
            $("#tab_1").hide();
            $('#tab_2').show();
            $('#tab_3').hide();
        }
        if (type == 3 && InitialForm2()) {
            $('#tab1').addClass('active');
            $('#tab2').addClass('active');
            $('#tab3').addClass('active');
            $("#tab_1").hide();
            $('#tab_2').hide();
            $('#tab_3').show();
        }
        return false;
    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
    }

    var saveArticle = function (status) {

            //验证
        if (!InitialForm1() && !InitialForm2() && !InitialForm3()) {
            return false;
        }

            var data = form.serializeObject();
            data.CategoryID = $("#Category").val();
            data.CategoryName = $("#Category option:selected").text();
            data.SubCategoryID = $("#SubCategory").val();
            data.SubCategoryName = $("#SubCategory").val() ? $("#SubCategory option:selected").text() : "";
            data.Content = encodeURIComponent(data.Content);
            data.Status = status;
            data.IsOuterLink = $("#IsOuterLink").val() == "1" ? true : false;
            data.IsFullScreen = $("#IsFullScreen").is(":checked") ? true : false;
            data.IsDisplayOnList = $("#IsDisplayOnList").val() == "0" ? false : true;
            if ($("#SetPictures").is(":checked") == false) {
                data.PhotoSmall = "";
            }
            if ($("#SetPictures_Middle").is(":checked") == false) {
                data.PhotoMiddle = "";
            }
            data.IsNotDisplayBottom = !data.IsDisplayBottom;
            data.IsNotDisplayPublishTime = !data.IsDisplayPublishTime;

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = data


            $.ajax({
                url: "/api/content/article/saveArticle",
                type: "POST",
                contentType: 'application/json',
                data: JSON.stringify(postData),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res?.d?.bizCode==1) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            if (status == 0) {
                                setTimeout(function () { window.location.href = "/a/content/Article/Article/Edit?mallID=" + $("#MallID").val() + "&articleId=" + data.ID + "&_t=3&groupID=7"; }, 500);
                            }
                            else
                            {
                                window.location.href = "/a/content/Article/Article/List?mallID=" + $("#MallID").val() + "&groupID=7";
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
        
    }


    //操作多选框
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    }

    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    }

    var getSubCategory = function (mallId, parentId) {

        $("#SubCategory").html("");

        if (!parentId) {   //选择的一级分类是 "待选择"
            $("#SubCategory").append("<option value=''>待选择</option>");
        }
        else {
            $.ajax({
                url: "/api/content/article/category/getSubCategory",
                type: "POST",
                data: { mallId: mallId, parentId: parentId },
                success: function (res) {
                    $("#SubCategory").append("<option value=''>待选择</option>");
                    if (res?.d?.data?.length) {
                        $.each(res.d.data, function (index, item) {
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

    var reloadCategory = function () {

        $("#Category").html("");
        $("#SubCategory").html("<option value=''>待选择</option>");
        $.ajax({
            url: "/api/content/article/list",
            type: "GET",
            data: { mallID: $("#MallID").val() },
            success: function (res) {
                if (res?.d?.data) {
                    $("#Category").append("<option value=''>待选择</option>");

                    $.each(res.d.data, function (index, item) {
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

    var yulan = function () {

        $("#divShow_mobilebox").modal("show").find(".mp-inner").html($(".content-yulan").val());
    }


    return {
        init: function (defaultData) {
            Initial(defaultData);
            App.initUniform();
        },
        delPhoto: delPhoto,
        showTab: showTab,
        YuLan:yulan,
    }
}();
