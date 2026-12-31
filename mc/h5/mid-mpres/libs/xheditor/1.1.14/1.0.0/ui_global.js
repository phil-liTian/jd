/******************************滑块组件**********************************/
var moveList = {
    mcMoveIcon: {}, //设置按钮是否显示
    p: 5, //操作区域边界到窗口边界的距离
    b: 128, //滑块到窗口底部的初始距离
    init: function (mcMoveIcon) {
        this.mcMoveIcon = mcMoveIcon;
        this.setStyle();
        this.creatDom();
        var obj_userAgent = ((window.navigator || {}).userAgent || '').toLowerCase()
        var isQuickApp = (obj_userAgent.indexOf('com.sharedream') != -1); //第三方快应用
        var isCmbApp = obj_userAgent.indexOf('mpbank') != -1; //招行应用
        if (this.mcMoveIcon.hasHome && !(isQuickApp || isCmbApp)) {
            $("#mc_common_homemenu").show();
        }
        if (this.mcMoveIcon.hasRefresh) {
            if (!this.mcMoveIcon.hasHome) {
                $("#mc_common_refreshmenu").addClass("active");
            }
            $("#mc_common_refreshmenu").show();
        }
        if (this.mcMoveIcon.hasTop) {
            if ((!this.mcMoveIcon.hasRefresh) && (!this.mcMoveIcon.hasHome)) {
                $("#mc_common_topmenu").addClass("active");
            }
            this.fullScroll("#mc_common_menuBtnGroup");
        }
        this.moveBox("#mc_common_menuBtnGroup", this.p, this.b);
        this.event();
    },
    setStyle: function () {
        var head = document.head || document.getElementsByTagName('head')[0];
        var css = document.createElement('style');

        css.innerHTML = '.sc-silent,.sc-silent body{overflow:hidden;}.btn-group {position: fixed;width: 50px;border: 1px solid transparent;padding: 4px;border-radius: 50px;box-sizing: border-box;z-index: 1000;}.btn-group.moveactive{border-color: #dadada;}.btn-group .active{margin-top: 0;}.btn-group div{ display: none;width: 40px;height: 40px;line-height: 40px;text-align: center;border-radius: 50%;background-color: rgba(0, 0, 0, .5);margin-top: 10px;}.btn-group div:first-child{margin-top: 0;}.btn-group div i:before{color: #fff;font-size: 18px;}';
        head.appendChild(css);
    },
    creatDom: function () {
        var html = '<div id="mc_common_menuBtnGroup" class="btn-group"><div class="gohome" id="mc_common_homemenu" data-theme-hide="10119 10050 11037"><i class="Sicon-home"></i></div><div class="gorefresh" id ="mc_common_refreshmenu"><i class="Sicon-spinner"></i></div><div class="gotop" id ="mc_common_topmenu"><i class="Sicon-totop"></i></div>';
        $("body").append(html);
    },
    moveBox: function (c, p, b) {
        var _x = 0,
            _y = 0,
            _w = 0,
            _h = 0;

        //获取页面窗口宽高
        var w = $(window).width();
        var h = $(window).height();

        //获取滑块的宽高
        if ($.fn && $.fn.jquery) {
            //jquery
            _w = $(c).width() + 10;
            _h = $(c).height() + 10;
        } else {
            //zepto
            _w = $(c).width();
            _h = $(c).height();
        }

        //设置左右吸附线的值
        var l = p + _w / 2;
        var r = w - p - _w / 2;

        //设置滑块初始位置
        var x = w - _w - p;
        var y = h - _h - b;

        $(c).css({
            "left": x + "px",
            "top": y + "px"
        });

        $(c).on('touchstart', function (event) {
            $('html').addClass('sc-silent');
            $(this).addClass("moveactive");

            var _touch = typeof (event.originalEvent) === 'undefined' ? event.targetTouches[0] : event.originalEvent.targetTouches[0];


            //开始滑动时，获取滑块的宽高
            if ($.fn && $.fn.jquery) {
                _w = $(c).width() + 10;
                _h = $(c).height() + 10;
            } else {
                _w = $(c).width();
                _h = $(c).height();
            }

            //获取点击窗口时的坐标
            var x0 = _touch.clientX;
            var y0 = _touch.clientY;

            //获取滑块相对于窗口的坐标
            var scrollPosition = document.body.scrollTop || document.documentElement.scrollTop;

            x = $(this).offset().left;
            y = $(this).offset().top - scrollPosition;
            //设置拖动滑块时点击的内部坐标
            _x = x0 - x;
            _y = y0 - y;
        });

        $(c).on('touchmove', function (event) {
            event.preventDefault();

            var _touch = typeof (event.originalEvent) === 'undefined' ? event.targetTouches[0] : event.originalEvent.targetTouches[0];

            var x1 = _touch.clientX;
            var y1 = _touch.clientY;

            //x轴范围
            if (x1 >= w - _w - p) {
                x = w - _w - p;
            } else if (x1 <= p + _x) {
                x = p;
            } else {
                x = x1 - _x;
            }

            //y轴范围
            if (y1 >= h - _h - p) {     //触底
                y = h - _h - p;
            } else if (y1 <= p + _y) {  //触顶
                y = p;
            } else {
                y = y1 - _y;
            }

            $(this).css({
                "left": x + "px",
                "top": y + "px"
            });

        });

        $(c).on('touchend', function () {
            //中间线
            var o = x + _w / 2;

            //拖动结束后，获取滑块的宽高
            if ($.fn && $.fn.jquery) {
                _w = $(c).width() + 10;
                _h = $(c).height() + 10;
            } else {
                _w = $(c).width();
                _h = $(c).height();
            }

            //判断拖动结束后x，y坐标范围
            if (x <= l) {                           //x小于左侧吸附线
                x = p;
            } else if (x + _w >= r) {               //x大于右侧吸附线
                x = w - _w - p;
            } else {
                if (y <= _h / 2 + p) {              //y的值小于自身1/2高度与边界p的和,向顶部吸附
                    y = p;
                } else if (y >= h - _h * 1.5 - p) {
                    y = h - _h - p;
                } else {
                    if (o <= w / 2) {               //x小于或等于o，向左吸附,否则向右吸附
                        x = p;
                    } else {
                        x = w - _w - p;
                    }
                }
            }

            $(this).css({
                "left": x + "px",
                "top": y + "px"
            }).removeClass("moveactive");

            $('html').removeClass('sc-silent');
        });
    },
    fullScroll: function (c) {
        var _this = this;
        $(window).bind("scroll", function () {
            var obj = $("#mc_common_topmenu");
            if ($(window).scrollTop() >= 200) {
                obj.show();
            } else {
                obj.hide();
            }
            _this.boolBottom(c);
        });
    },
    //滑块贴底时，若自身高度发生变化，始终将其吸附在底部
    boolBottom: function (c) {
        var scrollPosition = document.body.scrollTop || document.documentElement.scrollTop;
        var _top = $(c).offset().top - scrollPosition;
        if ($.fn && $.fn.jquery) {
            var _h = $(c).height() + 10;
        } else {
            var _h = $(c).height();
        }
        var h = $(window).height();

        if (_top + _h + this.p >= h) {
            $(c).css({
                "top": h - _h - this.p + "px"
            });
        } else {
            if (_top + _h + this.p + 50 == h) {
                $(c).css({
                    "top": h - _h - this.p + "px"
                });
            }
        }
    },
    event: function () {
        //返回主页按钮点击事件
        $('#mc_common_homemenu').click(function () {
            var cur_url = location.href;
            cur_url = cur_url.indexOf('?') > 0 ? cur_url.substr(0, cur_url.indexOf('?')) : cur_url;
            var isMNPEnv = false;
            if (cur_url.indexOf('mallcoo.cn') > 0 && window.IsWXminiprogramEnv && wx.miniProgram) {
                $HomeUrl = util.getLocalData('MNP_' + $mid + '_homeurl') || $HomeUrl;
                $HomeUrl = $HomeUrl ? decodeURIComponent($HomeUrl) : "";
                if (!!$HomeUrl) {
                    isMNPEnv = true;
                    if ($HomeUrl.indexOf('mallcoo.cn') > 0) {
                        isMNPEnv = false;
                    }
                }
            }

            if (isMNPEnv) { // 微信小程序环境
                window.wx.miniProgram.reLaunch({
                    url: $HomeUrl
                })
            } else if (cur_url.indexOf('mallcoo.cn') > 0 && window.IsAliminiprogramEnv) { // 支付宝小程序环境
                window.my.reLaunch({
                    url: '/v/index/index'
                })
            } else {
                if (window.appNative && window.appNative.goBackHome) {
                    window.appNative.goBackHome();
                } else {
                    window.location.href = $HomeUrl;
                }
            }
        });

        //刷新按钮点击事件
        $('#mc_common_refreshmenu').click(function () {
            window.location.reload();
        });

        //返回顶部按钮点击事件
        $('#mc_common_topmenu').click(function () {
            window.scroll(0, 0);
        })
    }
}
//滑块初始化
app.onReady(function () {
    if (typeof (window.$mcMoveIcon) == 'undefined') {
        var hasHomeIcon = true;
        window.$mcMoveIcon = {
            hasHome: hasHomeIcon,
            hasRefresh: false,
            hasTop: true
        };
    }
    //如果是微信小程序环境，则不显示所有的 返回首页 的icon
    if (window.IsWXminiprogramEnv) {
        //小程序首页地址记录 
        var callbackUrl = decodeURIComponent(decodeURIComponent(util.getQueryString('callbackUrl')));//传过来的回调url必须经过编码的。
        var redirectUrl = decodeURIComponent(util.getQueryString('redirectUrl'));
        var globalBackUrl = $HomeUrl;
        if (!util.isNullOrEmpty(callbackUrl) && callbackUrl != 'null') {
            globalBackUrl = callbackUrl;
        }
        else if (!util.isNullOrEmpty(redirectUrl) && redirectUrl != 'null') {
            globalBackUrl = redirectUrl;
        }
        globalBackUrl = globalBackUrl.indexOf('?') ? globalBackUrl.substr(globalBackUrl.indexOf('?') + 1) : '';
        if (!!util.getQueryString('__mnp_homeurl')) {
            $HomeUrl = decodeURIComponent(util.getQueryString('__mnp_homeurl'));
        } else if (!!util.getQueryString('mng_homeUrl')) {
            $HomeUrl = decodeURIComponent(util.getQueryString('mng_homeUrl'));
        } else if (!!util.queryStringToObj(globalBackUrl).__mnp_homeurl) {
            $HomeUrl = decodeURIComponent(util.queryStringToObj(globalBackUrl).__mnp_homeurl)
        }

        if (!!$HomeUrl) {
            util.setLocalData('MNP_' + $mid + '_homeurl', encodeURIComponent($HomeUrl));
        } else {
            $HomeUrl = util.getLocalData('MNP_' + $mid + '_homeurl');
        }

        if ($HomeUrl && !util.isNullOrEmpty(util.getCookie('MNP_' + $mid + '_homeurl'))) {
            $HomeUrl = util.getCookie('MNP_' + $mid + '_homeurl');
        }

        $HomeUrl = decodeURIComponent($HomeUrl);
        //获取当前url，并与mng_homeurl 匹配，如果匹配成功，则不显示返回首页icon
        var cur_url = location.href;
        cur_url = cur_url.indexOf('?__r=') > 0 ? cur_url.substr(0, cur_url.indexOf('?__r=')) : cur_url;
        //var cur_define_home_url=cur_url.substr(0,cur_url.indexOf($mid))+$mid;
        //if(cur_url.indexOf($HomeUrl)>=0 || $HomeUrl.indexOf(cur_define_home_url)>=0){
        if ($HomeUrl == cur_url || $HomeUrl + '/' == cur_url) {
            window.$mcMoveIcon = { hasHome: false, hasRefresh: false, hasTop: true };
        }
        //window.$mcMoveIcon.hasHome=false;
    }
    // 支付宝小程序环境处理
    if (window.IsAliminiprogramEnv) {
        var cur_url = location.href;
        cur_url = cur_url.indexOf('?__r=') > 0 ? cur_url.substr(0, cur_url.indexOf('?__r=')) : cur_url;
        if ($HomeUrl == cur_url || $HomeUrl + '/' == cur_url) {
            window.$mcMoveIcon = { hasHome: false, hasRefresh: false, hasTop: true };
        }
    }
    moveList.init(window.$mcMoveIcon);
})


/******************************APP分享 start********************************/
//APP分享 头部
function initHeaderRightAppShareHeader() {
    if ($IsFromApp) {
        //var rightstring = 'http:' + $SiteDomain_Res + 'mobile/css/1.0.0/images/share_click_white.png';
        //var rightstring = 'http://i1.mallcoo.cn/sp_mall/5fqfrad7-ca41-461e-97a0-10d0b1834527_300x1_3_0_0.png';
        //var rightstring = mcAppShare.getHeaderIcon();
        //appNative.header.onHeaderRightImage(rightstring, 'mcAppShare.headerRightAppShareJS');

        var rightstring = '';
        var appid = util.getQueryString('_appId');
        if (appid) {
            var isExists = 0;
            var _t = '';
            if (location.href.indexOf('m-t') > -1) {
                _t = '-t';
            }
            $.ajax({
                url: $SiteDomain_Res + 'nativeapp/custom' + _t + '/pa_' + appid + '/TabHeaderConfig.json',
                success: function (res) {
                    isExists = 1;
                    var result = res;
                    if (result != null && result.length > 0) {
                        for (i = 0; i < result.length; i++) {
                            if (result[i].mid == $mid) {
                                if (result[i].headerbgTag) {
                                    switch (result[i].headerbgTag) {
                                        case "0": //白色icon
                                            rightstring = 'http://i1.mallcoo.cn/sp_mall/5fqfrad7-ca41-461e-97a0-10d0b1834527_60x1_3_0_0.png';
                                            break;
                                        case "1": //黑色icon
                                            rightstring = 'http://i1.mallcoo.cn/sp_mall/5frdx6fc-83e6-4e52-84a1-3049e2082c03_60x60_3_0_0.png';
                                            break;
                                        case "2": //其他
                                            break;
                                        default:
                                            rightstring = 'http://i1.mallcoo.cn/sp_mall/5fqfrad7-ca41-461e-97a0-10d0b1834527_60x1_3_0_0.png';
                                            break;
                                    }
                                }
                                else {//默认白色
                                    rightstring = 'http://i1.mallcoo.cn/sp_mall/5fqfrad7-ca41-461e-97a0-10d0b1834527_60x1_3_0_0.png';
                                }
                            }
                        }
                        appNative.header.onHeaderRightImage(rightstring, 'headerRightAppShareJS');
                    }
                },
                error: function (err) {
                    isExists = 0;
                    alert(JSON.parse(err));
                }
            });
            if (isExists == 0) {
                rightstring = 'http://i1.mallcoo.cn/sp_mall/5fqfrad7-ca41-461e-97a0-10d0b1834527_60x1_3_0_0.png';
                appNative.header.onHeaderRightImage(rightstring, 'headerRightAppShareJS');
            }
        } else {
            rightstring = 'http://i1.mallcoo.cn/sp_mall/5fqfrad7-ca41-461e-97a0-10d0b1834527_60x1_3_0_0.png';
            appNative.header.onHeaderRightImage(rightstring, 'headerRightAppShareJS');
        }
    }

}

//调用 APP 分享
//分享成功后的回调函数：$mcShareCallback【方法名不可变】
function headerRightAppShareJS() {
    if ($IsFromApp) {
        if (typeof ($mcShare) == 'undefined') {
            //去掉_type，不然有可能会导致页面打开有问题
            var regUrl = new RegExp("(\\?|\\&)_type=\\d{1}", "gi");
            var pathName = window.location.pathname;
            window.$mcShare = {
                Title: document.title,
                Content: '',
                Image: '',
                URL: window.location.href.replace(regUrl, "").replace(pathName + "&", pathName + "?")
            };
        }
        var imgUrl = $mcShare.Image;
        if (imgUrl && (imgUrl.indexOf("http") != 0 || imgUrl.indexOf("//") != 0)) {
            imgUrl = 'https:' + imgUrl.substr(imgUrl.indexOf('/'))
        }
        appNative.webview.share($mcShare.Content || $mcShare.Title, $mcShare.Content || $mcShare.Title, $mcShare.URL, '', imgUrl, $mcShare.Title, "$mcShareCallback");
    }
}

//APP 分享结束的提示语, 'headerRightAppShareFinishJS'----此提示不需要，APP写（分享成功、分享失败）
function headerRightAppShareFinishJS() {
    ui_ctrl.showTip('分享成功')
}
/******************************APP分享 end********************************/


/******************************H5/微信 分享 start********************************/

var mcShareObj = {
    init: function (params) {
        this.setStyle();
        this.createDom();
        this.event(params);
    },
    setStyle: function () {
        var head = document.head || document.getElementsByTagName('head')[0];
        var css = document.createElement('style');
        css.innerHTML = '.sharebox{padding:10px 5px;margin:0 auto;}.sharebox h5{margin-bottom:10px;font-size:14px;color:#333;}.sharebox li{float:left;width:33%;}.sharebox li a{display:block;width:48px;height:48px;background:url("' + $SiteDomain_Res + 'mobile/css/1.0.0/images/share.png") no-repeat 0 0;margin:0 auto;' +
            'background-size:48px auto;}.sharebox li h6{font-size:12px;color:#333;text-align:center;margin-top:6px;}.sharebox li .sinat{background-position:0 -106px;}.sharebox li .qqzone{background-position:0 -53px;}.sharebox li .tcent{background-position:0 0;}' +
            '.sharebox li .weixin{background-position:0 -159px;}.weixintip1{position:absolute;top:50px;width:100%;z-index:1005;text-align:right;}.weixintip1 img{width:50px;margin-right:30px;margin-bottom:20px;}.weixintip1 p,.weixintip2 p{color:#fff;}' +
            '.weixintip2{position:absolute;top:50%;width:100%;margin-top:100px;left:0;z-index:1005;}.xcx_share{margin-right:40px !important;}';
        head.appendChild(css);
    },
    createDom: function () {
        var html = '<div id="sharebox" style="display:none;"><div class="sharebox" id="sharebox1"><h5>分享到：</h5>' +
            '<ul class="clearfixed">' +
            '<li><a class="item weixin" title="分享到微信" target="_blank" id="weixinShare" href="javascript:void(0);"></a><h6>微信</h6></li>';
        if (!window.IsWXminiprogramEnv) {
            html += '<li><a class="item sinat" title="分享到新浪微博" target="_blank" id="sinaShare" href="javascript:void(0);"></a><h6>新浪微博</h6></li>' +
                '<li><a class="item qqzone" title="分享到QQ空间" target="_blank" id="qqzoneShare" href="javascript:void(0);"></a><h6>QQ空间</h6></li>';
        }
        if (typeof ($IsFromThirdApp) != 'undefined' && !!$IsFromThirdApp) {
            html += '</ul></div></div>' +
                '<div class="weixintip1" style="display:none;"><img src="' + $SiteDomain_Res + 'mobile/css/1.0.0/images/weixinshare.png"/><p class="font18 taC">点击右上角"..."，分享给好友</p></div>';
        } else {
            html += '</ul></div></div>' +
                '<div class="weixintip1 ' + (window.IsWXminiprogramEnv ? 'xcx_share' : '') + '" style="display:none;"><img src="' + $SiteDomain_Res + 'mobile/css/1.0.0/images/weixinshare.png"/><p class="font18 taC">点击右上角，分享微信好友或朋友圈</p></div>' +
                '<div class="weixintip2" style="display:none;"><p class="font18 taC">请使用浏览器分享功能进行分享</p></div>';
        }
        $("body").append(html);
    },
    event: function (params) {
        var sname = params.Title;
        var Content = params.Content;
        var imgUrl = params.Image;
        if (imgUrl && (imgUrl.indexOf("http") != 0 || imgUrl.indexOf("//") != 0)) {
            imgUrl = 'https:' + imgUrl.substr(imgUrl.indexOf('/'))
        }
        //var $IsFromMp = params.$IsFromMp;
        //$('#btnShare').click(function () {
        $(document).tapDelegate('#btnShare', function () {
            //取当前页面的url，不用location.href的理由：app中会有_type,导致页面无法打开。
            var id = util.getQueryString() || 0;
            var shareUrl = $SiteDomain + _mid + '/shop/detail?id=' + id;
            var regUrl = new RegExp("_type=\\d{1}", "gi");
            var shareUrl = window.location.href.replace(regUrl, "");
            if ($IsFromApp) {
                if (imgUrl && (imgUrl.indexOf("http") != 0 || imgUrl.indexOf("//") != 0)) {
                    imgUrl = 'https:' + imgUrl.substr(imgUrl.indexOf('/'))
                }
                appNative.webview.share(Content || sname, Content || sname, shareUrl, '', imgUrl, sname);
            } else {
                $.Zebra_Dialog($("#sharebox").html(), {
                    'buttons': false,
                    onClose: function (caption) {
                        $(".weixintip1").hide();
                        $(".weixintip2").hide();
                    }
                });
                $('.sharebox').show();
                $('.showbox_mask').hide();
                $('#commShowBox').hide();
            }
            document.querySelector('.ZebraDialogOverlay') && document.querySelector('.ZebraDialogOverlay').addEventListener('touchmove', function (e) {
                e.preventDefault();
            }, false);
        })

        $('#sharebox1').live('click', function (e) {
            var shareName = encodeURIComponent(sname),
                shareUrl = encodeURIComponent(location.href);
            var $tar = $(e.target);
            if ($tar.attr('id') == 'sinaShare') { //分享--新浪
                if (typeof ($IsFromThirdApp) != 'undefined' && !!$IsFromThirdApp) {
                    $(".weixintip1").show();
                } else {
                    app.gotoPage('http://service.weibo.com/share/share.php?title=' + encodeURIComponent(sname) + '&url=' + encodeURIComponent(location.href) + '&pic=');
                }
            } else if ($tar.attr('id') == 'qqzoneShare') { //分享--QQ空间
                if (typeof ($IsFromThirdApp) != 'undefined' && !!$IsFromThirdApp) {
                    $(".weixintip1").show();
                } else {
                    location.href = 'http://sns.qzone.qq.com/cgi-bin/qzshare/cgi_qzshare_onekey?url=' + shareUrl + '&title=' + shareName;
                }
            } else if ($tar.attr('id') == 'tcentShare') { //分享--腾讯微博
                if (typeof ($IsFromThirdApp) != 'undefined' && !!$IsFromThirdApp) {
                    $(".weixintip1").show();
                } else {
                    location.href = 'http://share.v.t.qq.com/index.php?c=share&a=index&title=' + shareName + '&site=' + shareUrl + '&url=' + shareUrl;
                }
            } else if ($tar.attr('id') == 'weixinShare') { //分享--微信
                if ($IsFromMp || (typeof ($IsFromThirdApp) != 'undefined' && !!$IsFromThirdApp)) {
                    $(".weixintip1").show();
                } else {
                    $(".weixintip2").show();
                }
            }
        });
    }
}
    /******************************H5/微信 分享 end********************************/

    /******************************浮动广告 start********************************/
    ; (function () {
        var floatAD = {
            settingDuration: 3e5, //5分钟
            recordDuration: 15552e6, //180天
            settingCookie: "_floatADS",
            recordCookie: "_floatADR",
            setting: null,
            hasADToShow: false,
            allID: 3,
            paddingElement: null,
            paddingOrigin: -1,
            isHomePage: false,
            mallId: 0,
            api: function () {
                var host = location.host.toLowerCase();
                var index = host.replace("mallcoo.cn", "").indexOf(".m");
                if (index > -1) {
                    host = host.substring(index + 1);
                }
                var part = "/api/content/";
                var domain = ''
                var exec = new RegExp("m-?[tp]?.mallcoo.cn").exec(host)
                if (exec) {
                    domain = exec[0]
                } else {
                    domain = ''
                }
                this.domain = domain;
                if (domain) {
                    return "//" + domain + part;
                } else {
                    return part;
                }
            },
            //页面加载时候的检查
            check: function () {
                var that = this;
                //先从cookie中获取广告配置
                if (this.setting == null) {
                    this.setting = JSON.parse(util.getCookie(this.settingCookie));
                }
                if (this.setting != null && this.setting.Enable) {
                    var index = -1;
                    for (var i = 0; i < this.setting.List.length; i++) {
                        index = i;
                        if (typeof action != "undefined" && ((area != "" ? "/" : "") + area + "/" + controller + "/" + action).toLowerCase() == this.setting.List[i].url.toLowerCase()) {
                            that.hasADToShow = true;
                            if ((controller + action).toLowerCase() == "homeindex")
                                that.isHomePage = true;
                            break;
                        }
                        else if (this.setting.List[i].id == this.allID) {
                            that.hasADToShow = true;
                            break;
                        }
                    }

                    if (that.hasADToShow) {
                        this.showAD(this.setting.List[index].id);
                    }
                }
                else {
                    this.getADSetting(this.check);
                }
            },
            //获取遮罩广告的设置
            getADSetting: function (cb) {
                var that = this;
                var cookie = util.getCookie(this.settingCookie);

                if (typeof $mid == "undefined")
                    this.mallId = location.href.match(/\d+/)[0];
                else
                    this.mallId = $mid;

                if (cookie == null) {
                    var postData = { mid: this.mallId, mallid: this.mallId };
                    invokeAPI(this.api() + "AdsFloat/GetPageLocationList", postData, {
                        successCallback: function (res) {
                            that.setting = res.d;
                            util.setCookie(that.settingCookie, JSON.stringify(that.setting), that.settingDuration, "/", that.domain);
                            if (typeof cb == "function")
                                cb.call(that);
                        }, errorCallback: function (res) { }
                    }, 1);
                }
                else {
                    this.setting = JSON.parse(cookie);
                }
            },
            //显示具体的广告
            showAD: function (pid) {
                var that = this;
                var uid = util.getCookie("_uid");

                if (typeof $mid == "undefined")
                    this.mallId = location.href.match(/\d+/)[0];
                else
                    this.mallId = $mid;

                var postData = { mallid: this.mallId, pid: pid, uid: uid };
                invokeAPI(this.api() + "AdsFloat/AdsFloatShow", postData, {
                    successCallback: function (res) {
                        if (res.e == null) {
                            //环境判断
                            //微信中
                            if (that.isWeiXin() && res.d.env.indexOf("1") < 0)
                                return;
                            //APP中
                            if (appNative.isAppNative() && res.d.env.indexOf("2") < 0)
                                return;
                            //其他环境
                            if (!(that.isWeiXin() || appNative.isAppNative()) && res.d.env.indexOf("3") < 0)
                                return;

                            var records = JSON.parse(util.getCookie(that.recordCookie)) || [];

                            var found = records.filter(function (item) { return item.pid == res.d.pid && item.id == res.d.id })
                            if (found.length > 0) {
                                //首次进入
                                if (res.d.tt == 1) {
                                    return;
                                }

                                //每日一次
                                if (res.d.tt == 3 && found[0].showDate == new Date().toLocaleDateString()) {
                                    return;
                                }

                                //每次进入，但是已关闭了
                                if (res.d.tt == 2 && (new Date().getTime() - found[0].closedTime) < 72e5) {
                                    return;
                                }


                                //要求非登录，但已登录
                                if (res.d.ug == 2 && uid != null) {
                                    return;
                                }

                                //要求登录，但未登录
                                if (res.d.ug == 3 && uid == null) {
                                    return;
                                }
                            }


                            //获取图片高度等
                            var img = new Image();
                            img.src = util.formatImgUrl(res.d.p, 750, 800, 3, 100, "png");
                            var rate = 0.3;
                            img.onload = function () {
                                rate = img.height * 100 / img.width;
                                that.appendStyle(_show);
                            };

                            var isTop = res.d.fp == 1;
                            var hasCloseBtn = res.d.hcb;
                            var $temp;
                            var finish = false;


                            //顶部
                            if (!isTop && location.href.toLowerCase().indexOf("/list") > -1 && $("#loadmsg").length > 0 && $("#loadmsg").text() != "" && $("#loadmsg").css("display") != "none") {
                                $temp = $("#loadmsg");
                                finish = true;
                            }
                            else {
                                $temp = $(".wrap").eq(0);
                            }


                            var $fixedBottom = null;
                            var count = 0;

                            while (that.isHomePage && !isTop && !finish && count < 10) {
                                var $children = $temp.children();
                                var $lastChild = $children.last();
                                if ($children.length > 0) {
                                    $temp = $children.last();
                                    var _count = 0;
                                    while (true && _count < 10) {
                                        if ($temp.css("position") == "fixed" || $temp.css("position") == "absolute" || $temp.css("display") == "none" || $temp.css("display") == "table-cell" || $temp.css("display").indexOf("flex") > -1 || $temp.css("display").indexOf("box") > -1) {
                                            if ($temp.css("position") == "fixed" && $temp.css("bottom") == "0px")
                                                $fixedBottom = $temp;

                                            var $curent = $temp;
                                            $temp = $temp.prev();
                                            if ($temp.length == 0) {
                                                $temp = $curent.parent();

                                                //如果回溯到parent就一定结束了
                                                finish = true;
                                            }
                                        }
                                        else
                                            break;

                                        _count++;
                                    }
                                }
                                else
                                    break;

                                count++;
                            }

                            that.paddingElement = $temp;

                            that.paddingOrigin = isTop ? that.paddingElement.css("margin-top") : that.paddingElement.css("margin-bottom");

                            function _show() {
                                $("body").append('<div class="ad-slot ' + (isTop ? "top" : "bottom") + '-fiexd" style="padding-top:' + rate
                                    + '%;' + ($fixedBottom != null ? "bottom:" + $fixedBottom.height() + "px" : "") + '"><a href="javascript:void(0)" class="link" style="background-image:url(' + "'" + img.src + "')" + '"'
                                    + ((res.d.rurl || "" != "") ? ' data-href="' + res.d.rurl + '"' : '') + '></a>' +
                                    (hasCloseBtn ? '<i class="ad-slot-btn"  ' + "data-id=" + res.d.id + " data-pid=" + res.d.pid + " data-tt=" + res.d.tt + " data-istop=" + isTop + '></i>' : '') + '</div>')
                                //首页
                                var height = (img.height / img.width * $(document).width())
                                if (!isTop && that.isHomePage) {
                                    that.paddingElement.css("margin-bottom", height + "px");
                                }
                                else {
                                    //var $header = $("header");
                                    //$header.css("top", height + "px");
                                    //that.paddingElement.css("margin-top", height + "px");
                                }
                            }

                            var found = records.filter(function (item) { return item.pid == res.d.pid && item.id == res.d.id });
                            var now = new Date();
                            if (found.length > 0) {
                                found[0].showDate = now.toLocaleDateString();
                            }
                            else {
                                records.push({ pid: res.d.pid, id: res.d.id, tt: res.d.tt, showDate: now.toLocaleDateString() });
                            }

                            if (records.length > 0)
                                util.setCookie(that.recordCookie, JSON.stringify(records), that.recordDuration, "/", that.domain);
                        }
                    }, errorCallback: function (res) { }
                }, 1);
            },
            event: function (id, pid, tt, isTop) {
                var that = this;
                $(document).on("click", ".ad-slot-btn", function () {
                    var id = $(this).data("id");
                    var pid = $(this).data("pid");
                    var tt = $(this).data("tt");
                    var isTop = $(this).data("istop");

                    $('.ad-slot').remove();

                    if (!isTop)
                        that.paddingElement.css("margin-bottom", that.paddingOrigin);

                    if (isTop) {
                        //$("header").css("top", "0px");
                        //that.paddingElement.css("margin-top", that.paddingOrigin);
                    }

                    var records = JSON.parse(util.getCookie(that.recordCookie)) || [];
                    var found = records.filter(function (item) { return item.pid == pid && item.id == id });
                    var now = new Date();
                    var nowms = now.getTime();
                    if (found.length > 0) {
                        found[0].closedTime = nowms;
                    }
                    else {
                        records.push({ pid: pid, id: id, tt: tt, showDate: now.toLocaleDateString(), closedTime: nowms });
                    }

                    if (records.length > 0)
                        util.setCookie(that.recordCookie, JSON.stringify(records), that.recordDuration, "/", that.domain);
                })
            },
            //加载浮动广告需要的css
            appendStyle: function (cb) {
                var that = this;
                var style = document.createElement("style");
                style.innerHTML = ".ad-slot{position:fixed;left:0;width:100%;z-index:998;}" +
                    ".ad-slot.active{display:none}" +
                    ".ad-slot.top-fiexd{top:0}" +
                    ".ad-slot.bottom-fiexd{bottom:0}" +
                    ".ad-slot .link{position:absolute;left:0;top:0;width:100%;height:100%;background-repeat:no-repeat;background-position:0 0;background-size:100% 100%}" +
                    ".ad-slot .ad-slot-btn{position:absolute;top:0.2667rem;right:0.2667rem;background:url(http://i1.mallcoo.cn/sp_mall/5ct3f2a1-c378-4a3e-b507-3a7e386dd59a_500x1_3_0_0.png) no-repeat;background-size:0.667rem auto;width:0.667rem;height:0.667rem}" +
                    ".ad-slot .ad-slot-btn.active{display: none;}";
                document.body.appendChild(style);
                if ("onload" in style) {
                    style.onload = cb.bind(that);
                }
                else {
                    style.onreadystatechange = function () {
                        if (/loaded|complete/.test(style.readyState)) {
                            cb.call(that);
                        }
                    }
                }
            },
            isWeiXin: function () {
                var ua = window.navigator.userAgent.toLowerCase();
                if (ua.match(/MicroMessenger/i) == 'micromessenger') {
                    return true;
                }
                else {
                    return false;
                }
            }
        }
        app.onAction(function () {
            floatAD.check();
            floatAD.event();
        })
    })();
/******************************浮动广告 end**********************************/
// 全局协议弹窗
; (function () {
    var globalProtocol = {
        uid: '',
        mid: '',
        token: '',
        agreementList: [],
        agreementIDList: [],
        init: function () {
            if (window.location.host.indexOf('mallcoo.cn') != -1 && !this.isInWechatMP() && !this.isInAliMP()) {
                this.mid = util.getCookie('_mid');
                this.uid = util.getCookie('_uid');
                this.token = util.getCookie('_token');
                if (!this.testPathName() && this.token) {
                    this.getProtocol();
                }
            }
        },
        isInWechatMP: function () {
            var isInWxWebView = window.IsWXminiprogramEnv && wx.miniProgram ? true : false;
            return (navigator.userAgent.match(/micromessenger/i) && navigator.userAgent.match(/miniprogram/i)) || window.__wxjs_environment === 'miniprogram' || isInWxWebView;
        },
        isInAliMP: function () {
            var ua = window.navigator.userAgent.toLowerCase();
            return (ua.match(/AlipayClient/i) == 'alipayclient') || window.IsAliminiprogramEnv;
        },
        api: function () {
            return window.location.origin + '/api/user/';
        },
        testPathName: function () {
            var pathname = decodeURIComponent(window.location.pathname);
            var regArr = [{
                reg: '\/user\/\\d{5}\/login',
                title: '登录页',
            }, {
                reg: '\/passport\/\\d{5}\/login',
                title: '登录页',
            }, {
                reg: '\/user\/\\d{5}\/register',
                title: '注册页',
            }, {
                reg: '\/user\/loginout',
                title: '退登页',
            }, {
                reg: '\/user\/\\d{5}\/obc',
                title: '开卡页',
            }, {
                reg: '\/user\/\\d{5}\/changecard',
                title: '换绑卡',
            }, {
                reg: '\/user\/\\d{5}\/changemobile',
                title: '修改手机号',
            }, {
                reg: '\/user\/\\d{5}\/Password',
                title: '修改密码',
            }, {
                reg: '\/home\/\\d{5}\/Mall\/About',
                title: '注销用户页面',
            }, {
                reg: '\/user\/\\d{5}\/Info',
                title: '登出个人信息',
            }, {
                reg: '\/user\/\\d{5}\/UserAgreement',
                title: '用户协议',
            }, {
                reg: '\/\\d{5}\/ALi\/MemberUser',
                title: '旧，口碑会员卡',
            }, {
                reg: '\/\\d{5}\/ALi\/UnionMemberUser',
                title: '阿里云Mall',
            }, {
                reg: '\/\\d{5}\/ALi\/ISVAuthPage',
                title: '阿里商圈授权',
            }, {
                reg: '\/\\d{5}\/ALi\/NotAccess',
                title: '',
            }, {
                reg: '\/home\/\\d{5}\/Error',
                title: '',
            }, {
                reg: '\/custom\/\\d{5}\/weixin/activate',
                title: '',
            }, {
                reg: '\/passport\/\\d{5}\/MP\/AcceptWeiXinOpenID',
                title: '跳转中间页',
            }];

            var isMatch = regArr.some(function (item) {
                return new RegExp(item.reg, 'gi').test(pathname);
            });

            return isMatch;
        },
        initProtocolDomEvent: function () {
            var that = this;
            $(document).on('click', '#gProCancel', function () {
                that.cancelProtocol();
            });
            $(document).on('click', '#gProConfirm', function () {
                if (that.isBtnDisabled()) return;
                that.confirmProtocol();
            });
            $(document).on('click', '#gProViewConfirm', function () {
                that.removeViewModal();
            });
            $(document).on('click', '#gProAllCheckbox', function () {
                const isCheckAll = that.agreementList.every(function (item) { return item.IsDefultChecked });
                that.agreementList.forEach(function (item) {
                    item.IsDefultChecked = !isCheckAll;
                });
                that.refreshAgreementStatus();
            });
            $(document).on('click', '#gProGroup .js-gPro-checkbox', function (e) {
                var dataset = e.currentTarget.dataset;
                var index = dataset.index;
                that.agreementList[index].IsDefultChecked = !that.agreementList[index].IsDefultChecked;
                that.refreshAgreementStatus();
            });
            $(document).on('click', '#gProGroup .js-gPro-link', function (e) {
                var dataset = e.currentTarget.dataset;
                var type = dataset.type;
                var index = dataset.index;
                var config = that.agreementList[index].Config;

                 // 调用接口获取用户协议
                that.getAgreementContent(config, function(res) {
                    var agreementname = '';
                    var agreementcontent = '';
                    if (type === 'agre') {
                        agreementname = res.AgreementName;
                        agreementcontent = res.AgreementContent;
                    } else if (type === 'private') {
                        agreementname = res.PrivacyAgreementName;
                        agreementcontent = res.PrivacyAgreementContent;
                    }
                    that.renderViewModal({
                        AgreementName: agreementname,
                        AgreementContent: agreementcontent
                    });
                });
            });
        },
        removeAgreementModal: function () {
            // 数据重置
            this.agreementList = [];
            this.agreementIDList = [];

            // 移除dom
            var h = document.getElementById('globalproModal1Html');
            var c = document.getElementById('globalproModal1Css');
            h && h.parentNode.removeChild(h);
            c && c.parentNode.removeChild(c);
            this.modalHelp().beforeClose();
        },
        removeViewModal: function () {
            var h = document.getElementById('globalproModalHtml');
            var c = document.getElementById('globalproModalCss');
            h && h.parentNode.removeChild(h);
            c && c.parentNode.removeChild(c);
        },
        modalHelp: function () {
            var scrollTop;
            return {
                afterOpen: function () {
                    scrollTop = $(window).scrollTop();
                    $('body').addClass('globalpro-modal-open').css({ top: -scrollTop + 'px' });
                },
                beforeClose: function () {
                    $('body').removeClass('globalpro-modal-open').css({ top: '' });
                    $(window).scrollTop(scrollTop);
                }
            };
        },
        isBtnDisabled: function () {
            var isDisabled = this.agreementList.length ? this.agreementList.filter(function (item) {
                return item.IsForcedConfirmation;
            }).some(function (item) { return !item.IsDefultChecked }) : true;
            return isDisabled;
        },
        refreshAgreementStatus: function () {
            var checkAll = this.agreementList.every(function (item) { return item.IsDefultChecked; });
            var agreementIDList = this.agreementList.filter(function (item) { return item.IsDefultChecked; }).map(function (item) { return item.ID });

            // 全选按钮状态
            $('#gProAllCheckbox .mc-protocol-checkbox').toggleClass('active', checkAll);

            // 单选按钮状态
            for (var i = 0; i < this.agreementList.length; i++) {
                $('#gProGroup').find('.mc-protocol-item .mc-protocol-checkbox').eq(i).toggleClass('active', this.agreementList[i].IsDefultChecked);
            }

            // 提交按钮状态
            $('#gProConfirm').toggleClass('disabled', this.isBtnDisabled());

            // 提交的ID列表
            this.agreementIDList = agreementIDList;
        },
        renderAgreementModal: function () {
            var modal1StyleElem = document.createElement("style");
            var modal1HtmlElem = document.createElement("div");
            modal1StyleElem.setAttribute('id', 'globalproModal1Css');
            modal1HtmlElem.setAttribute('id', 'globalproModal1Html');

            var modalStyleStr = 'body.globalpro-modal-open {position: fixed;width: 100%;}'
                + '.globalpro-modal-mask{position:fixed;left:0;top:0;width:100%;height:100%;background:rgba(0,0,0,.6);z-index:1000}'
                + '.globalpro-modal{position:fixed;left:50%;top:50%;-webkit-transform:translate(-50%,-50%);transform:translate(-50%,-50%);width:85%;background:#fff;z-index:1001;border-radius:16px;overflow:hidden}'
                + '.globalpro-modal .globalpro-modal-head{padding:24px 16px 12px;text-align:center;font-size:18px;font-weight:700;color:#000;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}'
                + '.globalpro-modal .globalpro-modal-body{padding-bottom:22px}'
                + '.globalpro-modal .globalpro-modal-infor{font-size:16px;font-weight:400;color:#333}'
                + '.globalpro-modal .globalpro-modal-infor .infortext{color:#f5a623;word-break:break-all}'
                + '.globalpro-modal .globalpro-modal-footer{padding:0px 16px 9px}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn{width: 100%;display:-webkit-flex;display:flex;-webkit-align-items:center;align-items:center;-webkit-justify-content:center;justify-content:center;height:40px;font-size:16px;border-radius:20px}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:nth-of-type(1){background:linear-gradient(90deg,#f5a623 0,#ff722b 100%);color:#fff}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:nth-of-type(2){color:#999;background:transparent}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn.disabled{background:#ddd!important}'
                + '.mc-protocol .mc-protocol-desc{font-size:16px;color:#444;font-weight:400;line-height:25px;padding:0 16px}'
                + '.mc-protocol .mc-protocol-allcheck{display:-webkit-flex;display:flex;-webkit-align-items:center;align-items:center;margin-top:8px;margin-bottom:16px;padding:0 16px}'
                + '.mc-protocol .mc-protocol-allcheck .mc-protocol-label{font-size:14px;color:#999}'
                + '.mc-protocol .mc-protocol-allcheck .mc-protocol-sall{margin-left:auto;font-size:12px;color:#999;display:-webkit-flex;display:flex;-webkit-align-items:center;align-items:center}'
                + '.mc-protocol .mc-protocol-allcheck .mc-protocol-sall .mc-protocol-checkbox{margin-right:5px}'
                + '.mc-protocol .mc-protocol-checkbox{display:inline-block;vertical-align:middle;width:14px;height:14px;line-height:14px;border:1px #ccc solid;border-radius:4px;margin-right:5px;}'
                + '.mc-protocol .mc-protocol-checkbox.active{background-color:#f5a623;border-color:#f5a623;text-align:center}'
                + '.mc-protocol .mc-protocol-checkbox.active::after{content:"\\e91d";color:#fff;font-family:"smcfont";font-size:12px;-webkit-transform:scale(0.8);transform:scale(0.8);display:inline-block;vertical-align:top}'
                + '.mc-protocol .mc-protocol-scroll{max-height:250px;overflow-y: auto;-webkit-overflow-scrolling:touch;}'
                + '.mc-protocol .mc-protocol-group{padding:0 16px}'
                + '.mc-protocol .mc-protocol-group .mc-protocol-item{display:-webkit-flex;display:flex}'
                + '.mc-protocol .mc-protocol-group .mc-protocol-item:not(:first-child){margin-top:16px}'
                + '.mc-protocol .mc-protocol-group .mc-protocol-item .mc-protocol-text{flex:1;min-width:0;line-height:16px;font-size:12px;color:#999;word-break:break-all}'
                + '.mc-protocol .mc-protocol-group .mc-protocol-item .mc-protocol-text .mc-protocol-cur{color:#f5a623}';

            var modalContent = '';

            if (this.agreementList.length) {
                modalContent += '<div class="mc-protocol-allcheck"><div class="mc-protocol-label">协议授权</div><div class="mc-protocol-sall" id="gProAllCheckbox"><div class="mc-protocol-checkbox"></div>全部授权</div></div>'
                    + '<div class="mc-protocol-scroll"><div class="mc-protocol-group" id="gProGroup">';

                for (var i = 0; i < this.agreementList.length; i++) {
                    var item = this.agreementList[i];
                    var content = '';

                    if (item.IsAgreementContent) {
                        content += ((item.AgreementShowType === 0 || item.AgreementShowType === 2) && !!item.AgreementName ? '<span class="mc-protocol-cur js-gPro-link" data-index="' + i + '" data-type="agre">《' + item.AgreementName + '》</span>' : '')
                            + (item.AgreementShowType === 0 && !!item.AgreementName && !!item.PrivacyAgreementName?'及':'')
                            + (item.AgreementShowType === 0 && !!item.PrivacyAgreementName ? '<span class="mc-protocol-cur js-gPro-link" data-index="' +i + '" data-type="private">《' + item.PrivacyAgreementName + '》</span>' : '')
                            + (item.AgreementShowType === 1 && !!item.AgreementDiyContent ? '<span class="mc-protocol-cur">' + item.AgreementDiyContent + '</span>' : '');
                    }

                    var checkItemHtml = '<div class="mc-protocol-item">'
                        + '<div class="mc-protocol-checkbox js-gPro-checkbox" data-index="' + i + '"></div>'
                        + '<div class="mc-protocol-text">'
                        + (!!item.TipsCopywritingPrefix ? '<span class="mc-protocol-tip js-gPro-checkbox" data-index="' + i + '">' + item.TipsCopywritingPrefix + '</span>' : '')
                        + content
                        + '</div>'
                        + '</div>';

                    modalContent += checkItemHtml;
                }

                modalContent += '</div></div>';
            }

            var modalHtmlStr = '<div class="globalpro-modal-mask"></div>'
                + '<div class="globalpro-modal">'
                + '<div class="globalpro-modal-head">协议授权</div>'
                + '<div class="globalpro-modal-body">'
                + '<div class="globalpro-modal-infor">'
                + '<div class="mc-protocol">'
                + '<div class="mc-protocol-desc">请使用前查阅并充分了解以下相关信息，并完成相应操作：</div>'
                + modalContent
                + '</div>'
                + '</div>'
                + '</div>'
                + '<div class="globalpro-modal-footer">'
                + '<button id="gProConfirm" class="globalpro-modal-footer--btn globalpro-modal-footer--btn disabled">授权登录</button>'
                + '<button id="gProCancel" class="globalpro-modal-footer--btn">取消并退出</button>'
                + '</div>'
                + '</div>';

            modal1StyleElem.innerHTML = modalStyleStr;
            modal1HtmlElem.innerHTML = modalHtmlStr;
            document.head.append(modal1StyleElem);
            document.body.append(modal1HtmlElem);
            this.modalHelp().afterOpen();

            // 执行首次渲染
            this.refreshAgreementStatus();
        },
        renderViewModal: function (d) {
            this.removeViewModal();

            var modalStyleElem = document.createElement("style");
            var modalHtmlElem = document.createElement("div");
            modalStyleElem.setAttribute('id', 'globalproModalCss');
            modalHtmlElem.setAttribute('id', 'globalproModalHtml');

            var modalStyleStr = '.globalpro-modal-mask{position:fixed;left:0;top:0;width:100%;height:100%;background:rgba(0,0,0,.6);z-index:1002}'
                + '.globalpro-modal{position:fixed;left:50%;top:50%;-webkit-transform:translate(-50%,-50%);transform:translate(-50%,-50%);width:93.6%;background:#fff;z-index:1003;border-radius:5px;overflow:hidden}'
                + '.globalpro-modal .globalpro-modal-head{padding:18px 18px 15px;text-align:center;font-size:16px;color:#000;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;border-bottom:1px solid #f4f4f4}'
                + '.globalpro-modal .globalpro-modal-body{padding:0 18px;}'
                + '.globalpro-modal .globalpro-modal-inner{padding:13px 0 20px;-webkit-overflow-scrolling:touch;overflow-y:auto;height:62vh}'
                + '.globalpro-modal .globalpro-modal-footer{display:flex;border-top:1px solid #f4f4f4}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn{flex:1;padding:15px 0;font-size:16px;text-align:center}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:not(:first-child){border-left:1px solid #f4f4f4}'
                + '.globalpro-modal .globalpro-modal-footer .globalpro-modal-footer--btn:nth-of-type(2){color:#ff8500}';

            //追加富文本样式
            modalStyleStr += '.xheditorReset {overflow:hidden;font-size:14px;line-height:1.5;}'
                + '.xheditorReset * {max-width:100% !important;}'
                + '.xheditorReset pre {white-space:normal;}'
                + '.xheditorReset pre,'
                + '.xheditorReset p,'
                + '.xheditorReset ol,'
                + '.xheditorReset ul {margin:14px 0;}'
                + '.xheditorReset blockquote,'
                + '.xheditorReset ol,'
                + '.xheditorReset ul {margin-left:10px!important;}'
                + '.xheditorReset ol li {list-style-type: decimal;}'
                + '.xheditorReset ul li {list-style-type: disc;}'
                + '.xheditorReset em {font-style: italic;}'
                + '.xheditorReset u {font-style: italic;}'
                + '.xheditorReset a {color:rgb(0,0,238);}'
                + '.xheditorReset h1 {margin:18.76px 0;font-weight:bold;font-size:28px;}'
                + '.xheditorReset h2 {margin:17.43px 0;font-weight:bold;font-size:21px;}'
                + '.xheditorReset h3 {margin:16.38px 0;font-weight:bold;font-size:16.38px;}'
                + '.xheditorReset h4 {margin:18.62px 0;font-weight:bold;font-size:14px;}'
                + '.xheditorReset h5 {margin:20.04px 0;font-weight:bold;font-size:12px;}'
                + '.xheditorReset h6 {margin:27.96px 0;font-weight:bold;font-size:12px;}'
                + '.xheditorReset table {border-collapse:collapse;border-spacing:0;border:1px solid #ddd;border-width:1px 1px 0 0;}'
                + '.xheditorReset th,.xheditorReset td {padding:3px;border:1px solid #ddd;border-width:0 0 1px 1px;}';

            var modalHtmlStr = '<div class="globalpro-modal-mask"></div>'
                + '<div class="globalpro-modal">'
                + '<div class="globalpro-modal-head">'
                + d.AgreementName
                + '</div>'
                + '<div class="globalpro-modal-body">'
                + '<div class="globalpro-modal-inner">'
                + '<div class="xheditorReset">'
                + d.AgreementContent
                + '</div>'
                + '</div>'
                + '</div>'
                + '<div class="globalpro-modal-footer">'
                + '<div id="gProViewConfirm" class="globalpro-modal-footer--btn">关闭</div>'
                + '</div>'
                + '</div>';

            modalStyleElem.innerHTML = modalStyleStr;
            modalHtmlElem.innerHTML = modalHtmlStr;
            document.head.append(modalStyleElem);
            document.body.append(modalHtmlElem);
        },
        getProtocol: function () {
            this.removeAgreementModal();
            var that = this;
            var postData = {
                MallID: this.mid,
                UserID: this.uid,
                Header: { Token: this.token }
            };
            invokeAPI(this.api() + 'Agreement/NewCheckUserAgreementConfirm', postData, {
                successCallback: function (res) {
                    if (res.m == 1) {
                        if (res.d && res.d.IsNeedConfirmation) {
                            var userAgreementList = [];
                            var Type = res.d.Type

                            if (res.d.UserAgreement) {
                                var ID = res.d.UserAgreement.ID;
                                var AgreementShowType = res.d.UserAgreement.AgreementShowType;
                                var AgreementDiyContent = res.d.UserAgreement.AgreementDiyContent;
                                var AgreementName = res.d.UserAgreement.AgreementName;
                                var PrivacyAgreementName = res.d.UserAgreement.PrivacyAgreementName;
                                var IsForcedConfirmation = res.d.UserAgreement.IsForcedConfirmation;
                                var IsDefultChecked = res.d.UserAgreement.IsDefultChecked;

                                if (AgreementShowType === 0 || AgreementShowType === 1) {
                                    userAgreementList = [{
                                        ID: ID,
                                        TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
                                        IsAgreementContent: true,
                                        AgreementName: AgreementName,
                                        PrivacyAgreementName: PrivacyAgreementName,
                                        AgreementDiyContent: AgreementDiyContent,
                                        AgreementShowType: AgreementShowType,
                                        IsForcedConfirmation: IsForcedConfirmation,
                                        IsDefultChecked: IsDefultChecked,
                                        Type,
                                        UserAgreementID: ID,
                                        Config: {
                                            Title: AgreementName,
                                            ID,
                                            Type,
                                            AgreementShowType,
                                        },
                                        Config1: {
                                            Title: PrivacyAgreementName,
                                            ID,
                                            Type,
                                            AgreementShowType,
                                        },
                                    }];
                                } else if (AgreementShowType === 2) {
                                    if (res.d.CustomUserAgreementList && res.d.CustomUserAgreementList.length) {
                                        res.d.CustomUserAgreementList.forEach(function (item) {
                                            item.AgreementShowType = AgreementShowType;
                                            item.Type = Type
                                            item.UserAgreementID = ID
                                            item.Config = {
                                              Title: item.AgreementName,
                                              ID: item.ID,
                                              Type,
                                              AgreementShowType,
                                            }
                                        });
                                        userAgreementList = res.d.CustomUserAgreementList;
                                    }
                                }

                                that.agreementList = userAgreementList;
                                that.renderAgreementModal();
                                that.initProtocolDomEvent();
                            }
                        }
                    }
                }, errorCallback: function (res) { }
            }, 1);
        },
        cancelProtocol: function () {
            this.removeAgreementModal();
            window.location.href = window.location.origin + '/a/user/' + this.mid + '/loginout';
        },
        confirmProtocol: function () {
            var that = this;
            var postData = {};
            if (this.agreementList[0].AgreementShowType === 2) {
                postData = {
                    MallID: this.mid,
                    UserID: this.uid,
                    Type: this.agreementList[0].Type,
                    UserAgreementID: this.agreementList[0].UserAgreementID,
                    IsConfirmationCustomAgreement: true,
                    CustomAgreementIDList: this.agreementIDList,
                    Header: { Token: this.token }
                };
            } else {
                postData = {
                    MallID: this.mid,
                    UserID: this.uid,
                    Type: this.agreementList[0].Type,
                    UserAgreementID: this.agreementList[0].UserAgreementID,
                    Header: { Token: this.token }
                };
            }
            invokeAPI(this.api() + 'Agreement/NewUserAgreementConfirm', postData, {
                successCallback: function (res) {
                    if (res.m == 1) {
                        that.removeAgreementModal();
                    } else {
                        lib && lib.showError(res.e);
                    }
                }, errorCallback: function (res) { }
            }, 1);
        },
        getAgreementContent: function(params, cb) {
            var postData = { 
                MallID: util.getCookie('_mid'),
                ID: params.ID,
                Type: params.Type,
                AgreementShowType: params.AgreementShowType,
            };
            invokeAPI(this.api() + 'Agreement/GetUserAgreementContent', postData, {
                successCallback: function (res) {
                    if(res != null && res.m === 1 && res.d != null){
                        cb && cb({
                            AgreementName: params.Title,
                            AgreementContent: res.d.AgreementContent,
                            PrivacyAgreementName: params.Title,
                            PrivacyAgreementContent: res.d.PrivacyAgreementContent,
                        })
                    }
                },
            });
        }
    }
    app.onAction(function () {
        globalProtocol.init();
    });
})();
/******************************测试商场加水印 start**********************************/
; (function () {
    var globalWatermark = {

        api: function () {
            return window.location.origin + "/api/home/";
        },
        setStyle: function () {
            var head =
                document.head || document.getElementsByTagName("head")[0];
            var css = document.createElement("style");

            css.innerHTML = '.watermark{ position: fixed;left: 0;top: 0;width: 100%;pointer-events: none;z-index:1000;}'
                + '.watermark .img{mix-blend-mode: multiply;}'
            head.appendChild(css);
        },
        creatDom: function () {
            var html =
                '<div class="watermark"><img class="img" src="https://i1.mallcoo.cn/sp_mall/7a00ge80-8d29-442a-85c7-3f08600ec32b.png" width="100%"/></div>';
            $("body").append(html);
        },
        init: function () {
            var that = this;
            var postData = {
                ID: util.getCookie("_mid"),
            };
            invokeAPI(
                that.api() + "Mall/Get",
                postData,
                {
                    successCallback: function (res) {
                        if (res.m == 1) {
                            let result = res.d;
                            //如果是正式商场的测试mallid  商场类型（1.正式，2.测试）
                            if (result.MallType == 2) {
                                that.setStyle();
                                that.creatDom();
                            }
                        }
                    },
                    errorCallback: function (res) { },
                },
                1
            );
        },
    };
    app.onAction(function () {
        globalWatermark.init();
    });
})();
/******************************测试商场加水印 end**********************************/