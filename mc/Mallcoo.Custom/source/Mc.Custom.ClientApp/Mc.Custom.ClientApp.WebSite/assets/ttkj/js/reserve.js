var reserve = {
    availableDays: 14,
    selectDate: new Date(),
    today: new Date(),
    pid: 0,
    init: function () {
        this.lastAvailableDay = moment(this.today).add(this.availableDays - 1, 'days')._d;
        this.selectDateStr = moment(new Date()).format('YYYYMMDD');
        this.pid = pid[parseInt(util.getQueryString("t")) || 0];
        this.initDate();
    },
    initDate: function () {
        var dates = this.getDates(this.selectDate);
        $("#dates a").removeClass("disabled");
        for (var i = 0; i < 3; i++) {
            var $a = $("#dates a").eq(i);
            $a.find("div").text(dates[i].weekDay);
            $a.find("span").text(dates[i].showDate);
            $a.data("date", dates[i].date);
            $a.data("_date", dates[i]._date);
            if (dates[i].date > moment(this.lastAvailableDay).format('YYYYMMDD'))
                $a.addClass("disabled");
        }
        this.getListByDate();
    },
    getDates: function (selectDate) {
        //获取包括选择日期在内的三个日期及星期几
        var _this = this;
        var result = [];

        var date = selectDate;

        result.push({ date: moment(date).format('YYYYMMDD'), showDate: moment(date).format('MM-DD'), weekDay: _this.getWeekDay(date), _date: moment(date).format('YYYY-MM-DD') });
        for (var i = 1; i < 3; i++) {
            date = moment(selectDate).add(i, 'days');
            result.push({ date: moment(date).format('YYYYMMDD'), showDate: moment(date).format('MM-DD'), weekDay: _this.getWeekDay(date._d), _date: moment(date).format('YYYY-MM-DD') });
        }
        return result;
    },
    getWeekDay: function (date) {
        var day;
        if (date instanceof Date) {
            day = date.getDay();
        }
        else if (typeof date == "string")
            day = new Date(date).getDay();

        var days = ["周日", "周一", "周二", "周三", "周四", "周五", "周六"]
        return days[day];
    },
    event: function () {
        var _this = this;
        $('.more').mobiscroll().calendar({
            theme: 'ios',
            lang: 'zh',
            display: 'bottom',
            layout: 'liquid',
            min: new Date(),
            max: moment(this.today).add(_this.availableDays - 1, 'days')._d,
            showOuterDays: false,
            showEventCount: true,
            //月份加载
            onMonthLoading: function (event, inst) {
            },
            //月份
            onMonthChange: function (event, inst) {
            },
            // 加载后回调
            onShow: function (event, inst) {
            },
            //获取当前点击日期
            onSet: function (event, inst) {
                _this.setSelectDate(inst.getVal());
                _this.initDate();
                $(".inner.dis_flex").css({ "transform": "translate3d(0,0,0)" });
            }
        });

        $("#dates a").on("click", function () {
            var date = new Date($(this).data("_date"));
            if (date >= _this.lastAvailableDay) {
                return;
            }

            _this.setSelectDate(date);
            _this.initDate();

            $('.more').mobiscroll('setVal', _this.selectDate);
        });

        $(".restyle").on("click", ".getarchbtn", function () {
            if ($(this).hasClass("disabled"))
                return;

            var url = "http://ttkj.damankj.com/wap/tmpl/points_detail.html?pgoods_id=" + $(this).data("id");
            if ($IsFromMp == "True")
                app.gotoPage(url);
            else {
                $("#link").attr("src", $SiteDomain + "common/qrcode?qr=" + encodeURIComponent(url) + "&h=220&w=220");
                $("#tips").text("请使用微信扫一扫打开");
                $(".mask").show();
                $(".paypop").show();
            }
        });

        $(".wrap").on("click", ".paypop del", function () {
            $(".mask").hide();
            $(".paypop").hide();
        })
    },
    //设置选中的日期
    setSelectDate: function (date) {
        var _this = this;
        _this.selectDate = date;
        _this.selectDateStr = moment(_this.selectDate).format('YYYYMMDD');
    },
    getListByDate: function () {

        if (location.href.toLowerCase().indexOf("m-t") > -1)
            $mid = 10382;

        var postData = { MallID: $mid, Date: this.selectDateStr, PID: this.pid };
        invokeAPI($SiteDomain_API + 'svc/GetGoodsByDay', postData, {
            successCallback: function (res) {

                var data = JSON.parse(res.d);
                var str = "";
                if (typeof data.data == "undefined" || data.length == 0) {
                    str = "<div class=\"nodata\">暂无数据</div>";
                }
                else {
                    var list = doT.template($('#list').html());
                    str = list(data.data);
                }

                $(".restyle").html(str);
            }, errorCallback: function (res) {
                lib.showError(res.e);
            }
        });
    },
}

var pid = [1060, 1073, 1074];