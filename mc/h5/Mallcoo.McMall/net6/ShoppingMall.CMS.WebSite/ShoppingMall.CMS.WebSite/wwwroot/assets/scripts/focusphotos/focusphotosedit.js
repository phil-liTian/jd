var Edit = function () {
    var form = $('#formInfo');
    var index = 0;
    var folder = "mc";

    //提交数据
    var postData = function () {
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
            photo.Rank = $div.find('h4').attr('data-rank');
            photo.OfflineTime = $div.find('h4').attr('data-OfflineTime');


            //列表需要上传图片 详情需要选活动
            if (photo.TargetPageType == "1") {//list
                if (photo.Photo != undefined && photo.Photo != '') {
                    list.push(photo);
                }
                photo.CategoryID = $div.find('h4').attr('data-categoryid');
            }
            else if (photo.TargetPageType == "2") {//detail
                if (photo.ActivityID != undefined && photo.ActivityID != '0') {
                    list.push(photo);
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
        formJson.FocusPhotosType = type;
        $.ajax({
            type: "POST",
            data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/Template/DoFocusPhotosEdit",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    App.showTips(res.success ? "操作成功！" : res.err);
                    location.reload();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    var changeOfflineTime = function () {
        $div = $('#pickslist > div').eq(index);
        $div.find('h4').attr('data-OfflineTime', $('#OfflineTime').val());
    }

    //搜索活动
    var searchData = function (pageIndex) {

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            shopID: 0,
            type: $("#type").val(),
            keyword: $("#keyword").val(),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Template/ActivityListView",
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
        content = content.replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ").replace("+", " ");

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
        var item = $('#pickslist > div').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(pic, 300, 200));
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
        $("#Rank").val(item.find('h4').attr("data-rank")).unbind('keyup').bind('keyup', function (event) {
            item.find('h4').attr("data-rank", $(this).val());
        });

        $('#OfflineTime').val(item.find('h4').attr("data-offlinetime"));

        setvalueByCategory($("#Category").val(), item);

        $('#title').val(item.find('h4').html()).unbind('keyup').bind('keyup', function (event) {
            item.find('h4').html($(this).val());
        });
    }

    //删除
    var delPhoto = function (obj) {
        var curIndex = $('#pickslist > div').index($(obj).parent().parent());

        var item = $('#pickslist > div').eq(curIndex);
        //2015-04图片上传地址整合
        //item.find('img').attr('src', "https://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue","");
        item.find('img').attr('src', App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", "");

        item.find('h4').html("活动名称").attr('data-needlogin', "False").attr('data-rank', "0").attr('data-category', "1").attr('data-type', "1").attr('data-id', "0")
            .attr('data-url', "").attr('data-startTime', "").attr('data-endTime', "").attr('data-content', "");

    }

    //处理上传
    var handleUploadify = function () {
        if (type == 3) {
            serchPageInitImage();
            return;
        }

        App.uploadifive("photoUploadify", "上传", 56, 25, "", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var item = $('#pickslist > div').eq(index);
                    //搜索页上传图片严格按照尺寸来
                    if (type == 3) {
                        var img = new Image();
                        img.src = resJSON.fullPath;

                        if (img.complete) {
                            if (img.width != 686 || img.height != 220) {
                                App.showTips("尺寸错误，图片尺寸限制：686*220", 99999)
                                return;
                            }
                        } else {
                            img.onload = function () {
                                if (img.width != 686 || img.height != 220) {
                                    img.onload = null;
                                    App.showTips("尺寸错误，图片尺寸限制：686*220", 99999)
                                    return;
                                }
                                item.find('img').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
                                item.find('img').attr("srcvalue", folder + "/" + resJSON.filePath);
                                img.onload = null;
                            }
                            return;
                        }

                    } else if (type == 1) {
                        var img = new Image();
                        img.src = resJSON.fullPath;
                        if (img.complete) {
                            if (img.width != 750 || img.height != 440) {
                                App.showTips("尺寸错误，图片尺寸限制：750*440", 99999)
                                return;
                            }
                        } else {
                            img.onload = function () {
                                if (img.width != 750 || img.height != 440) {
                                    img.onload = null;
                                    App.showTips("尺寸错误，图片尺寸限制：750*440", 99999)
                                    return;
                                }
                                item.find('img').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
                                item.find('img').attr("srcvalue", folder + "/" + resJSON.filePath);
                                img.onload = null;
                            }
                            return;
                        }
                    }
                    item.find('img').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
                    item.find('img').attr("srcvalue", folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("photoUploadify2", "上传", 56, 25, "", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    if (type == 3) {
                        var img = new Image();
                        img.src = resJSON.fullPath;

                        if (img.complete) {
                            if (img.width != 686 || img.height != 220) {
                                App.showTips("尺寸错误，图片尺寸限制：686*220", 99999)
                                return;
                            }
                        } else {
                            img.onload = function () {
                                if (img.width != 686 || img.height != 220) {
                                    img.onload = null;
                                    App.showTips("尺寸错误，图片尺寸限制：686*220", 99999)
                                    return;
                                }
                                $('#Img2').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
                                $('#Img2').attr("srcvalue", folder + "/" + resJSON.filePath);
                                img.onload = null;
                            }
                            return;
                        }
                    }
                    //var item = $('#pickslist > div').eq(index);
                    $('#Img2').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
                    $('#Img2').attr("srcvalue", folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //web 页面首页轮换图片
        App.uploadifive("photoWebUploadify", "上传", 56, 25, "", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var item = $('#pickslist > div').eq(index);
                    $('#ImgWeb').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
                    $('#ImgWeb').attr("srcvalue", folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


    }

    var serchPageInitImage = function () {
        var width = 686;
        var height = 220;
        imageModule.init("photoUploadify", width, height, function (resJSON) {
            var item = $('#pickslist > div').eq(index);
            item.find('img').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
            item.find('img').attr("srcvalue", folder + "/" + resJSON.filePath);

            item.find('img').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
            item.find('img').attr("srcvalue", folder + "/" + resJSON.filePath);
        })
        imageModule.init("photoUploadify2", width, height, function (resJSON) {
            $('#Img2').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
            $('#Img2').attr("srcvalue", folder + "/" + resJSON.filePath);
        })

        imageModule.init("photoWebUploadify", 813, 360, function (resJSON) {
            $('#ImgWeb').attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 300, 200));
            $('#ImgWeb').attr("srcvalue", folder + "/" + resJSON.filePath);
        })
    }

    //删除Html页面
    var delHTMLPhoto = function (obj) {
        $("#title2").val("");
        //2015-04图片上传地址整合
        $("#Img2").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Img2").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");

        $("#url").val("");
        $("#startDate").val("");
        $("#endDate").val("");
        $("#content").val("");

        var item = $('#pickslist > div').eq(index);
        //2015-04图片上传地址整合
        item.find('img').attr('src', App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");

        item.find('h4').html("活动名称").attr('data-type', "").attr('data-id', "").attr('data-url', "").attr('data-startTime', "").attr('data-endTime', "").attr('data-content', "");
    }

    //绑定HTML页面
    var bindHTMLPage = function () {
        $("#htmlModal").modal("show");

        var item = $('#pickslist > div').eq(index);
        var title = item.find('h4').html();
        if (title != "活动名称") {
            $("#title2").val(title);
            var pic = item.find('img').attr('srcvalue');
            $("#Img2").attr("srcvalue", pic);
            if (pic != "") {
                $("#Img2").attr('src', App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(pic, 300, 200));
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

        var startDate = $("#startDate").val();
        var endDate = $("#endDate").val();
        var content = $("#content").val();

        var item = $('#pickslist > div').eq(index);
        item.find('img').attr('src', App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(pic, 300, 200));
        item.find('img').attr('srcvalue', pic);
        item.find('h4').html(title).attr('data-type', '90').attr('data-id', 0).attr('data-url', url).attr('data-startTime', startDate).attr('data-endTime', endDate).attr('data-content', content);;
        $("#title").val(title);


        $("#htmlModal").modal('hide');
    }



    //绑定Web页面  fl
    var bindWebPage = function () {
        $("#webModal").modal("show");

        var item = $('#pickslist > div').eq(index);
        var title = item.find('h4').html();
        $("#titleWeb").val(title);

        var picWeb = item.find('input[name="hidWebImg"]').val();
        if (picWeb != "") {
            $("#ImgWeb").attr("srcvalue", picWeb);
            $("#ImgWeb").attr('src', App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(picWeb, 300, 200));
        }
        else {
            //2015-04图片上传地址整合
            $("#ImgWeb").attr('src', App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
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
        //2015-04图片上传地址整合
        $("#ImgWeb").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
    }



    //选择跳转目标也类型相关操作
    //获取当前选中category
    var getCategory = function () {
        var item = $('#pickslist > div').eq(index);
        var category = $("#Category").val();
        item.find("h4").attr('data-category', category);
        setvalueByCategory(category, undefined);
    }

    //getNeedLogin
    var getNeedLogin = function () {
        var item = $('#pickslist > div').eq(index);
        var needlogin = $("#NeedLogin").val();
        item.find("h4").attr('data-needlogin', needlogin);
    }

    //点击编辑设置信息
    var setvalueByCategory = function (category, item) {
        if (category == "1") {
            $("#CategoryID").show();
            $("#spDetail").hide();
            $("#listType").show();
            if (item != undefined) {
                setListType(item.find("h4").attr('data-type'));
                setCategoryID(item.find("h4").attr('data-categoryid'));
            }
        }
        else {
            $("#CategoryID").hide();
            $("#spDetail").show();
            $("#listType").hide();
            //if (category == "2") {
            //    $("#spDetail").find("a").attr("href", "#activityModal");
            //}
            //else {
            //    $("#spDetail").find("a").attr("href", "#htmlModal");
            //}
        }
    }

    var setListType = function (listType) {
        $("#listType").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    var setCategoryID = function (listType) {
        $("#CategoryID").find("option[value='" + listType + "']").attr("selected", "selected");
    }

    var getListType = function () {
        var item = $('#pickslist > div').eq(index);
        item.find("h4").attr('data-type', $("#listType").val());
    }

    var getCategoryID = function () {
        var item = $('#pickslist > div').eq(index);
        item.find("h4").attr('data-categoryid', $("#CategoryID").val());
    }
    //弹出选择框
    var modalChoose = function () {
        var category = $("#Category").val();
        if (category == "2") {
            $('#activityModal').modal('show');
        }
        else if (category == "3") {
            bindHTMLPage();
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
            orientation: "right",
            autoclose: true,
            language: 'zh-CN',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        edit();


        $("#Category").change(function () {
            getCategory();
        });

        $("#listType").change(function () {
            getListType();
        });

        $("#CategoryID").change(function () {
            getCategoryID();
        });

        $("#NeedLogin").change(function () {
            getNeedLogin();
        });

        $('#Rank').bind("blur", function () {
            var obj = this;
            //纠正当前录入的值
            if (obj.value.trim() != "" && !isNaN(obj.value)) {
                obj.value = parseInt(obj.value);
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
            window.changeOfflineTime = changeOfflineTime;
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
            window.modalChoose = modalChoose;
        }
    };

}();