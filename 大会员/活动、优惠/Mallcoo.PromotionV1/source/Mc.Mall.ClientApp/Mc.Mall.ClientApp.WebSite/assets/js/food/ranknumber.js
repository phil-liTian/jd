/// <reference path="http://res-t.mallcoo.net/mobile/js/app/1.0.0/app.js?v=1.1" /> 
;
var mobi = $('#bor-tel-input').val();
var rank = {
    get: function () {
        var postData = {
            MallID: _mid,
            ShopIDList: [_sid]
        };
        invokeAPI($SiteDomain_API + "Restaurant/GetLineStatusBatch", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    $('#btn_send').addClass('disabled');
                    if (util.getCookie($TokenName)) {
                        var userInfo = util.queryStringToObj(util.getCookie($Cookie_UserInfo));
                        if (userInfo != null) {
                            mobi = userInfo.mobile;
                            $('#bor-tel-input').val(mobi);
                            $('#btn_send').removeClass('disabled');
                        }
                        
                    }
                    if (!util.isNullOrEmpty($('#bor-tel-input').val())) {
                        $('#btn_send').removeClass('disabled');
                    }
                    var data = res.d;
                    if (data.IsQueue && data.ShopQueueStatusList != null) {
                        if (data.ShopQueueStatusList.length > 0) {
                            if (data.ShopQueueStatusList[0].SeatModelList.length > 0) {
                                rank.handle(data.ShopQueueStatusList[0].ShopQueueStatus, data.ShopQueueStatusList[0].SeatModelList);
                                return;
                            }
                        }
                    }
                    var html = '<i class="tipnodata"></i><p class="mart10 font14">需要现场取号~~</p>';
                    $('#queuestatus').append(html);
                    $('#queuestatus').css("display", "block");
                }
            },
            errorCallback: function (res) {
                var msg = util.isNullOrEmpty(res.response) ? "排号失败" : res.e;
                lib.showTip(msg);
            }
        });
    },
    ////获取手机号
    //getMobile: function () {
    //    var requestData = { MallID: _mid };
    //    invokeAPI($SiteDomain_UserCenter_API + "user/GetUser", requestData, {
    //        successCallback: function (res) {
    //            if (res.m == 1) {
    //                if(res.d.Mobile){
    //                    $('#bor-tel-input').val(res.d.Mobile);
    //                }
    //            }
    //        },
    //        errorCallback: function () { },
    //        showLoadingFun: function () { }
    //    });
    //},
    handle: function (status, data) {
        if (status == 0) {
            var table = $('#table');
            var html = '';
            for (var i in data) {
                var str = (util.isNullOrEmpty(data[i].CurrentNum) || data[i].CurrentNum == '--') ? '' : ('<td>当前叫号<br /><span class="fc_default font16">' + data[i].CurrentNum + '</span></td>');
                html += '<tr><td><span class="f_color333 font16">' + data[i].SeatName + '</span><br /><span class="num">' + data[i].PersonNum + '</span></td><td>当前等待<br /><span class="fc_default font16">' + data[i].WaitNum + '桌</span></td>' + str + '</tr>';
            }
            table.append(html);
            $('#queuepg').css("display", "block");
        } else {
            var classSrc = "tipnodata";
            var part1 = '', part2 = '';
            switch (status) {
                case 2:
                    classSrc = "tipsuc";
                    part1 = '当前不需要排队';
                    part2 = '<p class="f_color666">快带上小伙伴来吃饭吧~</p>';
                    break;
                case 3:
                    part1 = '休息中~~';
                    break;
                case 1:
                    part1 = '需要现场取号~~';
                    break;
                case 4:
                    part1 = "暂停取号~~";
                    break;
                default:
                    break;
            }
            var html = '<i class="'+classSrc+'"></i><p class="mart10 font14">' + part1 + '</p>' + part2;
            $('#queuestatus').append(html);
            $('#queuestatus').css("display", "block");
        }
    }
}

//领号
$(document).tapDelegate('#btn_send', function () {
    if ($(this).hasClass('disabled')) {
        return;
    }
    if (util.isNullOrEmpty($token)) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    } else {
        var postData = {
            ShopID: _sid,
            MallID: _mid,
            PeopleNum: $('#numsele').val(),
            Mobile: $('#bor-tel-input').val()
        };

        if (!util.isMobile(postData.Mobile)) {
            lib.showTip('请填写正确的手机号码');
            return;
        }

        invokeAPI($SiteDomain_API + "Restaurant/LineUp", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1 && res.d.IsSuccess == true) {
                    var herf = $SiteDomain + $mid + '/food/rankdetail?sid=' + _sid + "&tid=" + res.d.ShopTicketID;
                    app.gotoPage(herf);
                } else {
                    lib.showTip(res.e);
                    return;
                }
            }
        });
    }
})

$('#bor-tel-input').bind('keyup', function (e) {
    if ($('#bor-tel-input').val().length > 0) {
        $('#btn_send').removeClass('disabled');
    } else {
        $('#btn_send').addClass('disabled');
    }
});