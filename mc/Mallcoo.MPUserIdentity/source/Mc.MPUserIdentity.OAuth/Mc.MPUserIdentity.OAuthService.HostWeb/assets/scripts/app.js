var Tools = {
    //获取指定的URL参数值 URL:http://www.baidu.com?name=55 参数：paramName URL参数 调用方法:GetParam 返回值:55("name")
    GetParam: function (paramName) {
        var r = new RegExp(paramName + '=([^=&]+)', 'i');
        var mm = window.location.search.match(r);
        if (mm) {
            return mm[1];
        }
        else {
            return null;
        }
    },
    //获取模板数据
    GetTemplate: function (url) {
        var msg = $.ajax({
            type: "get", //请求方式
            url: url + "?id=1", //地址，就是action请求路径
            dataType: "text", //数据类型text xml json  script  jsonp
            async: false//同步
        });
        return msg.responseText;
    },
    //模板请求地址
    TemplateUrl: {
        //获取票券tr模板
        tr_PromotionCoupon: "../../Template/Promotion/MallPromEdit/V3/PromotionCouponTemplate.txt"
    },
    //时间格式化 格式为：/Date:445552222/
    DateFormat: function (val) {
        if (val != null && val != "") {
            return eval(val.replace(/\/Date\((\d+)\)\//gi, "new Date($1)")).Format('yyyy-MM-dd hh:mm');
        }
    },
    // 验证url
    isURL: function (str_url) {
        var strRegex = "^((https|http|ftp|rtsp|mms)?://)"
        + "?(([0-9a-z_!~*'().&=+$%-]+: )?[0-9a-z_!~*'().&=+$%-]+@)?" // ftp的user@
        + "(([0-9]{1,3}\.){3}[0-9]{1,3}" // IP形式的URL- 199.194.52.184
        + "|" // 允许IP和DOMAIN（域名）
        + "([0-9a-z_!~*'()-]+\.)*" // 域名- www.
        + "([0-9a-z][0-9a-z-]{0,61})?[0-9a-z]\." // 二级域名
        + "[a-z]{2,6})" // first level domain- .com or .museum
        + "(:[0-9]{1,4})?" // 端口- :80
        + "((/?)|" // a slash isn't required if there is no file name
        + "(/[0-9a-z_!~*'().;?:@&=+$,%#-]+)+/?)$";
        var re = new RegExp(strRegex);
        return re.test(str_url);
    },
    //时间比较
    checkEndTime: function (startID, EndID) {
        var startTime = $("#" + startID).val();
        var start = new Date(startTime.replace("-", "/").replace("-", "/"));
        var endTime = $("#" + EndID).val();
        var end = new Date(endTime.replace("-", "/").replace("-", "/"));
        if (end > start) {
            return false;
        }
        return true;
    },
    //判断是为否为正整数
    CheckInt: function (obj) {
        var pattern = /^[1-9]\d*|0$/; //匹配非负整数        
        if (!pattern.test(obj)) {
            return false;
        }
        return true;
    },
    //HTML编码
    htmlEncode: function (s) {
        var div = document.createElement('div');
        div.appendChild(document.createTextNode(s));
        return div.innerHTML;
    },
    //HTML解码
    htmlDecode: function (s) {
        var div = document.createElement('div');
        div.innerHTML = s;
        return div.innerText || div.textContent;
    }
}

// 对Date的扩展，将 Date 转化为指定格式的String 
// 月(M)、日(d)、小时(h)、分(m)、秒(s)、季度(q) 可以用 1-2 个占位符， 
// 年(y)可以用 1-4 个占位符，毫秒(S)只能用 1 个占位符(是 1-3 位的数字) 
// 例子： 
// (new Date()).Format("yyyy-MM-dd hh:mm:ss.S") ==> 2006-07-02 08:09:04.423 
// (new Date()).Format("yyyy-M-d h:m:s.S")      ==> 2006-7-2 8:9:4.18 
Date.prototype.Format = function (fmt) { //author: meizz 
    var o = {
        "M+": this.getMonth() + 1,                 //月份 
        "d+": this.getDate(),                    //日 
        "h+": this.getHours(),                   //小时 
        "m+": this.getMinutes(),                 //分 
        "s+": this.getSeconds(),                 //秒 
        "q+": Math.floor((this.getMonth() + 3) / 3), //季度 
        "S": this.getMilliseconds()             //毫秒 
    };
    if (/(y+)/.test(fmt))
        fmt = fmt.replace(RegExp.$1, (this.getFullYear() + "").substr(4 - RegExp.$1.length));
    for (var k in o)
        if (new RegExp("(" + k + ")").test(fmt))
            fmt = fmt.replace(RegExp.$1, (RegExp.$1.length == 1) ? (o[k]) : (("00" + o[k]).substr(("" + o[k]).length)));
    return fmt;
}

//给Array扩展indexOf
Array.prototype.indexOf = function (e) {
    for (var i = 0, j; j = this[i]; i++) {
        if (j == e) { return i; }
    }
    return -1;
}
//给Array扩展lastIndexOf
Array.prototype.lastIndexOf = function (e) {
    for (var i = this.length - 1, j; j = this[i]; i--) {
        if (j == e) { return i; }
    }
    return -1;
}