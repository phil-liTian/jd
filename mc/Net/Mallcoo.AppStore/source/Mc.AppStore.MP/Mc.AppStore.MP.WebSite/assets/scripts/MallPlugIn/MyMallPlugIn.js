var pageSize = 12;
var MyMallPlugIn = function () {
    
    var getList = function (pageIndex=1) {

        var Data = {
            mallID: Tools.GetParam("mallID"),
            status: $("#Status").val(),
            pageIndex: pageIndex,
            pageSize: pageSize,
            name:$("#Name").val()
        };
        $('#pageHtml').html("");
        $('#PluginList').html("");

        $.ajax({
            type: "POST",
            data: Data,
            url: "/MallPlugIn/GetMyMallPluginList",
            success: function success(res) {
                if (res.Code == 1) {
                    var pluginListTemplate = doT.template($("#pluginListTemplate").html());
                    var html = pluginListTemplate(res.result);
                    if (res.count > 0) {
                        var pageHtml = "";
                        if (pageIndex == 1) {
                            pageHtml += "<li><a>首页</a></li>";
                            pageHtml += "<li><a>&lt;</a></li>";
                        } else {
                            pageHtml += "<li><a onclick=MyMallPlugIn.getList(" + 1 + ")>首页</a></li>";
                            pageHtml += "<li><a onclick=MyMallPlugIn.getList(" + (pageIndex - 1) + ")>&lt;</a></li>";
                        }
                        var count = 0;
                        if (res.count - parseInt(res.count / pageSize) * pageSize > 0) {
                            count = parseInt(res.count / pageSize) + 1;
                        } else {
                            count = parseInt(res.count / pageSize);
                        }
                        for (var i = 1; i <= count; i++) {
                            if (pageIndex == i) {
                                pageHtml += "<li><a class=\"active\" onclick=MyMallPlugIn.getList(" + i + ")>" + i + "</a></li>";
                            } else {
                                if (Math.abs(i - pageIndex) <= 5) {
                                    pageHtml += "<li><a onclick=MyMallPlugIn.getList(" + i + ")>" + i + "</a></li>";
                                }
                            }
                        }
                        if (pageIndex < count) {
                            pageHtml += "<li><a onclick=MyMallPlugIn.getList(" + (pageIndex + 1) + ",'" + "')>&gt;</a></li>";
                            pageHtml += "<li><a onclick=MyMallPlugIn.getList(" + count + ",'" + "')>尾页</a></li>";
                        } else {
                            pageHtml += "<li><a>&gt;</a></li>";
                            pageHtml += "<li><a>尾页</a></li>";
                        }

                        $('#pageHtml').append(pageHtml);
                    }
                    $('#PluginList').append(html);
                }
            },
            error: function error(res) { }
        });
    }

    var clear = function () {
        $("#Name").val("");
        $("#Status").find("option[value='']").attr("selected", true);
        $("#Status").select2()
    }
    return {
        init: function () {
            getList(1);
        },
        getList: getList,
        clear: clear

    };
}();