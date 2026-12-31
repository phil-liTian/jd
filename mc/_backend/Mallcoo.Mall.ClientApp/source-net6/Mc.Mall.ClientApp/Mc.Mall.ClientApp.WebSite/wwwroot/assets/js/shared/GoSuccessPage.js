gsPage = {
    //如果是 开卡/绑卡 操作，则在 开卡/绑卡 操作完成后，直接返回到来源页
    gotoObc: function () {
        var obcUrl = $ObcUrl + "&isGoSuccessPage=0";
        app.gotoPage(obcUrl);
    },
    //直接跳转到登陆页面，若用户没有注册的话会在注册后跳过成功页，直接返回到来源页
    gotoLogin: function () {
        var loginUrl = $LoginUrl + "&isGoSuccessPage=0";
        app.gotoPage(loginUrl);
    }
}