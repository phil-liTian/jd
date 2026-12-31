var Menu = {
    //初始化
    init:function () {

    },
    //当前站点地址
    siteUrl:'',
    //菜单获取接口站点地址
    siteUrl_Menu: '',
    //当前页面地址
    currentPagesUrl: '',
    //商场ID
    mallID: 0,
    //商家ID
    shopID: 0,
    //APPID
    APPID:0,
    //组ID
    groupID: 0,
    //页面是否加载完成
    isPageLoad: false,
    //菜单模板是否加载完成
    isMenuTempLoad: false,
    //菜单数据是否加载完成
    isMenuDataLoad: false,
    //菜单数据
    Data :{},
    //模板
    ContentTemp:'',
    //获取菜单模板
    GetTemp:function () {
        $.ajax({
            type: 'Get',
            url: Menu.Data.PageTempUrl,
            dataType: "text",
            success: function (res) {
                Menu.ContentTemp = res;
                Menu.isMenuTempLoad = true;
                //生成菜单
                Menu.GenerateMenu();
            },
            error: function (res, b, c) {

            }
        });
    },
    //生成菜单
    GenerateMenu:function () {
        if(Menu.isMenuDataLoad && Menu.isMenuTempLoad && Menu.isPageLoad){
            Menu.Data.BodyContent = $("#body-main").text();
            Menu.Data.MallID = Menu.mallID;
            Menu.Data.GroupID = Menu.groupID;
            Menu.Data.EnvironmentType = 1;
            var html = new EJS({ text: Menu.ContentTemp }).render({ Data: Menu.Data });
            $("#body_Content").html(html);
            $("#body-main").text("");
            Menu.pageinit();
        }
    },
    //登录跳转URL
    LogInJumpUrl:"",
    //获取菜单数据
    GetMenuData:function () {
        $.ajax({
            type: 'Post',
            url: Menu.siteUrl_Menu + 'API/Menu/',
            dataType: "json",
            xhrFields: { withCredentials: true },
            crossDomain: true,
            data: { mallID: Menu.mallID, shopID: Menu.shopID, siteID: 2, currentPagesUrl: Menu.currentPagesUrl, appID:Menu.APPID,groupID: Menu.groupID,resetSiteID:0,resetHost: '' },
            success: function (res) {
                if (res.Code == 1) {
                    Menu.isMenuDataLoad = true;
                    Menu.Data = res.Data;
                    //获取模板
                    Menu.GetTemp();
                    //生成菜单
                    Menu.GenerateMenu();
                } else {
                    window.location.href = Menu.LogInJumpUrl;
                }
            },
            error: function (res, b, c) {

            }
        });
    },
    //页面初始化
    pageinit:function () {
        App.currentDomainUrl = Menu.siteUrl;
        //IE8,IE9 Placeholder
        $('input, textarea').placeholder();
        //autocomplete 置为off
        $('input, textarea, select').attr("autocomplete", "off");
        App.init();//Init
        //上传组件删除按钮添加class命名
        $('.fileupload').find("button.btn").addClass("btn-del");

        try {
            $("#liid_"+ Menu.groupID).addClass("cur");
            //Tools.CreateJs('//i0.mallcoo.net/public/cms/mp/plugins/bootstrap-switch/static/js/bootstrap-switch.min.js', function () {}); 需要的页面单独加载
            Window.appInit();
        } catch (e) {

        }
        $(".make-switch").bootstrapSwitch();
    }
};

//屏幕<1366px 左侧导航 缩小
pageSideScreen();
//加入收藏
function AddFavorite(sURL, sTitle) {
    sURL = encodeURI(sURL);
    try {
        window.external.addFavorite(sURL, sTitle);
    }
    catch (e) {
        try {
            window.sidebar.addPanel(sTitle, sURL, "");
        }
        catch (e) {
            alert('您可以通过快捷键 ctrl + D 加入到收藏夹');
        }
    }
}
//显示错误消息
function ShowError(msg) {
    $("#div_Message").html(msg);
    $("#div_Msg").modal('show');
    setTimeout(function () {
        $('#div_Msg').modal('hide');
    }, 1500);
}
function ShowError2(msg) {
    $("#div_Message2").html(msg);
    $("#div_Msg2").modal('show');
}

/**
 * 显示删除消息  
 * @param msg 提示消息
 * @param event 确定按钮点击事件
 * @param param 传入参数
 */
function ShowDeleteConfirm(msg, event, param) {
    if(msg == ""){
        msg = "你确定要删除该记录吗？";
    }
    $("#div_Delete_Meessage").text(msg);
    $('#div_Delete_Confirm').modal('show');
    $('#btn_Delete_Confirm').unbind().click(function(){
        event(param);
    });
}

//关闭删除消息
function HideDeleteConfirm() {    
    $('#div_Delete_Confirm').modal('hide');
}