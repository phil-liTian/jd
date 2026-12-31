var page = {

    event: function () {
        var _this = this;
        $(function () {
            new FastClick(document.body);

            //点击会员卡二维码出弹框
            $('#use_card').click(function () {
                window.scrollTo(0, 0);
                $('.mask').addClass('fix-top');
                $('.mask').show();
                $('.card-QRCode').show();
                $('.user-close').click(function () {
                    $('.mask').removeClass('fix-top');
                    $('.mask').hide();
                    $('.card-QRCode').hide();
                });
            });

            //禁止阴影滚动
            document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        });
    },

    //获取用户信息及卡信息
    getPersonalCenterInfo: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }

        invokeAPI($SiteDomain_User_API + 'user/GetUserAndMallCard', postData, {
            successCallback: function (res) {

                var infocode = doT.template($('#card_code').html());
                var strcode = infocode(res.d);
                $("#card_QRcode").html(strcode);
            }, errorCallback: function () {

            }
        });

    },
    //分割卡号
    splitCardNumber: function (cardnoArr) {
        var cardnoformat = "";
        for (var i = 0; i < cardnoArr.length; i++) {
            if ((i + 1) % 4 != 0) {
                if (cardnoArr.length > i) {
                    cardnoformat += cardnoArr[i];
                }
            } else {
                if (cardnoArr.length > i) {
                    cardnoformat += (cardnoArr[i] + " ");
                }
            }
        }
        return cardnoformat;
    },
    getFocusPhotos: function () {
        var postData = {
            MallID: $mid,
            Code: 'CFDYC_TicketBarrier'
        }
        invokeAPI($SiteDomain_API + "YDYun/GetFocusPhotos", postData, {
            successCallback: function (res) {

                if (res.d != null && res.d.length > 0) {
                    $('#cardNoteHref').show();

                    var imgurl = util.formatImgUrl(res.d[0].Photo, 345 * 2, 120 * 2, 1, 100);
                    if (!util.isNullOrEmpty(res.d[0].Url)) {
                        $('#cardNoteHref').attr('data-href', res.d[0].Url);
                    }
                    $('#cardNoteImage').attr('src', imgurl);
                }
            },
            errorCallback: function (err) {

            }
        });
    }

}
