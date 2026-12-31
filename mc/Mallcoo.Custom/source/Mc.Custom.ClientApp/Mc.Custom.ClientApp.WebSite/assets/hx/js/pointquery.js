;
var pageIndex = 1, pageSize = 15;
var over = false; //所有数据
var loading = false; //加载状态
var date = '';

var isGetParkingPoint = false;
var isGetResetPoint = false;

var page = {
    queryTotalBonus: function () {
        var postData = {
            MallID: $mid,//商场ID
            Type: 0
        };
        invokeAPI($SiteDomain_API + "hx/QueryBonus", postData, {
            successCallback: function (res) {
                //总积分
                $("#totalBonus").text(res.d);
            },
            errorCallback: function (res) {
                $("#totalBonus").text(0);
            }
        });
    },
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
        invokeAPI($SiteDomain_API + "hx/GetBonusList", postData, {
            successCallback: function (res) {
                var Data = res.d.Details;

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
    QueryResetPoint: function () {
        if (isGetResetPoint)
            return;

        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "hx/QueryReset", postData, {
            successCallback: function (res) {
                isGetResetPoint = true;
                if(res.d.length > 0){
                    for (var i in res.d) {
                        var model = res.d[i];
                        if ($mid == 10291 || $mid == 10232) {
                            //长沙海信
                            if (model.PrjCode == 1015  ) {
                                $("#point").text(model.QlTotal);
                            }
                            if (model.PrjCode == 2015) {
                                $("#parkli").show();
                                $("#park").text(model.QlTotal);
                            }
                        }else if ($mid == 10292) {
                            //天津海信
                            if (model.PrjCode == 2001) {
                                $("#point").text(model.QlTotal);
                            }
                            if (model.PrjCode == 2003) {
                                $("#parkli").show();
                                $("#park").text(model.QlTotal);
                            }
                        } else {
                            if (model.PrjCode == 1009) {
                                $("#point").text(model.QlTotal);
                            }
                        }
                    }
                }

                $("#resetBonus").show();
            },
            errorCallback: function (res) {
                isGetResetPoint = true;
                //总积分
                $("#resetBonus").show().find("span").text(res.e).siblings().hide();
            }
        });
    },
    QueryParkingPoint: function () {
        if (isGetParkingPoint)
            return;

        var postData = {
            MallID: $mid,//商场ID
            Type: 1
        };
        invokeAPI($SiteDomain_API + "hx/QueryBonus", postData, {
            successCallback: function (res) {
                isGetParkingPoint = true;
                //总积分
                $("#parkingBonus").text(res.d);
            },
            errorCallback: function (res) {
                isGetParkingPoint = true;
                //总积分
                $("#parkingBonus").text(0);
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

        $(".sec_nav  a").click(function () {
            var index = $(this).index();
            $(this).addClass("cur").siblings().removeClass("cur");


            switch (index) {
                case 0: $("#div1").show().siblings().hide(); break;
                case 1: $("#div2").show().siblings().hide(); _this.QueryParkingPoint(); break;
                case 2: $("#div3").show().siblings().hide(); _this.QueryResetPoint(); break;
            }

        })
    }
};


var loadNewList = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading && !over) {
        page.getList(true);
    }
}