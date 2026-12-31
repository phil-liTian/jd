var custom_center = {
    iconlist: [],
    cardindex: 0,
    cardtitle:'',
    init: function () {
        var _this = this;
        _this.getMallCardList();

        //使用会员卡
        $(document).tapDelegate('#c_cardPhoto', function () {
            userCenter.getMallCardQrCode();
            window.scrollTo(0, 0);
            $('.mask').addClass('fix-top');
            if ($('#card_style_box').data('cardstyle') != '2') {
                $('.mask').show();
                $('.card-QRCode').show();
            }
            $('.user-close').click(function () {
                clearTimeout(usercenter_t);
                $('.mask').removeClass('fix-top');
                $('.mask').hide();
                $('.card-QRCode').hide();
            });
        });

    },
    getMallCardList: function () {
        var _this = this;
        var n = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "User/GetMemberRaidersCard", n, {
            successCallback: function (n) {
                if (n != null && n.d != null) {
                    for (var i in n.d.MemberCardConfigList) {
                        var info = n.d.MemberCardConfigList[i];
                        if (info.ID == n.d.MenberCardConfigID) {
                            _this.cardtitle = info.Title;
                            _this.cardindex = i;
                            _this.getUserInfo();
                        }

                    }
                }
            }
        })
    },
    getIcons: function (module) {
        var _this = this;
        var postData = {
            MallID: $mid,
            Code: module
        }
        invokeAPI($SiteDomain_Custom_API + "Common/GetIconList", postData, {
            successCallback: function (res) {
                if (res.d.length > 0) {
                    if (res.d[_this.cardindex] != null) {
                        var str = res.d[_this.cardindex].Icon;
                        if(!_this.isEmpty(str)){
                            var imgUserCard = util.formatImgUrl(str, 710, 420);
                            $('#c_cardPhoto').attr('src', imgUserCard);
                        }
                       
                    }
                }
            }
        });
    },
    getUserInfo: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_Custom_API + "common/GetUserInfo", postData, {
            successCallback: function (res) {
                if(res.d != null){
                    if (res.d.Gender == 1) {
                        _this.getIcons('YSFZ_MemberCardImage_M');
                    } else {
                        _this.getIcons('YSFZ_MemberCardImage_W');
                    }
                }
            }
        }, 1);
    },
    //判断空字符串
    isEmpty: function (obj) {
        if (typeof obj == "undefined" || obj == null || obj == "") {
            return true;
        } else {
            return false;
        }
    },
}

custom_center.init();