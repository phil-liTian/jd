var getCouponListData = function () {
    this.getListData = function () {
        url = $SiteDomain_API + "MyCoupon/ReceiveCouponList";
        var data = { MallID: MallID, ID: frozenID, GUID: guid }
        invokeAPI(url, data, {
            successCallback: function (res) {                
                console.log(JSON.stringify(res));
                var result = res.d;
                var strHtml = '';
                if (result != null && result.RefCouponRecordList.length > 0) {
                    var tempMsg = doT.template($("#ticktTemplate").html());
                    strHtml = tempMsg(result.RefCouponRecordList);                   
                    $('#getAllCoupon').css('display', 'block');
                } else {
                    strHtml = '<div class="nodata">哎呀，暂时没有可以领取的的券哦！</div>';
                }
                $('#ticktlist').html(strHtml);              

            }, errorCallback: function (res) {
                if (res.m == 670) {
                    var result = res.d;
                    var strHtml = '';
                    if (result != null && result.RefCouponRecordList.length > 0) {
                        var tempMsg = doT.template($("#ticktTemplate").html());
                        strHtml = tempMsg(result.RefCouponRecordList);
                        $('#getAllCoupon').css('display', 'block');
                    } else {
                        strHtml = '<div class="nodata">哎呀，暂时没有可以领取的的券哦！</div>';
                    }
                    $('#ticktlist').html(strHtml);

                    var str = "<p class='taC'>"
                        + "<img src='https://i1.mallcoo.cn/sp_mall/69m9ye77-77ff-4c8a-a122-eed063699f9e.png' width='148px'/><br/>"
                        + "<div class='mart10 taC font14 f_color999'>抱歉,您来晚了...您已超过领券最晚时<br>间,去商场看看其他精彩内容吧~~</div></p>"
                    ui_ctrl.mcAlert(str, "领取失败", function () {
                        window.location.href = $SiteDomain_Home + MallID;
                    }, "去看看更多内容");
                } else {
                    console.log(JSON.stringify(res));
                    lib.showTip(res.e);
                }
            }
        });

    }
 
    this.sendCouponFunction = function () {      
        location.href = $SiteDomain + MallID + '/MyCoupon/GetCouponListResult?id=' + encodeURIComponent(frozenID) + '&guid=' + encodeURIComponent(guid) + '&shopId=' + shopId;
    }



}