//alert("fx:" + shareTemp.URL);
//微信JS-SDK权限配置 
if (_type == 5) {
    var shareUrl = $mcShare.URL;
    if (shareUrl.indexOf("http") < 0) {
        shareUrlL = "https:" + shareUrl;
    }
    $.ajax({
        type: "Post",
        url: $WxSignatureAPI,
        dataType: "json",
        data: { SigUrl: shareUrl, MallID: $mid },
        success: function (res) {
            if (res.m == 1) {
                wxReady(res.d);
            }
        },
        error: function (e) {
            debugger
        }
    });
}


wx.error(function (res) {
    //alert("wx.error:" + res.errMsg);
    // config信息验证失败会执行error函数，如签名过期导致验证失败，具体错误信息可以打开config的debug模式查看，也可以在返回的res参数中查看，对于SPA可以在这里更新签名。
});

var wxReady = function (returnconfig) {

    wx.config({
        debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
        appId: returnconfig.appId, // 必填，公众号的唯一标识
        timestamp: returnconfig.timestamp, // 必填，生成签名的时间戳
        nonceStr: returnconfig.noncestr, // 必填，生成签名的随机串
        signature: returnconfig.signature,// 必填，签名，见附录1
        jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage'] // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
    });
    wx.ready(function () {
        wx.onMenuShareAppMessage({
            title: $mcShare.Title, // 分享标题
            desc: "",//shareTemp.Content, // 分享描述
            link: $mcShare.URL, // 分享链接
            imgUrl: "",//shareTemp.Image, // 分享图标
            type: 'link', // 分享类型,music、video或link，不填默认为link
            dataUrl: '', // 如果type是music或video，则要提供数据链接，默认为空
            success: function () {
                //alert("1"+shareTemp.Title + " | " + shareTemp.Content + " | " + shareTemp.Image);
                //alert("d: "+shareTemp.URL);
                $(".share-mask").hide();
                $(".share-page").hide();
                //alert("分享朋友成功");
              
            },
            cancel: function () {
                //alert("2" + shareTemp.Title + " | " + shareTemp.Content + " | " + shareTemp.Image);
                //alert("e: " + shareTemp.URL);
                $(".share-mask").hide();
                $(".share-page").hide();
            },
            fail: function (res) {
                //alert("3" + shareTemp.Title + " | " + shareTemp.Content + " | " + shareTemp.Image);
            }
        });

        wx.onMenuShareTimeline({
            title: $mcShare.Title, // 分享内容
            //desc: shareTemp.Content, // 分享描述 注释：微信接口有变化 2015.3.20
            link: $mcShare.URL, // 分享链接
            imgUrl: "",// shareTemp.Image, // 分享图标
            success: function (res) {
                //alert("4" + shareTemp.Title + " | " + shareTemp.Content + " | " + shareTemp.Image);
                $(".share-mask").hide();
                $(".share-page").hide();
                //alert("分享朋友圈成功");
            
            },
            cancel: function (res) {
                //alert("5" + shareTemp.Title + " | " + shareTemp.Content + " | " + shareTemp.Image);
                $(".share-mask").hide();
                $(".share-page").hide();
               
            },
            fail: function (res) {
                //alert("6" + shareTemp.Title + " | " + shareTemp.Content + " | " + shareTemp.Image);
                $(".share-mask").hide();
                $(".share-page").hide();
                //alert(JSON.stringify(res), "失败数据");
            }
        });
    });
}