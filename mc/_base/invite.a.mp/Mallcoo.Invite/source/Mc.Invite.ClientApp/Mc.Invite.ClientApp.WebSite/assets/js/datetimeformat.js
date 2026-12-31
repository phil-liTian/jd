//ios时间兼容，‘-’替换为‘/’
String.prototype.toDate = function () {
    return new Date(this.replace(/-/g, '/'));
};
String.prototype.toDateString = function (fmt) {
    return this.toDate().format(fmt);
};
Date.prototype.format = function (fmt) {
    var week = ["周日", "周一", "周二", "周三", "周四", "周五", "周六"];
    var o = {
        "M+": this.getMonth() + 1,                 //月份
        "d+": this.getDate(),                    //日
        "h+": this.getHours(),                   //小时
        "m+": this.getMinutes(),                 //分
        "s+": this.getSeconds(),                 //秒
        "q+": Math.floor((this.getMonth() + 3) / 3), //季度
        "S": this.getMilliseconds(),             //毫秒
        "Week": week[this.getDay()]
    };
    if (/(Day)/.test(fmt)) {
        var _day = "";
        switch (new Date().getDate() - this.getDate()) {
            case 0: _day = '今'; break;
            case 1: _day = '明'; break;
            default: _day = this.getMonth() + 1 + '月' + this.getDate(); break;
        }
        fmt = fmt.replace(RegExp.$1, _day);
    }
    if (/(y+)/.test(fmt)) {
        fmt = fmt.replace(RegExp.$1, (this.getFullYear() + "").substr(4 - RegExp.$1.length));
    }
    for (var k in o) {
        if (new RegExp("(" + k + ")").test(fmt)) {
            fmt = fmt.replace(RegExp.$1, (RegExp.$1.length == 1) ? (o[k]) : (("00" + o[k]).substr(("" + o[k]).length)));
        }
    }
    return fmt;

};
Date.prototype.addDate = function (date) {
    return new Date(this.setDate(this.getDate() + date));
};
Date.prototype.addMonth = function (month) {
    return new Date(this.setMonth(this.getMonth() + month + 1));
};
Date.prototype.addMinute = function (minute) {
    return new Date(this.setMinutes(this.getMinutes() + minute));
};
Date.prototype.addYear = function (year) {
    return new Date(this.setFullYear(this.getFullYear() + year));
};