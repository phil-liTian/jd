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

var revert_00 = function (time) {
    var days = time / 60 / 24;
    var daysRound = Math.floor(days);
    var hours = time / 60 - (24 * daysRound);
    var hoursRound = Math.floor(hours);
    var minutes = time - (24 * 60 * daysRound) - (60 * hoursRound);
    var minutesRound = Math.floor(minutes);
    var str = (daysRound > 0 ? daysRound + "天" : "") + (hoursRound + "小时") + (minutesRound + "分钟");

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
        relativeUrl.indexOf('http://') == 0 ||
        relativeUrl.indexOf('https://') == 0 ||
        relativeUrl.indexOf('//') == 0)
        return relativeUrl;
    return $SiteDomain + $mid + relativeUrl;
};


function checkURL(URL) {
    var str = URL;
    //判断URL地址的正则表达式为:http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?
    //下面的代码中应用了转义字符"\"输出一个字符"/"
    var Expression = /http(s)?:\/\/([\w-]+\.)+[\w-]+(\/[\w- .\/?%&=]*)?/;
    var objExp = new RegExp(Expression);
    if (objExp.test(str) == true) {
        return true;
    } else {
        return false;
    }
}; 

//按照有效数字位数进行四舍五入，默认6位有效数字
Math.signFigures = function (num, rank) {
    rank = rank || 10;
    if (!num) return (0);
    var sign = num / Math.abs(num);
    var number = num * sign;
    var temp = 0
    try {
        temp = rank - 1 - Math.floor(Math.log10(number));
    } catch (e) {
        temp = rank - 1 - Math.floor(Math.log(number) / Math.LN10)
    }
    var ans = 0.0;
    if (temp > 0) {
        ans = parseFloat(number.toFixed(temp));
    }
    else if (temp < 0) {
        ans = Math.round(number / Math.pow(10, temp)) * temp;
    }
    else {
        ans = Math.round(number);
    }
    return (ans * sign);
};

//思路：先使用round函数四舍五入成整数，然后再保留指定小数位
Number.prototype.toFixedNew = function (d) {
    return this.toFixed(d);
    //with (Math) {
    //    return round(this * pow(10, d)) / pow(10, d);
    //}
}

var load_mask = {
    showMask: function () {
        document.getElementById("maskon").style = "display:block;";
    },
    hideMask: function () {
        document.getElementById("maskon").style = "display:none;";
    }
}

var btn_disClass = "btn_disabled";

var CheckMCOpenID = function () {
    util.delCookie("MCOpendID")
    //var MCOpendID = util.getCookie("MCOpendID")
    //if (MCOpendID.indexOf("invaild") > -1) {
    //    MCOpendID = ""
    //    util.setCookie("MCOpendID", "")
    //}
    //return MCOpendID;
};