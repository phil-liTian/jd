//ios时间兼容，‘-’替换为‘/’
String.prototype.toDate = function () {
    return new Date(this.replace(/-/g, '/'));
};
String.prototype.toDateString = function (fmt) {
    var _date = this.toDate();
    if (_date.toString() === "Invalid Date") {
        return this.toString();
    }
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