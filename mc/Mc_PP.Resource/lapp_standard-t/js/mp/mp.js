;
//微信JS-SDK权限配置
preInitWx();

function preInitWx() {
    if (isFromMp == "False") {
        return;
    }

     var pathname = window.location.pathname.toLowerCase();
     var _url = window.location.href;

    // //获取微信分享内容
    // var url = domain_usercenter_api+"MP/GetMPShare";
    // var postData = { ID: _mid }
    // invokeAPI_Common(url, postData, {
        // successCallback: function (res) {
            // if (res.m == 1 && res.d) {
                // $mcShare = res.d;
                // $mcShare.Url = _url;
            // }
        // }
    // })

    //var allowPaths = new Array("/promotion/detail", "/groupon/detail", "/shop/detail")
    // 过滤无需加载wxconfig的请求

    if (_url.indexOf("#") != -1) {
        _url = _url.substring(0, _url.indexOf("#"));
    }
    var postData1 = { MallID: _mid, SigUrl: _url};
    invokeAPI_Common(domain_usercenter_api+"MP/GetWxConfig", postData1, {
        successCallback: function (res) {
            if (res.WxconfigSuccess == 1) {
                return;
            }
            else {
                initWX(res.d);
            }
        }
    });
}

function initWX($wxConfig) {
    console.log($wxConfig)
    wx.config({
        debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
        appId: $wxConfig.appid, // 必填，公众号的唯一标识
        timestamp: $wxConfig.timestamp, // 必填，生成签名的时间戳
        nonceStr: $wxConfig.noncestr,   // 必填，生成签名的随机串
        signature: $wxConfig.signature, // 必填，签名，见附录1
        jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage', 'scanQRCode', 'chooseImage', 'uploadImage', 'onMenuShareQQ', 'onMenuShareQZone', 'onMenuShareWeibo', 'openLocation', 'startSearchBeacons', 'stopSearchBeacons', 'onSearchBeacons'] // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
    });
 
 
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
}

var mp = {
    scanQRCode: function (url) {
		if (isFromMp == "False") {
			return;
		}
        //检查微信客户端是否支持该api
        wx.checkJsApi({
            jsApiList: [
              'scanQRCode'
            ],
            success: function (res) {
                if (res.errMsg == "checkJsApi:ok") {
                    //如果支持
                    if (res.checkResult.scanQRCode) {
                        wx.scanQRCode({
                            desc: '扫码',
                            needResult: 0, // 默认为0，扫描结果由微信处理，1则直接返回扫描结果，
                            scanType: ["qrCode", "barCode"], // 可以指定扫二维码还是一维码，默认二者都有
                            success: function (res) {
                                //var result = res.resultStr; // 当needResult 为 1 时，扫码返回的结果
								location.href=url
                            }
                        });
                    }
                    else {
                        dialog("您的微信客户端版本不支持该操作");
                    }
                }
                else {
                    dialog("未知错误，请稍后再尝试使用该功能");
                }
            }
        });
    }
}