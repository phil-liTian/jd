var parkid = util.getQueryString('pid');
var channel = parseInt(util.getQueryString('authChannel'));//授权方
var plateNo = decodeURIComponent(util.getQueryString("plateNo"));
var isSupportNoPwdPay = util.getQueryString('isSupportNoPwdPay');

var bindcarmanageedit = {
    init: function (res, agreementQuery) {
        $("#plateNo").text(plateNo);
        //授权
        var channels = res.d.AuthChannels;
        var indexof = $.inArray(parseInt(channel), channels);
        var html = '';
        if (isSupportNoPwdPay == "true") {
            switch (parseInt(channel)) {
                case 0://用户未开通
                    //车场开通支付宝
                    if (channels == 1) {
                        if ($IsFromAli) {
                            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-1"></i>';
                            html += '<div class="flex_box" data-href="' + agreementQuery.d.AgreementUrl + '"><span class="font16 fc_default">开通支付宝无感停车</span>';
                            html += '<i class="arrow-r"></i></div></div>';
                        } else {
                            html += '<div class="bar bar1 dis_flex disabled"><i class="icon-bank item-1"></i>';
                            html += '<div class="taR flex_box"><div class="font16 marb10">未开启支付宝无感停车</div>';
                            html += '<div class="f_color999 font14"> 请从支付宝—车主服务—停车缴费<br />开通免密支付</div></div></div>';
                        }
                    }
                    //车场开通微信
                    if (channels == 2) {
                        if ($IsFromMp) {
                            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-2"></i>';
                            html += '<div class="flex_box" data-href=""><span class="font16 fc_default">开通微信无感停车</span>';
                            html += '<i class="arrow-r"></i></div></div>';
                        } else {
                            html += '<div class="bar bar1 dis_flex disabled"><i class="icon-bank item-2"></i>';
                            html += '<div class="taR flex_box"><div class="font16 marb10">未开启微信无感停车</div>';
                            html += '<div class="f_color999 font14"> 请从微信服务<br />开通免密支付</div></div></div>';
                        }
                    }
                    //车场微信支付宝全开
                    if (channels.length > 1) {
                        html += '<div class="bar bar1 dis_flex disabled"><i class="icon-bank item-1"></i>';
                        html += '<div class="taR flex_box"><div class="font16 marb10">未开启支付宝无感停车</div>';
                        html += '<div class="f_color999 font14"> 请从支付宝—车主服务—停车缴费<br />开通免密支付</div></div></div>';

                        html += '<div class="bar bar1 dis_flex disabled"><i class="icon-bank item-2"></i>';
                        html += '<div class="taR flex_box"><div class="font16 marb10">未开启微信无感停车</div>';
                        html += '<div class="f_color999 font14"> 请从微信服务<br />开通免密支付</div></div></div>';
                    }
                    break;
                case 1://用户已开通支付宝
                    if (indexof < 0)
                        break;

                    html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-1"></i>';
                    html += '<div class="taR flex_box"><div class="font16 marb10">已开启支付宝无感停车</div>';
                    html += '<div class="f_color999 font14">如需关闭，请在支付宝车主服务中设置</div></div></div>';
                    break;
                case 2://用户已开通微信
                    if (indexof < 0)
                        break;

                    html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-2"></i>';
                    html += '<div class="taR flex_box"><div class="font16 marb10">已开启微信无感停车</div>';
                    html += '<div class="f_color999 font14">如需关闭，请在微信服务中设置</div></div></div>';
                    break;
                default:
                    break;
            }
        }
        $("#channels").append(html);
    },
    unbindcar: function () {
        var postData = {
            mallID: $mid,
            plateNo: plateNo
        };

        invokeAPI($SiteDomain_API + "BindCar/UnBindCar", postData, {
            successCallback: function (res) {
                app.gotoPage(CreateWholeUrl("/BindCar/BindCarManage?pid=" + parkid));
            }
        });
    }
}

//解绑
$(".deletbtn").on("click", function () {
    ui_ctrl.mcDialog("确定删除此车辆", "确定", function () {
        bindcarmanageedit.unbindcar();
    }, "取消", function () { });
})
