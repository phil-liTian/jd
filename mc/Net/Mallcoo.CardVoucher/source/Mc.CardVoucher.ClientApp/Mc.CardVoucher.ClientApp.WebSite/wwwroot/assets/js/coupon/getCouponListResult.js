var getReceiveCouponListData = function () {

    var cardNumber;//会员卡号
    var nickName;//会员昵称
    var phoneNumber;//会员手机号
    var uid;//会员ID
    var message;

    //海报初始化
    var recommend = function () {

        var postData = {
            RefID: frozenID,
            MallID: $mid,
            ModuleID: 4,    //1、 商户
            SubModuleID: 41 //11、商户详情
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                console.log(JSON.stringify(res));
                if (res.d != null) {
                    var html = new EJS({ text: $("#shopRecommend").html() }).render({ recommend: res.d });
                    $("#div_Recommend").html(html);
                    $("#div_Recommend").show();
                } else {

                    $("#div_Recommend").css('display','none');
                }
            }
        });
    }

    //获取领取券结果列表
    this.getListData = function () {
        url = $SiteDomain_API + "MyCoupon/ReceiveAllCouponResult";
        if (resultData.Code == 1) {
            cardNumber = resultData.Data.CardNo;
            nickName = resultData.Data.NickName;
            phoneNumber = resultData.Data.Mobile;
            uid = resultData.Data.UID;
            
            var data = { CardNumber: cardNumber, NickName: nickName, PhoneNumber: phoneNumber, GUID: guid, ID: frozenID, MallID: MallID, UserID: uid }
            invokeAPI(url, data, {
                successCallback: function (res) {
                    console.log(JSON.stringify(res));
                    var result = res.d

                    var strSuccessHtml = '';
                    var strFailHtml = '';
                    if (result != null) {
                        recommend();
                        if (result.SuccessList.length > 0) {
                            //领取成功列表
                            var tempMsg = doT.template($("#ticktSuccessTemplate").html());
                            strSuccessHtml = tempMsg(result.SuccessList);
                            $('#ticktlist').html(strSuccessHtml);
                        }
                        if (result.FaileList.length > 0) {
                            //领取失败列表
                            var tempMsg = doT.template($("#ticktFailTemplate").html());
                            strFailHtml = tempMsg(result.FaileList);
                            $('#ticktlist').append(strFailHtml);
                        }
                        $('#getAllCoupon').css('display', 'block');

                    } else {

                        strFailHtml = '<div class="nodata">哎呀，暂时没有可以领取的的券哦！</div>';
                        $('#ticktlist').html(strFailHtml);
                    }

                }, errorCallback: function (res) {
                    console.log(JSON.stringify(res));
                    //lib.showTip(res.e);
                    $('#fail_div').show();
                    var msg = "";
                    switch (res.m) {
                        case 3: msg = "服务器错误(01),请联系商场工作人员"; break;
                        case 613: msg = "服务器错误(02),请联系商场工作人员"; break;
                        case 669: msg = "优惠券已被领取,请联系商场工作人员"; break;
                        case 625: msg = "优惠券已发完,请联系商场工作人员"; break;
                        default: msg = res.e; break;

                    }

                    $('#fail_info').html(msg);
                    $('body').addClass('bodyClass');
                    $("#div_Recommend").hide();
                }
            });
            
        } else {
            message = resultData.Message;
            $('#fail_div').show();
            $('#fail_info').html(message);
            $('body').addClass('bodyClass');
            $("#div_Recommend").hide();
        }
        

    }

}