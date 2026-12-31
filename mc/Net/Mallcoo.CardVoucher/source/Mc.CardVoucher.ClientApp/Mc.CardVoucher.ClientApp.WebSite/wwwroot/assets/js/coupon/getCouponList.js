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
                console.log(JSON.stringify(res));
                lib.showTip(res.e);
            }
        });

    }
 
    this.sendCouponFunction = function () {      
        location.href = $SiteDomain + MallID + '/MyCoupon/GetCouponListResult?id=' + encodeURIComponent(frozenID) + '&guid=' + encodeURIComponent(guid);
    }



}