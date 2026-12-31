/*alipay  wap 版支付js工具类*/
(function () {
    function Get(url, data, isapi, callback) {
        var showloading;
        var hideloading;
        invokeAPIAsync(url, data, isapi,"post"
            , function (res) {
                if (res.m == 1) {
                    callback(res);
                }
                else {
                    dialog(res.e);
                }
            });
    };
    function SubmitPay(res) {
        var url = "http://wappaygw.alipay.com/service/rest.htm?" + res.d.sn;
        window.location.href = url;
    };

    function Alipay() {
        /**
     * 获取请求签名.
     * @param {oid:long} 订单ID.
     * @param {rn:string} 收件人姓名
     * @param {rt:string} 收件人手机号
     * @param {curl:string} 成功后跳转地址
     * @param {murl:string} 终止付款跳转地址
     * @return {String}
     */
        this.Pay = function (oid, md5Str, curl, murl) {
            var url = "Pay/GetPayToken";
            var data = {
                oid: oid,
                pt: 10,
                curl: curl,
                murl: murl,
                md5Str: md5Str
            };
            var callback = function (res) {

                SubmitPay(res);
            };
            Get(url, data, true, callback);
        };
    }
    window.alipay = new Alipay();
})()