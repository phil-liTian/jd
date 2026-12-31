//pid
var parkid = util.getQueryString('pid');

//清除历史记录
$(".result_x").click(function () {
    parkfee.clearPlates();
})

var postData = {
    MallID: $mid,
    ParkID: parkid,
    OpenId: util.getCookie("_openId"),
};

var parkfee = {
    //商场简介
    paybyplate: function (res, dataBindCar) {
        if (res != null && res.d != null) {
            setCarParkPlateNo(res.d.DefaultProvince);
            var count = 0;
            for (var i = 0; i < res.d.PlateNoList.length; i++) {
                if ($.inArray(res.d.PlateNoList[i], dataBindCar) > -1) {
                    $(".carPlate-history ul").before("<li><em>" + res.d.PlateNoList[i] + "</em><span>已绑定</span></li>");
                } else {
                    count++;
                    if (count <= 3) {
                        $(".carPlate-history ul").append("<li><em>" + res.d.PlateNoList[i] + "</em><span></span></li>");
                    }
                }
            }
            if (res.d.PlateNoList.length > 0) {
                $('.paylog').show();
            }

            GaPageInit("Vehicle plate payment", "车辆缴费");//ga插码

            if (res.d.DefaultPlateNo != "") {
                setCarParkPlateNo(res.d.DefaultPlateNo);
            }

            if (res.d.Ad.length > 0) {
                var adArr = res.d.Ad.split(',');
                $('.parkingActivity .slider-title').html('<a data-href="' + adArr[1] + '">' + adArr[0] + '<i class="icon-goInPage"></i></a>');
                $('.parkingActivity').show();
            }
            if (res.d.PayDesc.length > 0) {
                $(".paydesc").html(res.d.PayDesc.replace(/\r\n/g, "</br>"));
                $(".paydesc").parents(".carPark-sliderBox").show();
            }

            // 初始车牌
            var plateNo = util.getQueryString('plateNo');
            if (plateNo != null) setCarParkPlateNo(decodeURIComponent(plateNo));
        }
        else {
            util.showError("数据加载失败，请刷新页面");
        }
    },
    clearPlates: function () {
        $('.paylog').hide();
        invokeAPI($SiteDomain_API + "ParkFee/DelCommonPlateList", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    $(".carPlate-history ul").empty();
                }
            },
            errorCallback: function (res) {

            }
        }, 1);
    },
    btnClick: function (verSionNumber) {
        //确认
        $("#confirm").click(function () {
            if (!$(this).hasClass('active')) return;
            var plate = $.trim($.form.plate);
            if (plate == "") {
                return;
            }

            if ($mid == 10221) {
                location.href = $SiteDomain + $mid + "/ParkV3/ParkFee/FeeDetails?pid=" + parkid + "&plate=" + plate;
                return false;
            }
            
            var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + parkid + "&plate=" + plate);
            app.gotoPage(url);
        })
    }
}
