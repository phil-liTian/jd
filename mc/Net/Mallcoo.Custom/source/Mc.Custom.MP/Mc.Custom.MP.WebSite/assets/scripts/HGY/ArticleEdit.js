var EditArticle = function () {
    var form = $('#formInfo');
    var Initial = function () {
        $('#Content').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });
        $('.article-switch').bootstrapSwitch();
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
        $("#SubCategory").on("change", function (e) {

        })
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
                        $("#TitleImage_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#TitleImage").val(App.img_folder + "/" + resJSON.filePath);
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
        if ($("#IsOuterLink").val() == "1") {
            $(".yesOuterLink").show();
            $(".noOuterLink").hide();
        }
        else {
            $(".noOuterLink").show();
            $(".yesOuterLink").hide();
        }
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

    var saveArticle = function (status) {

        //验证
        if (!InitialForm2()) {
            return false;
        }
        var data = form.serializeObject();
        let tempSubCategoryIDs = $("#SubCategory").val();
        data.SubCategoryIDs = {};
        $($("#SubCategory")[0].innerHTML)[0].text
        tempSubCategoryIDs.forEach(item => {
            for (let i = 0; i < $($("#SubCategory")[0].innerHTML).length; i++) {
                if ($($("#SubCategory")[0].innerHTML)[i].value == item) {
                    data.SubCategoryIDs['"'+$($("#SubCategory")[0].innerHTML)[i].text+'"'] = item;
                }
            }
        });
        data.Content = window.filterXSSVal(data.Content);
        data.Content = escape(data.Content);
        data.Status = status;
        data.IsOuterLink = $("#IsOuterLink").val() == "1" ? true : false;
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        var postData = {
            entity: data
        };
        $.ajax({
            url: "/HGYArticle/Save",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('保存成功', 1500, function () {
                        window.location.href = "/HGYArticle/index/?mallID=" + $("#MallID").val() + "&groupID=1";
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

    return {
        init: function () {
            Initial();
        },
        delPhoto: delPhoto
    }
}();
