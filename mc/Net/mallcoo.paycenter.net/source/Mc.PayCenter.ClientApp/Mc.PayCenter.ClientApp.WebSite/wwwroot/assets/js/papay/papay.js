var returnUrl = window.location.href;
var accesstoken = util.getQueryString('accesstoken');
var papayhtml = {
    init: function () {
        if (!accesstoken||accesstoken=='') {
            var postData = {
                "MallId": $mid,
                "Scenario": "E",
                "ReturnUrl": returnUrl,
            };
            invokeAPI(config.GetPafServiceUrl, postData, {
                successCallback: function (data) {
                   if (data.m == 1) {
                       window.location.href = data.d;
                   } else {
                       ui_ctrl.mcDialog(data.e, '确定', function () {
                           var returnUrl = util.getQueryString('returnUrl');//
                           window.location.replace(decodeURIComponent(returnUrl));
                       });
                   }
                },
                errorCallback: function (res) {
                    ui_ctrl.mcDialog(res.e, '确定', function () {
                        //app.backPage();
                        var returnUrl = util.getQueryString('returnUrl');//
                        window.location.replace(decodeURIComponent(returnUrl));
                    });
                }
            });
       }
    },
    
};