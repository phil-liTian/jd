var EditArticle = function () {
    var form = $('#formInfo');
    var defaultData = {
        categoryId: categoryId, //初始值在页面上
        subCategoryIds: subCategoryIDs  //初始值在页面上
    }
    var Initial = function () {

        $('#Content').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        $("#Category").change(function () {
            getSubCategory($("#MallID").val(), $(this).val());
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

        $("#btnPublish").click(function () {
            saveArticle(1);//保存发表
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

    var saveArticle = function (status) {

        //验证
        if (!InitialForm1()) {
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
                            setTimeout(function () { window.location.href = "/Article/EditXC?mallID=" + $("#MallID").val() + "&articleId=" + res.aid + "&_t=3&groupID=1"; }, 500);
                        }
                        else {
                            window.location.href = "/Article/List/?mallID=" + $("#MallID").val() + "&groupID=1&editurl=editxc";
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

    var InitialForm1 = function () {
        if ($("#Category").val() == "") {
            App.showTips("请选择一级分类");
            return false;
        }
        if ($("#Title").val() == "") {
            App.showTips("请填写标题");
            return false;
        }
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

    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto
    }
}();
