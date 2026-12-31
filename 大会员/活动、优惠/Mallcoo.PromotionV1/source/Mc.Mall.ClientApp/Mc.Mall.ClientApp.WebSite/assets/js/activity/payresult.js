var _id = '', _payurl = '', _orderNo = '', _sessionID = '', _orderID = '';
_orderNo = util.getQueryString('id');
var s = 3;

function countdown() {
    s -= 1;
    if (s > 0) {
        $("#count").html(s);
    } else if (s == 0) {
        var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=true&oid=' + _orderID + '&sessionid=' + _sessionID;
        app.gotoPage(signUpResult);
    }
};

$PromotionList = $SiteDomain + $mid + '/promotion/index?t=1';

var result = {

    init: function () {
           
        $('#proCateTitle').html("支付结果");//标题
        document.title = "支付结果";
        var postData = {
            OrderNo: _orderNo
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetOrderPayState", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var state = res.d.PayState;
                    _payurl = res.d.PayUrl;
                    _id = res.d.PromotionID;
                    _sessionID = res.d.SessionID;
                    _orderID = res.d.OrderID;
                    if (state == 1) {                      
                        setInterval("countdown()",1000);                    
                    } else if (state == 2) {
                        $('#result').html("待支付");
                        $('#payResult').html("未完成支付，");
                        $('#payInfo').html("请重新支付");
                        $('#auto').hide();
                        $('#manual').html("去支付");
                        $("#icon").attr("class", 'tipfail');
                    } else if (state == 3) {
                        $('#result').html("支付超时");
                        $('#payResult').hide();
                        $('#payInfo').html("当前支付超时导致订单已关闭，请重新报名精彩活动");
                        $('#auto').hide();
                        $('#manual').html("返回活动列表");
                        $("#icon").attr("class", 'tipfail');
                    }
                }
            }, errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                });
            }
        });
        
    },

    ButtonBind: function () {
        //查看报名详情
        $(document).tapDelegate("#manual", function () {
            switch ($("#manual").html()) {
                case "手动跳转":
                    var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=true&oid=' + _orderID + '&sessionid=' + _sessionID;       
                    app.gotoPage(signUpResult); 
                    break;
                case "去支付":
                    app.gotoPage(_payurl);   
                    break;
                case "返回活动列表":
                    //返回活动列表
                    app.gotoPage($PromotionList);
                    break;
            }
            
        });

       
    }
}