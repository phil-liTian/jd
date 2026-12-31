var pageIndex = 1, pageSize = 15;
var over = false;
var page = {
    getList: function (isAppend) {
        var _this = this;

        if (over) {
            return false;
        }
        loading = true;
        var postData = {
            MallID: $mid,//商场ID
            pageIndex: pageIndex,
            pageSize: pageSize,
            Status:2
        };
        invokeAPI($SiteDomain_API + "svc/GetOrderList", postData, {
            successCallback: function (res) {
                var Data = res.d;

                // 最后一页
                if (Data != null) {
                    if (Data.length < pageSize) {
                        over = true;
                        if (pageIndex != 1 && Data.length == 0) {
                            return;
                        }
                    }
                }
                else {
                    over = true;
                    return;
                }

                pageIndex += 1;

                if (Data != null && Data.length > 0) {
                    var list = doT.template($('#list').html());
                    var str = list(res.d);

                    if (isAppend) {
                        $('.rechargelist').append(str);
                    }
                    else {
                        $('.rechargelist').html(str);
                    }
                }
                else {
                    str = "<div class=\"nodata\">暂无数据</div>";
                    $('.rechargelist').html(str);
                }
                // 加载结束
                loading = false;
            },
            errorCallback: function (err) {
                //ui_ctrl.showTip(err.e);
                // 加载结束
                loading = false;
                var str = "<div class=\"nodata\">暂无数据</div>";
                $('.rechargelist').html(str);
            }
        });
    }
}

var loadNewList = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading && !over) {
        bonus.getList(true);
    }
}