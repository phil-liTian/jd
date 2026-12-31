(function () {
    function Get(url, data, callback) {
        var showloading;
        var hideloading;
        invokeAPIAsync(url, data, true
            , function (res) {
                if (res.m == 1) {
                    callback(res);
                }
                else {
                    dialog(res._e);
                }
            });
    };

    function Kuaidi100() {
        this.ExpressSearch = function (orderID, callbackurl) {
            var data = {
                orderID: orderID
            };
            var callback = function (res) {
                var url = "http://m.kuaidi100.com/index_all.html?type=" + res.d.cc + "&postid=" + res.d.en + "&callbackurl=" + callbackurl;
                window.location.href = url;
            };
            Get("/MMall/Express/GetExpressInfo", data, callback);
        };
    }
    window.kuaidi100 = new Kuaidi100();
})()