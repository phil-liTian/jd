//iphoneX适配
var fitIphoneX = {
    //首页固底浮动框适配
    homeFooter:function () {
        if (fitIphoneX.isIphoneX()) {
            var liArray = $("#cofco_Home_footer ul li");
            for (var i = 0; i < liArray.length; i++) {
                var li = $(liArray[i]);
                var paddingBottom = parseInt(li.css("padding-bottom"));
                li.css("padding-bottom", paddingBottom + 34);
            }
        }
    },
    //商品详情页固底浮动框适配
    pdFooter:function(){
        if (fitIphoneX.isIphoneX()) {

        }
    },
    //当前是否为iphoneX进入
    isIphoneX: function () {
        if (_type == 2 && app.deviceInfo.screenHeight == 812) {
            return true;
        }
        return false;
    }
}