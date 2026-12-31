var Edit = function () {
    var form = $('#formInfo');
    var index = 0;
    //var folder = "mc";

    //提交数据
    var postData = function () {
        $("#btnSave").attr("disabled", "disabled").text("数据提交中...");

        var list = [];
        for (var i = 0; i < $('#pickslist li').length; i++) {
            $div = $('#pickslist li').eq(i);

            var photo = {};
            photo.Title = $div.find('h4').html();
            photo.Abstract = $div.find('h4').attr('data-abstract');
            photo.RefID = $div.find('h4').attr('data-id');
            photo.Type = $div.find('h4').attr('data-type');
            photo.CategoryID = $div.find('h4').attr('data-type1');
            photo.SubCategoryID = $div.find('h4').attr('data-type2');
            photo.Thumb = $div.find('img').attr('srcvalue');
            photo.TargetPageType = $div.find('h4').attr('data-category');
            photo.Url = $div.find('h4').attr('data-url');
            //photo.RefID = $div.find('h4').attr('data-refid');
            if (photo.Title==="") {
                alert("请填写标题！");
                $("#btnSave").removeAttr("disabled").text("保存");
                return false;
            }
            if (photo.Thumb == undefined || photo.Thumb == '') {
                alert("请上传图片！");
                $("#btnSave").removeAttr("disabled").text("保存");
                return false;
            }
            else if (photo.TargetPageType == "2") {//detail
                if (photo.RefID == undefined || photo.RefID == '0') {
                    alert("请选择具体关联对象！");
                    $("#btnSave").removeAttr("disabled").text("保存");
                    return false;
                }
            }
            else if (photo.TargetPageType == "3") {//链接
                if (photo.Url == undefined || photo.Url == "") {
                    alert("请选择页面跳转的URL！");
                    $("#btnSave").removeAttr("disabled").text("保存");
                    return false;
                }
            }
            else if (photo.TargetPageType == "4") {//系统功能（固定的链接）
                photo.Type = $div.find('h4').attr('data-sysfunc');
                if (!photo.Type) {
                    alert("请选择系统功能！");
                    $("#btnSave").removeAttr("disabled").text("保存");
                    return false;
                }
            }

            list.push(photo);
        }

        
        //如果没有绑定数据
        if (list.length == 0) {
            window.alert('请填充数据');
            $("#btnSave").removeAttr("disabled").text("保存");
            return;
        }

        //
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var articleList = list;
        
        $.ajax({
            type: "POST",
            data: { "id": id, "mallID": mallID, "articleList": JSON.stringify(articleList) },
            url: "/Weixin/DoArticleTemplateSave",
            success: function (res) {
                $("#btnSave").removeAttr("disabled").text("保存");
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                        try
                        {
                            if (typeof (parent.gotoArticleModal) == "undefined") {//判断是否是从选择多图文消息进来
                                parent.window.location.reload();
                                //window.location.href = "/weixin/articletemplatelist/?mallid=" + mallID + "&groupID=" + App.getQueryStringByName('groupID');
                            }
                            else {
                                parent.gotoArticleModal();
                            }
                        }
                        catch (e) {
                            var postObj = {
                                action: "gotoArticleModal",
                            };
                            parent.postMessage(postObj, '*');
                        }
                    });
                }
            },
            error: function (res) {
                $("#btnSave").removeAttr("disabled").text("保存");
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    //搜索活动
    var searchData = function (pageIndex) {

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            type: $("#type").val(),
            keyword: $("#keyword").val(),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Picks/ActivityListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！'+res.responseText,10000);
            }
        });
    }

    //选择活动
    var choose = function (id, title, pic, url, startTime, endTime, content) {
        title = decodeURIComponent(title);
        content = decodeURIComponent(content);
        content = content.replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ");

        content = decodeURI(content);
        for (var i = 0; i < $('#pickslist li').length - 1; i++) {
            $div = $('#pickslist li').eq(i);
            var actId = $div.find('h4').attr('data-id');
            var actType = $div.find('h4').attr('data-type');

            if (actType == $('#type').val() && actId == id) {
                alert("该活动已经存在，请重新选择！");
                return false;
            }
        }

        $('#title').val(title);
        //var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic);
        //App.imgLoad(upUrl, function (pw, ph) {
        //    if (pw < 720) {
        //        window.alert("图片宽度不能小于720");
        //        return false;
        //    }
        //    else {
        //        var rightHeight = pw * 0.8;
        //        if (ph<rightHeight) {
        //            window.alert("图片高度不能小于"+rightHeight);
        //            return false;
        //        }
        var item = $('#pickslist li').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
        item.find('img').attr('srcvalue', pic);
        $('#img_photo').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));

        item.find('h4').html(title).attr({
            //"data-category": "1",
            "data-type": $('#type').val(),
            "data-id": id
            //"data-url": url,
            //"data-content": content
        });
        $('#activityModal').modal('hide');
        //    }
        //});

    }

    //初始化精选
    var initPicks = function () {
        $('#pickslist .first').live("mouseover", function () {
            $(this).find('.item_mask').show();
        }).live("mouseout", function () {
            $(this).find('.item_mask').hide();
        });
    }

  
    var changeEdit = function (obj)
    {
        var item = $('#pickslist .editList li').eq(0);
        item.find('h4').attr("data-abstract", $(obj).val());
    }
    //编辑
    var edit = function (obj) {
        index = obj == null ? 0 : $('#pickslist li').index($(obj).parents("li"));
        var item = $('#pickslist .editList li').eq(index);
        $('#Abstract').val(item.find('h4').attr("data-abstract"));
        $('#img_photo').attr("src", item.find('img').attr("src"));
        $('#editPanel').css('top', item.position().top);
        $("#Category").find("option[value='" + item.find('h4').attr("data-category") + "']").attr("selected", "selected");
        setvalueByCategory($("#Category").val(), item,index);

        $('#title').val(item.find('h4').html()).unbind('keyup').bind('keyup', function (event) {
            item.find('h4').html($(this).val());
        });

        var dataCategory = item.find('h4').attr("data-category");
        if (dataCategory == 3) {//链接
            $('#url').val(item.find('h4').attr('data-url')).unbind('keyup').bind('keyup', function (event) {
                item.find('h4').attr('data-url', $(this).val());
            });
        }
        else if (dataCategory == 2) {//详情
            var type = item.find('h4').attr('data-type');
            $("#type").val(type);
        }


        //编辑框与保存按钮之间的距离
        var divHeight = $("#divDistance").height();
        var divBottom = $("#divDistance").offset().top + divHeight;
        var editBottom = $("#editPanel").offset().top + $("#editPanel").height();
        var actionDistance = divBottom - editBottom;
        if (actionDistance < 20) {//距离不够40就加到40
            divHeight += 20 - actionDistance;
            $("#divDistance").css("height", divHeight);
        }
    }

    //删除
    var delPhoto = function (obj) {
        var curIndex = $('#pickslist li').index($(obj).parents("li"));

        var item = $('#pickslist li').eq(curIndex);
        item.find('img').attr('src', App.ImgBaseURL + App.DefaultSrc).attr("srcvalue", "");


        item.find('h4').html("活动名称").attr({
            "data-category":"1",
            "data-type": "1",
            "data-id": "0",
            "data-url": "",
            "data-startTime": "",
            "data-endTime": "",
            "data-content": "",
            "data-category": "",
            "data-description": ""
        });
            //.attr('data-category', "1").attr('data-type', "1").attr('data-id', "0")
              //         .attr('data-url', "").attr('data-startTime', "").attr('data-endTime', "").attr('data-content', "");
    }

    //处理上传
    var handleUploadify = function () {

        App.uploadifive("photoUploadify", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            //index = obj == null ? 0 : $('#pickslist li').index($(obj).parents("li"));

            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (index == "0") {
                            if (pw > 900 || ph > 383) {
                                var tips = MpTools.getUploadPhotoTips(11, 900, 383, 2, true);
                                window.alert(tips);
                                return false;
                            }

                        } else {
                            if (pw > 500 || ph > 500) {
                                var tips = MpTools.getUploadPhotoTips(11, 500, 500, 2, true);
                                window.alert(tips);
                                return false;
                            }
                        }

                        var item = $('#pickslist li').eq(index);
                        item.find('img').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                        item.find('img').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                        $('#img_photo').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                    });



                    //var item = $('#pickslist li').eq(index);
                    //item.find('img').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                    //item.find('img').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                    //$('#img_photo').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("photoUploadify2", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var item = $('#pickslist > div').eq(index);
                    $('#Img2').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                    $('#Img2').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //web 页面首页轮换图片
        App.uploadifive("photoWebUploadify", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var item = $('#pickslist > div').eq(index);
                    $('#ImgWeb').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                    $('#ImgWeb').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    //删除Html页面
    var delHTMLPhoto = function (obj) {
        $("#title2").val("");
        $("#Img2").attr("src", App.ImgBaseURL + App.DefaultSrc);
        $("#Img2").attr("srcvalue", App.ImgBaseURL + App.DefaultSrc);

        $("#url").val("");
        $("#startDate").val("");
        $("#endDate").val("");
        $("#content").val("");

        var item = $('#pickslist li').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + App.DefaultSrc);

        item.find('h4').html("活动名称").attr({
            "data-type": "",
            "data-id": "",
            "data-url": "",
            "data-startTime": "",
            "data-endTime": "",
            "data-content": "",
            "data-targetpagetype": "",
            "data-description": ""
        });
    }

    //绑定HTML页面
    var bindHTMLPage = function () {
        $("#htmlModal").modal("show");

        var item = $('#pickslist li').eq(index);
        var title = item.find('h4').html();
        if (title != "活动名称") {
            $("#title2").val(title);
            var pic = item.find('img').attr('srcvalue');
            $("#Img2").attr("srcvalue", pic);
            if (pic != "") {
                $("#Img2").attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
            } else {
                $("#Img2").attr("srcvalue", "").attr('src', $("#Img2").attr('defaultsrc'));
            }
            $("#url").val(item.find('h4').attr('data-url'));
            $("#startDate").val(item.find('h4').attr('data-startTime'));
            $("#endDate").val(item.find('h4').attr('data-endTime'));
            $("#content").val(item.find('h4').attr('data-content'));
        } else {
            $("#title2").val("");
            $("#Img2").attr("srcvalue", "").attr('src', $("#Img2").attr('defaultsrc'));
            $("#url").val("");
            $("#startDate").val("");
            $("#endDate").val("");
            $("#content").val("");
        }
    }
    //保存HTML页面
    var saveHTMLPick = function () {
        var title = $("#title2").val();
        var pic = $("#Img2").attr("srcvalue");
        var url = $("#url").val();

        if (title == "") {
            alert("请输入标题");
            return false;
        }
        if (pic == "") {
            alert("请上传图片");
            return false;
        }
        if (url == "") {
            alert("请输入url");
            return false;
        }

        var startDate = $("#startDate").val();
        var endDate = $("#endDate").val();
        var content = $("#content").val();

        var item = $('#pickslist li').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
        item.find('img').attr('srcvalue', pic);
        item.find('h4').html(title).attr('data-type', '90').attr('data-id', 0).attr('data-url', url).attr('data-startTime', startDate).attr('data-endTime', endDate).attr('data-content', content);;
        $("#title").val(title);


        $("#htmlModal").modal('hide');
    }



    //绑定Web页面  fl
    var bindWebPage = function () {
        $("#webModal").modal("show");

        var item = $('#pickslist li').eq(index);
        var title = item.find('h4').html();
        $("#titleWeb").val(title);

        var picWeb = item.find('input[name="hidWebImg"]').val();
        if (picWeb != "") {
            $("#ImgWeb").attr("srcvalue", picWeb);
            $("#ImgWeb").attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(picWeb, 300, 200));
        }
        else {
            $("#ImgWeb").attr('src', App.ImgBaseURL + App.DefaultSrc);
        }
    }

    //保存Web页面  fl
    var saveWebPick = function () {
        var pic = $("#ImgWeb").attr("srcvalue");

        if (pic == "") {
            alert("请上传图片");
            return false;
        }

        var item = $('#pickslist li').eq(index);
        item.find('input[name="hidWebImg"]').val(pic);

        $("#webModal").modal('hide');
    }

    //删除Web页面 fl
    var delWebPhoto = function () {
        var item = $('#pickslist li').eq(index);
        item.find('input[name="hidWebImg"]').val("");

        $("#ImgWeb").attr("srcvalue", "");
        $("#ImgWeb").attr("src", App.ImgBaseURL + App.DefaultSrc);
    }



    //选择跳转目标也类型相关操作
    //获取当前选中category
    var getCategory = function () {
        var item = $('#pickslist li').eq(index);
        var category = $("#Category").val();
        item.find("h4").attr('data-category', category);
        setvalueByCategory(category, undefined,index);
    }

    //点击编辑设置信息
    var setvalueByCategory = function (category, item, index) {
        $("#listType").hide();
        $("#listType1").hide();
        $("#listType2").hide();
        $("#spDetail").hide();
        $("#linkDetail").hide();
        $("#ActivityType_Link").hide();

        if (index == "0") {
            $("#divAbstract").show();
            var tips = MpTools.getUploadPhotoTips(11, 900, 383, 2, false, 900, 383);
            $("#sizetip").html(tips);

        } else {
            $("#divAbstract").hide();
            var tips = MpTools.getUploadPhotoTips(11, 500, 500, 2, false, 200, 200);
            $("#sizetip").html(tips);
        }
        if (category == "1") {
            $("#listType").show();
            $("#listType1").show();
            if (item != undefined) {
                setListType(item.find("h4").attr('data-type'));
                //显示活动、优惠的一级分类
                showListType1();
            }
            $('#lblLevel2').text('列表：');
        }
        else if (category == "2") {
            $('#lblLevel2').text('详情：');
            $("#spDetail").show();
            $("#spDetail").find("a").attr("href", "#activityModal");
            //滚动屏webview修改页面带值 2015-01-23
            $("#spDetail").find("a").removeAttr("onclick");
        }
        else if (category == "3") {
            $('#lblLevel2').text('URL：');
            $("#linkDetail").show();
            $("#spDetail").find("a").attr("href", "#htmlModal");
            //滚动屏webview修改页面带值 2015-01-23
            $("#spDetail").find("a").attr("onclick", "bindHTMLPage()");
        }
        else if (category == "4") {
            $('#lblLevel2').text('功能：');
            $("#ActivityType_Link").show();
            if (item != undefined) {
                setSysfunc(item.find("h4").attr('data-sysfunc'));
                //显示活动、优惠的一级分类
            }
        }
    }

    var setListType = function (listType) {
        $("#listType").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    //一级分类
    var setListType1 = function () {
        var item = $('#pickslist li').eq(index);
        var listType1 = item.find("h4").attr('data-type1')
        if (listType1 != undefined) {
            $("#listType1").find("option[value='" + listType1 + "']").attr("selected", "selected");
        }
    }

    //二级分类
    var setListType2 = function () {
        var item = $('#pickslist li').eq(index);
        var listType2 = item.find("h4").attr('data-type2')
        if (listType2 != undefined) {
            $("#listType2").find("option[value='" + listType2 + "']").attr("selected", "selected");
        }
    }

    var setSysfunc = function (sysfunc) {
        $("#ActivityType_Link").find("option[value='" + sysfunc + "']").attr("selected", "selected");
    }

    //处理表单
    var handleForm = function () {

        $("#btnSearch").click(function () {
            searchData();
        });

        $("#btnSave").click(function () {
            postData();
        });

        $('.date-picker').datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            language: 'cn'
        });

        LoadCategory(1);//获取活动一级二级分类数据
        LoadCategory(2);//获取优惠一级二级分类数据

        edit();


        $("#Category").change(function () {
            getCategory();
        });

        $("#listType").change(function () {
            setPickListType();
            showListType1(true);
        });

        $("#listType1").change(function () {
            setPickListType1();
            showListType2($("#listType1").val(), true);
        });

        $("#listType2").change(function () {
            setPickListType2();
        });

        $("#ActivityType_Link").change(function () {
            var item = $('#pickslist li').eq(index);
            if (item != undefined) {
                item.find("h4").attr('data-sysfunc', $("#ActivityType_Link").val());
            }
        });

        $('#showActivityModal').click(function () {
            $('#list').html('');
        });

        $('#url').unbind('keyup').bind('keyup', function (event) {
            var item = $('#pickslist li').eq(index);
            item.find('h4').attr('data-url', $(this).val()); //先赋值，提交时检查
        });
    }

    //设置pick
    var setPickListType = function () {
        var item = $('#pickslist li').eq(index);
        if (item != undefined) {
            item.find("h4").attr('data-type', $("#listType").val());
        }
    }
    var setPickListType1 = function () {
        var item = $('#pickslist li').eq(index);
        if (item != undefined) {
            item.find("h4").attr('data-type1', $("#listType1").val());
        }
    }
    var setPickListType2 = function () {
        var item = $('#pickslist li').eq(index);
        if (item != undefined) {
            item.find("h4").attr('data-type2', $("#listType2").val());
        }
    }

    //临时分类集合
    var CategoryList_ActL1 = {};//活动分类
    var CategoryList_ActL2 = {};//活动分类
    var CategoryList_PrmL1 = {};//优惠分类
    var CategoryList_PrmL2 = {};//优惠分类
    //加载活动分类
    var LoadCategory = function (usedForType) {
        var PostData = {};
        PostData.mallID = $("#MallID").val();
        PostData.usedForType = usedForType;
        $.ajax({
            type: "POST",
            data: PostData,
            async: false,
            url: "/a/hui/Promotion/GetPromotionCategoryList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    //取得活动分类数据
                    if (usedForType == 1) {
                        CategoryList_ActL1 = res.dataL1;
                        CategoryList_ActL2 = res.dataL2;
                    }
                    else if (usedForType == 2) {
                        CategoryList_PrmL1 = res.dataL1;
                        CategoryList_PrmL2 = res.dataL2;
                    }
                } else {
                    App.showTips("获取分类列表失败");
                }
            },
            error: function (res) {
                App.showTips("网络异常，获取分类列表失败；" + res.responseText);
            }
        });
    };

    //一级分类；选中列表时显示
    var showListType1 = function (chgPick) {
        $("#listType1").hide();
        if ($("#Category").val() != 1) {//没选中列表
            return;
        }
        var actType = $("#listType").val();//1活动，2优惠
        if (actType != 1 && actType != 2) {//非活动非优惠
            return;
        }

        var list = actType == 1 ? CategoryList_ActL1 : CategoryList_PrmL1;
        var html = "<option value=''>请选择</option>";
        $(list).each(function (index, item) {
            html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
        });
        $("#listType1").html(html);
        if (list.length > 0) {
            $("#listType1").show();
            setListType1();
        }

        if (chgPick==true) {
            setPickListType1();
        }

        showListType2($("#listType1").val(), chgPick);
    };

    //二级分类；选中列表，且选中具体一级分类显示
    var showListType2 = function (listType1, chgPick) {
        $("#listType2").hide();

        var actType = $("#listType").val();//1活动，2优惠
        if (actType != 1 && actType != 2) {//非活动非优惠
            return;
        }

        var i = 0;
        var list = actType == 1 ? CategoryList_ActL2 : CategoryList_PrmL2;
        var html = "<option value=''>请选择</option>";
        $(list).each(function (index, item) {
            if (item.ParentID == listType1) {
                i++;
                html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
            }
        });
        $("#listType2").html(html);
        if (i > 0) {
            $("#listType2").show();
            setListType2();
        }

        if (chgPick == true) {
            setPickListType2();
        }
    };


    //添加
    $(".add-btn").click(function () {
        var defaultSrc = App.DefaultSrc || "sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7_500x1_3_0_0.jpg";
        var liStr = '<li>'
                    + '<div class="first editModel">'
                    + '   <div class="photo">'
                    + '       <img src="' + App.ImgBaseURL + defaultSrc + '" srcvalue="" />'

                    + '   </div>'
                    + '   <h4 data-url="" data-description="" data-category="1" data-type="1" data-id=""class="photo_bottom">'
                    + '编辑'
                    + '</h4>'
                    + '   <div class="item_mask">'
                    + '      <a href="javascript:;" class="btn" onclick="edit(this)"><i class="icon-edit"></i>编辑 </a>'
                    + '      <a href="javascript:;" class="btn remove-btn"><i class="icon-trash"></i>删除 </a>'
                    + '   </div>'
                    + '   <input type="hidden" name="hidWebImg" value="" />'
                    + '</div>'
                    + '</li>';
        $(liStr).appendTo($(".editList"));
        //进入新加项的编辑
        $(".editList .icon-edit:last").closest(".btn").trigger("click");
    });

    //删除
    $(".remove-btn").live("click", function () {
        var $this = $(this);
        $("#confirmDelSec").modal("show");
        $("#delSecMenu").unbind().bind('click', function () {
           $this.parents("li").remove();
        });
    });
    $("#goBack").bind("click", function () {
        parent.goBack();
    });

    return {
        init: function (list) {
            handleUploadify();
            initPicks(list);
            handleForm();

            window.searchData = searchData;
            window.choose = choose;
            window.edit = edit;
            window.changeEdit = changeEdit;
            window.delPhoto = delPhoto;

            window.bindHTMLPage = bindHTMLPage;
            window.saveHTMLPick = saveHTMLPick;
            window.delHTMLPhoto = delHTMLPhoto;

            window.bindWebPage = bindWebPage;
            window.saveWebPick = saveWebPick;
            window.delWebPhoto = delWebPhoto;
            window.getCategory = getCategory;
        }
    };
}();