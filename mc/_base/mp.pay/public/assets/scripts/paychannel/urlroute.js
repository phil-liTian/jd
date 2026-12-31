; (function () {

    //初始化urlroute的配置功能
    function initUrlRouteConfig() {
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: {
                ChannelId: App.getURLParameter("id")
            },
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/PayChannelApi/GetUrlRoute"),
            success: function (res) {
                if (res.Code === 1) {
                    var routeConfig = res.Data;
                    if (routeConfig) {
                        var strHtml = doT.template($("#UrlRouteSettingTemplate").html())(routeConfig);
                        $('#divUrlRouteConfig').html(strHtml);
                    }
                }
            },
            error: function (res) {
                App.showTips(res.Message);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //初始化方法
    function initEvent() {
        $("#btnSave").click(saveConfig);
        $("#btnTest").click(testConfig);
    }

    //测试域名连通性，这边为调用接口的连通性，使用心跳调用
    function testConfig() {
        alert("功能暂时未实现");
    }

    //保存配置信息
    function saveConfig() {
        var pageContent = $('#configtable');
        var data = {
            UrlRouteId: $("#hidUrlRouteId").val(),
            Channel: $("#hidChannel").val(),
            ChannelEnum: $("#hidChannelEnum").val(),
            Host: $("#txtHost").val(),
            UseUrlRoute: !!$("#cbUseUrlRoute").attr("checked"),
            AccountUrlList: []
        };
        $("#tbUrlRouteSettingList td.urlSetting input").each(function () {
            var eventType = $(this).data("eventtype");
            var url = $(this).val();
            data.AccountUrlList.push({
                EventType: eventType,
                Url: url
            });
        });

        App.blockUI(pageContent, false);
        $.ajax({
            data: data,
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/PayChannelApi/SaveUrlRoute"),
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("修改成功！", 1000, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/List");
                    });
                    return false;
                }
                App.showTips(res.Message);
            },
            error: function (res) {
                App.showTips(res.Message);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    window.urlRoute = {
        init: function () {
            initUrlRouteConfig();
            initEvent();
        }
    };
}());