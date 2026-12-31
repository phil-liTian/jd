var _id = '', _success = '', _audit = false, _free = true, _bonus = false, _price = false, _oid = '', _sessionID = '';
_id = util.getQueryString('id');
_success = util.getQueryString('success');
_oid = util.getQueryString('oid');
_sessionID = util.getQueryString('sessionid');
$SignUpDetail = $SiteDomain + $mid + '/activity/SignUpDetail?id=' + _id;
$PromotionList = $SiteDomain + $mid + '/promotion/index?t=1';

var result = {

    init: function () {
      
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            UserToken: decodeURIComponent($token)
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetActivityInfo", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    //分享
                   // PAShare(res.d);
                    if (res.d.IsDeductionBonus) {
                        _free = false;
                        _bonus = true;
                    }
                    if (res.d.IsNeedFee) {
                        _free = false;
                        _price = true;
                    }
                    if (res.d.IsAudit) {
                        _audit = true;
                    }
                    if (_free) {
                        //无积分无金额
                        if (_audit) {
                            //需要审核
                            $("#result").html('提交成功');
                            $("#info").html('请耐心等待审核结果');
                        } else {
                            //无需审核
                            $("#info").html('已成功报名，请留意入场时间以免错过精彩活动');
                        }
                    } else {
                        //有支付积分金额
                        if (_success == 'false') {
                            //积分不足报名失败
                            $("#result").html('报名失败');
                            $("#icon").attr("class", "tipfail");
                            $("#fail").show();
                            $("#info").hide();
                            $("#gotoDetail").hide();
                        } else {
                            if (_audit) {
                                //需审核
                                $("#result").html('提交成功');
                                if (_bonus) {
                                    //单积分支付
                                    $("#info").html('请耐心等待审核结果，若未审核成功，系统将自动退还已支付的积分');
                                }
                                if (_price) {
                                    //单金额支付
                                    $("#info").html('请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额');
                                }
                                if (_bonus && _price) {
                                    //混合支付
                                    $("#info").html('请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额和积分');
                                }
                            } else {
                                //无需审核
                                $("#info").html('已成功报名，请留意入场时间以免错过精彩活动');
                            }
                        }
                    }
                } 
            }, errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                });
            }
        });
        $('#proCateTitle').html("报名结果");//标题
        document.title = "报名结果";
             
    },

    ButtonBind: function () {
        //查看报名详情
        $(document).tapDelegate("#gotoDetail", function () {
            app.gotoPage($SignUpDetail + '&oid=' + _oid + '&sessionID=' + _sessionID);
        });

        //>返回活动列表
        $(document).tapDelegate("#gotoList", function () {
            app.gotoPage($PromotionList);
        });
    }
}