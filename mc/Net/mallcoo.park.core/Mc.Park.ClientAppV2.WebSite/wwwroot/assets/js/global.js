//判断是否为车牌
String.prototype.IsCarNumber = function () {
    if (this.length == 7) {
        var regex = /^[\u4e00-\u9fa5]{1}[A-Z_a-z_0-9]{6}$/;
        var regex2 = /^[\u4e00-\u9fa5]{1}[A-Z_a-z_0-9]{5}$/;
        if (this[6] == '学') {
            if (regex2.test(this.substring(0, 6))) {
                return true;
            }
            else {
                return false;
            }
        } else {
            if (regex.test(this)) {
                return true;
            }
            else {
                return false;
            }
        }
    }
    else { // 新能源车牌校验
        var regex = /^[\u4e00-\u9fa5]{1}[A-Z_a-z_0-9]{7}$/;
        if (regex.test(this)) {
            return true;
        }
        else {
            return false;
        }
    }
}
var revert = function (time) {
    var days = time / 60 / 24;
    var daysRound = Math.floor(days);
    var hours = time / 60 - (24 * daysRound);
    var hoursRound = Math.floor(hours);
    var minutes = time - (24 * 60 * daysRound) - (60 * hoursRound);
    var minutesRound = Math.floor(minutes);
    var str = (daysRound > 0 ? daysRound + "天" : "") + (hoursRound > 0 ? hoursRound + "小时" : "") + (minutesRound > 0 ? minutesRound + "分钟" : "");

    //var str = "";
    //if (daysRound > 0) {
    //    str = daysRound + "天" + hoursRound + "小时" + minutesRound + "分钟";
    //}
    //else {
    //    if (hoursRound > 0) {
    //        if (minutesRound > 0) {
    //            str = hoursRound + "小时" + minutesRound + "分钟";
    //        }
    //        else {
    //            str = hoursRound + "小时";
    //        }
    //    }
    //    else {
    //        str = minutesRound + "分钟";
    //    }
    //}
    return str;
}

var CreateWholeUrl = function (relativeUrl) {
    if (relativeUrl.indexOf('tel:') > -1 ||
        relativeUrl.indexOf('http://') > -1 ||
        relativeUrl.indexOf('https://') > -1 ||
        relativeUrl.indexOf('//') > -1)
        return relativeUrl;
    return $SiteDomain + $mid + relativeUrl;
};