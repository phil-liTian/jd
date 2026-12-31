var maskAD = {
    settingDuration: 3e5,
    recordDuration: 5184e3,
    settingCookie: "_maskADS",
    recordCookie: "_maskADR",
    setting: null,
    api: function () {
        var host = location.host.toLowerCase();
        var index = host.replace("mallcoo.cn", "").indexOf(".m");
        if (index > -1) {
            host = host.substring(index + 1);
        }
        var part = "/api/content/";
        var domain = new RegExp("m-?[tp]?.mallcoo.cn").exec(host)[0];
        this.domain = domain;
        return "//" + domain + part;
    },
    //页面加载时候的检查
    check: function () {
        var that = this;
        if (this.setting == null) {
            this.setting = JSON.parse(util.getCookie(this.settingCookie));
        }
        if (this.setting != null && this.setting.Enable) {
            for (var i = 0; i < this.setting.List.length; i++) {
                console.log(("/" + controller + "/" + action).toLowerCase())
                console.log(this.setting.List[i].url.toLowerCase())
                if (("/" + controller + "/" + action).toLowerCase() == this.setting.List[i].url.toLowerCase()) {
                    this.appendStyle(this.showAD, this.setting.List[i].id);
                    break;
                }
            }
        }
        else {
            this.getADSetting(this.check);
        }
    },
    //获取遮罩广告的设置
    getADSetting: function (cb) {
        var that = this;
        var cookie = util.getCookie(this.settingCookie);
        if (cookie == null) {
            var postData = { mid: $mid };
            invokeAPI(this.api() + "AdsMask/GetPageLocationList", postData, {
                successCallback: function (res) {
                    that.setting = res.d;
                    util.setCookie(that.settingCookie, JSON.stringify(that.setting), that.settingDuration, "/", that.domain);
                    if (typeof cb == "function")
                        cb.call(that);
                },
                errorCallback: function (res) { },
                showLoadingFun: function () { },
                hideLoadingFun: function () { }
            }, 1);
        }
        else {
            this.setting = JSON.parse(cookie);
        }
    },
    //显示具体的广告
    showAD: function (pid) {
        var that = this;
        var uid = util.getCookie("_uid");
        var postData = { mid: $mid, pid: pid, uid: uid };
        invokeAPI(this.api() + "AdsMask/AdsMaskShow", postData, {
            successCallback: function (res) {
                if (res.e == null) {
                    //var records = JSON.parse(util.getCookie(that.recordCookie)) || [];
                    var records = [];
                    if (uid != null && uid != 0) {
                        var locationKey = "homeShade" + $mid + "" + uid;//遮罩广告
                        records = util.getLocalData(locationKey) == "" ? [] : JSON.parse(util.getLocalData(locationKey));
                    }
                    if (records.length < 1) {
                        var locationKey = "homeShade" + $mid;//遮罩广告
                        records = util.getLocalData(locationKey) == "" ? [] : JSON.parse(util.getLocalData(locationKey));
                    }
                    for (var i = 0; i < records.length; i++) {
                        var rec = records[i];
                        if (rec.pid == res.d.pid && rec.id == res.d.id) {
                            if (res.d.tt == 1) {
                                return;
                            }

                            if (res.d.ug == 2 && uid != null) {
                                return;
                            }

                            if (res.d.ug == 3 && uid == null) {
                                return;
                            }
                        }
                    }

                    $("body").append('<div class="maskADS"><div class="positionADS"><div><img src="' + util.formatImgUrl(res.d.p, 750, 800, 3, 100, "png") + '"' + ((res.d.rurl || "" != "") ? ' data-href="' + res.d.rurl + '"' : '') + '></div><span class="closeADS Sicon-close" onclick="maskADClose()"></span></div></div>')
                    $("body").append("<script>document.querySelector('.maskADS') && document.querySelector('.maskADS').addEventListener('touchmove', function (e) { e.preventDefault(); }, false); function maskADClose() {$('.maskADS').hide();}</script>")


                    var index = -1;
                    for (var i = 0; i < records.length; i++) {
                        if (records[i].pid == res.d.pid && records[i].id == res.d.id)
                            index = i;
                    }
                    if (index == -1) {
                        records.push({ pid: res.d.pid, id: res.d.id, tt: res.d.tt });
                    }
                    if (uid != null && uid != 0) {
                        var locationKey = "homeShade" + $mid + "" + uid;
                        util.removeLocalData(locationKey);
                        util.setLocalData(locationKey, JSON.stringify(records));
                        util.removeLocalData("homeShade" + $mid);
                    } else {
                        var locationKey = "homeShade" + $mid;
                        util.setLocalData(locationKey, JSON.stringify(records));
                    }
                    //util.setCookie(that.recordCookie, JSON.stringify(records), that.recordDuration, "/", that.domain);
                }
            },
            errorCallback: function (res) { },
            showLoadingFun: function () { },
            hideLoadingFun: function () { }
        }, 1);
    },
    //加载遮罩广告需要的css
    appendStyle: function (cb, id) {
        var that = this;
        var style = document.createElement("style");
        style.innerHTML = ".maskADS {position: fixed; top: 0; left: 0; z-index: 99999;width: 100%; height: 100%;background: rgba(0,0,0,.5);text-align: center;}" +
            ".positionADS {position: absolute; top: 50%; left: 0;width: 100%;transform: translate(0%,-50%);-webkit-transform: translate(0%,-50%);}" +
            ".maskADS img {max-width: 9.466rem;max-height: 10.08rem;}" +
            ".closeADS {margin-top: 0.266rem;font-size: 36px;}.closeADS:before {color: #ddd;}";
        document.body.appendChild(style);
        if ("onload" in style) {
            style.onload = cb.call(that, id);
        }
        else {
            style.onreadystatechange = function () {
                if (/loaded|complete/.test(style.readyState)) {
                    cb.call(that, id);
                }
            }
        }
    },
    setRecord: function () {
    }
}


app.onAction(function () {
    maskAD.check();
})