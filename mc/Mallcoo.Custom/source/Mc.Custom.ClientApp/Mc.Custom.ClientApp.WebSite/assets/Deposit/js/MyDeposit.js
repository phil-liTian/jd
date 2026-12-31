var MyDeposit = {
    vipcode:"",
    init: function () {
        var _this = this;

        $(".cancelback").on('click', function () {
            var url = $SiteDomain_UserCenter_WebSite + $mid + '/Center';
            app.gotoPage(url);
            //app.backPage();
        });
        $(".redEnvelope").on('click', function () { //发红包
            var url = $SiteDomain + $mid + "/Deposit/sendpacket?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $(".myCooupon").on('click', function () { //储值卡券包
            var url = $SiteDomain + $mid + "/Deposit/storedvaluecard?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });

        $(".gotoobc").on('click', function () {
            var url = $SiteDomain_UserCenter_WebSite + $mid + "/OBC?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $("#openDepositCard").on('click', function () {
            var url = $SiteDomain + $mid + "/Deposit/CardInfo?deposit=open&redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $("#editCardInfo").on('click', function () {
            var url = $SiteDomain + $mid + "/Deposit/CardInfo?deposit=edit&redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $("#payList").on('click', function () {
            var url = $SiteDomain + $mid + "/Deposit/PayList?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $("#storedList").on('click', function () {
            var url = $SiteDomain + $mid + "/Deposit/storedList?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $("#expenseList").on('click', function () {
            var url = $SiteDomain + $mid + "/Deposit/ExpenseList?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });
        $("#editPwd").on('click', function () {
            var url = $SiteDomain + $mid + "/Deposit/EditPwd?redirectUrl=" + encodeURIComponent(location.href);
            app.gotoPage(url);
        });

        $(".delbtn").on('click', function () {
            $(this).parents(".popup").hide();
        });
        $(".giftconfim").on('click', function () {
            $(this).parents(".popup").hide();
        });

        var ref = !0;
        $("#showQRCode,#showQR").on('click', function () {
            _this.getVipSaleQRcode();
        });
        $(".explain1").on('click', function () {
            $('.useExplain').show();
        });
        $('#refresh').on('click', function () {
            ref ? (ref = !1,
            _this.refreshDepositAomunt()) : ui_ctrl.mcDialog("请稍后再试");
            setTimeout(function () {
                ref = !0
            }, 1e4)
        });
        $('#cashpopup').on('click', function () {
            $('.cashpopup').show();   
        });
        $('#giftCard').on('click', function () {
            $('.giftCard').show();
            $('#giftCardID').val('');
            $('#giftCardPwd').val('');
        });
        $('.close').on('click', function () {
            $('.cashpopup').hide();
        });
        $('#goPay').on('click', function () {
            console.log("去支付");
            $('#cash li').each(function () {
                if ($(this).hasClass('current')) {
                    _this.goPay($(this).data('id'), $(this).data('val'));
                }
            })
        });
        $('#giftPay').on('click', function () {
            console.log("礼品卡校验");
            $('.errtips').hide();
            _this.giftCardVerification();
        });

        $("ul#cash").on("click", "li", function () { 
            var cash = $(this).data('val');
            console.log('金额' + cash);
            $(this).addClass("current").siblings().removeClass("current");
            $('#goPay').removeClass('disabled');

        });
        
        $('.inputbox input').bind("input propertychange", function (event) {
            var new1 = $('#giftCardID').val();
            var new2 = $('#giftCardPwd').val();
            if (!util.isNullOrEmpty(new1) && !util.isNullOrEmpty(new2)) {
                $('#giftPay').removeClass('disabled');
            } else {
                $('#giftPay').addClass('disabled');
            }
        });
        $(".invitefd").click(function () {
            var url = $SiteDomain + $mid + '/Deposit/SharePoster';
            app.gotoPage(url);
        });

        _this.GetShareItConfig()
    },
    getDepositInfo: function () {
        var _this = this;
        var postData = {
            MallID: $mid,
            UID: util.getCookie("_uid")
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/GetDepositInfo', postData, {
            successCallback: function (res) {
                if (res.d) {
                    //if (_this.ShareUID) {
                    //    let Linkurl = $SiteDomain + $mid + "/Deposit/Recharge?ShareUID=" + _this.ShareUID;
                    //    app.gotoPage(Linkurl); 
                    //}
                    $(".notOpenCard").hide();
                    $(".hasOpenCard").show();
                    //$(".cardnum").text(res.d.CardNo);
                    _this.vipcode = res.d.CardNo;
                    $("#aomunt").text(res.d.Aomunt);
                    if (res.d.WaitPayCount > 0) {
                        $("#waitPayCount").show();
                        $("#waitPayCount").text("待支付 " + res.d.WaitPayCount);
                    } else {
                        $("#waitPayCount").hide();
                    }
                }
            }, errorCallback: function (err) {
                $(".notOpenCard").show();
                $(".hasOpenCard").hide();
                if(err.m == 403){
                    $("#openCard").show(); return false;
                } else if (err.m == 11403) {
                    $("#cardAlert").show(); return false;
                } else if(err.m == 320){
                    app.gotoPage($login_url); return false;
                }
                //lib.showError(err.e);

            }
        });
    },
    getDepositConfig: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/GetDepositConfig', postData, {
            successCallback: function (res) {
                if (res) {
                    var imgurl = util.formatImgUrl(res.d.CardImage, 686, 406, 1, 100);
                    $('.cardimg').attr('src', imgurl);
                    $('#notes').html(res.d.Notes);
                    $('#description').html(res.d.Description);
                    if (res.d.TelType == 1) {
                        $('#tel').attr('href', 'tel:' + res.d.PhoneNumber);
                    } else {
                        $('#tel').attr('href', 'tel:' + res.d.Code + '-' + res.d.CodeNumber);
                    }
                    if (res.d.RechargeList != null && res.d.RechargeList.length > 0) {
                        var dot = doT.template($('#domTem').html());
                        var strHtml = dot(res.d.RechargeList);
                        $("#cash").html(strHtml);
                    }
                }

            }, errorCallback: function () {
            }
        });
    },
    getUserAndMallCard: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_Custom_API + 'Common/GetUserAndMallCard', postData, {
            successCallback: function (res) {
                $(".cardTitle").text(util.isNullOrEmpty(res.d.CardTitle) ? "" : res.d.CardTitle);
                $(".nickName").text(util.isNullOrEmpty(res.d.NickName) ? "" : res.d.NickName);
                custom_common.getAvatar("userphoto", res.d.Avatar);
                custom_common.getAvatar("userphoto1", res.d.Avatar);
                //test code
                //_this.vipcode = res.d.CardNo;

            }, errorCallback: function () {
            }
        });
    },

    getVipSaleQRcode: function () {
        var _this = this;
        if(util.isNullOrEmpty(_this.vipcode)){
            return false;
        }
        var postData = {
            MallID: $mid,
            CardNo: _this.vipcode
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/GetVipSaleQRcode', postData, {
            successCallback: function (res) {
                if (res.d) {
                    $('.qrcode').show();
                    $('#qrCode').text('No. ' + res.d);
                    var barurl = $SiteDomain_Home + $mid + "/service/CreateBarCode?code=" + res.d + "&w=710&h=140";
                    var qrurl = $SiteDomain_Home + $mid + "/service/CreateQrCode?code=" + res.d + "&w=440&h=440";
                    $('#barImg').attr('src', barurl);
                    $('#qrImg').attr('src', qrurl);
                }

            }, errorCallback: function (err) {
                lib.showError(err.e);
            }
        });
    },

    refreshDepositAomunt: function () {
        var _this = this;
        if (util.isNullOrEmpty(_this.vipcode)) {
            return false;
        }
        var postData = {
            MallID: $mid,
            CardNo: _this.vipcode
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/GetDepositAomunt', postData, {
            successCallback: function (res) {
                lib.showError("刷新成功");
                if (res.d) {
                    $("#aomunt").text(res.d);
                }
            }, errorCallback: function (err) {
                lib.showError(err.e);
            }
        });
    },
    //现金支付
    goPay: function (amountid, amount) {
        var _this = this;
        //debugger;
        var timestamp = new Date().getTime();
        var postData = {
            MallID: $mid,
            Amount: amount,
            AmountID: amountid,
            Timestamp: timestamp,
            Signature: md5("amountId=" + amountid + "&amount=" + amount + "&timestamp=" + timestamp),
            PayType: 2,
            CallbackUrl: $SiteDomain + $mid + "/Deposit/PayResult?orderNo=",
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/DepositRechargeV2', postData, {
            successCallback: function (res) {
                if (res.d) { //充值成功 主动刷新 余额
                    $('.cashpopup').hide();
                    var resultData = res.d;
                    if (!util.isNullOrEmpty(resultData.PayOrderID)) {
                        app.gotoPage($SiteDomain_PayCenter + $mid + "/pay/payorder?id=" + resultData.PayOrderID);
                    } 
                }

            }, errorCallback: function (err) {
                lib.showError(err.e);
            }
        });
    },
    //礼品卡校验
    giftCardVerification: function (amount) {
        var _this = this;
        var gid = $('#giftCardID').val();
        var gpwd = $('#giftCardPwd').val();
        if (util.isNullOrEmpty(gid) || util.isNullOrEmpty(gpwd)) {
            return;
        }

        var postData = {
            MallID: $mid,
            GiftCardNo: gid,
            GiftCardPwd: gpwd
        }
        invokeAPI($SiteDomain_Custom_API + 'Deposit/GiftCardVerification', postData, {
            successCallback: function (res) {
                $('.inputbox').hide();
                $('.cardMoney').show();
                $('.success').show();
                if (res.d) { //充值成功 主动刷新 余额
                    $("#aomunt").text(res.d);
                }
            }, errorCallback: function (err) {
                $('.errtips').show();
            }
        });
    },

    GetShareItConfig: function () {
        var postData = {
            MallID: $mid,
        }
        invokeAPI($SiteDomain_Custom_API + 'ParkMall/GetShareItConfig', postData, {
            successCallback: function (res) {
                if (res.d&&res.d.status != 2) {
                    $(".invitefd").hide()
                }
            }, errorCallback: function (err) {
            }
        });
    },

}