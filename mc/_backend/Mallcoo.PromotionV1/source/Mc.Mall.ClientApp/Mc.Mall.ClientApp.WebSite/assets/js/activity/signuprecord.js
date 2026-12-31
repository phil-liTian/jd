
$SignUpDetail = $SiteDomain + $mid + '/activity/SignUpDetail?id=';
$Detail = $SiteDomain + $mid + '/activity/Detail?id=';
var _countDown, _currentTime;
var _timer = 0;

var record = {
    searchType: 0,//类型
    pageIndex: 1,//页数
    pageSize: 10,//数量
    over: false,//是否结束加载数据（正常）
    loading: false,//加载状态
    init: function () {
        // 继续加载
        window.addEventListener('scroll', loadonnew, false);
        function loadonnew() {
            var h = document.documentElement.clientHeight;
            var h1 = document.documentElement.scrollHeight;
            var h2 = document.body.scrollTop || document.documentElement.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400 && !record.loading) {
                record.list(true);
            }
        }
        $('#proCateTitle').html("报名记录");//标题
        document.title = "报名记录";
        record.list(false);

    },
    list: function (isAppend) {
        //数据加载完
        if (record.over) {
            return;
        }

        localStorage.removeItem("SelectSessionCount");
        localStorage.removeItem("SelectSession");

        record.loading = true;
        var postData = {
            MallID: $mid,
            SearchType: record.searchType,
            PageIndex: record.pageIndex,
            PageSize: record.pageSize,
            Version: 1
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetSignList", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res != null) {
                    var result = res.d;
                    if (result.length < record.pageSize) {
                        record.over = true;
                        $("#loadmsg").html('以上为全部');
                        if (result.length == 0) {
                            if (record.pageIndex == 1) {
                                $("#loadmsg").html('暂无记录');
                            }
                            return;
                        }
                    }

                    record.pageIndex += 1;
                    var strHtml = '';
                    if (res.m == 1) {
                        if (result.length > 0) {
                            clearInterval(_countDown);
                            _timer = 0;
                            for (var i = 0; i < result.length; i++) {
                                if (i == 0) {
                                    _currentTime = result[i].CurrentTime;
                                }
                                result[i].Photo = util.formatImgUrl(result[i].Photo, 70, 70, 0, 100, "jpg");
                                result[i].OperationTime = util.dateFormat(result[i].OperationTime, 'yyyy-MM-dd HH:mm:ss');
                            }

                            var tempMsg = doT.template($("#activityTemplate").html());
                            strHtml = tempMsg(result);
                            if (isAppend) {
                                $('#activitylist').append(strHtml);
                            } else {
                                $('#activitylist').html(strHtml);
                            }
                            _countDown = setInterval("record.countDown()", 1000);
                           
                            
                            new FastClick(document.body);
                            record.loading = false;
                        }
                    }
                }
            }, errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                });
            }, showLoadingFun: function () {
                $('#loadmsg').html('<span>正在加载中...</span>');
            }, hideLoadingFun: function() {
                $('#loadmsg').html('');
            }
        });

    },

    countDown: function () {
        
        $(".activilist .state").each(function (index, item) {
            var expire = $(item).find(".countdown").attr("data-expire");
            if (typeof expire == 'undefined' || expire == null || expire == '') {
                return;
            }
            var operation = $(item).find(".countdown").attr("data-operation");
            var nowTimw = new Date(_currentTime);//当前时间
            var expireTime = new Date(expire);//过期时间
            
            var timeDifference = expireTime.getTime() - nowTimw.getTime() - _timer;  //时间差的毫秒数
            var leave1 = timeDifference % (24 * 3600 * 1000);
            //计算相差分钟数          
            var leave2 = leave1 % (3600 * 1000);        //计算小时数后剩余的毫秒数
            var minutes = Math.floor(leave2 / (60 * 1000));
            //计算相差秒数
            var leave3 = leave2 % (60 * 1000);      //计算分钟数后剩余的毫秒数
            var seconds = Math.round(leave3 / 1000);
            if (minutes <= 0) {
                minutes = 0;
            }
            if (seconds == 60) {
                minutes += 1;
                seconds = 0;
            }

            if (minutes ==0 && seconds <= 0) {
                seconds = 0;
            }
           
            $(item).find(".countdown").html("倒计时：" + minutes + ":" + seconds);
            
            if (minutes == 0 && seconds == 0) {
                $(item).find(".fr").find(".f_blue").html("订单关闭");
                var statusClass = 'f_color999';
                $(item).find(".fr").find(".f_blue").attr("class", statusClass);
                $(item).find(".countdown").html(util.dateFormat(operation, 'yyyy-MM-dd HH:mm:ss'));
            }
        });
        _timer += 1000;
    },

    ClickBind: function () {
        $('#activitylist').delegate('#activityItem', "click", function () {
            var sessionID = $(this).find("a").attr("data-SessionID");
            var promotionID = $(this).find("a").attr("data-PromotionID");
            var oid = $(this).find("a").attr("data-OrderID");
            var version = $(this).find("a").attr("data-Version");
            console.log(version)
            if (version == 2) {
                app.gotoPage($SignUpDetail + promotionID + '&oid=' + oid + '&sessionID=' + sessionID);
            } else {
                app.gotoPage($Detail + promotionID);
            }
            
        });

        $(".inner .item").click(function () {           
            $(this).addClass("cur").siblings().removeClass("cur");
            var type = $(this).text();
            record.pageIndex = 1;
            record.over = false;
            $('#activitylist').html("");
            switch (type) {
                case "全部":                  
                    record.searchType = 0;
                    record.list(false);
                    break;
                case "待审核":
                    record.searchType = 1;
                    record.list(false);
                    break;
                case "已报名":
                    record.searchType = 2;
                    record.list(false);
                    break;
                case "已取消":
                    record.searchType = 3;
                    record.list(false);
                    break;
                case "待支付":
                    record.searchType = 4;
                    record.list(false);
                    break;
            }
        })
    },

}