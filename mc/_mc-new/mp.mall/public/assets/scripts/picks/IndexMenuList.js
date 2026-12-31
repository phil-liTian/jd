var Edit = function () {
    var form = $('#formInfo');
    //var folder = "mc";
    var flag = true;
    var itemDom = $('#index-nav-alert-2');
    var dom = "";
    var form1 = $('#formSecret1');

    var postData = function () {

        var list = [];
        for (var i = 0; i < $('#menuItemList > li').length; i++) {
            $div = $('#menuItemList > li').eq(i);

            var menuItem = {};
            menuItem.Photo = $div.attr('data-photo');
            menuItem.Name = $div.find('div[id="MenuItemNameR"]').html();
            menuItem.TargetPageType = $div.attr('data-targetpagetype') != null ? $div.attr('data-targetpagetype') : 0;
            menuItem.Type = $div.attr('data-type') == "" ? 90 : $div.attr('data-type');
            menuItem.CategoryID = $div.attr('data-categoryid') != "null" ? $div.attr('data-categoryid') : 0;
            menuItem.CategoryName = $div.attr('data-categoryname');
            menuItem.SubCategoryID = $div.attr('data-subcategoryid') != "" ? $div.attr('data-subcategoryid') : 0;
            menuItem.SubCategoryName = $div.attr('data-subcategoryname');
            menuItem.ActivityID = $div.attr('data-activityid') != null ? $div.attr('data-activityid') : 0;
            menuItem.ActivityName = $div.attr('data-activityname');
            menuItem.Url = $div.attr('data-url');

            list.push(menuItem);
        }

        var formJson = form.serializeObject();
        formJson.MenuItemList = list;

        $.ajax({
            type: "POST",
            data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/Picks/IndexMenuDoEdit",
            success: function (res) {

                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 2000, function () {
                        if (res.success) {
                            location.reload();
                        }
                    });

                }
            },
            error: function (res) {

                App.showTips('操作失败，请重试！');
            }
        });
    }

    // 顶部新建的按钮弹窗并初始化数据
    $("#index-nav-add").click(function () {
        var menuCount = $('#menuItemList > li').length;
        if (menuCount < 10) {//提示后弹出新增modal
            App.showTips("模板包含10个按钮，您已设置" + menuCount + "个按钮", 2000, function () {
                showAddModal();
            });
        } else {//限制不能新增
            App.showTips("操作已取消，模板包含10个按钮，您已全部设置");
            return;
        }

        ////新建菜单提示
        //var tips = $("#addMenuTips").val();
        //if ($("#canAddMenu").val() == "False") {//限制不能新增
        //    if (tips != "") {
        //        App.showTips(tips);
        //    }
        //    return;
        //}
        //else if (tips != "") {//提示后弹出新增modal
        //    App.showTips(tips, 2000, function () {
        //        showAddModal();
        //    });
        //}
        //else {//不提示直接弹出新增modal
        //    showAddModal();
        //}
    });

    var showAddModal = function () {
        flag = true;
        $('#index-nav-alert-2').modal('show');
        // $('#index-nav-alert-2').modal('show').on("shown.bs.modal", function () {
        $("#index-nav-alert-2").attr("data-newdit", "new");
        $("#index-nav-alert-2 .modal-body").find("p").eq(0).find("img").attr("src", App.ImgBaseURL + App.DefaultSrc);
        $("#index-nav-alert-2 .modal-body").find("input[type=\"text\"]").eq(0).val(name);

        $("#TargetPageType").val("");
        $("#ActivityType").val("");
        $("#ActivityTypeDetail").val("");
        $("#MenuItemURL").val("");

        $("#TypeList").attr("style", "display:none");
        $("#TypeList_Link").attr("style", "display:none");
        $("#TypeDetail").attr("style", "display:none");
        $("#TypeWeb").attr("style", "display:none");
        // });
    }

    //修改方法
    $(".index-nav-mod-addbtn").off("click").click(function () {
        if (form1.validate().form()) {
            var img = $('#photoimg').attr("srcvalue");
            var imgDis = $('#photoimg').attr("src");
            var name = $("#index-nav-alert-2 .modal-body").find("input[type=\"text\"]").eq(0).val();
            //目标类型
            var targetPageType = $('#TargetPageType').val();
            var targetPageTypeName = $("#TargetPageType option:selected").html();
            //列表类别
            var activityType = $('#ActivityType').val() != "" ? $('#ActivityType').val() : 0;
            activityTypeName = $('#ActivityType option:selected').html();

            //详情
            var activityDisplayNameID = $('#ActivityDisplayNameID').val();
            var activityDisplayName = $('#ActivityDisplayName').val();

            //列表-类别一级目录
            var categoryID = $("#listType1").val() ? $("#listType1").val() : 0;
            var categoryName = "";
            if (categoryID != 0) {
                categoryName = $('#listType1 option:selected').html();
            }

            //列表-类别-二级目录
            var subCategoryID = $("#listType2").val() ? $("#listType2").val() : 0;
            var subCategoryName = "";
            if (subCategoryID != 0) {
                subCategoryName = $('#listType2 option:selected').html();
            }

            //外部链接url
            var menuItemURL = $('#MenuItemURL').val();



            menuitem.Url = menuItemURL;
            menuitem.Photo = img;
            menuitem.Name = name;
            menuitem.TargetPageType = targetPageType;
            menuitem.ActivityName = activityDisplayName;
            menuitem.ActivityID = activityDisplayNameID ? activityDisplayNameID : 0;


            var displayName = targetPageTypeName;
            if (targetPageType == 1) {//列表

                if (activityType == 0) {
                    alert("类别为列表时，必须选择一级目录");
                    return false;
                }
                displayName = targetPageTypeName + "-" + activityTypeName;
                menuitem.type = activityType;
                menuitem.ActivityName = "";
                menuitem.ActivityID = 0;
                menuitem.CategoryID = categoryID;
                menuitem.CategoryName = categoryName;
                if (subCategoryID != 0) {
                    menuitem.SubCategoryID = subCategoryID;
                    menuitem.SubCategoryName = subCategoryName;
                } else {
                    menuitem.SubCategoryID = 0;
                    menuitem.SubCategoryName = "";
                }

            }
                //系统功能
            else if (targetPageType == 4) {
                activityType = $('#ActivityType_Link').val() != "" ? $('#ActivityType_Link').val() : 0;
                activityTypeName = $('#ActivityType_Link option:selected').html();
                displayName = targetPageTypeName + "-" + activityTypeName;
                if (activityType == 0) {
                    alert("类别为系统功能时，必须选择一个功能");
                    return false;
                }

                //menuItemURL = getUrlByLink(activityType);
                menuitem.type = activityType;
                menuitem.ActivityName = "";
                menuitem.ActivityID = 0;
                menuitem.CategoryID = 0;
                menuitem.CategoryName = "";
                menuitem.SubCategoryID = 0;
                menuitem.SubCategoryName = "";
            }
                //详情
            else if (targetPageType == 2) {
                if (!menuitem.ActivityName) {
                    alert("类别为详情时，必须选择详情");
                    return false;
                }
                displayName = targetPageTypeName + "-" + menuitem.ActivityName;
                //menuitem.ActivityName = $("#ActivityDisplayName").val();
                //menuitem.type = 0;
                //if (targetPageType == 4) {
                //    menuitem.type = $("#ActivityType_Link").val();
                //}
                //else {
                //    menuitem.type = ((menuitem.type == "null" || menuitem.type == 0) ?
                //        ($("#ActivityType").val() == "" ? 90 : $("#ActivityType").val()) : menuitem.CategoryID);
                //}
            }
                //外部链接
            else if (targetPageType == 3) {
                menuitem.type = 0;
                menuitem.ActivityName = "";
                menuitem.CategoryID = 0;
                menuitem.CategoryName = "";
                menuitem.SubCategoryID = 0;
                menuitem.SubCategoryName = "";
                menuitem.ActivityID = 0;
                if (menuItemURL == null || menuItemURL == "") {
                    alert("类别为链接时，必须填写URL");
                    return false;
                } else {
                    if (!Tools.isURL(menuItemURL)) {
                        alert('URL填写错误！');
                        return false;
                    }
                    //判断输入的url地址是否存在http//$(".selector").find("option:selected").text();
                    if (menuItemURL.indexOf("http://") != 0 && menuItemURL.indexOf("https://") != 0 && menuItemURL.indexOf("ftp://") != 0 && menuItemURL.indexOf("mallcooapp://") != 0) {
                        menuItemURL = "http://" + menuItemURL;
                    }
                }
            }

            if (flag == false) {
                dom.attr("data-photo", img);
                dom.attr("data-targetpagetype", menuitem.TargetPageType);
                dom.attr("data-type", menuitem.type);
                dom.attr("data-activityname", menuitem.ActivityName);
                dom.attr("data-activityid", menuitem.ActivityID);
                dom.attr("data-categoryid", menuitem.CategoryID);
                dom.attr("data-categoryname", menuitem.CategoryName);
                dom.attr("data-subcategoryid", menuitem.SubCategoryID);
                dom.attr("data-subcategoryname", menuitem.SubCategoryName);
                dom.attr("data-url", menuItemURL);
                dom.find("#MenuItemNameR").html(menuitem.Name);
                dom.find("#DisplayName").html(displayName);
                dom.find("img").attr("src", imgDis);
            }
            else {
                var text = "<li class=\"dd-item row\" data-photo=\"" + menuitem.Photo + "\" data-targetpagetype=\"" + menuitem.TargetPageType + "\" data-type=\"" + menuitem.type +
            "\" data-categoryid=\"" + menuitem.CategoryID + "\" data-activityid='" + menuitem.ActivityID + "' data-activityname=\"" + menuitem.ActivityName + "\" data-categoryname=\"" + menuitem.CategoryName + "\" data-subcategoryid=\"" + menuitem.SubCategoryID + "\" data-subcategoryname=\"" + menuitem.SubCategoryName + "\" data-url=\"" + menuItemURL + "\"data-name=\"" + menuitem.Name
            + "\"><div class=\"dd-handle col-md-1\"><i class=\"icon-move\"></i></div><div class=\"col-md-2\"><img src=\"" + imgDis + "\" width=\"97px\"></div><div class=\"col-md-3\" id=\"MenuItemNameR\">" + menuitem.Name
            + "</div><div class=\"col-md-3\" id=\"DisplayName\">" + displayName + "</div><div class=\"col-md-3\"><a class=\"btn btn-xs green index-nav-edit\"><i class=\"icon-edit\"></i>&nbsp;修改</a>&nbsp;<a class=\"index-nav-delete btn btn-xs red\" href=\"javascript:;\"><i class=\"icon-remove\"></i>&nbsp;删除</a></div></li>";
                $(".index-nav-oli ol").append(text);
            }

            $('#index-nav-alert-2').modal('hide');
            clearFrom1();
        }
    });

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
                    $('#list').html('<p class="text-center">暂无数据!</p>');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#list').html('<p class="text-center">搜索失败，请重试!</p>');
            }
        });
    }

    //目录相关数据
    var menuitem = {
        CategoryID: 0,
        CategoryName: "",
        SubCategoryID: 0,
        SubCategoryName: "",
        ActivityID: 0,
        ActivityName: "",
        Url: "",
        type: 0,
        Photo: "",
        Name: "",
        TargetPageType: 0,
    }

    var choose = function (id, title, pic, url, startTime, endTime, content, CategoryID, CategoryName, SubCategoryID, SubCategoryName) {
        if (!CategoryID) {
            CategoryID = 0;
        }
        if (!SubCategoryID) {
            SubCategoryID = 0;
        }

        itemDom.find('#ActivityDisplayName').val(title);
        itemDom.find('#ActivityDisplayNameID').val(id);
        itemDom.find('#ActivityDisplayName').attr('style', "display:inline");
        //itemDom.find('#photoimg').attr('src', App.ImgBaseURL + "/" + App.img_folder  + "/" + App.getNewImage(pic, 300, 200));
        //itemDom.find('#photoimg').attr('srcvalue', pic);
        itemDom.find('#MenuItemURL').val(url);

        menuitem.ActivityID = id;
        menuitem.ActivityName = title;
        menuitem.CategoryID = CategoryID;
        menuitem.CategoryName = CategoryName;
        menuitem.SubCategoryID = SubCategoryID;
        menuitem.SubCategoryName = SubCategoryName;
        menuitem.type = $("#type").val();

        $('#activityModal').modal('hide');
        $('#index-nav-alert-2').modal('show');
    }

    $("#TargetPageType").change(function () {

        $("#TypeList").attr("style", "display:none");
        $("#TypeList_Link").attr("style", "display:none");
        $("#TypeDetail").attr("style", "display:none");
        $("#TypeWeb").attr("style", "display:none");
        $("#ActivityTypeDetailDiv").attr("style", "display:none");

        var targetPageType = $("#TargetPageType").val();
        if (targetPageType == 1) {
            $("#TypeList").attr("style", "display:inline");
            $("#TypeList_Link").attr("style", "display:none");
            $("#TypeDetail").attr("style", "display:none");
            $("#TypeWeb").attr("style", "display:none");
            $("#ActivityTypeDetailDiv").attr("style", "display:none");
        }
        if (targetPageType == 2) {
            $("#TypeList").attr("style", "display:none");
            $("#TypeList_Link").attr("style", "display:none");
            $("#TypeDetail").attr("style", "display:inline");
            $("#TypeWeb").attr("style", "display:none");
        }
        if (targetPageType == 3) {
            $("#TypeList").attr("style", "display:none");
            $("#TypeList_Link").attr("style", "display:none");
            $("#TypeDetail").attr("style", "display:none");
            $("#TypeWeb").attr("style", "display:inline");
        }
        if (targetPageType == 4) {
            $("#TypeList").attr("style", "display:none");
            $("#TypeList_Link").attr("style", "display:inline");
            $("#TypeDetail").attr("style", "display:none");
            $("#TypeWeb").attr("style", "display:none");
        }

        $("#ActivityType").val("");
        $("#ActivityTypeDetailDiv").val("");
        $('#MenuItemURL').val("");
    });

    $("#ActivityType").change(function () {
        var activityType = $("#ActivityType").val();
        $("#ActivityTypeDetailDiv").attr("style", "display:none");
        if (activityType == 1) {
            $("#ActivityTypeDetailDiv").attr("style", "display:inline");
        }
        if (activityType == 2) {
            $("#ActivityTypeDetailDiv").attr("style", "display:inline");
        }
        if (activityType == 3) {
            $("#ActivityTypeDetailDiv").attr("style", "display:inline");
        }
        showListType1();
    });

    $("#listType1").change(function () {
        showListType2($("#listType1").val());
    });

    $("#listType2").change(function () {

    });


    //一级分类；选中列表时显示
    var showListType1 = function () {
        $("#listType1").hide();
        if ($("#TargetPageType").val() != 1) {//没选中列表
            return;
        }
        var actType = $("#ActivityType").val();//1活动，2优惠，3团购
        if (actType != 1 && actType != 2 && actType != 3) {//非活动非优惠 非团购
            return;
        }

        var list = {} ;
        if (actType == 1)
            list = CategoryList_ActL1;
        else if (actType == 2)
            list = CategoryList_PrmL1;
        else if (actType == 3)
            list = CategoryList_Tuan;
        var html = "<option value=''>请选择</option><option value='-2'>全部</option>";
        $(list).each(function (index, item) {
            html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
        });
        $("#listType1").html(html);
        if (list.length > 0) {
            $("#listType1").show();
            setListType1();
        }

        showListType2($("#listType1").val());
    };

    //二级分类；选中列表，且选中具体一级分类显示
    var showListType2 = function (listType1) {
        $("#listType2").hide();
        //if (listType1 == null || listType1 == "") {//没选中具体一级分类
        //    pickItem.find("h4").attr('data-type2', '');
        //    return;
        //}

        var actType = $("#ActivityType").val();//1活动，2优惠
        if (actType != 1 && actType != 2 && actType != 3) {//非活动非优惠
            return;
        }

        var i = 0;
        var list = actType == 1 ? CategoryList_ActL2 : CategoryList_PrmL2;
        var html = "<option value=''>请选择</option>";
        //console.info(listType1);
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
    };


    //一级分类
    var setListType1 = function () {

        var categoryid = dom.attr("data-categoryid");

        $("#listType1").find("option[value='" + categoryid + "']").attr("selected", "selected");
    }

    //二级分类
    var setListType2 = function () {
        var subcategoryid = dom.attr("data-subcategoryid");
        $("#listType2").find("option[value='" + subcategoryid + "']").attr("selected", "selected");

    }


    //临时分类集合
    var CategoryList_ActL1 = {};//活动分类
    var CategoryList_ActL2 = {};//活动分类
    var CategoryList_PrmL1 = {};//优惠分类
    var CategoryList_PrmL2 = {};//优惠分类
    var CategoryList_Tuan = {};//团购分类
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

    //加载团购分类
    var LoadTuanCategory = function () {
        var PostData = {};
        PostData.mallID = $("#MallID").val();
        $.ajax({
            type: "POST",
            data: PostData,
            async: false,
            url: "/Service/GetTuanCategoryList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    CategoryList_Tuan = res.data;
                    if (CategoryList_Tuan) {//处理ID问题
                        $(CategoryList_Tuan).each(function (index,item) {
                            item.ID = item.Id;
                        });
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



    $("#btnSelect").click(function () {
        $('#index-nav-alert-2').modal('hide');
        $("#activityModal").modal('show');
    });

    //绑定modal hide触发事件
    $("#activityModal").on('hide.bs.modal', function () {
        $('#index-nav-alert-2').modal('show');
    });

    $("#btnSearch").click(function () {
        searchData();
    });

    // 固定模块的按钮弹窗
    $("#index-nav-modadd").click(function () {
        //新建菜单提示
        var tips = $("#addMenuTips").val();
        if ($("#canAddMenu").val() == "False") {//限制不能新增
            if (tips != "") {
                App.showTips(tips);
            }
            return;
        }
        else if (tips != "") {//提示后弹出新增modal
            App.showTips(tips, 2000, function () {
                $('#index-nav-alert-1').modal('show');
            });
        }
        else {//不提示直接弹出新增modal
            $('#index-nav-alert-1').modal('show');
        }
    });

    // 修改按钮弹窗
    $(".index-nav-oli").on("click", ".index-nav-edit", function () {
        dom = $(this).parents("li");
        flag = false;
        var self = this;
        var img = $(this).parents("li").find("img").attr("src");
        $('#photoimg').attr("srcvalue", $(this).parents("li").attr("data-photo"));

        menuitem.Url = $(this).parents("li").attr("data-url");
        menuitem.type = $(this).parents("li").attr("data-type");
        menuitem.Photo = $(this).parents("li").attr("data-photo");
        menuitem.Name = $(this).parents("li").attr("data-name");
        menuitem.TargetPageType = $(this).parents("li").attr("data-targetpagetype");
        menuitem.ActivityID = $(this).parents("li").attr("data-activityid");
        menuitem.ActivityName = $(this).parents("li").attr("data-activityname");
        menuitem.CategoryID = $(this).parents("li").attr("data-categoryid");
        menuitem.CategoryName = $(this).parents("li").attr("data-categoryname");
        menuitem.SubCategoryID = $(this).parents("li").attr("data-subcategoryid");
        menuitem.SubCategoryName = $(this).parents("li").attr("data-subcategoryname");

        $('#index-nav-alert-2').modal('show');


        $("#index-nav-alert-2").attr("data-newdit", "edit");
        $("#index-nav-alert-2 .modal-body").find("p").eq(0).find("img").attr("src", img);
        $("#index-nav-alert-2 .modal-body").find("input[type=\"text\"]").eq(0).val(menuitem.Name);

        $('#TargetPageType').val(menuitem.TargetPageType);
        if (menuitem.TargetPageType == 1) {

            $("#TypeList").attr("style", "display:inline");
            $("#TypeList_Link").attr("style", "display:none");
            $("#TypeDetail").attr("style", "display:none");
            $("#TypeWeb").attr("style", "display:none");
            $("#ActivityTypeDetailDiv").attr("style", "display:none");
            $('#ActivityType').val(menuitem.type);

            $("#ActivityTypeDetailDiv").attr("style", "display:none");
            if (menuitem.type == 1 || menuitem.type == 2) {
                $("#ActivityTypeDetailDiv").attr("style", "display:inline");
            }

            showListType1();
        }
        if (menuitem.TargetPageType == 2) {
            $("#TypeList").attr("style", "display:none");
            $("#TypeList_Link").attr("style", "display:none");
            $("#TypeDetail").attr("style", "display:inline");
            $("#TypeWeb").attr("style", "display:none");

            $('#ActivityDisplayName').attr('style', "display:inline");
            $('#ActivityDisplayName').val(menuitem.ActivityName);
            $('#ActivityDisplayID').val(menuitem.ActivityID);
        }
        if (menuitem.TargetPageType == 3) {
            $("#TypeList").attr("style", "display:none");
            $("#TypeList_Link").attr("style", "display:none");
            $("#TypeDetail").attr("style", "display:none");
            $("#TypeWeb").attr("style", "display:inline");

            $('#MenuItemURL').val(menuitem.Url);
        }
        if (menuitem.TargetPageType == 4) {
            $("#TypeList").attr("style", "display:none");
            $("#TypeList_Link").attr("style", "display:inline");
            $("#TypeDetail").attr("style", "display:none");
            $("#TypeWeb").attr("style", "display:none");

            $('#ActivityType_Link').val(menuitem.type);
        }

    });

    // 预览按钮弹窗
    $("#index-nav-preview").click(function () {
        $('#index-nav-alert-3').modal('show');
    });

    // 删除菜单当前列
    $(".index-nav-oli").on("click", ".index-nav-delete", function () {
        $("#divConfirm").modal('show');
        var del = $(this).parents("li");
        $("#btnConfirm").click(function () {
            del.remove();
        });
        //$(this).parents("li").remove();
    });

    // 选择模板并插入进菜单列表
    $(".index-nav-mod-btn").click(function () {
        var img = $(this).parents("li").attr("data-photo");
        var imgDis = $(this).parents("li").find("img").attr("src");
        var name = $(this).parents("li").attr("data-name");
        var path = $(this).parents("li").attr("data-path");
        var targetpagetype = $(this).parents("li").attr("data-targetpagetype");
        var type = $(this).parents("li").attr("data-type");
        var categoryid = $(this).parents("li").attr("data-categoryid");
        var activityname = $(this).parents("li").attr("data-activityname");
        var categoryname = $(this).parents("li").attr("data-categoryname");
        var url = $(this).parents("li").attr("data-url");
        var activityid = $(this).parents("li").attr("data-activityid");

        var text = "<li class=\"dd-item row\" data-activityid=\"" + activityid + "\" data-photo=\"" + img + "\" data-targetpagetype=\"" + targetpagetype + "\" data-type=\"" + type +
        "\" data-categoryid=\"" + categoryid + "\" data-activityname=\"" + activityname + "\" data-categoryname=\"" + categoryname + "\" data-url=\"" + url
        + "\"><div class=\"dd-handle col-md-1\"><i class=\"icon-move\"></i></div><div class=\"col-md-2\"><img src=\"" + imgDis + "\" width=\"97px\"></div><div class=\"col-md-3\" id=\"MenuItemNameR\">" + name + "</div><div class=\"col-md-3\" id=\"DisplayName\">" + path + "</div><div class=\"col-md-3\"><a class=\"btn btn-xs green index-nav-edit\"><i class=\"icon-edit\"></i>&nbsp;修改</a>&nbsp;<a class=\"index-nav-delete btn btn-xs red\" href=\"javascript:;\"><i class=\"icon-remove\"></i>&nbsp;删除</a></div></li>";
        $(".index-nav-oli ol").append(text);

        $('#index-nav-alert-1').modal('hide');
    });

    $("#btnSave").click(function () {
        postData();
    });

    var handleUploadify = function () {

        App.uploadifive("photoUploadify", "上传", 56, 25, "", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 97 || ph > 97) {
                            window.alert("图片宽度不能高于97,高度不能高于97");
                            return false;
                        }
                        $('#photoimg').attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 97, 97));
                        $('#photoimg').attr("srcvalue", App.img_folder + "/" + resJSON.filePath);
                    })
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }

    var clearFrom1 = function () {
        $('#MenuItemName').val("");
        $("#index-nav-alert-2 .modal-body").find("p").eq(0).find("img").attr("src", App.ImgBaseURL + App.DefaultSrc);
        $('#TargetPageType').val("");
        $('#ActivityType').val("");
        $('#ActivityTypeDetail').val("");
        $('#MenuItemURL').val("");

    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form1);
        var success = $('.alert-success', form1);
        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                MenuItemName: {
                    required: true,


                },
                TargetPageType: {
                    required: true,
                    min: 1

                },
            },

            messages: {
                MenuItemName: {
                    required: "请填写名称",
                },
                TargetPageType: {
                    required: "请填写类别",
                    min: "请填写类别"
                },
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
            submitHandler: function (form1) {
                success.show();
                error.hide();
            },
            errorPlacement: function (error, element) {
                if (element.is(":checkbox"))
                    error.appendTo($("#chkTargetParent"));
                else
                    error.insertAfter(element);
            }
        });
    }

    return {
        init: function () {
            handleUploadify();
            handleBasicInfo();
            window.searchData = searchData;
            window.choose = choose;
            LoadCategory(1);//获取活动一级二级分类数据
            LoadCategory(2);//获取优惠一级二级分类数据
            LoadTuanCategory();//获取团购分类数据
        }
    };
}();