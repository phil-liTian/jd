//微信JS-SDK权限配置
preInitWx();

function preInitWx() {
    var isPass = false;
    if (isFromMp == "False" || noJsSDK == "True") {
        return;
    }

    var _url = window.location.href;

    if (_url.indexOf("#") != -1) {
        _url = _url.substring(0, _url.indexOf("#"));
    }

    $.post("/" + $mid + "/Common/JSSDKConfig", { url: _url }, function (res) {
        console.log(res);
        if (res.WxconfigSuccess == 1) {
            return;
        }
        else {
            initWX(res.wxConfig);
        }
    });
}

function initWX($wxConfig) {
    wx.config({
        debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
        appId: $wxConfig.appId, // 必填，公众号的唯一标识
        timestamp: $wxConfig.timestamp, // 必填，生成签名的时间戳
        nonceStr: $wxConfig.noncestr,   // 必填，生成签名的随机串
        signature: $wxConfig.signature, // 必填，签名，见附录1
        jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage', 'scanQRCode', 'chooseImage', 'uploadImage', 'onMenuShareQQ', 'onMenuShareQZone', 'onMenuShareWeibo', 'openLocation', 'startSearchBeacons', 'stopSearchBeacons', 'onSearchBeacons', 'chooseCard', 'addCard'], // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
        success: function (res) {
            alert('success：' + res.errMsg);
        },
        fail: function (res) {
            alert('fail：' + res.errMsg);
        }
    });

    if (WxconfigSuccess == 0) {
        //右上角分享按钮
        document.addEventListener('WeixinJSBridgeReady', function onBridgeReady() {
            WeixinJSBridge.call('onMenuShareAppMessage');
            WeixinJSBridge.call('onMenuShareTimeline');
        });

        wx.ready(function () { 
            wx.onMenuShareAppMessage({
                title: $mcShare.Title, // 分享标题
                desc: $mcShare.Content, // 分享描述
                link: $mcShare.Url, // 分享链接
                imgUrl: $mcShare.Image, // 分享图标
                type: 'link', // 分享类型,music、video或link，不填默认为link
                dataUrl: '', // 如果type是music或video，则要提供数据链接，默认为空
                success: function () {

                },
                cancel: function () {

                },
                fail: function (res) {

                }
            });
            wx.onMenuShareTimeline({
                title: $mcShare.Content, // 分享内容
                //desc: $mcShare.Content, // 分享描述 注释：微信接口有变化 2015.3.20
                link: $mcShare.Url, // 分享链接
                imgUrl: $mcShare.Image, // 分享图标
                success: function (res) {

                },
                cancel: function (res) {

                },
                fail: function (res) {

                }
            });
            //分享QQ
            wx.onMenuShareQQ({
                title: $mcShare.Title, // 分享标题
                desc: $mcShare.Content, // 分享描述
                link: $mcShare.URL, // 分享链接
                imgUrl: $mcShare.Image, // 分享图标
                success: function () {
                    // 用户确认分享后执行的回调函数
                },
                cancel: function () {
                    // 用户取消分享后执行的回调函数
                }
            });
            //分享QQ空间
            wx.onMenuShareQZone({
                title: $mcShare.Title, // 分享标题
                desc: $mcShare.Content, // 分享描述
                link: $mcShare.URL, // 分享链接
                imgUrl: $mcShare.Image, // 分享图标
                success: function () {
                    // 用户确认分享后执行的回调函数
                },
                cancel: function () {
                    // 用户取消分享后执行的回调函数
                }
            })
            //分享到腾讯微博
            wx.onMenuShareWeibo({
                title: $mcShare.Title, // 分享标题
                desc: $mcShare.Content, // 分享描述
                link: $mcShare.URL, // 分享链接
                imgUrl: $mcShare.Image, // 分享图标
                success: function () {
                    // 用户确认分享后执行的回调函数
                },
                cancel: function () {
                    // 用户取消分享后执行的回调函数
                }
            });

        });

        wx.error(function (res) {
            //alert('err123:' + res.errMsg);
        });
    }
}