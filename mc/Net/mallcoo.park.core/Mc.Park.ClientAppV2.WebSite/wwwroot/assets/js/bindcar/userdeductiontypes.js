var parkid = util.getQueryString('pid');
var plateno = util.getQueryString('plateno');
var formanage = util.getQueryString('formanage');

var userdeductiontypes = {
    init: function () {
        $('.track').click(function () {
            if ($(this).find('.indicator').hasClass('switch-on')) {
                $(this).find('.indicator').removeClass('switch-on').addClass('switch-off');
                $(this).addClass('track-gray');
            }
            else {
                $(this).find('.indicator').removeClass('switch-off').addClass('switch-on');
                $(this).removeClass('track-gray');
            }
        });
    }
}

var BindUserDeductionTypes = function () {
    var deductionTypes = [];
    $(".switch-on").each(function () {
        deductionTypes.push($(this).parents(".item").attr("data-value"));
    });

    var postData = {
        MallID: $mid,
        AllowDeductionTypes: JSON.stringify(deductionTypes)
    };
    invokeAPI($SiteDomain_API + "BindCar/BindUserDeductionTypes", postData, {
        successCallback: function (res) {
            if (formanage == "true") {
                app.gotoPage(CreateWholeUrl("/BindCar/BindCarManage?pid=" + parkid));
            } else {
                IsSupportNoPwdPay();
            }
        }
    });
};

var IsSupportNoPwdPay = function () {
    var postData = {
        MallID: $mid,
        ParkID: parkid
    };
    invokeAPI($SiteDomain_API + "BindCar/GetParkAuthConfig", postData, {
        successCallback: function (res) {
            if (res.m == 1) {
                if (res.d.IsSupportNoPwdPay) {
                    app.gotoPage(CreateWholeUrl("/BindCar/BindPayer?pid=" + parkid + "&plateno=" + plateno));
                } else {
                    app.gotoPage(CreateWholeUrl("/BindCar/BindCarManage?pid=" + parkid));
                }
            }
        }
    });
}

$("#confirm").click(function () {
    BindUserDeductionTypes();
});
