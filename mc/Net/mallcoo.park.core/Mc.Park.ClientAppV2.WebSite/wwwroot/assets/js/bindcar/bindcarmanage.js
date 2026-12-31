var parkid = util.getQueryString('pid');
var htmlequity = "";
var htmlcar = "";
var bindCarNumber = 1;
var bindCarInfo = null;
var bindCarInfoLength = 0;
var isSupportNoPwdPay = false;

var bindcarmanage = {
    init: function () {
        bindcarmanage.verify();

        var postData = {
            MallID: $mid,
            ParkID: parkid
        };
        invokeAPI($SiteDomain_API + "BindCar/GetBindCarManageInfo", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    bindcarmanage.initData(res);
                }
            }
        });
    },
    verify: function () {
        if (!$IsLogin || uid == 0) {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    app.gotoPage($LoginUrl);
                }
            }
            else {
                app.gotoPage($LoginUrl);
            }
            return false;
        }
    },
    initData: function (res) {
        bindCarNumber = res.d.BindCarNumber;
        bindCarInfo = res.d.BindCarInfo;
        bindCarInfoLength = res.d.BindCarInfo.length;
        isSupportNoPwdPay = res.d.IsSupportNoPwdPay;

        if (bindCarNumber <= bindCarInfoLength) {
            $(".addcar").hide();
        } else {
            $('.addcar').attr('data-href', "/BindCar/AddBindCar?pid=" + parkid);
        }

        if (bindCarInfoLength > 0) {
            htmlequity += '<div class="tip font16 taR">';
            for (var i = 0; i < res.d.AllowDeductionTypes.length; i++) {
                switch (parseInt(res.d.AllowDeductionTypes[i])) {
                    case 0://权益
                        htmlequity += '<i class="icon-user item-4"></i>';
                        break;
                    case 1://补贴
                        htmlequity += '<i class="icon-user item-3"></i>';
                        break;
                    case 2://券
                        htmlequity += '<i class="icon-user item-2"></i>';
                        break;
                    case 3://积分
                        htmlequity += '<i class="icon-user item-1"></i>';
                        break;
                    default:

                }
            }
            htmlequity += '<i class="arrow-r"></i></div>';
            htmlequity += '<p class="font14 f_color999">开车离场时自动使用权益抵扣车费</p>';

            for (var i = 0; i < bindCarInfoLength; i++) {
                htmlcar += '<div class="bar" data-href="/BindCar/BindCarManageEdit?plateNo=' + bindCarInfo[i].PlateNo + "&pid=" + parkid + "&authChannel=" + bindCarInfo[i].AuthChannel + "&isSupportNoPwdPay=" + isSupportNoPwdPay + '">';
                htmlcar += '<label class="font18">' + bindCarInfo[i].PlateNo + '</label>';
                if (isSupportNoPwdPay) {
                    htmlcar += parseInt(bindCarInfo[i].AuthChannel) == 0 ? ('<div class="fr mart0"><span class="fc_default font14">去开启无感停车</span><i class="arrow-r"></div></i></div>') : (parseInt(bindCarInfo[i].AuthChannel) == 1 ? ('<div class="fr"><div class="stag stag_zfb"><em>支</em><span>无感停车</span></div><i class="arrow-r"></i></div>') : ('<div class="fr"><div class="stag stag_wx"><em>微</em><span>无感停车</span></div><i class="arrow-r"></i></div>'));
                }
                htmlcar += '</div>';
            }
            //权益
            $(".flex_box").html(htmlequity);
            //车辆
            $("#mycar").append(htmlcar);
            //用户权益管理
            $("#deductionTypes").click(function () {
                app.gotoPage(CreateWholeUrl("/BindCar/UserDeductionTypes?pid=" + parkid + "&formanage=true"));
            });
        }
    }
}