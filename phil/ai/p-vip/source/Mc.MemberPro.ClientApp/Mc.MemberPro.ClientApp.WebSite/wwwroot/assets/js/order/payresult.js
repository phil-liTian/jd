//支付结果页js

(function () {

    //支付单编号
    var payOrderID = "";
    var timeToJump = 3;
    var redirectUrl = "";


    function showInfo() {
        var data = {
            MallID: $mid,
            OrderNo: util.getQueryString("orderNo")
        }
        invokeAPI($SiteDomain_API + "order/getpayresult", data, {
            successCallback: function (res) {
                payOrderID = res.d.PayOrderID;
                redirectUrl = res.d.RedirectURL;

                if (!util.isNullOrEmpty(redirectUrl) && util.isURL(redirectUrl)) {
                    setInterval(go, 1000);
                }

                //变更页面标题
                document.title = res.d.Title;
                var htmlStr = '<h3 class="tit font18" style="text-overflow:ellipsis;overflow:hidden;white-space:nowrap;" id="proCateTitle">' + res.d.Title + '</h3>';

                appNative.header.onHeaderTitle(htmlStr, "", "");
                if (util.isNullOrEmpty($("#proCateTitle").html())) {
                    $("#proCateTitle").html(res.d.Title);
                }

                //绑定数据并显示
                var orderInfoTempHtml = orderInfoTemp(res.d);
                $("#div_content").html(orderInfoTempHtml);
            },
            errorCallback: function (err) {
                if (!err) { return false; }

                if (err.m == 9214) {
                    ui_ctrl.mcDialog(err.e, "确定", function () {
                        var redirectUrl = $SiteDomain + $mid + "/order/confirm";
                        app.gotoPage(redirectUrl);
                    });
                }
                else {
                    ui_ctrl.showError(err.e);
                }
            }
        });
    }

    function go() {
        timeToJump--;
        if (timeToJump > 0) {
            document.getElementById("sp").innerHTML = timeToJump; //每次设置的x的值都不一样了。 
        } else {
            location.href = redirectUrl;
        }
    } 

    function payResult() {
        this.init = function () {
            //重新支付
            $(document).tapDelegate("#btn_gotoPay", function () {
                var goPayUrl = domain_goPay + "?id=" + payOrderID;
                app.gotoPage(goPayUrl);
            });
        }

        this.action = function () {
            //获取并展示基本数据
            showInfo();            
        }
    }

    window.payResult = new payResult;
})();