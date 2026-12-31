;
/** 1.0.2版本 修改内容
* 1、格式化图片Url [formatImgUrl]
* 2、是否是正确的URL地址【isURL】
* 3、截取html文本字符串（从start字节到end字节）	 subHtmlString:function(str,start,end)；
**/

var util = (function () {
    return {
        //是否是密码
        isPwd: function (value) {
            //var tPwd = /^[a-zA-Z]{1}([a-zA-Z0-9]|[._]){5,19}$/;//（首位字母，后面5-19位是“字母”“数字”和“.”“-”）
            //var tPwd = /^([a-zA-Z0-9]){6,20}$/;//没有特殊字符
            //var tPwd=/^(?=.{6,20}$)(?![0-9]+$)(?!.*(.).*\1)[0-9a-zA-Z!@#$%^&]+$/;//由数字、字母、特殊字符组成，不能全是数字，不能重复
            var tPwd = /^(?=.{6,20}$)(?![0-9]+$)(?![a-zA-Z]+$)[0-9a-zA-Z]+$/;//由数字、字母组成。
            if (value != undefined && tPwd.test(value)) {
                return true;
            } else return false;
        },

        //是否价格
        isPrice: function (value) {
            var tPrice = /^[0-9]+(.[0-9]{1,2})?$/;
            if (value != undefined && tPrice.test(value)) {
                return true;
            }
            else return false;
        },

        //是否为数字
        isNum: function (value) {

            var tNum = /^[0-9]*$/;
            if (value != undefined && value != "" && tNum.test(value)) {
                return true;
            }
            else return false;
        },

        //是否为手机号
        isMobile: function (value) {
            if (value.indexOf('-') > 0 && value.split('-')[0] != '86' && value.split('-')[1] != 'null' && value.split('-')[1] != '') {
                return true;
            }
            var tMobile = /^1[0-9]\d{9}$/;
            if (value != undefined && value != "" && tMobile.test(value)) {
                return true;
            } else return false;
            // var tMobile = /^1[0-9]\d{9}$/;
            // if (value != undefined && value != "" && tMobile.test(value)) {
            //     return true;
            // }
            // else return false;
        },

        //是否是正确的URL地址
        isURL: function (str_url) {
            return !!str_url.match(/^(?:(?:(?:https?|ftp):)?\/\/)(?:\S+(?::\S*)?@)?(?:(?!(?:10|127)(?:\.\d{1,3}){3})(?!(?:169\.254|192\.168)(?:\.\d{1,3}){2})(?!172\.(?:1[6-9]|2\d|3[0-1])(?:\.\d{1,3}){2})(?:[1-9]\d?|1\d\d|2[01]\d|22[0-3])(?:\.(?:1?\d{1,2}|2[0-4]\d|25[0-5])){2}(?:\.(?:[1-9]\d?|1\d\d|2[0-4]\d|25[0-4]))|(?:(?:[a-z\u00a1-\uffff0-9]-*)*[a-z\u00a1-\uffff0-9]+)(?:\.(?:[a-z\u00a1-\uffff0-9]-*)*[a-z\u00a1-\uffff0-9]+)*(?:\.(?:[a-z\u00a1-\uffff]{2,})).?)(?::\d{2,5})?(?:[/?#]\S*)?$/i);
        },

        //内陆身份证：身份证号码为15位或者18位，15位时全为数字，18位前17位为数字，最后一位是校验位，可能为数字或字符X  
        isCardNo: function (value) {
            var tCardNo = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/;
            if (value != undefined && value != "" && tCardNo.test(value)) {
                return true;
            } else return false;
        },

        //香港居民身份证：Ａ１２３４５６（０）
        isCardNoForHK: function (str) {
            var strValidChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            if (str.length < 8) { return false; }
            if (str.charAt(str.length - 3) == '(' && str.charAt(str.length - 1) == ')')
                str = str.substring(0, str.length - 3) + str.charAt(str.length - 2);
            // convert to upper case
            str = str.toUpperCase();
            // regular expression to check pattern and split
            var hkidPat = /^([A-Z]{1,2})([0-9]{6})([A0-9])$/;
            var matchArray = str.match(hkidPat);
            // not match, return false
            if (matchArray == null)
                return false;
            // the character part, numeric part and check digit part
            var charPart = matchArray[1];
            var numPart = matchArray[2];
            var checkDigit = matchArray[3];
            // calculate the checksum for character part
            var checkSum = 0;
            if (charPart.length == 2) {
                checkSum += 9 * (10 + strValidChars.indexOf(charPart.charAt(0)));
                checkSum += 8 * (10 + strValidChars.indexOf(charPart.charAt(1)));
            } else {
                checkSum += 9 * 36;
                checkSum += 8 * (10 + strValidChars.indexOf(charPart));
            }
            // calculate the checksum for numeric part
            for (var i = 0, j = 7; i < numPart.length; i++ , j--) {
                checkSum += j * numPart.charAt(i);
            }
            // verify the check digit
            var remaining = checkSum % 11;
            var verify = remaining == 0 ? 0 : 11 - remaining;
            return verify == checkDigit || (verify == 10 && checkDigit == 'A');
        },

        //台湾居民身份证：Ａ１２３４５６７８（０）
        isCardNoForTW:function(str){
            var hkidPat = /^([A-Z]{1,2})([0-9]{9})$/;;
            var matchArray = str.match(hkidPat); 
            if (matchArray == null){
                return false;
            }else{
                return ture;
            }
        },

        //澳门居民身份证：１２３４５６７（０）
        isCardNoForMacao:function(str){
            var hkidPat = /^([0-9]{8})$/;
            var matchArray = str.match(hkidPat); 
            if (matchArray == null){
                return false;
            }else{
                return ture;
            }
        },

        //是否是正确的邮件格式
        isEmail: function (value) {
            var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            if (value != undefined && value != "" && filter.test(value)) {
                return true;
            } else {
                return false;
            }
        },

        //是否有特殊字符（除了@和.符号）
        isSpecialChars: function (value) {
            //var containSpecial = RegExp(/[(\ )(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\()(\))(\-)(\_)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\;)(\:)(\')(\")(\,)(\丶)(\、)(\/)(\<)(\>)(\?)(\……)(\——)(\)]+/); 
            //var containSpecial = RegExp(/[(\ )(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\-)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\')(\")(\/)(\<)(\>)(\?)(\……)(\——)(\)]+/); 
            var containSpecial = RegExp(/[(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\')(\")(\/)(\<)(\>)(\?)(\……)(\——)]+/);
            return containSpecial.test(value);
        },

        // 是否是正确的护照编号
        // 规则：因私普通护照：14/15+7位数，G+8位数;因公普通护照：P.+7位数;公务护照：S.+7位数或者 S+8位数;外交护照：以D开头，D=diplomatic
        isPassPortCard: function (value) {
            var regRule = RegExp(/^1[45]\d{7}$|[G|g]\d{8}$|[P|p]\d{7}$|[S|s]\d{7,8}$|[D|d]\d+$/);
            return regRule.test(value);
        },

        // 是否是正确的港澳通行证编号
        // 规则：字母 + 6到10位数字 + 任意字符（可选）
        isHKMacaoCard: function (value) {
            var regRule = RegExp(/^([A-Z]\d{6,10}(\w1)?)$/);
            return regRule.test(value);
        },

        // 是否是正确的台湾通行证编号
        // 规则：字母 + 8数字
        isTaiwanCard: function (value){
            var regRule = RegExp(/^[a-zA-Z]\d{8}$/);
            return regRule.test(value);
        },

        // 是否是正确的军官证编号
        // 规则：军/兵/士/文/职/广/（其他中文） + "字第" + 4到8位字母或数字 + "号"
        isOfficerCard: function (value){
            var regRule = RegExp(/^[\u4E00-\u9FA5](字第)([0-9a-zA-Z]{4,8})(号?)$/);
            return regRule.test(value);
        },

        //去掉特殊字符（除了@符号）
        removeSpecialChars: function (value) {
            return value.replace(/[&\|\\\*^%$#\-]/g, "");
        },

        //如果是一位数字，则在该数字前面补0
        coverNum: function (num) {
            return num.length == 1 ? '0' + num : num;
        },

        //所有的空格替换成其他字符
        replaceSpaceToOther: function (value, chars) {
            return value.replace(new RegExp(/( )/g), chars);
        },

        //车牌号验证
        isVehicleNumber: function (vehicleNumber) {
            // var result = false;
            // if (vehicleNumber.length == 7){
            // var express = /^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳]{1}$/;
            // result = express.test(vehicleNumber);
            // }else if(vehicleNumber.length == 8){//新能源车牌
            // var express = /^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领A-Z]{1}[A-Z]{1}(([0-9]{5}[DF]$)|([DF][A-HJ-NP-Z0-9][0-9]{4}$))/;
            // result = express.test(vehicleNumber);
            // }
            // return result;
            return true;
        },

        //获取原始图片尺寸
        imgLoad: function (url, callback) {
            var img = new Image();
            img.src = url;

            if (img.complete) {
                callback(img.width, img.height);
            } else {
                img.onload = function () {
                    callback(img.width, img.height);
                    img.onload = null;
                }
            }
        },

        //判断是否为空字符或null
        isNullOrEmpty: function (value) {

            if (value == null || String.prototype.trim.call(value) === "") {
                return true;
            }
            else {
                return false;
            }
        },

        //数字格式化，四舍五入
        //@s:数字
        //@n:位数
        numFormat: function (s, n) {

            n = n >= 0 && n <= 20 ? n : 2;
            s = parseFloat((s + "").replace(/[^\d\.-]/g, "")).toFixed(n) + "";
            return s;
        },

        //数字格式化，舍去
        //@s:数字
        //@n:位数
        numFormatWithRounding: function (s, n) {
            s = this.numFormat(s, n + 1);
            if (s.length > 1) {
                s = s.substr(0, s.length - 1);
            }
            return s;
        },

        //千分位数字
        milliFormat: function (number) {

            if (number == null || number === "") return "";
            var num = number + "";
            if (num === "0") return num;
            num = num.replace(new RegExp(",", "g"), "");
            // 正负号处理   
            var symble = "";
            if (/^([-+]).*$/.test(num)) {
                symble = num.replace(/^([-+]).*$/, "$1");
                num = num.replace(/^([-+])(.*)$/, "$2");
            }

            if (/^[0-9]+(\.[0-9]+)?$/.test(num)) {
                var num = num.replace(new RegExp("^[0]+", "g"), "");
                if (/^\./.test(num)) {
                    num = "0" + num;
                }

                var decimal = num.replace(/^[0-9]+(\.[0-9]+)?$/, "$1");
                var integer = num.replace(/^([0-9]+)(\.[0-9]+)?$/, "$1");

                var re = /(\d+)(\d{3})/;

                while (re.test(integer)) {
                    integer = integer.replace(re, "$1,$2");
                }
                return symble + integer + decimal;

            } else {
                return number;
            }
        },

        //时间格式化
        //@date:日期 Date
        //@format:yyMMddmmHHss String
        dateFormat: function (date, format) {
            if (!(date instanceof Date)) {
                date = date.replace(/-/g, '/').replace('T', ' ');
                date = new Date(date);
            }

            var o = {
                "y+": date.getYear() + 1, //year
                "M+": date.getMonth() + 1, //month
                "d+": date.getDate(),    //day
                "H+": date.getHours(),   //hour
                "m+": date.getMinutes(), //minute
                "s+": date.getSeconds(), //second
                "q+": Math.floor((date.getMonth() + 3) / 3),  //quarter
                "S": date.getMilliseconds() //millisecond
            }
            if (/(y+)/.test(format)) format = format.replace(RegExp.$1, (date.getFullYear() + "").substr(4 - RegExp.$1.length));
            for (var k in o) if (new RegExp("(" + k + ")").test(format))
                format = format.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] :
                    ("00" + o[k]).substr(("" + o[k]).length));
            return format;
        },



        splitString: function (val, separator) {
            if (util.isNullOrEmpty(val))
                return "";
            separator = separator || " ";
            var len = val.length;
            var res = "";
            for (var i = 0; i < len; i++) {
                if (i > 0 && i % 4 === 0) {
                    res += separator;
                }
                res += val[i];
            }
            return res;

        },
        //a=1&b=2 => {a:1,b:2}
        queryStringToObj: function (val, separator) {
            if (util.isNullOrEmpty(val)) {
                return null;
            }

            var data = {};
            try {
                separator = separator || "&";
                var array = val.split(separator);
                for (var i = 0; i < array.length; i++) {
                    var temp = array[i].split("=");
                    data[temp[0]] = decodeURIComponent(temp[1]);
                }

                return data;
            }
            catch (e) {
                return null;
            }
        },
        //{a:1,b:2} => a=1&b=2
        objToQueryString: function (obj, separator) {
            if (!obj) {
                return null;
            }

            var queStr = [];
            try {
                separator = separator || "&";
                for (var i in obj) {
                    if (!obj.hasOwnProperty(i) || obj[i] == null) {
                        continue;
                    }
                    queStr.push(i + "=" + encodeURIComponent(obj[i]));
                }

                return queStr.join("&");
            }
            catch (e) {
                return null;
            }
        },
        // 获取url中的参数 a.aspx?id=123 => 123
        getQueryString: function (name) {
            // var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
            // var r = window.location.search.substr(1).match(reg);
            // if (r != null) {
            // return decodeURIComponent(r[2]);
            // }
            // return null;
            var val = window.location.search.substr(1)
            if (util.isNullOrEmpty(val)) {
                return null;
            }

            name = name || "";
            name = name.toLowerCase();

            var array = val.split("&");
            for (var i = 0; i < array.length; i++) {
                var temp = array[i].split("=");
                if (temp[0].toLowerCase() === name) {
                    return temp.length > 1 ? temp[1] : null;
                }
                //data[temp[0]] = decodeURIComponent(temp[1]);
            }

            return null;
        },
        //写cookies
        setCookie: function (name, value, exp, path, domain) {
            domain = domain || "";
            path = path || "/";
            var expDate = new Date();
            if (typeof (exp) == "number") {
                expDate.setTime(expDate.getTime() + (exp));
            }
            else if (Object.prototype.toString.call(exp) == "[object Date]") {
                expDate = exp;
            }
            //else {
            //    expDate.setTime(expDate.getTime() + 2592000000);  //默认一个月
            //}
            var cookieStr = name + "=" + encodeURIComponent(value) + ";path=" + path + (this.isNullOrEmpty(domain) ? "" : ";domain=" + domain);
            if (!util.isNullOrEmpty(exp)) {
                cookieStr += ";expires=" + expDate.toGMTString();
            }
            document.cookie = cookieStr;
        },
        ////写cookies
        //setCookieV2: function (name, value, exp, path, domain) {
        //    domain = domain || "";
        //    path = path || "/";
        //    var expDate = new Date();
        //    if (typeof (exp) == "number") {
        //        expDate.setTime(expDate.getTime() + (exp));
        //    }
        //    else if (Object.prototype.toString.call(exp) == "[object Date]") {
        //        expDate = exp;
        //    }
        //    //else {
        //    //    expDate.setTime(expDate.getTime() + 2592000000);  //默认一个月
        //    //}
        //    var cookieStr = name + "=" + value + ";path=" + path + (this.isNullOrEmpty(domain) ? "" : ";domain=" + domain);
        //    if (!util.isNullOrEmpty(exp)) {
        //        cookieStr += ";expires=" + expDate.toGMTString();
        //    }
        //    document.cookie = cookieStr;
        //},
        //读取cookies
        getCookie: function (name) {
            var arr, reg = new RegExp("(^| )" + name + "=([^;]*)(;|$)");
            if (arr = document.cookie.match(reg))
                return (decodeURIComponent(arr[2]));
            else
                return null;
        },

        //删除cookies
        delCookie: function (name, path, domain) {

            domain = domain || "";
            path = path || "/";

            var exp = new Date();
            exp.setTime(exp.getTime() - 10000);
            var cval = this.getCookie(name);
            if (cval != null) {
                var cookieStr = name + "="+cval+";path=" + path + (this.isNullOrEmpty(domain) ? "" : ";domain=" + domain) + ";expires=" + exp.toGMTString();
                document.cookie = cookieStr;//name + "=" + cval + ";expires=" + exp.toGMTString();
            }
        },

        //获取本地存储的值
        getLocalData: function (key) {

            var val = "";
            if (window.localStorage) {
                val = window.localStorage.getItem(key);
            }
            else {
                val = this.getCookie(key);
            }
            if (this.isNullOrEmpty(val) || val == "undefined") return "";
            return val;
        },

        //设置本地存储的值
        setLocalData: function (key, val) {

            this.removeLocalData(key);
            if (window.localStorage) {
                try {
                    window.localStorage.setItem(key, val);
                } catch (e) {
                    alert("您处于无痕浏览，部分功能无法正常使用");
                }
            }
            else {
                this.setCookie(key, val);
            }
        },

        //删除本地存储
        removeLocalData: function (key) {

            if (window.localStorage) {
                window.localStorage.removeItem(key);
            }
            else {
                this.delCookie(key);
            }
        },

        //四舍五入
        round: function (v, e) {
            var t = 1;
            for (; e > 0; t *= 10, e--);
            for (; e < 0; t /= 10, e++);
            return Math.round(v * t) / t;
        },

        //计算字符串长度
        charLen: function (str) {

            var len = 0;
            for (var i = 0; i < str.length; i++) {
                if (str.charCodeAt(i) > 255 || str.charCodeAt(i) < 0) len += 2; else len++;
            }
            return len;
        },

        //截取汉子字符串（从start字节到end字节）		
        subCHString: function (str, start, end) {
            var len = 0;
            var str2 = "";
            str.strToChars();
            for (var i = 0; i < str.length; i++) {
                if (str.charsArray[i][1])
                    len += 2;
                else
                    len++;
                if (end < len)
                    return str2;
                else if (start < len)
                    str2 += str.charsArray[i][0]; shi
            }
            return str2;
        },

        //截取html文本字符串（从start字符到end字符）
        subHtmlString: function (str, start, end) {
            var retStr = str.replace(/<[^<>]+?>/g, '').replace(/(\s|&nbsp;)+/g, '');
            retStr = retStr.substr(start, end);
            if (!util.isNullOrEmpty(str) && str.length > end) {
                retStr += '...';
            }
            return retStr;
        },


        //解析url参数
        decodeUrlParams: function (val) {
            var i = val.indexOf("?");
            val = val.substr(i + 1);
            val = val.split("&");
            var _temp;

            var data = {};
            for (var i in val) {
                if (!val.hasOwnProperty(i)) { continue; }
                _temp = val[i].split("=");
                if (_temp.length == 2) {
                    data[_temp[0]] = _temp[1];
                }
            }

            return data;
        },

        //在url里添加参数
        addUrlParams: function (originUrl, data) {
            var i = originUrl.indexOf("?");
            var url = i > -1 ? originUrl.substr(0, i) : originUrl;
            var _data = this.decodeUrlParams(originUrl);
            for (var i in data) {
                _data[i] = data[i];
            }

            url += "?";
            var j = 0;
            for (var i in _data) {
                if (!_data.hasOwnProperty(i) || this.isNullOrEmpty(_data[i])) { continue; }
                if (j > 0) {
                    url += "&" + i + "=" + _data[i];
                }
                else {
                    j++;
                    url += i + "=" + _data[i];
                }
            }

            return url;
        },
        /**
         * 格式化图片Url
         * @param value 图片地址 
         * @param width 宽度
         * @param height 高度
         * @param type 0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
         * @param quality 图片质量（1--100）
         * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
         * @param shape 1:正方形(圆形) 2：长方形
         */
        formatImgUrl: function (value, width, height, type, quality, folder, shape) {
            type = type || 0;
            quality = quality || 80;
            shape = shape || 1;

            if (value == undefined || value == '') {
                switch (shape) {
                    case 1:
                        return $SiteDomain_Res + "img/noimage1.png";
                    case 2:
                        return $SiteDomain_Res + "img/noimage2.png";
                    case 3:
                        return $SiteDomain_Res + "img/noimage3.png";
                    case 4:
                        return $SiteDomain_Res + "img/noimage4.png";
                }
            }
            // http 全地址 直接返回
            var reg = /^http|^\/\//;
            if(reg.test(value)){
                return value;
            }
            var _imgUrl = "";
            var arr = value.toString().split("/");
            var folders = arr[arr.length - 1].split(".");
            var _folder = folders[folders.length - 1];
  
            if( folder ==='png'){
                _folder = 'png'
            }else if(!folder && _folder==='png'){
                _folder = 'jpg'
            }
            folders.pop();
            var len = folders.join('').split('-')[0].length;
            arr[arr.length - 1] = folders.join("");

            for (var i = arr.length - 1; i >= 0; i--) {
                if ((len == 2 && i >= arr.length - 4) || (len == 8 && i >= arr.length - 1)) {
                    _imgUrl = arr[i] + _imgUrl;
                }
                else {
                    _imgUrl = arr[i] + "/" + _imgUrl;
                }
            }

            _imgUrl = $DynamicImagePath + _imgUrl + "_" + width + "x" + height + "_" + type + "_0_" + quality + "." + _folder;
            return _imgUrl;

        },
        /**
         * 格式化全路径图片Url
         * @param value 图片地址 
         * @param width 宽度
         * @param height 高度
         * @param type 0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
         * @param quality 图片质量（1--100）
         * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
         * @param shape 1:正方形(圆形) 2：长方形
         */
        formatFullImgUrl: function (value, width, height, type, quality, folder, shape) {
            type = type || 0;
            quality = quality || 80;
            shape = shape || 1;

            if (value == undefined || value == '') {
                switch (shape) {
                    case 1:
                        return $SiteDomain_Res + "img/noimage1.png";
                    case 2:
                        return $SiteDomain_Res + "img/noimage2.png";
                }
            }
            // http 全地址 直接返回
            var reg = /^http|^\/\//;
            if(reg.test(value)){
                return value;
            }
            var _imgUrl = "";
            var arr = value.toString().split("/");
            var folders = arr[arr.length - 1].split(".");
            var _folder = folders[folders.length - 1];

            if( folder ==='png'){
                _folder = 'png'
            }else if(!folder && _folder==='png'){
                _folder = 'jpg'
            }
            folders.pop();
            var len = folders.join('').split('-')[0].length;
            arr[arr.length - 1] = folders.join("");

            for (var i = arr.length - 1; i >= 0; i--) {
                if ((len == 2 && i >= arr.length - 4) || (len == 8 && i >= arr.length - 1)) {
                    _imgUrl = arr[i] + _imgUrl;
                }
                else {
                    _imgUrl = arr[i] + "/" + _imgUrl;
                }
            }

            _imgUrl = util.formatUrl($DynamicImagePath) + _imgUrl + "_" + width + "x" + height + "_" + type + "_0_" + quality + "." + _folder;
            return _imgUrl;

        },
        //转换URL，使URL能兼容APP，兼容HTTP及HTTPS
        formatUrl: function (url) {
            if (url.indexOf("//") == 0) {
                url = window.location.protocol + url;
            }
            else if (url.indexOf("http") != 0 && url.indexOf("https") != 0) {
                //如果在MallID前面有“/”就将其删除
                if (url.indexOf("/") != 0) {
                    //去掉url最前面的“/”（否则会和domain组合后多出一个来）
                    url = "/" + url
                }
                url = window.location.protocol + "//" + window.location.host + url;
            }
            return url;
        },

        //去掉url请求协议头
        removeScheme: function (url) {
            var i = url.indexOf("://");
            return url.substr(i + 1);
        },

        //求笛卡尔积
        descartes: function (list) {
            //parent上一级索引;count指针计数
            var point = {};
            var result = [];
            var pIndex = null;
            var tempCount = 0;
            var temp = [];

            //根据参数列生成指针对象
            for (var index in list) {
                if (typeof list[index] == 'object') {
                    point[index] = { 'parent': pIndex, 'count': 0 }
                    pIndex = index;
                }
            }

            //单维度数据结构直接返回
            if (pIndex == null) {
                return list;
            }

            //动态生成笛卡尔积
            while (true) {
                for (var index in list) {
                    tempCount = point[index]['count'];
                    temp.push(list[index][tempCount]);
                }

                //压入结果数组
                result.push(temp);
                temp = [];

                //检查指针最大值问题
                while (true) {
                    if (point[index]['count'] + 1 >= list[index].length) {
                        point[index]['count'] = 0;
                        pIndex = point[index]['parent'];
                        if (pIndex == null) {
                            return result;
                        }

                        //赋值parent进行再次检查
                        index = pIndex;
                    }
                    else {
                        point[index]['count']++;
                        break;
                    }
                }
            }
        },

        tapEventName: (function () {

            var isTouchPad = (/hp-tablet/gi).test(navigator.appVersion);
            var ontouchstartSupported = 'ontouchstart' in window && !isTouchPad;
            if (ontouchstartSupported) {
                return "tap";
            }
            else {
                return "click";
            }
        })(),

        ////时间段（三小时前、30分钟内等）
        //dateSlotFromat: function (date) {
        //    if (date.indexOf('-')) {
        //        date = date.replace('-', '/').replace('-', '/')
        //    }
        //    var str = '';
        //    var oldTime = new Date(date);
        //    var nowTime = new Date();
        //    var difMinute = (nowTime - oldTime) / 1000 / 60;
        //    if (difMinute <= 60) {//一个小时以内显示具体多少分钟
        //        return Math.round(difMinute) + '分钟前';
        //    }
        //    var difHour = difMinute / 60;
        //    if (difHour / 60 <= 24) {//一天内显示多少小时
        //        return Math.round(difHour) + '小时前';
        //    }
        //    return date;
        //},
        //时间段（ 1分钟内，显示刚刚; 1小时内，显示几分钟前; 3天内，显示几天前;  大于3天，显示年月日时分;）
        dateSlotFromat: function (date) {
            if (date.indexOf('-')) {
                date = date.replace('-', '/').replace('-', '/')
            }
            var str = '';
            var oldTime = new Date(date);
            var nowTime = new Date();
            var difMinute = (nowTime - oldTime) / 1000 / 60;
            if (difMinute <= 1) {//1分钟内，显示刚刚
                return '刚刚';
            }

            if (difMinute <= 60) {//一个小时以内显示具体多少分钟
                return Math.round(difMinute) + '分钟前';
            }
            var difHour = difMinute / 60;
            if (difHour <= 24) {//一天内显示多少小时
                return Math.round(difHour) + '小时前';
            }

            var difDay = difHour / 24;
            if (difDay <= 3) {//三天以内显示具体多少天
                return Math.round(difDay) + '天前';
            }

            //显示年月日时分
            return date.substring(0, 16);
        },
        //替换Mobile 中间四位
        replaceMiddleMobile: function (mobile) {
            return mobile.replace(/(\d{3})\d{4}(\d{4})/, '$1****$2');
        },
    }
})();

//#region (GUID)。

function Guid(g) {
    var arr = new Array(); //存放32位数值的数组
    if (typeof (g) == "string") { //如果构造函数的参数为字符串
        initByString(arr, g);
    }
    else {
        initByOther(arr);
    }
    //返回一个值，该值指示 Guid 的两个实例是否表示同一个值。
    this.equals = function (o) {
        if (o && o.isGuid) {
            return this.toString() == o.toString();
        }
        else {
            return false;
        }
    }

    //Guid对象的标记
    this.isGuid = function () { }

    //返回 Guid 类的此实例值的 String 表示形式。
    this.toString = function (format) {
        if (typeof (format) == "string") {
            if (format == "N" || format == "D" || format == "B" || format == "P") {
                return toStringWithFormat(arr, format);
            }
            else {
                return toStringWithFormat(arr, "D");
            }
        }
        else {
            return toStringWithFormat(arr, "D");
        }
    }

    //由字符串加载
    function initByString(arr, g) {
        g = g.replace(/\{|\(|\)|\}|-/g, "");
        g = g.toLowerCase();
        if (g.length != 32 || g.search(/[^0-9,a-f]/i) != -1) {
            initByOther(arr);
        }
        else {
            for (var i = 0; i < g.length; i++) {
                arr.push(g[i]);
            }
        }
    }

    //由其他类型加载
    function initByOther(arr) {
        var i = 32;
        while (i--) {
            arr.push("0");
        }
    }

    /*
    根据所提供的格式说明符，返回此 Guid 实例值的 String 表示形式。
    N  32 位： xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
    D  由连字符分隔的 32 位数字 xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
    B  括在大括号中、由连字符分隔的 32 位数字：{xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}
    P  括在圆括号中、由连字符分隔的 32 位数字：(xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx)
    */
    function toStringWithFormat(arr, format) {

        switch (format) {

            case "N":

                return arr.toString().replace(/,/g, "");

            case "D":

                var str = arr.slice(0, 8) + "-" + arr.slice(8, 12) + "-" + arr.slice(12, 16) + "-" + arr.slice(16, 20) + "-" + arr.slice(20, 32);

                str = str.replace(/,/g, "");

                return str;

            case "B":

                var str = toStringWithFormat(arr, "D");

                str = "{" + str + "}";

                return str;

            case "P":

                var str = toStringWithFormat(arr, "D");

                str = "(" + str + ")";

                return str;

            default:

                return new Guid();

        }

    }

}

//Guid 类的默认实例，其值保证均为零。
Guid.empty = new Guid();

//初始化 Guid 类的一个新实例。
Guid.newGuid = function () {
    var g = "";
    var i = 32;
    while (i--) {
        g += Math.floor(Math.random() * 16.0).toString(16);
    }
    return new Guid(g);
}
//#endregion


/*   
* MAP对象，实现MAP功能
*
* 接口：
* size()     获取MAP元素个数
* isEmpty()    判断MAP是否为空
* clear()     删除MAP所有元素
* put(key, value)   向MAP中增加元素（key, value)
* remove(key)    删除指定KEY的元素，成功返回True，失败返回False
* get(key)    获取指定KEY的元素值VALUE，失败返回NULL
* containsKey(key)  判断MAP中是否含有指定KEY的元素
* containsValue(value) 判断MAP中是否含有指定VALUE的元素
* values()    获取MAP中所有VALUE的数组（ARRAY）
* keys()     获取MAP中所有KEY的数组（ARRAY）
*
* 例子：
* var map = new HashMap();
*
* map.put("key", "value");
* var val = map.get("key")
* ……
*
*/
function HashMap() {
    /** Map 大小 **/
    var size = 0;
    /** 对象 **/
    var entry = new Object();
    /** 存 **/
    this.put = function (key, value) {
        if (!this.containsKey(key)) {
            size++;
        }
        entry[key] = value;
    }
    /** 取 **/
    this.get = function (key) {
        if (this.containsKey(key)) {
            return entry[key];
        } else {
            return null;
        }
    }
    /** 删除 **/
    this.remove = function (key) {
        if (delete entry[key]) {
            size--;
        }
    }
    /** 是否包含 Key **/
    this.containsKey = function (key) {
        return (key in entry);
    }
    /** 是否包含 Value **/
    this.containsValue = function (value) {
        for (var prop in entry) {
            if (entry[prop] == value) {
                return true;
            }
        }
        return false;
    }
    /** 所有 Value **/
    this.values = function () {
        var values = new Array(size);
        for (var prop in entry) {
            values.push(entry[prop]);
        }
        return values;
    }
    /** 所有 Key **/
    this.keys = function () {
        var keys = new Array(size);
        for (var prop in entry) {
            keys.push(prop);
        }
        return keys;
    }
    /** Map Size **/
    this.size = function () {
        return size;
    }
}
