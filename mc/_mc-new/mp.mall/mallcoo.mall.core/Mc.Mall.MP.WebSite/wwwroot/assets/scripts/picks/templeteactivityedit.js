var Edit = function () {
    var form = $('#formInfo');
    var index = 0;
    //var folder = "mc";
    //var defaultImgVal = "mc/35-ca-b8-7c-dd16-4cca-8890-1d3f12ccd7f8";
    var defaultImg = App.ImgBaseURL + App.DefaultSrc;

    //提交数据
    var postData = function () {
        var list = new Array();

        var tempActId = $(".temp-tree li.current").attr("data-tempid");

        var objDivs = $(".temp-tree li.current").find(".thumb");
        for (var i = 0; i < objDivs.length; i++) {
            $div = $(objDivs[i]);

            var photo = {
                TargetPageType :$div.attr('data-category'),
                ActivityID : $div.attr('data-id'),
                ActivityName: $div.attr('data-name'),
                IsDisplayName: $div.attr('data-isdisplayname'),
                IsDisplayContent: $div.attr('data-isdisplaycontent'),
                Type: $div.attr('data-type'),
                CategoryID: $div.attr('data-categoryid'),
                CategoryName: $div.attr('data-categoryname'),
                SubCategoryID: $div.attr('data-subcategoryid'),
                SubCategoryName: $div.attr('data-subcategoryname'),
                Photo: $div.find('img').attr('srcvalue'),
                Width: $div.find('img').attr('data-width'),
                Height: $div.find('img').attr('data-height'),
                Url : $div.attr('data-url'),
                Content: $div.attr('data-content'),
                Remark: $div.attr('data-remark'),
            };
            
            if (tempActId != 8) {

                //列表需要上传图片 详情需要选活动
                if (photo.TargetPageType == "1") {//list
                    if (photo.Photo != undefined && photo.Photo != '') {
                        list.push(photo);
                    } else {
                        alert("请上传图片"); return false;
                    }
                }
                else if (photo.TargetPageType == "2") {//detail
                    if (photo.ActivityID != undefined && photo.ActivityID != '0') {
                        list.push(photo);
                    }
                    else {
                        alert("请选择活动且上传图片"); return false;
                    }
                }
                else {//webview
                    if (photo.Photo != undefined && photo.Photo != '') {
                        list.push(photo);
                    }
                    else {
                        alert("请上传图片"); return false;
                    }
                }
            }
            else {//图文新闻模板,可以不传图片
                if (photo.TargetPageType == "2") {//detail
                    if (photo.ActivityID != undefined && photo.ActivityID != '0') {
                        list.push(photo);
                    }
                    else {
                        alert("请选择活动"); return false;
                    }
                }
                else {
                    list.push(photo);
                }
            }
        }

        //如果没有绑定数据
        if (list.length == 0) {
            window.alert('请填充/绑定活动数据');
            return false;
        }

        //
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);

        //模板活动信息
        var $tempAct = $(".temp-tree li.current");

        var icon = "";
        var iconmore = "";
        var width = "", height = "";
        var hasMore=$tempAct.find(".title").attr("data-isdisplaytitle");
        if (hasMore == "true" || hasMore == "True") {
            if ($tempAct.find('.t-title img').attr('src') != defaultImg) {
                icon = $tempAct.find('.t-title img').attr('srcvalue');
            }
            if ($tempAct.find('.t-more img').attr('src') != defaultImg) {
                iconmore = $tempAct.find('.t-more img').attr('srcvalue');
            }
            width = $tempAct.find('.title img').attr('data-width');
            height = $tempAct.find('.title img').attr('data-height');
        }
        else {
            var img = $tempAct.find('.t-title img');
            if (img.length > 0) {
                icon = $(img).attr('srcvalue');
                width = $(img).attr('data-width');
                height = $(img).attr('data-height');
            }
            var img1 = $tempAct.find('.t-more img');
            if (img1.length > 0) {
                iconmore = $(img1).attr('srcvalue');
                width = $(img1).attr('data-width');
                height = $(img1).attr('data-height');
            }
        }

        var formJson = {
            ID: $tempAct.attr("data-tempactid"),
            Icon: icon,
            IconMore:iconmore,
            Width: width,
            Height:height,
            Name: $tempAct.find(".t-name").text(),
            NameMore: encodeURIComponent( $tempAct.find(".t-more").text() ),
            FontColor: $tempAct.find(".title").attr("data-fontcolor"),
            Rank: $tempAct.attr("data-rank"),
            IsDisplayTitle: $tempAct.find(".title").attr("data-isdisplaytitle"),
            TargetPageType: $tempAct.find(".title").attr('data-category'),
            Type: $tempAct.find(".title").attr('data-type'),
            Url: $tempAct.find(".title").attr('data-url'),
            CategoryID: $tempAct.find(".title").attr('data-categoryid'),
            CategoryName: $tempAct.find(".title").attr('data-categoryname'),
            SubCategoryID: $tempAct.find(".title").attr('data-subcategoryid'),
            SubCategoryName: $tempAct.find(".title").attr('data-subcategoryname'),
            TempleteID: $tempAct.attr("data-tempid"),
            TempleteName: $tempAct.attr("data-tempname"),
            MallID: $("#MallID").val(),
            MallName: $("#MallName").val(),
            ActivityInfoList: list//ActivityInfoList
        };

        $.ajax({
            type: "POST",
            data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/Picks/DoTempleteActivityEdit",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                        window.location.reload();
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
        content = decodeURI(content);
        
        var objDivs = $(".temp-tree li.current").find(".thumb");
        for (var i = 0; i < objDivs.length - 1; i++) {
            var actId = $(objDivs[i]).attr('data-id');
            var actType = $(objDivs[i]).attr('data-type');

            if (actType == $('#type').val() && actId == id) {
                alert("该活动已经存在，请重新选择！");
                return false;
            }
        }

        var item = $(".temp-tree li.current").find(".thumb.current");
        var xs = parseInt(item.find('img').attr("data-width"));
        var ys = parseInt(item.find('img').attr("data-height"));

        if (pic) {
            item.find('img').attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(pic, xs, ys, App.PhotoResizeType.Cut));
            item.find('img').attr('srcvalue', pic);
        }
        else
        {
            item.find('img').attr('src', "http://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_300x200_1_0_0.jpg");
            item.find('img').attr('srcvalue', "");
        }

        item.attr('data-type', $('#type').val()).attr('data-id', id).attr('data-name', title).attr('data-url', url).attr('data-content', content);

        $('#activityModal').modal('hide');
        $(".edit-title").hide();
        $(".edit-details").hide();
    }

    //处理上传
    var handleUploadify = function () {

        App.uploadifive("photoUploadify", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var item = $(".temp-tree li.current").find(".thumb.current");
                    var xs = parseInt(item.find('img').attr("data-width"));
                    var ys = parseInt(item.find('img').attr("data-height"));

                    var tid = $(".temp-tree li.current").attr("data-tempid");

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (tid == "7" || tid == "5" || tid == "14") {
                            if (pw != xs) {
                                window.alert("请上传宽" + xs + "PX的图片");
                                return false;
                            }
                        } else {
                            if (tid == "3" && ys == 463) {//美食463高改为464，单数怕C端模糊
                                ys = 464;
                            }

                            if (tid == "3" && xs == 66 && ys == 66) {
                                if (pw != ph) {
                                    window.alert("请上传宽、高比例为 1:1的图片");
                                    return false;
                                }
                            }
                            else if (pw != xs || ph != ys) {
                                var tips = MpTools.getUploadPhotoTips(1, xs, ys, 4, true);
                                window.alert(tips);
                                return false;
                            }
                        }
                        
                        item.find('img').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(App.img_folder + "/" + resJSON.filePath, xs, ys, App.PhotoResizeType.WidthBase));
                        item.find('img').attr("srcvalue", App.img_folder + "/" + resJSON.filePath)
                    });

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //控件头部左侧图
        App.uploadifive("photoUploadifyTitle", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var item = $(".temp-tree li.current").find(".title .t-title");
                    var xs = parseInt(item.find('img').attr("data-width"));
                    var ys = parseInt(item.find('img').attr("data-height"));

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw!=ph) {
                            window.alert("请上传宽、高比例为 1:1 ，大小在 4M 以内的图片。建议尺寸50PX*50PX。");
                            return false;
                        }

                        item.find('img').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(App.img_folder + "/" + resJSON.filePath, xs, ys, App.PhotoResizeType.WidthBase));
                        item.find('img').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                        item.find('img').show();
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
                    $('#Img2').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 200));
                    $('#Img2').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //控件头部右侧图
        App.uploadifive("photoUploadifyMore", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var item = $(".temp-tree li.current").find(".title .t-more");
                    var xs = parseInt(item.find('img').attr("data-width"));
                    var ys = parseInt(item.find('img').attr("data-height"));

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) {
                            window.alert("请上传宽、高比例为 1:1 ，大小在 4M 以内的图片。建议尺寸50PX*50PX。");
                            return false;
                        }

                        item.find('img').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(App.img_folder + "/" + resJSON.filePath, xs, ys, App.PhotoResizeType.WidthBase));
                        item.find('img').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                        item.find('img').show();
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }

    //删除Html页面
    var delHTMLPhoto = function (obj) {
        $("#Img2").attr("src", App.ImgBaseURL + App.DefaultSrc);
        $("#Img2").attr("srcvalue", App.ImgBaseURL + App.DefaultSrc);
    }

    //绑定HTML页面
    var bindHTMLPage = function () {

        //$("#htmlModal").modal("show");
        var item = $(".temp-tree li.current").find(".thumb.current");
        var xs = parseInt(item.find('img').attr("data-width"));
        var ys = parseInt(item.find('img').attr("data-height"));

        $("#title2").val(item.attr('data-name'));
        var pic = item.find('img').attr('srcvalue');
        if (pic != "") {
            $("#Img2").attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(pic, 300, 200));
        }
        $("#Img2").attr("srcvalue", pic);
        $("#url").val(item.attr('data-url'));
        $("#content").val(item.attr('data-content'));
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

        var content = $("#content").val();

        var item = $(".temp-tree li.current").find(".thumb.current");
        var xs = parseInt(item.find('img').attr("data-width"));
        var ys = parseInt(item.find('img').attr("data-height"));

        item.find('img').attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(pic, xs, ys, App.PhotoResizeType.Cut));
        item.find('img').attr('srcvalue', pic);
        item.attr('data-type', '90').attr('data-id', 0).attr('data-name', title).attr('data-url', url).attr('data-content', content);

        $("#htmlModal").modal('hide');
    }


    //选择跳转目标也类型相关操作
    //**获取当前选中Category（ST-20）**//
    var getCategory = function () {
        var category = $("#Category").val();
        var item = $(".temp-tree li.current").find(".thumb.current");

        $(item).attr('data-category', category);
        //(ST-21)
        setvalueByCategory(category, item);
        if(category=="1")
        {
            $(item).attr('data-type', $("#listType").val());
            $(item).attr('data-categoryid', $("#CategoryID").val());
            $(item).attr('data-categoryname', $("#CategoryID").find("option:selected").text());
            $(item).attr('data-subcategoryid', $("#SubCategoryID").val());
            $(item).attr('data-subcategoryname', $("#SubCategoryID").find("option:selected").text());
        }
        else if (category == "4") {
            $(item).attr('data-type', $("#listType_Link").val());
            var url = getUrlByLink($("#listType_Link").val());
            $(item).attr('data-url', url);
        }
    }


    //getCategoryID(ST-24)
    var getCategoryID = function () {
        var categoryid = $("#CategoryID").val();
        $(".temp-tree li.current").find(".thumb.current").attr('data-categoryid', categoryid);

        if (categoryid == "0") {
            $('#CategoryName').val("");
        }
        else {
            $('#CategoryName').val($("#CategoryID").find("option:selected").text());
        }
        $(".temp-tree li.current").find(".thumb.current").attr('data-categoryname', $("#CategoryName").val());

        //设置列表二级分类(ST-25)
        initSubCategoryIDList();
        //$("#SubCategoryID").find("option[value='" + $(".temp-tree li.current").find(".thumb.current").attr('data-subcategoryid') + "']").attr("selected", "selected");
    }

    //getSubCategoryID(ST-26)
    var getSubCategoryID = function () {
        var categoryid = $("#SubCategoryID").val();
        $(".temp-tree li.current").find(".thumb.current").attr('data-subcategoryid', categoryid);

        if (categoryid == "0") {
            $('#SubCategoryName').val("");
        }
        else {
            $('#SubCategoryName').val($("#SubCategoryID").find("option:selected").text());
        }
        $(".temp-tree li.current").find(".thumb.current").attr('data-subcategoryname', $("#SubCategoryName").val());
    }


    //getCategoryIDTitle(ST-11)
    var getCategoryIDTitle = function () {
        var categoryid = $("#CategoryIDTitle").val();
        $(".temp-tree li.current").find(".title").attr('data-categoryid', categoryid);

        if (categoryid == "0") {
            $('#CategoryNameTitle').val("");
        }
        else {
            $('#CategoryNameTitle').val($("#CategoryIDTitle").find("option:selected").text());
        }
        $(".temp-tree li.current").find(".title").attr('data-categoryname', $("#CategoryNameTitle").val());

        //设置列表二级分类(ST-12)
        initSubCategoryIDTitleList();
        //$("#SubCategoryIDTitle").find("option[value='" + $(".temp-tree li.current").find(".title").attr('data-subcategoryid') + "']").attr("selected", "selected");
    }

    //getSubCategoryIDTitle
    var getSubCategoryIDTitle = function () {
        var categoryid = $("#SubCategoryIDTitle").val();
        $(".temp-tree li.current").find(".title").attr('data-subcategoryid', categoryid);

        if (categoryid == "0") {
            $('#SubCategoryNameTitle').val("");
        }
        else {
            $('#SubCategoryNameTitle').val($("#SubCategoryIDTitle").find("option:selected").text());
        }
        $(".temp-tree li.current").find(".title").attr('data-subcategoryname', $("#SubCategoryNameTitle").val());
    }

    //点击编辑设置信息（ST-16、ST-21）
    var setvalueByCategory = function (category, item) {
        if (category == "1") {//List
            $("#spDetail").hide();
            $("#listType").show();
            $("#listType_Link").hide();
            $("#urlwebview").hide();
            if (item != undefined) {
                //(ST-17)
                setListType($(".temp-tree li.current").find(".thumb.current").attr('data-type'));
            }
            //活动一级分类（ST-18）
            initCategoryIDList();
            $("#CategoryID").find("option[value='" + $(".temp-tree li.current").find(".thumb.current").attr('data-categoryid') + "']").attr("selected", "selected");
            //活动二级分类（ST-19）
            initSubCategoryIDList();
            $("#SubCategoryID").find("option[value='" + $(".temp-tree li.current").find(".thumb.current").attr('data-subcategoryid') + "']").attr("selected", "selected");
        }
        else {
            $("#spDetail").hide();
            $("#urlwebview").hide();
            $("#listType").hide();
            $("#listType_Link").hide();
            $("#CategoryID").hide();
            $("#SubCategoryID").hide();

            if (category == "2") {//Detail
                $("#spDetail").show();
                $("#spDetail").find("a").attr("href", "#activityModal");
            }
            else if (category == "3") {//WebView
                $("#spDetail").hide();
                $("#urlwebview").show();
                //$("#spDetail").find("a").attr("href", "#htmlModal");
                //var item = $(".temp-tree li.current").find(".thumb.current");
                $("#url").val(item.attr('data-url'));
               // bindHTMLPage();
            }
            else if(category=="4") //Link 链接（系统功能）
            {
                $("#spDetail").hide();
                $("#listType_Link").show();
                if (item != undefined) {
                    setListType_Link($(".temp-tree li.current").find(".thumb.current").attr('data-type'));
                }
            }
        }
    }

    //(ST-17)
    var setListType = function (listType) {
        $("#listType").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    var setListType_Link = function (listType) {
        $("#listType_Link").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    //(ST-21)
    var getListType = function () {
        $(".temp-tree li.current").find(".thumb.current").attr('data-type', $("#listType").val());

        //活动一级分类(ST-22)
        initCategoryIDList();

        //活动二级分类(ST-23)
        initSubCategoryIDList();
    }

    var getListType_Link = function () {
        var item = $(".temp-tree li.current").find(".thumb.current");

        $(item).attr('data-type', $("#listType_Link").val());
        var url = getUrlByLink($("#listType_Link").val());
        $(item).attr('data-url', url);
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

    //**获取当前选中Category Title(ST-3)**//
    var getCategoryTitle = function () {
        var category = $("#CategoryTitle").val();
        var item = $(".temp-tree li.current").find(".title");
        $(item).attr('data-category', category);

        //点击编辑设置信息(ST-4)
        setvalueByCategoryTitle(category, item);
    }

    //点击编辑设置信息(ST-4)
    var setvalueByCategoryTitle = function (category, item) {
        $("#urlwebviewTitle").hide();
        if (category == "1") {//List
            //$("#spDetailTitle").hide();
            $("#listTypeTitle").show();
            if (item != undefined) {
                //设置列表分类(ST-5)
                setListTypeTitle($(".temp-tree li.current").find(".title").attr('data-type'));
            }
            //设置列表一级分类(ST-6)
            initCategoryIDTitleList();
            $("#CategoryIDTitle").find("option[value='" + $(".temp-tree li.current").find(".title").attr('data-categoryid') + "']").attr("selected", "selected");

            //设置列表二级分类(ST-7)
            initSubCategoryIDTitleList();
            $("#SubCategoryIDTitle").find("option[value='" + $(".temp-tree li.current").find(".title").attr('data-subcategoryid') + "']").attr("selected", "selected");
        }
        else {
            //$("#spDetailTitle").show();
            $("#listTypeTitle").hide();
            $("#CategoryIDTitle").hide();
            $("#SubCategoryIDTitle").hide();
            if (category == "2") {//Detail
                //$("#spDetailTitle").find("a").attr("href", "#activityModal");
            }
            else if (category == "3") {//WebView
                $("#urlwebviewTitle").show();
                $("#urlTitle").val(item.attr('data-url'));

                //$("#spDetailTitle").find("a").attr("href", "#htmlModal");
                //bindHTMLPage();
            }

          


        }
    }

    //设置列表分类(ST-5)
    var setListTypeTitle = function (listType) {
        $("#listTypeTitle").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    //获取列表分类(ST-8)
    var getListTypeTitle = function () {
        $(".temp-tree li.current").find(".title").attr('data-type', $("#listTypeTitle").val());
        //活动一级分类(ST-9)
        initCategoryIDTitleList();

        //活动二级分类(ST-10)
        initSubCategoryIDTitleList();
    }


    //获取所有模板活动数据
    function getActivityList() {
        var postData = {
            mallId: $("#MallID").val()
        };

        $.ajax({
            type: "POST",
            //async: false,
            data: postData,
            url: "/Picks/GetTempleteActivityList",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success == true) {
                        if (res.templeteActivityList != null && res.templeteActivityList.length > 0) {
                            disPlayActivityList(res.templeteActivityList);
                        }
                    }
                    else {
                        App.showTips('操作失败，请重试!');
                    }
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试!');
            }
        });
    }

    //展示模板活动
    function disPlayActivityList(activityList) {
        $.each(activityList, function (i, item) {
            //获取并克隆Html代码
            var htmlCode = $("#AppTempleteHtmlCode_" + item.TempleteID).children();
            $(htmlCode).attr("id", "AppTempleteActivity_" + item.ID);
            $(htmlCode).clone().appendTo($(".temp-tree ul"));
            $(htmlCode).attr("id", "AppTempleteActivity_0");

            //模板数据
            var tempActivity = $("#AppTempleteActivity_" + item.ID);
            $(tempActivity).attr("data-tempactid", item.ID).attr("data-rank", item.Rank);
            $(tempActivity).find(".title").attr("data-fontcolor", item.FontColor);
            $(tempActivity).find(".title").attr("data-category", item.TargetPageType);
            $(tempActivity).find(".title").attr("data-type", item.Type);
            $(tempActivity).find(".title").attr("data-categoryid", item.CategoryID);
            $(tempActivity).find(".title").attr("data-categoryname", item.CategoryName);
            $(tempActivity).find(".title").attr("data-subcategoryid", item.SubCategoryID);
            $(tempActivity).find(".title").attr("data-subcategoryname", item.SubCategoryName);
            $(tempActivity).find(".title").attr("data-url", item.Url);
            $(tempActivity).find(".t-name").text(item.Name).css("color", item.FontColor);
            $(tempActivity).find("span.t-more").text(item.NameMore);
            
            //Img
            var objImg = $(tempActivity).find(".t-title img");
            if (objImg != undefined) {
                var xsx = parseInt($(objImg).attr("width") * 2);
                var ysx = parseInt($(objImg).attr("height") * 2);

                if (item.Icon != null && item.Icon != "") {
                    $(objImg).attr("srcvalue", item.Icon)
                    .attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(item.Icon, xsx, ysx, App.PhotoResizeType.Cut));
                } else {
                    $(objImg).hide();
                }
            }
            var objImg1 = $(tempActivity).find(".t-more img");
            if (objImg1 != undefined) {
                var xsx = parseInt($(objImg1).attr("width") * 2);
                var ysx = parseInt($(objImg1).attr("height") * 2);

                if (item.IconMore != null && item.IconMore != "") {
                    $(objImg1).attr("srcvalue", item.IconMore)
                    .attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(item.IconMore, xsx, ysx, App.PhotoResizeType.Cut));
                } else {
                    $(objImg1).hide();
                }
            }
            //More
            if (item.IsDisplayTitle==true) {
                $(tempActivity).find(".tshow").show();
                $(tempActivity).find(".title").attr("data-isdisplaytitle", "true");

            } else {
                $(tempActivity).find(".tshow").hide();
                $(tempActivity).find(".title").attr("data-isdisplaytitle", "false");
            }

            //活动数据
            var objDivs = $(tempActivity).find(".thumb");
            var actItem = item.ActivityInfoList;
            $.each(objDivs, function (j, objDiv) {
                if (actItem[j] != null) {
                    $(objDiv).attr("data-category", actItem[j].TargetPageType)
                             .attr("data-type", actItem[j].Type)
                             .attr("data-id", actItem[j].ActivityID)
                             .attr("data-name", actItem[j].ActivityName)
                             .attr("data-isdisplayname", actItem[j].IsDisplayName == undefined ? "false" : actItem[j].IsDisplayName)
                             .attr("data-isdisplaycontent", actItem[j].IsDisplayContent == undefined ? "false" : actItem[j].IsDisplayContent)
                             .attr("data-url", actItem[j].Url)
                             .attr("data-categoryid", actItem[j].CategoryID)
                             .attr("data-categoryname", actItem[j].CategoryName)
                             .attr("data-subcategoryid", actItem[j].SubCategoryID)
                             .attr("data-subcategoryname", actItem[j].SubCategoryName)
                             .attr("data-content", actItem[j].Content)
                             .attr("data-remark", actItem[j].Remark);

                    //img
                    var xs = parseInt($(objDiv).find('img').attr("data-width"));
                    var ys = parseInt($(objDiv).find('img').attr("data-height"));

                    if (actItem[j].Photo != "") {
                        $(objDiv).find("img").attr("srcvalue", actItem[j].Photo)
                        .attr('src', App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImageByType(actItem[j].Photo, xs, ys, App.PhotoResizeType.Cut));
                    } else {
                        $(objDiv).find("img").attr("srcvalue", "").attr('src', App.ImgBaseURL + App.DefaultSrc);
                    }

                    //subname
                    var emSubName = $(objDiv).find("em");
                    if (emSubName != undefined) {
                        $(emSubName).html(actItem[j].ActivityName);
                    }

                    //subcontent
                    var pSubContent = $(objDiv).find("p");
                    if (pSubContent != undefined) {
                        $(pSubContent).html(actItem[j].Content);
                    }

                    //remark
                    var aRemark = $(objDiv).find(".fc_default");
                    if (aRemark.length>0) {
                        $(aRemark).html(actItem[j].Remark);
                    }

                } else {
                    var xs = parseInt($(objDiv).find('img').attr("data-width"));
                    var ys = parseInt($(objDiv).find('img').attr("data-height"));

                    $(objDiv).find("img").attr("srcvalue", App.DefaultSrc).attr('src', defaultImg);
                }
                                     
            });
        });

        $(".temp-tree").show();
    }


    //删除
    var doPostDelete = function (tempActId, objTarget) {

        if (tempActId == "0")
        {
            if ($(objTarget).siblings().length > 0) {
                $(objTarget).remove();
            } else {
                $(objTarget).remove();
                $(".temp-tree").hide();
            }

            $(".edit-title").hide();
            $(".edit-details").hide();

            return;
        }

        var rqData = {
            tempActId: tempActId
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Picks/RemoveTempleteActivity",
            success: function (res) {
                if (res.success == true) {
                    //
                    if ($(objTarget).siblings().length > 0) {
                        $(objTarget).remove();
                    } else {
                        $(objTarget).remove();
                        $(".temp-tree").hide();
                    }
                    $(".edit-title").hide();
                    $(".edit-details").hide();

                    //getActivityList();
                } else {
                    App.showTips(res.err, 3000);
                }
            },
            error: function (res) {
                App.showTips("操作失败，请重试!");
            }
        });
    }

    //活动一级分类（ST-18、ST-22）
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

    //活动二级分类（ST-19、ST-23）
    var initSubCategoryIDList = function () {

        $("#SubCategoryID").empty();
        $("#SubCategoryID").append("<option value='0'>请选择</option>");
        if ($("#listType").val() == "1" || $("#listType").val() == "2") {
            //获取二级分类列表
            $.ajax({
                type: "POST",
                data: "mallId=" + $("#MallID").val() + "&typeId=" + $("#listType").val()+"&parentId=" + $("#CategoryID").val(),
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


    //获取活动一级分类列表（ST-6、ST-9）
    var initCategoryIDTitleList = function () {

        $("#CategoryIDTitle").empty();
        $("#CategoryIDTitle").append("<option value='0'>请选择</option>");
        if ($("#listTypeTitle").val() == "1" || $("#listTypeTitle").val() == "2" || $("#listTypeTitle").val() == "93" || $("#listTypeTitle").val() == "3") {
            
            $.ajax({
                type: "POST",
                data: "mallId=" + $("#MallID").val() + "&typeId=" + $("#listTypeTitle").val(),
                url: "/Picks/GetCategoryList",
                async: false,
                success: function (res) {
                    if (res.categorys.length > 0) {
                        $("#CategoryIDTitle").empty();
                        $("#CategoryIDTitle").append("<option value='0'>请选择</option>");
                        for (var i = 0; i < res.categorys.length; i++) {
                            $("#CategoryIDTitle").append("<option value='" + res.categorys[i].ID + "'>" + res.categorys[i].Name + "</option>");  //添加一项option
                        }
                    }
                },
                error: function (res) {
                    alert("获取分类列表失败");
                }
            });

            $("#CategoryIDTitle").show();
        }
        else {
            $("#CategoryIDTitle").hide();
        }
    }

    //获取活动二级分类列表（ST-7、ST-10、ST-12）
    var initSubCategoryIDTitleList = function () {
        
        $("#SubCategoryIDTitle").empty();
        $("#SubCategoryIDTitle").append("<option value='0'>请选择</option>");
        if ($("#listTypeTitle").val() == "1" || $("#listTypeTitle").val() == "2") {
            
            $.ajax({
                type: "POST",
                data: "mallId=" + $("#MallID").val() + "&typeId=" + $("#listTypeTitle").val() + "&parentId=" + $("#CategoryIDTitle").val(),
                url: "/Picks/GetSubCategoryList",
                async: false,
                success: function (res) {
                    if (res.categorys.length > 0) {
                        $("#SubCategoryIDTitle").empty();
                        $("#SubCategoryIDTitle").append("<option value='0'>请选择</option>");
                        for (var i = 0; i < res.categorys.length; i++) {
                            $("#SubCategoryIDTitle").append("<option value='" + res.categorys[i].ID + "'>" + res.categorys[i].Name + "</option>");  //添加一项option
                        }
                    }
                },
                error: function (res) {
                    alert("获取二级分类列表失败");
                }
            });

            $("#SubCategoryIDTitle").show();
        }
        else {
            $("#SubCategoryIDTitle").hide();
        }
    }


    //处理表单
    var handleForm = function () {

        //静态模板操作
        $(".thumbnails-list li .temp").hover(function () {
            $(this).parent().addClass("current").siblings("li").removeClass("current");
        }, function () {
            $(this).parent().removeClass("current");
        });

        $(".thumbnails-list li .temp .temp-mask").bind("click", function () {
            var tempId = Number($(this).attr("data-tempid"));
            $("#AppTempleteHtmlCode_" + tempId).children().clone().appendTo($(".temp-tree ul"));
            $(".temp-tree").show();
            $(".edit-title").hide();
            $(".edit-details").hide();
        });

        var editMask = $("<div class=\"editMask\">点击编辑</div>");

        //edit title
        $(".tempItem .title,.tempItem .thumb span").live("mouseover", function () {
            var top = $(this).offset().top;
            $(".edit-title").css({ "position": "relative", "top": top - 460-200 });
            $(editMask).appendTo($(this));
            $(".editMask").css({ "line-height": parseFloat($(this).height()) + "px" })
        });

        $(".tempItem .title,.tempItem .thumb span").live("mouseleave", function () {
            $(this).find(".editMask").remove();
        });

        //标题编辑（ST-1）
        $(".tempItem .title").live("click", function () {
            $(this).parents("li").addClass("current").siblings().removeClass("current");
            $(this).find(".editMask").remove();

            //Title Edit
            var item = $(".temp-tree li.current").find(".title");
            var objTitle = $(item).find(".t-name");
            $("#Name").val($(objTitle).text());
            $("#NameMore").val($(item).find(".t-more").text());
            $("#FontColor").val($(item).attr("data-fontcolor"));
            $("#Rank").val($(item).parents("li").attr("data-rank"));

            var hasMore = $(item).attr("data-isdisplaytitle");
            if (hasMore == "true" || hasMore == "True") {
                $("#IsDisplayTitle").val("true");
            }
            else {
                $("#IsDisplayTitle").val("false");
            }

            //
            $("#listTypeTitle").val($(item).attr("data-type"));

            $("#CategoryTitle").find("option[value='" + $(item).attr("data-category") + "']").attr("selected", "selected");

            //设置列表分类（ST-16）
            setvalueByCategoryTitle($("#CategoryTitle").val(), item);


            //initCategoryIDTitleList();//二级（活动一级分类）
            //原有模板的html中缺少categoryid
            if ($(item).attr("data-categoryid") != undefined && $(item).attr("data-categoryid")!=0) {
                $("#CategoryIDTitle").val($(item).attr("data-categoryid"));
                $("#CategoryNameTitle").val($(item).attr("data-categoryname"));
            }

            //initSubCategoryIDTitleList();//三级（活动二级分类）
            //原有模板的html中缺少categoryid
            if ($(item).attr("data-subcategoryid") != undefined && $(item).attr("data-subcategoryid") != 0) {
                $("#SubCategoryIDTitle").val($(item).attr("data-subcategoryid"));
                $("#SubCategoryNameTitle").val($(item).attr("data-subcategoryname"));
            }


            $(".edit-title").show();
            $(".edit-details").hide();
        });

        //标题编辑(ST-13)
        $("#title-btnSave").live("click", function () {
            //判空验证
            var cate = $("#CategoryTitle").val();
            if (cate == 1) {
                if ($("#listTypeTitle").val() == 0 || $("#listTypeTitle").val()==null) {
                    alert("类别为列表时，必须选择一个列表类型");
                    return false;
                }
            }
            else if (cate == 3) {
                if (!$("#urlTitle").val()) {
                    alert("类别为链接时，必须填写URL");
                    return false;
                }
                else if (!Tools.isURL($("#urlTitle").val())) {
                    alert('URL填写错误！');
                    return false;
                }
            }

            var item=$(".temp-tree li.current");

            if ($("#FontColor").val() != null || $("#FontColor").val() != "") {
                $(item).find(".title").attr("data-fontcolor", $("#FontColor").val());
                $(item).find(".t-name").css("color", $("#FontColor").val());
            }
            $(item).find(".t-name").text($("#Name").val());
            $(item).find("span.t-more").text($("#NameMore").val());
            $(item).attr("data-rank", $("#Rank").val());

            //var hasMore = $(item).find(".t-more");
            var hasMore = $("#IsDisplayTitle").val();
            if (hasMore == "true" || hasMore == "True") {
                $(item).find(".title").attr("data-isdisplaytitle", "true");
            }
            else {
                $(item).find(".title").attr("data-isdisplaytitle", "false");
            }
            $(item).find(".title").attr('data-category', $("#CategoryTitle").val());
            $(item).find(".title").attr('data-categoryid', $("#CategoryIDTitle").val());
            $(item).find(".title").attr('data-categoryname', $("#CategoryIDTitle").find("option:selected").text());
            $(item).find(".title").attr('data-subcategoryid', $("#SubCategoryIDTitle").val());
            $(item).find(".title").attr('data-subcategoryname', $("#SubCategoryIDTitle").find("option:selected").text());

            $(item).attr('data-category', $("#Category").val());

            if (cate == 3) {
                $(item).find(".title").attr('data-type', 90);
                $(item).find(".title").attr('data-id', 0);
                $(item).find(".title").attr('data-url', $("#urlTitle").val());
            }
            else if(cate==1){
                $(item).find(".title").attr('data-type', $("#listTypeTitle").val());
            }

            $(".edit-title").hide();
        });


        //edit details(ST-15)
        $(".tempItem .thumb span").live("click", function () {
            var top = $(this).offset().top;
            $(".edit-details").css({ "position": "relative", "top": top - 460-200 });

            $(this).parents("li").addClass("current").siblings().removeClass("current");
            $(this).parent().addClass("current").siblings().removeClass("current");

            var item = $(".temp-tree li.current").find(".thumb.current");

            $("#Category").find("option[value='" + $(item).attr("data-category") + "']").attr("selected", "selected");
            //设置列表分类（ST-16）
            setvalueByCategory($("#Category").val(), item);

            //子标题
            $("#SubName").val($(item).attr("data-name"));
            //子内容
            $("#SubContent").val($(item).attr("data-content"));

            //图片比例计算
            var xs = parseInt(item.find('img').attr("data-width"));
            var ys = parseInt(item.find('img').attr("data-height"));
            
            var tid = $(this).parents("li").attr("data-tempid");
            //备注
            $("#Remark").val($(item).attr("data-remark"));
            $("#divRemark").hide();
            if (tid == 22) {
                $("#divRemark").show();
            }

            var strBalance;
            if (tid == "7" || tid == "5" || tid == "14") {
                //strBalance = xs + ":" + "*";
                console.log(tid);
                if (tid == "7") {//模幅
                    strBalance = MpTools.getUploadPhotoTips(2, xs, ys, 4, false, 750, 300);
                }
                else if (tid == "5") {//团购
                    strBalance = MpTools.getUploadPhotoTips(2, xs, ys, 4, false, 250, 150);
                }
                else if (tid == "14") {//特卖
                    strBalance = MpTools.getUploadPhotoTips(2, xs, ys, 4, false, 375, 200);
                }
            } else {
                //strBalance = xs + ":" + ys;
                if (tid == "3" && ys==463) {//美食463高改为464，单数怕C端模糊
                    ys = 464;
                }
                strBalance = MpTools.getUploadPhotoTips(1, xs, ys, 4, false);
                if (tid == "3" && xs == 66 && ys == 66) {
                    strBalance = "请上传宽、高比例为 1:1 ，大小在 XM 以内的图片。建议尺寸66PX*66PX。<br>仅支持png/jpg/jpeg格式，RGB模式。";
                }
            }
            
            //$("#emBalance").html(strBalance);
            $("#spanTips_Balance").html(strBalance);

            $(".edit-title").hide();
            $(".edit-details").show();

        });

        //子标题编辑(ST-27)
        $("#btnSubName").click(function () {
            var item = $(".temp-tree li.current").find(".thumb.current");

            //Name
            var emSubName = $(item).find("em");
            var subName = $("#SubName").val();
            if (emSubName.length>0) {
                $(emSubName).html(subName);
                $(item).attr("data-name", subName).attr("data-isdisplayname", "true");
            }
            else {
                $(item).attr("data-name", subName).attr("data-isdisplayname", "false");
            }
            //Content
            var pSubContent = $(item).find("p");
            var subContent = $("#SubContent").val();
            if (pSubContent.length > 0) {
                $(pSubContent).html(subContent);
                $(item).attr("data-content", subContent).attr("data-isdisplaycontent", "true");
            }
            else {
                $(item).attr("data-content", subContent).attr("data-isdisplaycontent", "false");
            }

            //Remark
            var aRemark = $(item).find(".fc_default");
            if (aRemark.length>0) {
                var remark = $("#Remark").val();
                $(aRemark).html(remark);
                $(item).attr("data-remark", remark);
            }


            //判空验证
            var cate = $("#Category").val();
            if (cate == 1)
            {
                if ($("#listType").val() == 0)
                {
                    alert("类别为列表时，必须选择一个列表类型");
                    return false;
                }
            }
            else if (cate == 2)
            {
                if ($(item).attr('data-id')==0)
                {
                    alert("类别为详情时，必须选择详情");
                    return false;
                }
            }
            else if(cate==3)
            {
                if (!$("#url").val())
                {
                    alert("类别为链接时，必须填写URL");
                    return false;
                }
                else if (!Tools.isURL($("#url").val()))
                {
                    alert('URL填写错误！');
                    return false;
                }
            }
            else if (cate == 4)
            {
                if ($("#listType_Link").val() == 0)
                {
                    alert("类别为系统功能时，必须选择一个功能");
                    return false;
                }
            }


            $(item).attr('data-category', $("#Category").val());
            if ($("#Category").val() == 4) {
                $(item).attr('data-type', $("#listType_Link").val()); 
            }
            else if ($("#Category").val() == 3)
            {
                $(item).attr('data-type', 90);
                $(item).attr('data-id', 0);
                var url = $("#url").val();
                $(item).attr('data-url', url);
            }
            else if ($("#Category").val() == 2)
            { }
            else {
                $(item).attr('data-type', $("#listType").val());
            }
            $(item).attr('data-categoryid', $("#CategoryID").val());
            $(item).attr('data-categoryname', $("#CategoryID").find("option:selected").text());
            $(item).attr('data-subcategoryid', $("#SubCategoryID").val());
            $(item).attr('data-subcategoryname', $("#SubCategoryID").find("option:selected").text());


            //item.attr('data-type', '90').attr('data-id', 0).attr('data-name', title).attr('data-url', url).attr('data-content', content);
            
            $(".edit-details").hide();
        });



        //活动保存
        $(".temp-tree li .save").live("click", function () {
            $(this).parents("li").addClass("current").siblings("li").removeClass("current");
            
            postData();//提交数据
            
            $(".edit-title").hide();
            $(".edit-details").hide();
        });

        //活动删除
        $(".temp-tree li .delete").live("click", function () {
            $('#divConfirm').modal('show');

            var objTarget = $(this).parents("li");

            $("#btnConfirm").unbind("click").bind("click", function () {
                doPostDelete($(objTarget).attr("data-tempactid"), objTarget);
            });
        });

        //IsDisplayTitle
        $("#IsDisplayTitle").change(function () {
            var hasMore = $(this).val();
            var item = $(".temp-tree li.current").find(".title");
            //var spanMore = $(item).find(".t-more");
            var icon = $(item).find("img");

            if (hasMore == "true" || hasMore == "True") {
                //$("#editPanelTitle").show();
                //$("#editPanelTitleCategory").show();
                $(item).find(".tshow").show();
                $(item).attr("data-isdisplaytitle", "true");

                //图标
                //if (icon.length > 0) {
                //    $("#editPanelTitleIcon").show();
                //} else {
                //    $("#editPanelTitleIcon").hide();
                //}
            }
            else {
                //$("#editPanelTitle").show();
                //$("#editPanelTitleCategory").hide();

                $(item).find(".tshow").hide();
                $(item).attr("data-isdisplaytitle", "false");

                //图标
                //if (icon.length > 0) {
                //    $("#editPanelTitleIcon").show(); 
                //} else {
                //    $("#editPanelTitleIcon").hide();
                //}
            }
        });


        //取色控件
        $('#FontColor').colorpicker({
            format: 'hex'
        });


        //Category（ST-20）
        $("#Category").change(function () {
            getCategory();
        });

        //ListType(ST-21)
        $("#listType").change(function () {
            getListType();
        });

        $("#listType_Link").change(function () {
            getListType_Link();
        });

        //CategoryID(ST-24)
        $("#CategoryID").change(function () {
            getCategoryID();
        });

        //SubCategoryID(ST-26)
        $("#SubCategoryID").change(function () {
            getSubCategoryID();
        });


        //Category Title(ST-2)
        $("#CategoryTitle").change(function () {
            getCategoryTitle();
        });

        //活动列表（ST-8）
        $("#listTypeTitle").change(function () {
            getListTypeTitle();
        });

        //活动一级分类（ST-11）
        $("#CategoryIDTitle").change(function () {
            getCategoryIDTitle();
        });

        $("#SubCategoryIDTitle").change(function () {
            getSubCategoryIDTitle();
        });


        //搜索活动
        $("#btnSearch").click(function () {
            searchData();
        });


        //业务逻辑部分-展示活动
        getActivityList();


        $('#btnRemoveTitle').click(function () {
            var item = $(".temp-tree li.current");
            item.find(".t-title img").attr("src", $("#defalultLogo").val());
            item.find(".t-title img").hide();
        });
        $('#btnRemoveMore').click(function () {
            var item = $(".temp-tree li.current");
            item.find(".t-more img").attr("src", $("#defalultLogo").val());
            item.find(".t-more img").hide();
        });
    }

    return {
        init: function (list) {
            handleUploadify();
            handleForm();

            window.searchData = searchData;
            window.choose = choose;

            window.bindHTMLPage = bindHTMLPage;
            window.saveHTMLPick = saveHTMLPick;
            window.delHTMLPhoto = delHTMLPhoto;

            window.getCategory = getCategory;
        }
    };
}();