var mid = '', cid = '', url = '';
mid = util.getQueryString('mid');
cid = util.getQueryString('cid');
var index = {

    //获取Link
    getLinkDeal: function () {
        var openid = util.getCookie($OpenIDCookieName);
        console.log("openid = " + openid)
        var postData = {
            LocationID: cid,
            MallID: mid,
            OpenID: openid,
            NeedStatistic: true,

        };
        invokeAPI($SiteDomain_API + "PQR/PQRLinkDeal", postData, {
            successCallback: function (res) {
                if (res != null) {
                    //判断数据是否获取失败
                    if (res.m == 0) {
                        lib.showError(res.e); 
                        return;
                    }
                    var type = res.d.Type;
                    if (type == 1) {
                        window.location.href = res.d.Url
                    } else {
                        $(".jumpapplets").show();
                        var url = window.location.href + "&NeedStatistic=false";
                        history.pushState(null, null, url);
                        initWeappNavi();
                        
                    }
                    
                }
            }
        });
    },
};