/// <reference path="../../plugins/jquery-2.2.4.min.js" />
/// <reference path="../app.js" />
/// <reference path="../_Layout.js" />
/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../DataDict.js" />

var Index = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //分页数据
    PageData: [],
    //是否有编辑权限
    PermissionEdit:true,
    //初始化
    Init: function () {
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });
        Index.PageSelect();
    },    
    /**
     * 分页查询
     * @param pageIndex 页数
     */
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_Developer :input");
        if (postData.CreateTimeEnd != "") {
            postData.CreateTimeEnd = postData.CreateTimeEnd + " 23:59:59";
        }
        Index.PageIndex = pageIndex;
        postData.PageIndex = Index.PageIndex;
        postData.PageSize = Index.PageSize;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Developer/GetDeveloperInfoPageList_MP/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    Index.PageData = res;
                    Index.LoadData();
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //加载数据
    LoadData: function () {
        $("#tbody_Data").html("");
        if (Index.PageData.Data.length == 0) {
            $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>");
        }
        //加载分页
        $("#div_Page").html(Index.PageData.Page);
        //循环加载列表
        $(Index.PageData.Data).each(function (index, item) {
            var html = $($("#template_Developer").text()).clone();
            html.find('td:eq(0)').html(item.ID);
            html.find('td:eq(1)').html(item.Name);
            html.find('td:eq(2)').html(item.Email);
            html.find('td:eq(3)').html(item.RealName);
            html.find('td:eq(4)').html(item.PhoneNumber);
            html.find('td:eq(5)').html(item.CreateName);
            html.find('td:eq(6)').html(item.CreateTime.format("YYYY-MM-DD hh:mm:ss"));
            html.find('td:eq(7)').html(StatusArray[item.State]);
            //编辑
            html.find('td:eq(8) a:eq(0)').click(function () {
                window.location.href = Menu.siteUrl + "Developer/Edit?DevID=" + item.ID;
            });
            //判断是冻结还是启用
            if (item.State == 0) {
                html.find('td:eq(8) a:eq(1)').html(html.find('td:eq(8) a:eq(1)').html().replace("冻结", "启用"));
                //启用
                html.find('td:eq(8) a:eq(1)').click(function () {
                    ShowDeleteConfirm("开发者账号一旦启用，其下的应用皆可使用，你确定要启用吗？", Index.EnableDeveloper, item.ID);
                });
            } else {
                //冻结
                html.find('td:eq(8) a:eq(1)').click(function () {
                    ShowDeleteConfirm("开发者账号一旦冻结，其下的应用皆不可使用，你确定要冻结吗？", Index.FrozenDeveloper, item.ID);
                });
            }            
            //应用管理
            html.find('td:eq(8) a:eq(3)').click(function () {
                window.location.href = Menu.siteUrl + "App/Index?DevID=" + item.ID;
            });
            //应用类型管理
            html.find('td:eq(8) a:eq(2)').click(function () {
                window.location.href = Menu.siteUrl+"AppType/List?DevID=" + item.ID;
            });
            $("#tbody_Data").append(html);
        });
    },
    /**
     * 冻结开发者
     * @param DevID 开发者ID
     */
    FrozenDeveloper: function (DevID) {
        var pageContent = $('#div_Delete_Confirm');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.DevID = DevID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Developer/FrozenDeveloper/",
            success: function (res) {
                if (res.Code == 1) {
                    Index.PageSelect(Index.PageIndex);
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                HideDeleteConfirm();
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                HideDeleteConfirm();
            }
        });
    },
    /**
     * 启用开发者
     * @param DevID 开发者ID
     */
    EnableDeveloper: function (DevID) {
        var pageContent = $('#div_Delete_Confirm');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.DevID = DevID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Developer/EnableDeveloper/",
            success: function (res) {
                if (res.Code == 1) {
                    Index.PageSelect(Index.PageIndex);
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                HideDeleteConfirm();
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                HideDeleteConfirm();
            }
        });
    }
};