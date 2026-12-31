window.$mcMoveIcon = { hasHome: false, hasRefresh: false, hasTop: true };
$st_isLazy = true;//是否延迟调用埋点方法

var PageAsseEnum = {
    FocusPhotos: 1,
    Menu: 2,
    Row: 9,
    Navigator: 5,
};

var home = {
    Init: function (data) {
        data = JSON.parse(data);
        document.title = data.IndexPage.MallName;
        if (isThirdIndexUrl == 'True') {
            home.setThirdHtml(data.IndexPage.ThirdIndexUrl);
            return;
        }

        var htmlAll = '';
        if (data && data.HtmlList) {
            var myList = data.HtmlList;
            for (i = 0; i < myList.length; i++) {
                if (myList[i]) {
                    htmlAll += myList[i];
                }
            }
        }
        var tempIndex = doT.template($('#indexHtml').html());
        var html = tempIndex(htmlAll)
        $("#div_index").html(html);
        home.focusSwiper();//首页顶部滚屏
        home.initSwiper();//左右、上下 滚屏
        home.focusVideoSwiper();//有视频的首页顶部滚屏
        // 黑白主题（悼念）
        var isGrayTheme = data.IndexPage.GlobalSetting.IsGrayTheme
        if(typeof isGrayTheme=='boolean' && isGrayTheme){
            document.documentElement.style["-webkit-filter"] = "grayscale(100%)";
        }
    },
    //首页顶部滚屏
    focusSwiper: function () {
        if ($("#div_index").children(".swiper-container").find('.swiper-slide').length > 1) {
            var swiper = new Swiper('.swiper-container-top', {
                pagination: '.swiper-top',
                paginationClickable: true,
                autoplay: 5000,
                loop: true, //自动循环

                autoplayDisableOnInteraction: false,
                prevButton: '.swiper-button-prev',
                nextButton: '.swiper-button-next'
            });
        }
    },
    //左右、上下 滚屏
    initSwiper: function () {
        home.initOneSwiper(1);//单图
        home.initOneSwiper(1, 'vertical');//单图上下滚屏
        home.initOneSwiper(3);//三图
        home.initOneSwiper(4);//四图
        home.initOneSwiper(6);//六图
    },
    initOneSwiper: function (slideCount, direction) {
        direction = direction || 'horizontal';
        var drtClass = direction == 'vertical' ? 'tmpl-slide-vert' : 'tmpl-slide-horz';
        //temp5多图滚动
        new Swiper(".temp5 .swiper-container.tmpl-slide" + slideCount + ":not(.swiper-container-horizontal)." + drtClass, {
            pagination: ".temp5 .swiper-pagination",
            slidesPerView: slideCount,
            paginationClickable: true,
            autoplay: 3000,
            loop: true,  //手动循环
            autoplayDisableOnInteraction: false,
            direction: direction
        });
    },
    //有视频的首页顶部滚屏
    focusVideoSwiper: function () {
        if ($("#div_index .video-swiper").children(".swiper-container").find('.swiper-slide').length > 1) {
            var swiper = new Swiper('.swiper-container-video', {
                pagination: '.swiper-top',
                paginationClickable: true,

                autoplayDisableOnInteraction: false,
                prevButton: '.swiper-button-prev',
                nextButton: '.swiper-button-next',
                onSlideChangeEnd: function (swiper) {
                    if (swiper.activeIndex == 0) {
                        $(".video-swiper .swiper-pagination").hide()
                        $(".btnVideo").addClass("current").siblings(".btnImage").removeClass("current")
                        $(".swiper-video").get(0).pause();
                        $(".openvideo").show()
                    } else {
                        $(".video-swiper .swiper-pagination").show()
                        $(".btnImage").addClass("current").siblings(".btnVideo").removeClass("current")
                    }
                },
            });
            //视频图片切换
            $(".video-swiper .btnVideo").click(function () {
                $(this).addClass("current").siblings(".btnImage").removeClass("current")
                swiper.slideTo(0)
            })
            $(".video-swiper .btnImage").click(function () {
                $(this).addClass("current").siblings(".btnVideo").removeClass("current")
                swiper.slideTo(1)
            })
        }
    },
    ///倒计时
    ///end：结束时间
    ///$obj：当前倒计时dom
    ///isDay：是否显示天数
    countdown: function (end, $obj, isDay) {
        if (typeof end === 'String' || typeof end === 'string') {
            end = end.replace(/-/g, '/');
        }
        var endD = new Date(end)
        var now = +new Date();
        var leftTime = parseInt((endD - now) / 1000);
        leftTime = leftTime <= 0 ? 0 : leftTime;
        var d = parseInt(leftTime / 86400);
        var s = leftTime % 60;
        var m = parseInt(leftTime / 60 % 60);
        var h = parseInt(leftTime / 3600 % 24);
        var leftText=$obj.find(".left-text").html();
        if (!isDay) {
            if (leftTime >= 86400) {
                h = h + 24 * d;
            }
        }
        if(leftText&& leftText.indexOf("{day}")>=0){
            $obj.find(".left-text").html(leftText.replace("{day}","<span id='spanday'>"+d+"天</span>"))
         }else if(leftText && leftText.lastIndexOf("天")>=0){
            $obj.find(".left-text").find("#spanday").html(d+"天");
         }

        $obj.find('#d').html(d);
        $obj.find('#h').html(util.coverNum(h + '', 2));
        $obj.find('#m').html(util.coverNum(m + '', 2));
        $obj.find('#s').html(util.coverNum(s + '', 2));

        if (leftTime <= 0) {
            return;
        }

        setTimeout(function () {
            home.countdown(endD, $obj, isDay);
        }, 1000);
    },
    //设置第三方首页html
    setThirdHtml: function (url) {
        $.ajax({
            type: "GET",
            url: url,
            context: document.body,
            crossDomain: true,
            success: function (res) {
                if (res) {
                    var body = home.getBody(res);
                    $('#div_index').html(body)
                }
                else {
                    ui_ctrl.showTip('获取第三方首页html失败，请稍后重试！');
                }
            },
            error: function (res) {
                ui_ctrl.showTip('获取第三方首页html异常，请稍后重试！');
            }
        });
    },
    getBody: function (content) {
        var REG_BODY = /<body[^>]*>([\s\S]*)<\/body>/;
        var result = REG_BODY.exec(content);
        if (result && result.length === 2)
            return result[1];
        return content;
    },
    //获取商场信息
    getMallName: function () {
        var postData = {
            ID: $mid
        };
        invokeAPI($SiteDomain_API + "Mall/Get", postData, {
            successCallback: function (res) {
                //分享信息
                $mcShare.Title = res.d.Name;
                $mcShare.Content = res.d.Desc ? util.subHtmlString(res.d.Desc, 0, 40) : '';
                $mcShare.Image = res.d.Logo ? util.formatImgUrl(res.d.Logo, 100, 100) : '';
                statistics.doTrackPv();//埋点方法
            }
        }, 1);
    }
};

// 向上翻滚效果
$.fn.sliderText = function (opts) {
    var defaults = {
        len: 1,
        speed: 1000
    }
    opts = $.extend({}, defaults, opts);
    var $ul = $('.clearfix', this),
        $li = $('.thumb', this),

        li_len = $li.length,
        li_h = $li.height(),
        item_len = Math.ceil(li_len / opts.len),
        slider_h = li_h * opts.len; //单次滚动高度

    $ul.wrap('<div class="slider_wrap"></div>');
    if (opts.count <= 1) {
        return;
    }
    var $ul_duplicate = $ul.clone();
    $('.slider_wrap', this).append($ul_duplicate);

    function animate(n, obj) {
        $('.slider_wrap .clearfix', obj).eq(0).animate({ 'margin-top': -slider_h * n }, opts.speed, function () {
            if (n >= item_len) {
                $('.slider_wrap .clearfix', obj).eq(0).css({ 'margin-top': 0 });
                $('.slider_wrap .clearfix', obj).eq(1).after($('.slider_wrap .clearfix', obj).eq(0));
                n = 0;
            }
            setTimeout(function () { animate(++n, obj); }, opts.speed);
        })
    }
    animate(0, this);
}