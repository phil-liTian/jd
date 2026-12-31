/*!
 * statistics 1.0.0
 * http://jquery.com/
 * 
 * @author: Fanli
 * Date: 2018-12-03T17:12Z
 */

(function (global) {

    function MCStatistics() {
        var trackPvHistory, fullSite, st_url, st_title, st_mobile;

        var st_title = document.title;
        var isContinue = false;
        var mc_hmt = typeof (_mc_st) ? _mc_st : [];
        mc_hmt.forEach(function (arr) {
            if (arr._mc_mid) {
                global._st_mid = arr._mc_mid;
                isContinue = true;
            }
            if (arr._mc_title) {
                st_title = arr._mc_title;
            }
            if (arr._mc_mobile) {
                st_mobile = arr._mc_mobile;
            }
        })

        if (!global._st_mid) {
            return;
        }

        /**
         * 执行trackpv
         */
        this.doTrackPv = function () {
            var that = this;
            fullSite = that.getCookie('_mc_fullSite');
            fullSite = that.queryStringToObj(fullSite);

            //如果apptype为空时，重新取apptype值
            if (!global._st_at) {
                if (!fullSite) {
                    fullSite = {};
                    global._st_at = 0;
                }

                var postData = {
                    MallID: global._st_mid
                };
                $.ajax({
                    url:"//m-t.mallcoo.cn/api/home/Mall/GetProjectConfigIDStandard",
                    data: JSON.stringify(postData),
                    type: 'POST',
					headers: {
						Accept: "application/json; charset=utf-8",
					},
					contentType: 'text/plain',
					dataType: 'json',
                    success:function(res){
                        if (res != null && res.d != null) {
                            global._st_at = res.d;
                            fullSite['projectConfig'] = global._st_at;
                            that.setCookie("_mc_fullSite", that.objToQueryString(fullSite));
                            that.doTrackPv();
                        }
                    }
                })
            } else if (!global._st_uid) {
                var cookie_other_uid=that.getQueryString('_mc_other_uid');//that.getCookie('_uid')||that.getCookie('_mc_other_uid');
                if(isNullOrEmpty(cookie_other_uid)){
                    var curUrl = location.href.indexOf('?') > 0 ? location.href.substr(0, location.href.indexOf('?')) : location.href;
                    if(curUrl.indexOf('mallcoo.cn')>0){
                        cookie_other_uid=that.getCookie('_uid');
                    }else{
                        cookie_other_uid=that.getCookie('_mc_other_uid');
                    }
                }
                if(isNullOrEmpty(cookie_other_uid)){
                    cookie_other_uid=that.getLocalData('_mc_other_uid');
                }
                if(!util.isNullOrEmpty(cookie_other_uid)){
                    global._st_uid = cookie_other_uid;
                    fullSite['mc_uid'] = global._st_uid;
                    that.setCookie("_mc_fullSite", that.objToQueryString(fullSite));
                    that.setLocalData('_mc_other_uid',cookie_other_uid);
                    that.doTrackPv();
                }

                // var postData = {
                //     MallID: global._st_mid,
                //     Mobile: st_mobile
                // };
                // $.ajax({
                //     url:"//m-t.mallcoo.cn/api/user/user/GetUserByMobile",
                //     data: JSON.stringify(postData),
                //     type: 'POST',
				// 	headers: {
				// 		Accept: "application/json; charset=utf-8",
				// 	},
				// 	contentType: 'text/plain',
				// 	dataType: 'json',
                //     success:function(res){
                //         if (res != null && res.d != null) {
                //             global._st_uid = res.d.ID;
                //             fullSite['mc_uid'] = global._st_uid;
                //             that.setCookie("_mc_fullSite", that.objToQueryString(fullSite));
                //             that.doTrackPv();
                //         }
                //     }
                // })
                // // invokeAPI("//m.mallcoo.cn/api/user/user/GetUser", postData, {
                // //     successCallback: function (res) {
                // //         if (res != null && res.d != null) {
                // //             global._st_uid = res.d.ID;
                // //             fullSite['mc_uid'] = global._st_uid;
                // //             that.setCookie("_mc_fullSite", this.objToQueryString(fullSite));
                // //             that.doTrackPv();
                // //         }
                // //     },
                // //     errorCallback: function () { },
                // //     showLoadingFun: function () { }
                // // });
            } else {
                that.invokeTrackPv();
            }
        }

        this.setCookie = function (name, value, exp, path, domain) {
            domain = domain || "";
            path = path || "/";
            var expDate = new Date();
            if (typeof (exp) == "number") {
                expDate.setTime(expDate.getTime() + (exp));
            }
            else if (Object.prototype.toString.call(exp) == "[object Date]") {
                expDate = exp;
            }
            var cookieStr = name + "=" + encodeURIComponent(value) + ";path=" + path + (this.isNullOrEmpty(domain) ? "" : ";domain=" + domain);
            if (!this.isNullOrEmpty(exp)) {
                cookieStr += ";expires=" + expDate.toGMTString();
            }
            document.cookie = cookieStr;
        }

        /**
         * 读取cookies
         * @param {any} name 
         */
        this.getCookie = function (name) {
            var arr, reg = new RegExp("(^| )" + name + "=([^;]*)(;|$)");
            if (arr = document.cookie.match(reg))
                return (decodeURIComponent(arr[2]));
            else
                return null;
        }

        /**
         * {a:1,b:2} => a=1&b=2
         * @param {any} obj 
         * @param {any} separator 
         */
        this.objToQueryString = function (obj, separator) {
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
        }

        /**
         * a=1&b=2 => {a:1,b:2}
         * @param {any} val 
         * @param {any} separator 
         */
        this.queryStringToObj = function (val, separator) {
            if (this.isNullOrEmpty(val)) {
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
        }
        
        /**
         * 判断是否为空字符或null 
         * @param {any} value 
         */
        this.isNullOrEmpty = function (value) {

            if (value == null || String.prototype.trim.call(value) === "") {
                return true;
            }
            else {
                return false;
            }
        }

        /**
        * get UUID
        */
        this.getUuid = function () {
            var uuid = this.getCookie("_uuid");

            if (this.isNullOrEmpty(uuid)) {
                uuid = this.Guid.newGuid().toString("N");
                this.setLocalData('_mc_uuid', uuid);
            }
            return uuid;
        }
        
        /**
         * 获取本地存储的值
         * @param {any} key 
         */
        this.getLocalData= function (key) {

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

        /**
         * set localStorage
         * @param {any} key 
         * @param {any} val 
         */
        this.setLocalData = function (key, val) {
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
        }
        
        /**
         * 删除本地存储
         * @param {any} key 
         */
        this.removeLocalData = function (key) {

            if (window.localStorage) {
                window.localStorage.removeItem(key);
            }
            else {
                this.delCookie(key);
            }
        }

        /**
         * 生成当前页面的唯一标识 mark pmark
         */
        this.getUrl = function () {
			var url = typeof(_st_url)!='undefined' ? _st_url:'';
            if (this.isNullOrEmpty(url)) {
                url=location.href;
            }
            var url0 = url.split('?')[0];
            var curUrl = location.href.indexOf('?') > 0 ? location.href.substr(0, location.href.indexOf('?')) : location.href;
            var retUrl = curUrl;
            if (curUrl.indexOf('mallcoo.cn') > 0) {
                retUrl = _st_wsk + url0;
                if (url0.indexOf(_st_wsk) > -1) {
                    retUrl = url0;
                }
                var st_type = this.getQueryString('_st_type') || global.$st_type || null; //具体某个（活动、商户等）ID
                if (!this.isNullOrEmpty(st_type)) {
                    retUrl += '|' + st_type;
                }
            }

            return retUrl;
        }
        /**
         * 获取url中的参数 a.aspx?id=123 => 123
         * @param {any} name 
         */
         
        this.getQueryString = function (name) {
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
            }

            return null;
        },
        /**
         * 解析url参数
         * @param {any} val 
         */
        this.decodeUrlParams = function (val) {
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
        }
        /**
         * 在url里添加参数
         * @param {any} originUrl 
         * @param {any} data 
         */
        this.addUrlParams = function (originUrl, data) {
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
        }

        //#region (GUID)。 
        this.Guid = function (g) {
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
                        return new this.Guid();
                }
            }
        }

        //Guid 类的默认实例，其值保证均为零。
        this.Guid.empty = new this.Guid();

        //初始化 Guid 类的一个新实例。
        this.Guid.newGuid = function () {
            var that = this;
            var g = "";
            var i = 32;
            while (i--) {
                g += Math.floor(Math.random() * 16.0).toString(16);
            }
            return new this(g);
        }
        //#endregion

        /**
         * 执行pv调用
         * @param {any} apiUrl 可自定义apiUrl
         * @param {any} option 可自定义参数
         */
        this.invokeTrackPv = function (apiUrl, option) {
            option = option || {};
            apiUrl = apiUrl || "//track.mallcoo.cn/api/trackpageview";

            st_url = this.getUrl();

            trackPvHistory = this.getCookie("trackPv");
            trackPvHistory = this.queryStringToObj(trackPvHistory);
            if (!trackPvHistory) {
                trackPvHistory = {};
            }

            //是否为当前页
            if (trackPvHistory["currPn"] != st_url) {
                trackPvHistory["prevPn"] = trackPvHistory["currPn"];
                trackPvHistory["currPn"] = st_url;
                if (this.isNullOrEmpty(trackPvHistory["prevPn"])) {
                }
                this.setCookie("trackPv", this.objToQueryString(trackPvHistory));
            }

            var data = {
                _at: global._st_at,
                mid: global._st_mid,
                mobile: st_mobile,
                csrc: 3,
                psrc: 3,
                src: 3,
                mrk: option.currPn || (trackPvHistory ? trackPvHistory["currPn"] : ''),
                pmrk: option.prevPn || (trackPvHistory ? trackPvHistory["prevPn"] : ''),//!util.isNullOrEmpty(app.appInfo.pmrk) ? app.appInfo.pmrk : "@referrerUrl"
                uuid: this.getUuid(),
                uid: global._st_uid,
                _rt: option._rt || encodeURIComponent(st_title),//具体某个（活动、商户等）名称
                //ip: app.deviceInfo.ip,
                browser: global._st_browser,//客户端浏览器信息
            };

            var script = document.createElement("script");
            script.id = "mc_statistics";
            script.type = "text/javascript";
            script.src = apiUrl;
            script.src = this.addUrlParams(script.src, data);
            var body = document.getElementsByTagName("body")[0];
            body.appendChild(script);
        }
    }

    var mc_statistics = new MCStatistics();
    global.mc_statistics = mc_statistics;
    mc_statistics.doTrackPv();


}(this || window));