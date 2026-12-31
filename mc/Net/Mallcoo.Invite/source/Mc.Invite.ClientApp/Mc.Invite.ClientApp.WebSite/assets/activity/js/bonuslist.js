;
var pageIndex = 1, pageSize = 15;
var over = false; //所有数据
var loading = false; //加载状态
var date = '';

var bonus = {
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
            Mobile: util.queryStringToObj(util.getCookie("_userInfo"))["mobile"],
            Date: date
        };
        invokeAPI($SiteDomain_API + "Activity/GetBonusList", postData, {
            successCallback: function (res) {
                //res.d.Bonus = 100;
                //res.d.Details = [];
                //for (var i = 0; i < 10 - pageIndex + 1; i++) {
                //    var detail = {};
                //    detail.ProductName = "洗面奶";
                //    detail.TransactionTime = "2017-03-13 11:22:00";
                //    detail.Bonus = 10;
                //    res.d.Details.push(detail);
                //}


                var Data = res.d.Details;

                //总积分
                $("#totalBonus").text(res.d.Bonus);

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
                var str = '';

                if (Data != null && Data.length > 0) {
                    for (var i = 0; i < Data.length; i++) {
                        str += '<div class="item">'
                        str += '<h3 class="font14 ellipsis">' + Data[i].ProductName + '</h3>'
                        str += '<p>' + Data[i].TransactionTime + '</p>'
                        str += '<span class="score' + (Data[i].Bonus > 0 ? " f-green" : " f-brown") + '">' + Data[i].Bonus.toFixed(2) + '积分</span>'
                        str += '</div>';
                    }

                    if (isAppend) {
                        $('.jf-list').append(str);
                    }
                    else {
                        $('.jf-list').html(str);
                    }
                }
                else {
                    str = "<div class=\"nodata\">暂无数据</div>";
                    $('.jf-list').html(str);
                }
                // 加载结束
                loading = false;
            },
            errorCallback: function (err) {
                //ui_ctrl.showTip(err.e);
                // 加载结束
                loading = false;
                var str = "<div class=\"nodata\">暂无数据</div>";
                $('.jf-list').html(str);
            }
        });
    },
    initiate: function () {
        date = $("#year").html() + "-" + ('0' + $("#month").html()).slice(-2) + "-01 00:00:00";

        var _this = this;
        $('.calendar_mob').mobiscroll().date({
            theme: 'ios',     // Specify theme like: theme: 'ios' or omit setting to use default
            mode: 'mixed',       // Specify scroller mode like: mode: 'mixed' or omit setting to use default
            display: 'bottom', // Specify display mode like: display: 'bottom' or omit setting to use default
            lang: 'zh',        // Specify language like: lang: 'pl' or omit setting to use default
            dateFormat: "yy-mm",
            dateOrder: 'yymm', //面板年月日
            onSelect: function (v) {
                var year = v.split("-")[0];
                var month = v.split("-")[1];
                if (v.split("-")[1].indexOf("0") == 0) {
                    month = month.slice(-1);
                }

                $("#year").html(year);
                $("#month").html(month);

                date = $("#year").html() + "-" + ('0' + $("#month").html()).slice(-2) + "-01 00:00:00";

                pageIndex = 1;
                over = false;
                _this.getList(false);
            }
        });
    }
};


var loadNewList = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading && !over) {
        bonus.getList(true);
    }
}