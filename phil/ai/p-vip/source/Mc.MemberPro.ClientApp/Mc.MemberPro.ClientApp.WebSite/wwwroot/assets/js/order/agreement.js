(function () {
    //获取数据并展示在页面
    function getInfo() {
        var data = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_API + "order/GetAgreement", data, {
            successCallback: function (res) {

                //变更页面标题
                document.title = res.d.Item1;
                var htmlStr = '<h3 class="tit font18" style="text-overflow:ellipsis;overflow:hidden;white-space:nowrap;" id="proCateTitle">' + res.d.Item1 + '</h3>';

                appNative.header.onHeaderTitle(htmlStr, "", "");
                if (util.isNullOrEmpty($("#proCateTitle").html())) {
                    $("#proCateTitle").html(res.d.Item1);
                }

                $("#agreement").html(res.d.Item2);
            }
        });
    }

    function agreement() {
        this.init = function() {
            getInfo();
        }
    }

    window.agreement = new agreement;
})();