/// <reference path="http://res-t.mallcoo.net/mobile/js/app/1.0.0/app.js?v=1.1" /> 
;
var wait = true;
var detail = {};
var rdetail = {
    get: function () {
        var postData = {
            MallID: _mid,
            ShopTicketID: _tid,
            ShopID: _sid
        };

        invokeAPI($SiteDomain_API + "Restaurant/GetLineUpDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    detail = res.d;
                    rdetail.handle(res.d.TicketStatus, res.d);
                    $('#sec_tit').show();
                    $('#setbar').show();
                    $('#padlr10').show();
                }
            },
            errorCallback: function (res) {
                //lib.showTip(res.e);
                var classSrc = "tipnodata";
                part = '<p class="q-state3 mart10 font14">商家不支持排号~~</p>';
                $("#s_btn_lg").hide();
                html = '<i class="'+classSrc+'"></i>' + part;
                $('#queuestatus').html(html);
            }
        });
    },
    getShop: function () {
        $('#logo').attr("src", $DefaultImage1);
        var postData = {
            ID: _sid,
            MallID: _mid
        };
        invokeAPI($SiteDomain_API + "shop/get", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    data = res.d;
                    $('#logo').attr("src", util.formatImgUrl(data.Logo, 160, 160));
                    $('#shopname').html(data.Name);
                    //判断是否有电话，如果没有，则不显示行
                    if (!util.isNullOrEmpty(data.Telphone)) {
                        $('#shopPhone').html(data.Telphone);//电话
                        $('#shopPhone').data('tel', data.Telphone);
                    }
                    else {
                        $('#que_tiem_box').hide();
                    }
                }
            }
        });
    },
    handle: function (status, data) {
        var part = '', classSrc = '';
        var html = '';

        $('#fc_default').html(data.TicketDisplay);
        $('#infor span').html(data.PeopleNum + '人');
        $('#ordertime').html(util.dateFormat(data.TicketDate, "yyyy-MM-dd HH:mm:ss"));
        $('#orderphone').html(util.replaceMiddleMobile(data.Mobile));

        switch (status) {
            case 4:
                classSrc = "tipsuc";
                part = '<p class="q-state2 mart10 font14">到我啦</p><p class="f_color666">请联系餐厅工作人员出示此页入座，过号作废</p>';
                $("#s_btn_lg").hide();
                break;
            case 2:
                classSrc = "tipsuc";
                part = '<p class="q-state2 mart10 font14">到我啦</p><p class="f_color666">已到餐厅入座</p>';
                $("#s_btn_lg").hide();
                break;
            case 1:
                classSrc = "tipProcessing";
                part = '<p class="mart10 font14">前面还有<span class="q-state3">' + data.WaitCount + '</span>桌，请耐心等待</p><p class="f_color666">过号需要重新领号，请注意关注排号信息哦</p>';
                $("#s_btn_lg").text('取消排号');
                break;
            case 0:
                classSrc = "tipfail";
                part = '<p class="q-state1 mart10 font14">过号作废</p><p class="f_color666">您的排号已过，请重新排号</p>';
                wait = false;
                $("#s_btn_lg").text('重新排号');
                break;
            case 3:
                classSrc = "tipProcessing";
                part = '<p class="q-state3 mart10 font14">正在排号中...</p>';
                $("#s_btn_lg").text('取消排号');
                break;
            case -1:
                classSrc = "tipnodata";
                part = '<p class="q-state3 mart10 font14">您的排号已取消~~</p>';
                $("#s_btn_lg").hide();
                break;
            default:
                break;
        }

        html = '<i class="' + classSrc + '"></i>' + part;
        $('#queuestatus').html(html);
    }
}

$(document).tapDelegate('#s_btn_lg',function () {
    if (wait) {//取消排号
        ui_ctrl.mcDialog('确定取消排号？', '确定', function () {
            var postData = {
                MallID: _mid,
                ShopID: _sid,
                ShopTicketID: _tid
            };
            invokeAPI($SiteDomain_API + "Restaurant/CancelLineUp", postData, {
                successCallback: function (res) {
                    if (res != null && res.d != null && res.d) {
                        lib.showLoading('成功取消排号');
                        //app.backPage();
                        app.gotoPage(document.referrer);
                    } else {//取消失败
                        lib.showTip(res.e);
                    }
                }
            });
        }, '取消');
        
    } else {//重新排号
        ui_ctrl.mcDialog('确定重新排号？', '确定', function () {
            var postData = {
                MallID: _mid,
                ShopID: _sid,
                PeopleNum: detail.PeopleNum,
                Mobile: detail.Mobile
            };
            invokeAPI($SiteDomain_API + "Restaurant/LineUp", postData, {
                successCallback: function (res) {
                    if (res != null && res.m == 1 && res.d.IsSuccess == true) {
                        lib.showLoading('重新排号成功');
                        var herf = $SiteDomain + $mid + '/food/rankdetail?sid=' + _sid + "&tid=" + res.d.ShopTicketID;
                        app.gotoPage(herf);
                    } else {//重新排号失败
                        lib.showTip(res.e);
                    }
                }
            });
        }, '取消');
    }
})

//拨打电话
$(document).tapDelegate('#call', function () {
    if ($IsFromApp) {
        appNative.device.phoneCall($(this).data('tel'));
    } else {
        $(this).attr('href', "tel:" + $(this).data('tel'));
    }
})

