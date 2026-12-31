var Edit = function () {
    var form = $('#formInfo');
    var index = 0;
    //var folder = "mc";

    //提交数据
    var postData = function () {
        //纠正当前录入的值
        if ($('#Rank').val().trim() != "" && !isNaN($('#Rank').val())) {
            $('#Rank').val(Math.abs(parseInt($('#Rank').val())));
        } else {
            $('#Rank').val(0);
        }
        var list = [];
        for (var i = 0; i < $('#pickslist > div').length; i++) {
            $div = $('#pickslist > div').eq(i);

            var photo = {};
            photo.ActivityName = $div.find('h4').html();
            photo.ActivityID = $div.find('h4').attr('data-id');
            photo.Type = $div.find('h4').attr('data-type');
            photo.Photo = $div.find('img').attr('srcvalue');
            photo.Url = $div.find('h4').attr('data-url');
            photo.StartTime = $div.find('h4').attr('data-startTime');
            photo.EndTime = $div.find('h4').attr('data-endTime');
            photo.Content = $div.find('h4').attr('data-content');
            //web图片路径  fl
            photo.PhotoForWeb = $div.find('input[name="hidWebImg"]').val();
            photo.TargetPageType = $div.find('h4').attr('data-category');
            photo.NeedLogin = $div.find('h4').attr('data-needlogin');
            photo.CategoryID = $div.find('h4').attr('data-categoryid');
            photo.CategoryName = $div.find('h4').attr('data-categoryname');
            photo.SubCategoryID = $div.find('h4').attr('data-subcategoryid');
            photo.SubCategoryName = $div.find('h4').attr('data-subcategoryname');
            photo.Rank = $div.find('h4').attr('data-rank');

            //列表需要上传图片 详情需要选活动
            if (photo.TargetPageType == "1") {//list
                if (photo.ActivityName == undefined || photo.ActivityName == "") {
                    alert("第" + (i + 1) + "行请填写标题");
                    return false;
                }

                if (photo.Photo != undefined && photo.Photo != '') {
                    list.push(photo);
                } else {
                    alert("第" + (i + 1) + "行标题为：" + photo.ActivityName + ";的滚屏需要上传图片");
                    return false;
                }
            }
            else if (photo.TargetPageType == "2") {//detail
                if (photo.ActivityName == undefined || photo.ActivityName == "") {
                    alert("第" + (i + 1) + "行请填写标题");
                    return false;
                }

                if (photo.ActivityID != undefined && photo.ActivityID != '0') {
                    list.push(photo);
                } else {
                    alert("第" + (i + 1) + "行标题为：" + photo.ActivityName + ";选择详情时需要选活动");
                    return false;
                }
            }
            else if (photo.TargetPageType == 3) {
                if (photo.ActivityName == undefined || photo.ActivityName == "") {
                    alert("第" + (i + 1) + "行请填写标题");
                    return false;
                }

                if (!Tools.isURL(photo.Url)) {
                    alert("第" + (i + 1) + "行标题为：" + photo.ActivityName + ';的链接类型URL填写错误！');
                    return false;
                }

                if (photo.Photo == undefined && photo.Photo == '') {
                    alert("第" + (i + 1) + "行标题为：" + photo.ActivityName + ";的滚屏需要上传图片");
                    return false;
                }

                list.push(photo);

            } else if (photo.TargetPageType == "4") {
                if (photo.ActivityName == undefined || photo.ActivityName == "") {
                    alert("第" + (i + 1) + "行请填写标题");
                    return false;
                }

                if (photo.Photo != undefined && photo.Photo != '') {
                    list.push(photo);
                } else {
                    alert("第" + (i + 1) + "行标题为：" + photo.ActivityName + ";的滚屏需要上传图片");
                    return false;
                }
            }
            else {//webview
                if (photo.Photo != undefined && photo.Photo != '') {
                    list.push(photo);
                }
            }
        }

        //如果没有绑定数据
        if (list.length == 0) {
            window.alert('请填充/绑定活动数据');
            return;
        }

        //
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var formJson = form.serializeObject();
        //formJson.IsHaveChoiceness = $("#isHaveChoiceness").is(":checked");
        formJson.PhotoInfoList = list;
        formJson.DisplayWidth = 750;
        var displayrate = $("[name='displayRate']:checked").val();
        if (displayrate == "750*320") {
            formJson.DisplayHeight = 320;
        }
        else if (displayrate == "750*360") {
            formJson.DisplayHeight = 360;
        }
        else if (displayrate == "750*440") {
            formJson.DisplayHeight = 440;
        }
        else {
            formJson.DisplayHeight = 320;
        }

        $.ajax({
            type: "POST",
            data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/Picks/DoFocusPhotosEdit",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    App.showTips(res.success ? "操作成功！" : res.err, 1000, function () {
                        location.reload();
                    });

                }
            },
            error: function (res) {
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

                App.showTips('操作失败，请重试！');
            }
        });
    }

    //选择活动
    var choose = function (id, title, pic, url, startTime, endTime, content) {
        content = decodeURIComponent(content);
        //content = content.replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ");
        content = content.replace(new RegExp(/(\+)/g), ' ');

        content = decodeURI(content);
        for (var i = 0; i < $('#pickslist > div').length - 1; i++) {
            $div = $('#pickslist > div').eq(i);
            var actId = $div.find('h4').attr('data-id');
            var actType = $div.find('h4').attr('data-type');

            if (actType == $('#type').val() && actId == id) {
                alert("该活动已经存在，请重新选择！");
                return false;
            }
        }

        $('#title').val(title);
        //var upUrl = App.ImgBaseURL + "/" + App.img_folder  + "/" + App.getNewImage(pic);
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
        var item = $('#pickslist > div').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
        item.find('img').attr('srcvalue', pic);
        item.find('h4').html(title).attr('data-type', $('#type').val()).attr('data-id', id).attr('data-url', url).attr('data-startTime', startTime).attr('data-endTime', endTime).attr('data-content', content);
        $('#activityModal').modal('hide');
        //    }
        //});

    }

    //初始化精选
    var initPicks = function () {

        $('#pickslist .first').mouseover(function () {

            $(this).find('.item_mask').show();
        }).mouseout(function () {
            $(this).find('.item_mask').hide();
        });
    }

    //编辑
    var edit = function (obj) {
        index = obj == null ? 0 : $('#pickslist > div').index($(obj).parent().parent());
        var item = $('#pickslist > div').eq(index);

        //$('#editPanel').css('position', "absolute");
        $('#editPanel').css('top', item.position().top);
        $("#Category").find("option[value='" + item.find('h4').attr("data-category") + "']").attr("selected", "selected");
        $("#NeedLogin").find("option[value='" + item.find('h4').attr("data-needlogin") + "']").attr("selected", "selected");
        $("#CategoryID").find("option[value='" + item.find('h4').attr("data-categoryid") + "']").attr("selected", "selected");
        $("#CategoryName").find("option[value='" + item.find('h4').attr("data-categoryname") + "']").attr("selected", "selected");
        $("#SubCategoryID").find("option[value='" + item.find('h4').attr("data-subcategoryid") + "']").attr("selected", "selected");
        $("#SubCategoryName").find("option[value='" + item.find('h4').attr("data-subcategoryname") + "']").attr("selected", "selected");
        $("#Rank").val(item.find('h4').attr("data-rank")).unbind('keyup').bind('keyup', function (event) {

            //纠正当前录入的值
            if ($('#Rank').val().trim() != "" && !isNaN($('#Rank').val())) {
                $('#Rank').val(Math.abs(parseInt($('#Rank').val())));
            } else {
                $('#Rank').val(0);
            }

            var rank = $('#Rank').val();
            item.find('h4').attr("data-rank", rank);
        });

        $("#url").val(item.find('h4').attr("data-url")).unbind('keyup').bind('keyup', function (event) {

            var rank = $('#url').val();
            item.find('h4').attr("data-url", rank);
        });

        setvalueByCategory($("#Category").val(), item);

        $('#title').val(item.find('h4').text().trim()).unbind('keyup').bind('keyup', function (event) {

            item.find('h4').html($(this).val());
        });
    }

    //删除
    var delPhoto = function (obj) {

        $('#divConfirm').modal('show');
        $("#btnConfirm").click(function () {

            var curIndex = $('#pickslist > div').index($(obj).parent().parent());
            var item = $('#pickslist > div').eq(curIndex);
            item.find('img').attr('src', App.ImgBaseURL + App.DefaultSrc).attr("srcvalue", "");
            item.find('h4').html("活动名称").attr('data-categoryname', "").attr('data-categoryid', "0").attr('data-categoryname', "").attr('data-categoryid', "0")
                            .attr('data-needlogin', "False").attr('data-rank', "0").attr('data-category', "0")
                            .attr('data-type', "1").attr('data-id', "0")
                            .attr('data-url', "").attr('data-startTime', "").attr('data-endTime', "").attr('data-content', "");
            index = obj == null ? 0 : $('#pickslist > div').index($(obj).parent().parent());
            var top = $('#pickslist > div').eq(index).position().top;
            top = top + 47;
            var templateTop = $('#editPanel').position().top;

            if (top == templateTop) {
                edit(obj);
            }
        });
    }

    //处理上传
    var handleUploadify = function () {

        App.uploadifive("photoUploadify", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 ) {
                            window.alert("请上传宽度为750像素的图片");
                            return false;
                        }
                        var item = $('#pickslist > div').eq(index);
                        item.find('img').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 1336, 570));
                        item.find('img').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                    });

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
        //var curIndex = $('#pickslist > div').index($(obj).parent().parent());
        $("#title2").val("");
        $("#Img2").attr("src", App.ImgBaseURL + App.DefaultSrc);
        $("#Img2").attr("srcvalue", App.ImgBaseURL + App.DefaultSrc);

        $("#url").val("");
        $("#startDate").val("");
        $("#endDate").val("");
        $("#content").val("");

        var item = $('#pickslist > div').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + App.DefaultSrc);

        item.find('h4').html("活动名称").attr('data-type', "").attr('data-id', "").attr('data-url', "").attr('data-startTime', "").attr('data-endTime', "").attr('data-content', "");
    }

    //绑定HTML页面
    var bindHTMLPage = function () {
        $("#htmlModal").modal("show");

        var item = $('#pickslist > div').eq(index);
        var title = item.find('h4').html().trim();
        if (title != "活动名称") {
            $("#title2").val(title);
            var pic = item.find('img').attr('srcvalue');
            $("#Img2").attr("srcvalue", pic);
            if (pic != "") {
                $("#Img2").attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
            }
            $("#url").val(item.find('h4').attr('data-url'));
            //判断是否包含时间部分
            if (item.find('h4').attr('data-startTime').substr(11) == "00:00:00") {
                $("#startDate").val(item.find('h4').attr('data-startTime').substr(0, 10));
            } else {
                $("#startDate").val(item.find('h4').attr('data-startTime'));
            }
            //判断是否包含时间部分
            if (item.find('h4').attr('data-endTime').substr(11) == "00:00:00") {
                $("#endDate").val(item.find('h4').attr('data-endTime').substr(0, 10));
            } else {
                $("#endDate").val(item.find('h4').attr('data-endTime'));
            }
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

        var item = $('#pickslist > div').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
        item.find('img').attr('srcvalue', pic);
        item.find('h4').html(title).attr('data-type', '90').attr('data-id', 0).attr('data-url', url).attr('data-startTime', startDate).attr('data-endTime', endDate).attr('data-content', content);;
        $("#title").val(title);


        $("#htmlModal").modal('hide');
    }



    //绑定Web页面  fl
    var bindWebPage = function () {
        $("#webModal").modal("show");

        var item = $('#pickslist > div').eq(index);
        var title = item.find('h4').html().trim();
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

        var item = $('#pickslist > div').eq(index);
        item.find('input[name="hidWebImg"]').val(pic);

        $("#webModal").modal('hide');
    }

    //删除Web页面 fl
    var delWebPhoto = function () {
        var item = $('#pickslist > div').eq(index);
        item.find('input[name="hidWebImg"]').val("");

        $("#ImgWeb").attr("srcvalue", "");
        $("#ImgWeb").attr("src", App.ImgBaseURL + App.DefaultSrc);
    }



    //选择跳转目标也类型相关操作
    //获取当前选中category
    var getCategory = function () {
        var item = $('#pickslist > div').eq(index);
        var category = $("#Category").val();
        item.find("h4").attr('data-category', category);
        setvalueByCategory(category, item);
        var itemh4 = item.find("h4");
        if (category == "1") {
            $(itemh4).attr('data-type', $("#listType").val());
            $(itemh4).attr('data-categoryid', $("#CategoryID").val());
            $(itemh4).attr('data-categoryname', $("#CategoryID").find("option:selected").text());
            $(itemh4).attr('data-subcategoryid', $("#SubCategoryID").val());
            $(itemh4).attr('data-subcategoryname', $("#SubCategoryID").find("option:selected").text());
        }
        else if (category == "4") {
            $(itemh4).attr('data-type', $("#listType_Link").val());
            var url = getUrlByLink($("#listType_Link").val());
            $(itemh4).attr('data-url', url);
        }
    }

    //getNeedLogin
    var getNeedLogin = function () {
        var item = $('#pickslist > div').eq(index);
        var needlogin = $("#NeedLogin").val();
        item.find("h4").attr('data-needlogin', needlogin);
    }

    //getCategoryID
    var getCategoryID = function () {
        var item = $('#pickslist > div').eq(index);
        var categoryid = $("#CategoryID").val();
        item.find("h4").attr('data-categoryid', categoryid);

        if (categoryid == "0") {
            $('#CategoryName').val("");
        }
        else {
            $('#CategoryName').val($("#CategoryID").find("option:selected").text());
        }
        item.find("h4").attr('data-categoryname', $("#CategoryName").val());

        //设置列表二级分类(ST-25)
        initSubCategoryIDList();
    }

    //getSubCategoryID
    var getSubCategoryID = function () {
        var item = $('#pickslist > div').eq(index);
        var categoryid = $("#SubCategoryID").val();
        item.find("h4").attr('data-subcategoryid', categoryid);

        if (categoryid == "0") {
            $('#SubCategoryName').val("");
        }
        else {
            $('#SubCategoryName').val($("#SubCategoryID").find("option:selected").text());
        }
        item.find("h4").attr('data-subcategoryname', $("#SubCategoryName").val());
    }


    //点击编辑设置信息
    var setvalueByCategory = function (category, item) {
        if (category == "1") {//List
            $("#spDetail").hide();
            $("#listType").show();
            $("#listType_Link").hide();
            $("#urlwebview").hide();
            if (item != undefined) {
                setListType(item.find("h4").attr('data-type'));
            }
            initCategoryIDList();
            $("#CategoryID").find("option[value='" + item.find("h4").attr('data-categoryid') + "']").attr("selected", "selected");

            initSubCategoryIDList();
            $("#SubCategoryID").find("option[value='" + item.find("h4").attr('data-subcategoryid') + "']").attr("selected", "selected");
        }
        else {
            $("#spDetail").hide();
            $("#listType").hide();
            $("#listType_Link").hide();
            $("#CategoryID").hide();
            $("#SubCategoryID").hide();
            $("#urlwebview").hide();
            if (category == "2") {//Detail
                $("#spDetail").show();
                $("#spDetail").find("a").attr("href", "#activityModal");
                //滚动屏webview修改页面带值 2015-01-23 start
                $("#spDetail").find("a").removeAttr("onclick");
                //滚动屏webview修改页面带值 2015-01-23  end
            }
            else if (category == "3") {//WebView
                $("#spDetail").hide();
                $("#urlwebview").show();
                //滚动屏webview修改页面带值 2015-01-23 start
                //$("#spDetail").find("a").attr("href", "#htmlModal");
                //$("#spDetail").find("a").removeAttr("href");
                //$("#spDetail").find("a").attr("onclick", "bindHTMLPage()");
                //滚动屏webview修改页面带值 2015-01-23  end

                //var item = $(".temp-tree li.current").find(".thumb.current");
                $("#url").val(item.find('h4').attr('data-url'));

            }
            else if (category == "4") //Link 链接
            {
                $("#spDetail").hide();
                $("#listType_Link").show();
                if (item != undefined) {
                    setListType_Link(item.find("h4").attr('data-type'));
                }
            }
        }
    }

    var setListType = function (listType) {
        $("#listType").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    var setListType_Link = function (listType) {
        $("#listType_Link").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    var getListType = function () {
        var item = $('#pickslist > div').eq(index);
        item.find("h4").attr('data-type', $("#listType").val());

        initCategoryIDList();

        initSubCategoryIDList();

    }

    var getListType_Link = function () {
        var item = $('#pickslist > div').eq(index);
        item.find("h4").attr('data-type', $("#listType_Link").val());
        var url = getUrlByLink($("#listType_Link").val());
        item.find("h4").attr('data-url', url);
    }

    var getUrlByLink = function (linkType) {
        var mallID = $("#MallID").val();
        var url = "";
        switch (linkType) {
            //case "20":
            //    url = (isPubished ? "http://lapp.mallcoo.cn/" : "http://lapp-t.mallcoo.cn/") + "shop/map_p0?_mid=" + mallID;
            //    break;
            //case "94":
            //    url = (isPubished ? "http://m.mallcoo.cn/" : "http://m-t.mallcoo.cn/") + mallID + "/User/UserCenter";
            //    break;
            default:
                break;
        }
        return url;
    }

    var initCategoryIDList = function () {

        $("#CategoryID").empty();
        $("#CategoryID").append("<option value='0'>请选择</option>");
        if ($("#listType").val() == "1" || $("#listType").val() == "2" || $("#listType").val() == "93" || $("#listType").val() == "3") {
            //获取二级分类列表
            $.ajax({
                type: "POST",
                data: "mallId=" + $("#MallID").val() + "&typeId=" + $("#listType").val(),
                url: "/Picks/GetCategoryList",
                async: false,
                success: function (res) {
                    if (res.categorys.length > 0) {
                        $("#CategoryID").empty();
                        $("#CategoryID").append("<option value='0'>请选择</option>");  //添加一项option
                        for (var i = 0; i < res.categorys.length; i++) {
                            $("#CategoryID").append("<option value='" + res.categorys[i].ID + "'>" + res.categorys[i].Name + "</option>");  //添加一项option
                        }
                    }
                },
                error: function (res) {
                    alert("获取分类列表失败");
                }
            });

            $("#CategoryID").show();
        }
        else {
            $("#CategoryID").hide();
        }
    }

    var initSubCategoryIDList = function () {

        $("#SubCategoryID").empty();
        $("#SubCategoryID").append("<option value='0'>请选择</option>");
        if ($("#listType").val() == "1" || $("#listType").val() == "2") {
            //获取二级分类列表
            $.ajax({
                type: "POST",
                data: "mallId=" + $("#MallID").val() + "&typeId=" + $("#listType").val() + "&parentId=" + $("#CategoryID").val(),
                url: "/Picks/GetSubCategoryList",
                async: false,
                success: function (res) {
                    if (res.categorys.length > 0) {
                        $("#SubCategoryID").empty();
                        $("#SubCategoryID").append("<option value='0'>请选择</option>");
                        for (var i = 0; i < res.categorys.length; i++) {
                            $("#SubCategoryID").append("<option value='" + res.categorys[i].ID + "'>" + res.categorys[i].Name + "</option>");  //添加一项option
                        }
                    }
                },
                error: function (res) {
                    alert("获取分类列表失败");
                }
            });

            $("#SubCategoryID").show();
        }
        else {
            $("#SubCategoryID").hide();
        }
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

        edit();


        $("#Category").change(function () {
            getCategory();
        });

        $("#listType").change(function () {
            getListType();
        });

        $("#listType_Link").change(function () {
            getListType_Link();
        });

        $("#NeedLogin").change(function () {
            getNeedLogin();
        });

        $("#CategoryID").change(function () {
            getCategoryID();
        });

        $("#SubCategoryID").change(function () {
            getSubCategoryID();
        });


        $('#Rank').bind("blur", function () {
            var obj = this;
            //纠正当前录入的值
            if (obj.value.trim() != "" && !isNaN(obj.value)) {
                obj.value = Math.abs(parseInt(obj.value));
            } else {
                obj.value = "0";
            }
        });

    }

    return {
        init: function (list) {
            handleUploadify();
            initPicks(list);
            handleForm();

            window.searchData = searchData;
            window.choose = choose;
            window.edit = edit;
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