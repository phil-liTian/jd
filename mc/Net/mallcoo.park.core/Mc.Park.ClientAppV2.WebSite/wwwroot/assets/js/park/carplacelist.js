var carplacelist = {
    init: function () {
        Mobiscroll();

        //确认
        $("#btn_bookcar").click(function () {
            //车牌号
            var plateNo = $("#plateNo").val().trim();
            //车牌验证
            if (!plateNo.IsCarNumber()) {
                lib.showError("请输入正确格式的车牌");
                return false;
            }

            var newDate = new Date();
            //获取当前年
            var year = newDate.getFullYear();
            //获取当前月
            var month = (String)(newDate.getMonth() + 1).length == 2 ? newDate.getMonth() + 1 : "0" + (newDate.getMonth() + 1);
            //获取当前日
            var date = newDate.getDate();
            //拼接预定时间
            var etime = year + "-" + month + "-" + date + " " + $("#timeend").val() + ":00";
            var stime = year + "-" + month + "-" + date + " " + $("#timestart").val() + ":00";

            //时间验证
            if ($("#timeend").val() == "" || $("#timestart").val() == "") {
                lib.showError("请选择预定时间");
                return false;
            }
            if (!DateDiff(stime, etime)) {
                lib.showError("预定结束时间必须大于开始时间");
                return false;
            }

            var spaceNo = $("#spaceNo").html();
            var parkid = util.getQueryString("pid");//停车场ID
            if (parkid == "") {
                parkid = 1;
            }
            var postData = {
                mallID: $mid,
                parkCode: parkid,
                spaceNo: spaceNo,
                plateNo: plateNo,
                beginTime: stime,
                endTime: etime
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: $SiteDomain_API + "Park/BookCarPlace",
                success: function (res) {
                    var msg = (res.e == null ? "执行失败" : res.e)
                    if (res.d) {
                        app.gotoPage(CreateWholeUrl("/Park/BookCarPlace?spaceNo=" + spaceNo + "&beginTime=" + stime.replace(" ", "+") + "&endTime=" + etime.replace(" ", "+")));//url的空格用+代替传递
                    } else {
                        app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + msg));
                    }
                },
                error: function (err) {
                    app.gotoPage(CreateWholeUrl("/Error/Error?msg=执行失败"));
                }
            });
        });
    }
}

//时间控件
var Mobiscroll = function () {
    var currYear = (new Date()).getFullYear();
    var opt = {};
    opt.time = { preset: 'time' };
    opt.default = {
        display: 'bottom', //显示方式
        mode: 'scroller', //日期选择模式
        lang: 'zh',
        startYear: currYear - 10, //开始年份
        endYear: currYear + 10 //结束年份
    };
    var optTime = $.extend(opt['time'], opt['default']);
    $("#timestart,#timeend").mobiscroll(optTime).time(optTime);
}

//日期判断
var DateDiff = function (startDate, endDate) {
    var startTime = (new Date(startDate)).getTime();//传过来的开始时间转换为毫秒
    var endTime = (new Date(endDate)).getTime()

    if (endTime <= startTime) {
        return false;//表示结束日期不能小于开始日期
    }
    return true;
}