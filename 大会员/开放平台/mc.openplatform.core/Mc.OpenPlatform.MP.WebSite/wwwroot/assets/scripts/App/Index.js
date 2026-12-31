var Index = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //分页数据
    PageData: [],
    //是否有编辑权限
    PermissionEdit: true,
    //应用密钥重置后过期时间(分钟)
    APPKeyExpireTime: 0,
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
        Index.LoadData();
    },
    /**
     * 分页查询
     * @param pageIndex 页数
     */
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_WebApp :input");
        if (postData.CreateTimeEnd != "") {
            postData.CreateTimeEnd = postData.CreateTimeEnd + " 23:59:59";
        }
        Index.PageIndex = pageIndex;
        postData.PageIndex = Index.PageIndex;
        postData.PageSize = Index.PageSize;
        //postData.DevID = (Tools.GetParam("DevID") == null ? 0 : Tools.GetParam("DevID"));
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/App/GetAppPageList_MP/",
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
            var html = $($("#template_WebApp").text()).clone();
            html.find('td:eq(0)').html(item.ID);
            html.find('td:eq(1)').html(item.Name);
            html.find('td:eq(2)').html(item.PrivateKey);
            html.find('td:eq(3)').html(item.PublicKey);
            html.find('td:eq(4)').html(function () {
                switch (item.OrgType) {
                    case 1:
                        return "集团应用"
                    case 2:
                        return "商场应用"
                    case 3:
                        return "平台应用"
                    default:
                        return "商场应用"
                }
            });
            html.find('td:eq(5)').html(function () {
                switch (item.OrgType) {
                    case 1:
                        return item.MallGroupID
                    case 2:
                        return item.MallID
                    case 3:
                        return '-'
                    default:
                        return item.MallID
                }
            });
            html.find('td:eq(6)').html(function () {
                switch (item.OrgType) {
                    case 1:
                        return item.MallGroupName
                    case 2:
                        return item.MallName
                    case 3:
                        return '-'
                    default:
                        return item.MallName
                }
            });
            html.find('td:eq(7)').html(item.DeveloperInfoID);
            html.find('td:eq(8)').html(item.DeveloperInfoName);
            html.find('td:eq(9)').html((item.IsPerpetual ? "是" : "否"));
            //设置应用有效时间
            if (item.IsPerpetual) {
                html.find('td:eq(10)').html("-");
            } else {
                html.find('td:eq(10)').html((moment(item.BeginTime).format("YYYY-MM-DD")) + "至" + (moment(item.EndTime).format("YYYY-MM-DD")));
            }
            html.find('td:eq(11)').html(moment(item.CreateTime).format("YYYY-MM-DD HH:mm:ss"));
            html.find('td:eq(12)').html(StatusArray[item.State]);
            //编辑
            html.find('td:eq(13) a:eq(0)').click(function () {
                window.location.href = Menu.siteUrl + "APP/Edit?DevID=" + item.DeveloperInfoID + "&APPID=" + item.ID + "&OrgType=" + (item.OrgType == null ? 2 : item.OrgType);
            });
            //判断是冻结还是启用
            if (item.State == 0) {
                html.find('td:eq(13) a:eq(1)').html(html.find('td:eq(13) a:eq(1)').html().replace("冻结", "启用"));
                //启用
                html.find('td:eq(13) a:eq(1)').click(function () {
                    ShowDeleteConfirm("应用一旦冻结，与此应用相关的一切皆可使用，你确定要启用吗？", Index.EnableWebApp, item.ID);
                });
            } else {
                //冻结
                html.find('td:eq(13) a:eq(1)').click(function () {
                    ShowDeleteConfirm("应用一旦冻结，与此应用相关的一切皆不可使用，你确定要冻结吗？", Index.FrozenWebApp, item.ID);
                });
            }
            //重置密钥
            html.find('td:eq(13) a:eq(2)').click(function () {
                var msg = "密钥一旦重置之前的密钥将会再{0}分钟后过期，之后必须使用新的密钥";
                ShowDeleteConfirm(msg.format(Index.APPKeyExpireTime), Index.ResetWebAppKey, item.ID);
            });
            $("#tbody_Data").append(html);
        });
    },
    /**
     * 冻结应用
     * @param APPID 应用ID
     */
    FrozenWebApp: function (APPID) {
        var pageContent = $('#div_Delete_Confirm');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.APPID = APPID;
        postData.State = 0;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/App/UpdateAppState/",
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
     * 启用应用
     * @param APPID 应用ID
     */
    EnableWebApp: function (APPID) {
        var pageContent = $('#div_Delete_Confirm');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.APPID = APPID;
        postData.State = 1;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/App/UpdateAppState/",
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
     * 重置应用密钥
     * @param APPID 应用ID
     */
    ResetWebAppKey: function (APPID) {
        var pageContent = $('#div_Delete_Confirm');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.APPID = APPID;
        postData.DevID = Tools.GetParam("DevID");
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/App/UpdateAppKey/",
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