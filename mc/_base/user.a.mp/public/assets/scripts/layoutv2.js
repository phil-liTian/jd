var Menu = {
    //初始化
    init: function (appid, siteid,siteurl, siteurl_menu, currentpageurl, mallid, shopid,callback,version,groupid) {
        Menu.appID = appid;
        Menu.siteID = siteid;
        //菜单获取接口站点地址
        Menu.siteUrl_Menu = siteurl_menu;
        //当前站点地址
        Menu.siteUrl = siteurl;
        //当前页面地址
        Menu.currentPagesUrl = currentpageurl;
        //项目ID
        Menu.mallID = mallid;
        //商家ID
        Menu.shopID = shopid;
        //版本
        Menu.version = version;
        //groupID
        Menu.groupID = groupid;

        Menu.GetMenuData(callback);
    },
    //页面是否加载完成
    isPageLoad: false,
    //菜单模板是否加载完成gr
    isMenuTempLoad: false,
    //菜单数据是否加载完成
    isMenuDataLoad: false,
    //菜单数据
    Data :{},
    //模板
    ContentTemp:'',
    //获取菜单模板
    GetTemp: function (callback) {
        $.ajax({
            type: 'Get',
            url: Menu.Data.PageTempUrl,
            dataType: "text",
            success: function (res) {
                Menu.ContentTemp = res;
                Menu.isMenuTempLoad = true;
                //生成菜单
                Menu.GenerateMenu(callback);
            },
            error: function (res, b, c) {

            }
        });
    },
    //生成菜单
    GenerateMenu:function (callback) {
        if (Menu.isMenuDataLoad && Menu.isMenuTempLoad && Menu.isPageLoad) {
            Menu.Data.BodyContent = $("#body-main").text();
            Menu.Data.MallID = Menu.mallID;
            Menu.Data.GroupID = Menu.groupID;
            Menu.Data.EnvironmentType = 1;
            var html = new EJS({ text: Menu.ContentTemp }).render({ Data: Menu.Data });
            $('.all-loading').hide();
            $("#body_Content").html(html);
            $("#body-main").text("");
            callback();

           
            //Menu.pageinit();
        }
    },
    //获取菜单数据
    GetMenuData: function (callback) {
        $.ajax({
            type: 'Post',
            url: Menu.siteUrl_Menu + 'API/Menu2/',
            dataType: "json",
            xhrFields: { withCredentials: true },
            crossDomain: true,
            data: { mallID: Menu.mallID, shopID: Menu.shopID, siteID: Menu.siteID, currentPagesUrl: Menu.currentPagesUrl, appID: Menu.appID, groupID: Menu.groupID, resetSiteID: Menu.siteID, resetHost: '', version: Menu.version },
            success: function (res) {
                if (res.Code == 1) {
                    Menu.isMenuDataLoad = true;
                    Menu.Data = res.Data;
                    Menu.groupID = res.Data.GroupID;
                    //获取模板
                    Menu.GetTemp(callback);
                    //生成菜单
                   // Menu.GenerateMenu(callback);
                } else {
                    console.log(res);
                }
            },
            error: function (res, b, c) {
                console.log(res);
            }
        });
    }
}

//获取菜单数据


jQuery(document).ready(function () {
    Menu.isPageLoad = true;
    //生成菜单
    Menu.GenerateMenu();
});