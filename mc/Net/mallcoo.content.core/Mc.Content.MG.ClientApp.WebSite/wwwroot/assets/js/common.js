var mall = function () {
    return {
        formatImgUrl: function (DynamicImagePath,value, width, height, type, quality, folder, shape) {
            type = type || 0;
            quality = quality || 80;
            folder = folder || "jpg";
            shape = shape || 1;

            if (value == undefined || value == '') {
                switch (shape) {
                    case 1:
                        return SiteDomain_Res + "img/noimage1.png";
                    case 2:
                        return SiteDomain_Res + "img/noimage2.png";
                    case 3:
                        return SiteDomain_Res + "img/noimage3.png";
                    case 4:
                        return SiteDomain_Res + "img/noimage4.png";
                }
            }

            var _imgUrl = "";
            var arr = value.toString().split("/");
            var folders = arr[arr.length - 1].split(".");
            var _folder = folder || folders[folders.length - 1];
            if (folder == '_raw') {
                _folder = folders[folders.length - 1];
            }

            folders.pop();
            arr[arr.length - 1] = folders.join("");

            for (var i = arr.length - 1; i >= 0; i--) {
                if (i >= arr.length - 4) {
                    _imgUrl = arr[i] + _imgUrl;
                }
                else {
                    _imgUrl = arr[i] + "/" + _imgUrl;
                }
            }

            _imgUrl = DynamicImagePath + _imgUrl + "_" + width + "x" + height + "_" + type + "_0_" + quality + "." + _folder;
            return _imgUrl;

        },
        uploadImg:function($obj,callback)
        {
            var zloading;
            var _type = util.getQueryString('_type'); // C端应用进入
            var _platform = window._platform || util.getQueryString('_platform'); // 猫管家进入
            var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';

            
            if (_type == 1 || _platform == 1) {
                var mallMPEnv =  window.MallcooJavaScriptInterface && window.MallcooJavaScriptInterface.openCamera;
                var mallCEnv =  window.MallcooJavaScriptInterface && window.MallcooJavaScriptInterface.opendCamera;

                window.openAlbum = function (dataURL) {
                    if (!dataURL) { zloading.close(); return }
                    zloading && zloading.close();
                    callback(dataURL);
                }

                window.opendCamera = function (dataURL) {
                    if (!dataURL) { zloading.close(); return }
                    zloading && zloading.close();
                    callback(dataURL);
                }

                window.openAlbumError = function () {
                    zloading && zloading.close();
                }

                window.opendCameraError = function () {
                    zloading && zloading.close();
                }

                $('html').on('click', '.appCre .Cre', function () {
                    if (mallMPEnv) {
                        window.MallcooJavaScriptInterface.openCamera('opendCamera', 'opendCameraError', '0');
                    } else if (mallCEnv) {
                        window.MallcooJavaScriptInterface.opendCamera('opendCamera', '0');
                    }
                    if (mallMPEnv || mallCEnv) {
                        $('.appCre').remove();
                        zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
                    }
                });
                
                $('html').on('click', '.appCre .Album', function () {
                    if (mallMPEnv) {
                        window.MallcooJavaScriptInterface.openAlbum('openAlbum', 'openAlbumError', '0');
                    } else if (mallCEnv) {
                        window.MallcooJavaScriptInterface.openAlbum('openAlbum', '0');
                    }
                    if (mallMPEnv || mallCEnv) {
                        $('.appCre').remove();
                        zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
                    }
                });
                
                $('html').on('click', '.appCre .appCre-exit', function () {
                    $('.appCre').remove();
                });

                $($obj).bind("click", function () {
                    $('body').append(_html);
                    return false;
                });

            } else {
                $($obj).makeThumb({
                    width: 1920,
                    height: 1080,
                    success: function (dataURL, tSize, file, sSize, fEvt) {
                        zloading && zloading.close();
                        callback(dataURL)
                    }
                });
            }
        }
        ,
        //图片放大预览
        showPic : function (elm, type) {
            var imgItem;
            type = type == undefined ? true : type;
            $(elm).on('click', 'img', function () {
                imgItem = [];
                var img = type ? $(this).closest(elm).find('img') : $(this);
                img.each(function () {
                    var obj = { src: '', w: this.naturalWidth, h: this.naturalHeight };
                    obj.src = this.getAttribute('src');
                    imgItem.push(obj);
                });
                openPhotoSwipe($(this).closest('.filephoto').index());
            });

            var openPhotoSwipe = function (photoIndex) {
                var pswpElement = document.querySelectorAll('.pswp')[0];
                // build items array
                var items = imgItem;
                // define options (if needed)
                var options = {
                    // history & focus options are disabled on CodePen
                    index: photoIndex,
                    history: false,
                    focus: false,
                    shareEl: false,
                    closeEl: false,
                    fullscreenEl: false,
                    tapToClose: true,
                    showAnimationDuration: 0,
                    hideAnimationDuration: 0
                };
                var gallery = new PhotoSwipe(pswpElement, PhotoSwipeUI_Default, items, options);
                gallery.init();
            };
        }
    }
}();



// 对Date的扩展，将 Date 转化为指定格式的String
// 月(M)、日(d)、小时(h)、分(m)、秒(s)、季度(q) 可以用 1-2 个占位符，
// 年(y)可以用 1-4 个占位符，毫秒(S)只能用 1 个占位符(是 1-3 位的数字)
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

/* 计算两日期相差的日期年月日等   [m，时间] */
Date.prototype.dateDiff = function (interval, objDate2) {
    var d = this, i = {}, t = d.getTime(), t2 = objDate2.getTime();
    i['y'] = objDate2.getFullYear() - d.getFullYear();
    i['q'] = i['y'] * 4 + Math.floor(objDate2.getMonth() / 4) - Math.floor(d.getMonth() / 4);
    i['m'] = i['y'] * 12 + objDate2.getMonth() - d.getMonth();
    i['ms'] = objDate2.getTime() - d.getTime();
    i['w'] = Math.floor((t2 + 345600000) / (604800000)) - Math.floor((t + 345600000) / (604800000));
    i['d'] = Math.floor(t2 / 86400000) - Math.floor(t / 86400000);
    i['h'] = Math.floor(t2 / 3600000) - Math.floor(t / 3600000);
    i['n'] = Math.floor(t2 / 60000) - Math.floor(t / 60000);
    i['s'] = Math.floor(t2 / 1000) - Math.floor(t / 1000);
    return i[interval];
}

/* 得到日期年月日等加数字后的日期 【y/m/d/m,number】 */
Date.prototype.dateAdd = function (interval, number) {
    var d = this;
    var k = { 'y': 'FullYear', 'q': 'Month', 'm': 'Month', 'w': 'Date', 'd': 'Date', 'h': 'Hours', 'n': 'Minutes', 's': 'Seconds', 'ms': 'MilliSeconds' };
    var n = { 'q': 3, 'w': 7 };
    eval('d.set' + k[interval] + '(d.get' + k[interval] + '()+' + ((n[interval] || 1) * number) + ')');
    return d;
}


//源于C#中的string.Format()
//两种调用方式
//var template1 = "我是{0}，今年{1}了";
//var template2 = "我是{name}，今年{age}了";
String.prototype.format = function (args) {
    var result = this;
    if (arguments.length > 0) {
        if (arguments.length == 1 && typeof (args) == "object") {
            for (var key in args) {
                if (args[key] != undefined) {
                    var reg = new RegExp("({" + key + "})", "g");
                    result = result.replace(reg, args[key]);
                }
            }
        }
        else {
            for (var i = 0; i < arguments.length; i++) {
                if (arguments[i] != undefined) {
                    //var reg = new RegExp("({[" + i + "]})", "g");//这个在索引大于9时会有问题，谢谢何以笙箫的指出
                    var reg = new RegExp("({)" + i + "(})", "g");
                    result = result.replace(reg, arguments[i]);
                }
            }
        }
    }
    return result;
}

var Tools = {
    GetParam: function (name) {
        var reg = new RegExp('(^|&)' + name + '=(.*)(&[^&=]+=)');
        var regLast = new RegExp('(^|&)' + name + '=(.*)($)');
        var r = window.location.search.substr(1).match(reg) || window.location.search.substr(1).match(regLast);
        if (r != null) {
            var l = r[2].match(/&[^&=]+=/)
            if (l) {
                return decodeURIComponent(r[2].split(l[0])[0]);
            } else return decodeURIComponent(r[2]);
        }
        return null;
    },

    getFDate: function (date) {
        if (!date) {
            return "";
        }
        var d = eval('new ' + date.substr(1, date.length - 2));

        var ar_date = [d.getFullYear(), d.getMonth() + 1, d.getDate()];
        var ar_time = [d.getHours(), d.getMinutes(), d.getSeconds()];

        for (var i = 0; i < ar_date.length; i++) ar_date[i] = Tools.dFormat(ar_date[i]);
        for (var i = 0; i < ar_time.length; i++) ar_time[i] = Tools.dFormat(ar_time[i]);

        return ar_date.join('-') + ' ' + ar_time.join(':');
    },
    dFormat: function (i) {
        return i < 10 ? "0" + i.toString() : i;
    }
}

