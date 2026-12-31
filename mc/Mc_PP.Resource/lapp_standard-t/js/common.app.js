;
/* 长宽占位 rem算法, 根据root的rem来计算各元素相对rem, 默认html 750/10 = 75px */
updataHtml();
function updataHtml() {
    var w = document.documentElement.offsetWidth;
    document.documentElement.style.fontSize = w / 10 + 'px';
}
window.onresize = function () {
    updataHtml();
}

var rpcID = 1;

function initHeader() {
    var header = {
        //Token: util.getCookie(tokenName) ? util.getCookie(tokenName) : ""
        "TrackID": window.trackID || "",
        "RpcID": rpcID++
    };
    return header;
}

/******************************调用本地接口option begin********************************/

//异步调用服务器接口option
function invokeAPI_Common(url, data, option) {
    option = option || {};
    data = data || {};
    var _option = {
        dataType: option.dataType || "json",
        method: option.method || "POST",
        contentType: option.contentType || "application/json",//"text/plain",//
        successCallback: option.successCallback,
        errorCallback: option.errorCallback,
        showLoadingFun: option.showLoadingFun,
        hideLoadingFun: option.hideLoadingFun
    };

    if (_type == 5) {
        url = util.addUrlParams(url, { __v: (Math.random().toString()).substr(2) })
    }

    if (typeof (showLoadingFun) == "function") {
        showLoadingFun();
    } else {
        showLoading();
    }
    //token
    data.Header = initHeader();
    $.ajax({
        url: url,
        data: JSON.stringify(data),
        headers: {
            Accept: "application/json; charset=utf-8",
        },
        type: _option.method,
        contentType: _option.contentType,
        dataType: _option.dataType,
        success: function (res) {
            if (typeof (res) == "object" && res != "null") {
                try {
                    //res = JSON.parse(res);
                }
                catch (e) {
                    console.log(e);
                }
            }

            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                hideLoading && hideLoading();
            }

            if (res.m == 1) {
                if (typeof (_option.successCallback) == "function") {
                    _option.successCallback(res);
                }
            }
            else {
                if (typeof (_option.errorCallback) == "function") {
                    _option.errorCallback(res);
                }
                else {
                    dialog(res.e || "加载失败，请重试");
                }
            }
        },
        error: function (err) {
            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                hideLoading && hideLoading();
            }

            if (typeof (_option.errorCallback) == "function") {
                _option.errorCallback(err);
            }
            else {
                dialog("加载失败，请重试");
            }
            dialog(err.e);
        }
    });
}
/******************************调用本地接口option end********************************/


/******************************loading begin********************************/
var Zebra_loading = null;
//显示loading
function showLoading() {
    if (!Zebra_loading) {
        Zebra_loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
    }
}

var hideLoadingFlag = true;
//隐藏loading
function hideLoading() {
    if (Zebra_loading && hideLoadingFlag) {
        Zebra_loading.close();
        Zebra_loading = null;
    }
}

//消息提示
function dialog(str, onClose) {
    new $.Zebra_Dialog(str, {
        'buttons': false,
        'modal': false,
        'auto_close': 2000,
        'onClose': onClose || undefined
    });
}
/******************************loading end********************************/



//返回顶部
$(window).bind("scroll", function () {
	var obj = $(".backtop");
	if ($(window).scrollTop() >= 200) {
		obj.show("slow");
	}
	else {
		obj.hide("slow");
	}
}).scroll();