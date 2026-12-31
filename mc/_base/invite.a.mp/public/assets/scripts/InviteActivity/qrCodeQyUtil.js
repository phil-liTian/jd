var qyUtil = {
    qyIframe: null,
    init: function (options) {
        $("#" + options.iframeId).modal("show");
        var iframe = $("#" + options.iframeId).find("iframe")[0];
        if (!$(iframe).attr("src")) {
            $(iframe).attr("src", options.iframeUrl);
            $("#" + options.confirmBtnId).click(function () {
                qyUtil.postMsg(qyUtil.qyIframe, "confirm");
            });
            qyUtil.getMsg("close", function (e) {
                options.confirm(e);
                $("#" + options.iframeId).modal("hide");
            });
        }

        $(iframe)
            .off("load")
            .on("load", function () {
                qyUtil.qyIframe = iframe.contentWindow;
                qyUtil.postMsg(qyUtil.qyIframe, "open", options.data);
            });
    },
    postMsg: function (iframe, name, data) {
        iframe.postMessage(
            {
                type: "mp-wecom-" + name + "-message",
                data: data ? data : {},
            },
            "*"
        );
    },
    getMsg: function (name, cb) {
        window.addEventListener("message", function (event) {
            var type = event.data.type;
            var data = event.data.data;
            if (type == "mp-wecom-" + name + "-message") {
                cb && cb(data);
            }
        });
    },
    //判断是否为空字符或null
    isNullOrEmpty: function (value) {

        if (value == null || value == undefined || String.prototype.trim.call(value) === "" || String.prototype.trim.call(value) === "undefined") {
            return true;
        }
        else {
            return false;
        }
    },
};