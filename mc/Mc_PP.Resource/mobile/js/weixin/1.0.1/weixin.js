;
//微信JS-SDK权限配置
var mcWeiXinShare={
	preInitWx:function() {
		if ($IsFromMp == false || $IsFromMp == 'False') {
			return;
		}

		var pathname = window.location.pathname.toLowerCase();
		var _url = window.location.href;

		if (_url.indexOf("#") != -1) {
			_url = _url.substring(0, _url.indexOf("#"));
		}
		var postData1 = { MallID: $mid, SigUrl: _url };
		invokeAPI($WxSignatureAPI, postData1, {
			successCallback: function (res) {
				if (res.m == 1) {
					if (res.d.appid == '') {
						ui_ctrl.mcDialog("<div style='text-align: center; padding-bottom:20px'>请配置AppID</div>");
						return;
					}
					mcWeiXinShare.initWX(res.d);
				}
			},
			showLoadingFun: function () { },
			hideLoadingFun: function () { }
		});
	},

	initWX:function($wxConfig) {
		//console.log($wxConfig)
		jsAPIList = ['onMenuShareTimeline', 'onMenuShareAppMessage', 'scanQRCode', 'chooseImage', 'uploadImage', 'onMenuShareQQ', 'onMenuShareQZone', 'onMenuShareWeibo', 'openLocation', 'startSearchBeacons', 'stopSearchBeacons', 'onSearchBeacons', 'chooseCard', 'addCard','getLocation'];
		wx.config({
			debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
			appId: $wxConfig.appid, // 必填，公众号的唯一标识
			timestamp: $wxConfig.timestamp, // 必填，生成签名的时间戳
			nonceStr: $wxConfig.noncestr,   // 必填，生成签名的随机串
			signature: $wxConfig.signature, // 必填，签名，见附录1
			jsApiList: jsAPIList, // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
			openTagList: ['wx-open-launch-app','wx-open-launch-weapp'] // 可选，需要使用的开放标签列表，例如['wx-open-launch-app']
		});


		//右上角分享按钮
		function onBridgeReady() {
			WeixinJSBridge.call('onMenuShareAppMessage');
			WeixinJSBridge.call('onMenuShareTimeline');
		}
		
		if (!window.WeixinJSBridge || !WeixinJSBridge.invoke) {
			if (document.addEventListener) {
				document.addEventListener('WeixinJSBridgeReady', onBridgeReady, false);
			} else if (document.attachEvent) {
				document.attachEvent('WeixinJSBridgeReady', onBridgeReady);
				document.attachEvent('onWeixinJSBridgeReady', onBridgeReady);
			}
		} else {
			onBridgeReady();
		}
		
		mcWeiXinShare.wxShareMsg();
	},

	wxShareMsg:function(){
		wx.ready(function () {
			wx.onMenuShareAppMessage({
				title: $mcShare.Title|| document.title, // 分享标题
				desc: $mcShare.Content, // 分享描述
				link: $mcShare.URL, // 分享链接
				imgUrl: ($mcShare.Image && ($mcShare.Image.indexOf("http") != 0 || $mcShare.Image.indexOf("//") != 0)?'https:'+$mcShare.Image.substr($mcShare.Image.indexOf('/')):''), // 分享图标
				type: 'link', // 分享类型,music、video或link，不填默认为link
				dataUrl: '', // 如果type是music或video，则要提供数据链接，默认为空
				success: function (res) {
					if (typeof ($mcShare.successShareAppMessageCallback) == "function") {
						$mcShare.successShareAppMessageCallback(res);
					}
				},
				cancel: function (res) {
					if (typeof ($mcShare.cancelShareAppMessageCallback) == "function") {
						$mcShare.cancelShareAppMessageCallback(res);
					}
				},
				fail: function (res) {
					if (typeof ($mcShare.failShareAppMessageCallback) == "function") {
						$mcShare.failShareAppMessageCallback(res);
					}
				}
			});

			wx.onMenuShareTimeline({
				title: $mcShare.Title, // 分享内容
				//desc: $mcShare.Content, // 分享描述 注释：微信接口有变化 2015.3.20
				link: $mcShare.URL, // 分享链接
				imgUrl: ($mcShare.Image && ($mcShare.Image.indexOf("http") != 0 || $mcShare.Image.indexOf("//") != 0)?'https:'+$mcShare.Image.substr($mcShare.Image.indexOf('/')):''), // 分享图标
				success: function (res) {
					if (typeof ($mcShare.successShareTimelineCallback) == "function") {
						$mcShare.successShareTimelineCallback(res);
					}
				},
				cancel: function (res) {
					if (typeof ($mcShare.cancelShareTimelineCallback) == "function") {
						$mcShare.cancelShareTimelineCallback(res);
					}
				},
				fail: function (res) {
					if (typeof ($mcShare.failShareTimelineCallback) == "function") {
						$mcShare.failShareTimelineCallback(res);
					}
				}
			});
			//分享QQ
			wx.onMenuShareQQ({
				title: $mcShare.Title, // 分享标题
				desc: $mcShare.Content, // 分享描述
				link: $mcShare.URL, // 分享链接
				imgUrl: ($mcShare.Image && ($mcShare.Image.indexOf("http") != 0 || $mcShare.Image.indexOf("//") != 0)?'https:'+$mcShare.Image.substr($mcShare.Image.indexOf('/')):''), // 分享图标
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
				imgUrl: ($mcShare.Image && ($mcShare.Image.indexOf("http") != 0 || $mcShare.Image.indexOf("//") != 0)?'https:'+$mcShare.Image.substr($mcShare.Image.indexOf('/')):''), // 分享图标
				success: function () {
					// 用户确认分享后执行的回调函数
				},
				cancel: function () {
					// 用户取消分享后执行的回调函数
				}
			});
			//分享到腾讯微博
			wx.onMenuShareWeibo({
				title: $mcShare.Title, // 分享标题
				desc: $mcShare.Content, // 分享描述
				link: $mcShare.URL, // 分享链接
				imgUrl: ($mcShare.Image && ($mcShare.Image.indexOf("http") != 0 || $mcShare.Image.indexOf("//") != 0)?'https:'+$mcShare.Image.substr($mcShare.Image.indexOf('/')):''), // 分享图标
				success: function () {
					// 用户确认分享后执行的回调函数
				},
				cancel: function () {
					// 用户取消分享后执行的回调函数
				}
			});
			
			// //监听周边设备
			// wx.onSearchBeacons({
			// complete:function(argv){
			// alert(argv);
			// for(i=0;i<argv.beacons.length;i++){
			// alert(argv.beacons[i].major);
			// console.log(argv.beacons[i].major)
			// }
			// }
			// });
		});
	},
}

mcWeiXinShare.preInitWx();

var mp = {
    //needResult: 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
    //t: 默认为0，直接返回url；1则返回带返回接口参数的url;2则返回callback
    //url: 当needResult 为 1 时，扫码返回的结果
    scanQRCode: function (needResult, t, url, callback) {
        if ($IsFromMp == false || $IsFromMp == 'False') {
            ui_ctrl.showTip('请在微信中使用扫码');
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
                            needResult: needResult || 0, // 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
                            scanType: ["qrCode", "barCode"], // 可以指定扫二维码还是条形码，默认二者都有
                            success: function (res) {
                                var result = res.resultStr;
                                if (needResult == 1 && t == 1) {
                                    location.href = url + result;
                                    return;
                                }
                                if (t == 2) {
                                    callback(result);
                                    return;
                                }
								ui_ctrl.scanQRCodeSuccess(result);
                            }
                        });
                    }
                    else {
                        ui_ctrl.mcDialog("您的微信客户端版本不支持该操作");
                    }
                }
                else {
                    ui_ctrl.mcDialog("未知错误，请稍后再尝试使用该功能");
                }
            }
        });
    },


    //添加微信卡券
    addWxCard: function (wxCardSignatureAPI, mallID, cardId, code, openid) {
        if (util.isNullOrEmpty(cardId)) {
            ui_ctrl.mcDialog("参数有误，cardid不能为空");
            return;
        }
        if (util.isNullOrEmpty(code)) {
            ui_ctrl.mcDialog("参数有误，code不能为空");
            return;
        }
        if (util.isNullOrEmpty(openid)) {
            ui_ctrl.mcDialog("参数有误，openid不能为空");
            return;
        }
        var postData = { MallID: mallID, card_id: cardId, code: code };
        var openidStr = '';
        if (!util.isNullOrEmpty(openid)) {
            postData.openid = openid;
            openidStr = ',"openid":"' + openid + '"';
        }
        //$.post("/" + _mid + "/common/JSSDKConfig_WxCard", { cardId: cardId, code: code, openid: openid }, function (res) {
        invokeAPI(wxCardSignatureAPI, postData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    var $wxConfig = res.d;
                    var cardExt = '{"code":"' + code + '"' + openidStr + ',"timestamp":"' + $wxConfig.timestamp + '","nonce_str":"' + $wxConfig.noncestr + '","signature":"' + $wxConfig.signature + '","outer_id":"1"}';//定义jssdk接口投放方式的场景值为1，用于统计
                    //alert(cardExt);//test
                    wx.addCard({
                        cardList: [{
                            cardId: cardId,
                            //wxcard201602241408
                            cardExt: cardExt
                        }], // 需要添加的卡券列表
                        success: function (res) {
                            var cardList = res.cardList; // 添加的卡券列表信息
                            //alert('success：' + res.errMsg);
                        },
                        fail: function (res) {
                            //alert('fail：' + res.errMsg);
                        }
                    });
                }
            }
        });
    }
}