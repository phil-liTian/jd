var EditArticle = function () {
    var form = $('#formInfo');
    var defaultData = {
        categoryId: categoryId, //初始值在页面上
        subCategoryIds: subCategoryIDs  //初始值在页面上
    }
    var Initial = function () {
        $('[data-toggle="tooltip"]').tooltip();

        $("#refresh").click(function () {
            reloadCategory();
        })

        $('#Content').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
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

        $("#HaveExtButton").change(function () {
            if ($(this).is(':checked')) {
                $(this).val("true");
                $("#setHaveExtButtonShow").show();
            }
            else {
                $(this).val("false");
                $("#setHaveExtButtonShow").hide();
            }
        });
        $("#SubCategory").on("change", function (e) {
    
        })
        $("#chkArticle").click(function () {
            IsDataChk(this);
        })
        $("#chkFree").click(function () {
            IsDataChk(this);
        })

        $("#btnPreview").click(function () {
            var val = $("#" + $(this).attr('data-id') + "").val()
            var filterval = window.filterXSSVal(val);
            $("#divShow_mobilebox").modal("show").find(".mp-inner").html(filterval);

            $("#PreviewModal").modal("show");
        });

        $("#Category").change(function () {
            getSubCategory($("#MallID").val(), $(this).val());
        });
        App.uploadifive("up_PhotoSmall", "上传", 56, 25, "div_QueueForUploadifyPhotoSmall", App.img_folder, App.UpLoadType.File, function () {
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
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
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
        //头图
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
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
                        $("#TitleImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#TitleImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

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
                        $("#LTitleImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#LTitleImage").val(App.img_folder + "/" + resJSON.filePath);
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
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) { App.showTips("请上传宽高为1:1的图片"); return false; }//80*80
                        $("#ContentImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#ContentImage").val(App.img_folder + "/" + resJSON.filePath);
                        //$('#ContentImage').attr("photowidth", pw).attr("photoheight", ph);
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
            //saveArticle(0);//保存草稿
        });

        if ($("#IsOuterLink").val() == "1") {
            $(".yesOuterLink").show();
            $(".noOuterLink").hide();
        }
        else {
            $(".noOuterLink").show();
            $(".yesOuterLink").hide();
        }

        if ($("#HaveExtButton").val() == "true") {
            $("#setHaveExtButtonShow").show();
        }
        else {
            $("#setHaveExtButtonShow").hide();
        }


        // 保存草稿后刷新页面到最后一步
        var t = App.getURLParameter("_t");
        if (t == "3") {
            showTab(3);
        }
    }

    var InitialForm1 = function () {
        if ($("#Category").val() == "") {
            App.showTips("请选择一级分类");
            return false;
        }
        if ($("#Title").val() == "") {
            App.showTips("请填写标题");
            return false;
        }
        //if ($("#LSubTitle").val() == "") {
        //    App.showTips("请填写列表页副标题");
        //    return false;
        //}

        if ($("#LTitleImage").val() == "") {
            App.showTips("请上传列表页图片");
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
            if ($("#TitleImage").val() == "") {
                App.showTips("请上传详情页图片");
                return false;
            }
            if ($("#Content").val() == "") {
                App.showTips("请填写正文内容");
                return false;
            }

        }


        var is_v = $("#HaveExtButton").val();
        if (is_v == "true") {
            if ($("#ExtButtonTitle").val() == "") {
                App.showTips("请填写按钮标题");
                return false;
            }
            if ($("#ExtButtonUrl").val() == "") {
                App.showTips("请填写按钮外部页面地址");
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

        if (type == 1) {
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
    //判断是否为空字符或null
   var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    var saveArticle = function (status) {

        //验证
        if (!InitialForm2()) {
            return false;
        }

        var data = form.serializeObject();
        data.CategoryID = $("#Category").val();
        data.CategoryName = $("#Category option:selected").text();
        data.SubCategoryIDs = $("#SubCategory").val();
        var scids = $("#SubCategory").val();
        if (scids != null && scids.length > 0) {
            data.SubCategoryID = scids[0];
        }
        var snames = $("#SubCategory").val() ? $("#SubCategory option:selected").text() : "";
        if(!isNullOrEmpty(snames)){
            snames = snames.replace(/^\s+|\s+$/g, "");
            snames = snames.replace(/\s/g, '，')
        }

        data.SubCategoryName = snames;
        data.Content = window.filterXSSVal(data.Content);
        data.Content = escape(data.Content);
        data.Status = status;
        data.IsOuterLink = $("#IsOuterLink").val() == "1" ? true : false;
        data.IsDisplayOnList = $("#IsDisplayOnList").val() == "0" ? false : true;
        //data.Rank = 0;

        //if ($("#SetPictures").is(":checked") == false) {
        //    data.PhotoSmall = "";
        //}
        //if ($("#SetPictures_Middle").is(":checked") == false) {
        //    data.PhotoMiddle = "";
        //}
        //data.IsNotDisplayBottom = !data.IsDisplayBottom;
        //data.IsNotDisplayPublishTime = !data.IsDisplayPublishTime;

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        var postData = {
            postData: JSON.stringify(data)
        };


        $.ajax({
            url: "/Article/SaveArticle",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                        if (status == 0) {
                            setTimeout(function () { window.location.href = "/Article/Edit?mallID=" + $("#MallID").val() + "&articleId=" + res.aid + "&_t=3&groupID=1"; }, 500);
                        }
                        else {
                            window.location.href = "/Article/List/?mallID=" + $("#MallID").val() + "&groupID=1";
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

        $('#SubCategory').val([]).trigger('change');
        $("#SubCategory").html("");
        if (!parentId) {   //选择的一级分类是 "待选择"
            //$("#SubCategory").append("<option value=''>待选择</option>");
        }
        else {
            $.ajax({
                url: "/ArticleCategory/GetSubCategory",
                type: "POST",
                data: { mallId: mallId, parentId: parentId },
                success: function (res) {
                    //$("#SubCategory").append("<option value=''>待选择</option>");
                    if (res.success && res.data.length > 0) {
                        $.each(res.data, function (index, item) {
                            $("#SubCategory").append("<option value='" + item.ID + "'>" + item.Title + "</option>");

                            //if (item.ID == defaultData.subCategoryId) { //主要处理编辑时：刷新分类仍然选中待编辑的二级分类
                            //    $("#SubCategory").append("<option selected value='" + item.ID + "'>" + item.Title + "</option>");
                            //    $('#SubCategory').val([item.ID]).trigger('change');

                            //} else {
                            //    $("#SubCategory").append("<option value='" + item.ID + "'>" + item.Title + "</option>");
                            //}
                        });
                        $('#SubCategory').val(defaultData.subCategoryIds).trigger('change');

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
        //$("#SubCategory").html("<option value=''>待选择</option>");
        $.ajax({
            url: "/ArticleCategory/GetSubCategory",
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

    var yulan = function () {
        var val = $(".content-yulan").val()
        var filterval = window.filterXSSVal(val);
        $("#divShow_mobilebox").modal("show").find(".mp-inner").html(filterval);
    }


    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto,
        showTab: showTab,
        YuLan: yulan,
    }
}();
