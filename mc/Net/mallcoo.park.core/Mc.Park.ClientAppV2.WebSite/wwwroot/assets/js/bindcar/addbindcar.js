//pid
var parkid = util.getQueryString('pid');

//确认
$("#confirm").click(function () {
    if (!$(this).hasClass('active')) return;
    var plate = $.trim($.form.plate);
    if (plate == "") {
        return;
    }

    var postData = {
        mallID: $mid,
        parkID: parkid,
        plateNo: plate
    };

    invokeAPI($SiteDomain_API + "BindCar/BindCar", postData, {
        successCallback: function (res) {
            app.gotoPage(CreateWholeUrl("/BindCar/UserDeductionTypes?pid=" + parkid + "&plateno=" + plate + "&formanage=false"));
        },
        errorCallback: function (res) {
            if (res.m == 1155) {
                ui_ctrl.mcDialog("该车牌已被绑定<br/>如有疑问请前往商场服务台咨询", "确定");
            } else {
                app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + res.e));
            }
        }
    });
})


var addbindcar = {
    init: function (res) {
        if (res != null && res.d != null) {
            setCarParkPlateNo(res.d.DefaultProvince);
            for (var i = 0; i < res.d.PlateNoList.length; i++) {
                $(".carPlate-history ul").append("<li><em>" + res.d.PlateNoList[i] + "</em></li>");
            }
            if (res.d.PlateNoList.length > 0) {
                $('.paylog').show();
            }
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
        }
        else {
            util.showError("数据加载失败，请刷新页面");
        }
    }
}