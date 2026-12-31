var page = {
    CardLevel: '',
    selectindex:0,
    getUserInfo: function () {
        that = this;
        var requestData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_Custom_API + "Common/GetUserAndMallCard", requestData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    if (res.d.Avatar && !util.isNullOrEmpty(res.d.Avatar)) {
                        var i = util.formatImgUrl(res.d.Avatar, 100, 100);
                        $(".membersvip-photo").attr("src", i);
                    }
                    $(".login .cardLevel").text(res.d.CardTitle);
                    $(".login .cardintegral").text(res.d.Bonus)
                    $(".login .integral").text("当前积分")
                    $(".login").removeClass("hide")
                    $(".nologin").addClass("hide")
                    that.CardLevel = res.d.CardLevel;
                    that.getAllCard();
                }
            },
            errorCallback: function (res) {
                if (res.d == null) {
                    return false;
                }
            }
        })
    },
    getAllCard: function () {
        var that = this;
        let data = {
            mallId: $mid
        };
        invokeAPI($SiteDomain_Custom_API + "HGY/HGYCards", data
            , {
                successCallback: function (res) {
                if (res.m == 1) {
                    res.d.list.forEach((item,index) => {
                        item.img = util.formatImgUrl(item.CardImg, 640, 320);
                        if (item.CardLevel == that.CardLevel) {
                            that.selectindex = index;
                        }
                    })
                    var str = doT.template($('#templeCardList').html())(res.d.list);
                    $('.CardList').html(str);
                    that.bindEvents();
                    if (that.selectindex) {
                        that.mySwiper.slideTo(that.selectindex);
                    }
                }
            },
            errorCallback: function (res) {
                console.log(res);
                if (res.d == null) {
                    return false;
                }
            }
        })
    },
    getCardDetail: function (cardid) {
        var requestData = {
            MallId: $mid,
            CardId: cardid
        };
        invokeAPI($SiteDomain_Custom_API + "HGY/HGYCardDetail", requestData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    res.d.forEach(item => {
                        item.img = util.formatImgUrl(item.TitleImage, 60, 60, 0, true, 100, "png");
                    })
                    var str = doT.template($('#templeCardDetail').html())(res.d);
                    $('.membersvip-nav').html(str);
                }
            },
            errorCallback: function (res) {
                console.log(res);
                if (res.d == null) {
                    return false;
                }
            }
        })
    },
    bindEvents: function () {
        var that = this;
        if ($("#swiper-vipcontainer .swiper-slide").length > 1) {
            that.mySwiper = new Swiper("#swiper-vipcontainer", {
                autoplay: false,
                loop: true,
                spaceBetween: 0,
                preloadImages: true,
                updateOnImagesReady: true,
                slidesPerView: 'auto',
                centeredSlides: true,
                autoplayDisableOnInteraction: false,
                pagination: { el: '.swiper-pagination', clickable: true },
                on: {
                    slideChangeTransitionEnd: function () {
                        var $slide = $(this.slides[this.activeIndex]),
                            index = $slide.data('swiper-slide-index'),
                            txt = $slide.data('swiper-txt');
                        $('#membersvip-pop').addClass('hide');
                        that.getCardDetail($(this.slides[this.activeIndex]).attr("data-cardid"));
                        $('#swiperTxt').text(txt);
                        //$('.membersvip-nav').addClass('hide');
                        //$('.membersvip-nav' + index).removeClass('hide');

                    }
                }
            });
        }

        $('body').on('click', '.membersvip-navitem', function (e) {
            that.eventList.navItemHandle(e);
        });
        $('#membersvip-pop .membersvip-popclosse').on('click', function () {
            $('#membersvip-pop').addClass('hide')
        })
    },
    eventList: {
        navItemHandle: function (e) {
            var $this = $(e.currentTarget),
                src = $this.find('.membersvip-navimg').attr('src'),
                tit = $this.find('.membersvip-navtxt').text(),
                con = $this.data('con') || '',
                $href=$this.data('href'),
                $membersvip = $('#membersvip-pop');
            if ($href) {
                app.gotoPage($href);
            } else {
                $membersvip.find('.membersvip-popimg').attr('src', src);
                $membersvip.find('.membersvip-poptxt').text(tit);
                $membersvip.find('.membersvip-popcon').html(con);
                $membersvip.removeClass('hide');
            }
        }
    },
    init() {
        if ($IsLogin) {
            $(".membersvip-nologin").removeClass("membersvip-nologin")
            this.getUserInfo();
        } else {
            this.getAllCard(0);
        }
        $(".membersvip-how").click(function () {
            app.gotoPage($SiteDomain + $mid + "/HGY/MemberUpgrade");
        })
        $(".nologin").click(() => {
            app.gotoPage($SiteDomain_UserCenter_WebSite + $mid + '/login/?_ops_id=20000&_ops_data=' + encodeURIComponent("花果园会员权益") + 'redirectUrl=' + encodeURIComponent(window.location.href));
        });
    }
}
app.onReady(function () {
    page.init()
});
app.onAction(function () {

});