
function formatSpecTime(time, format = "yyyy-MM-dd HH:mm:ss") {
    //if (time == null) { return }
    //let dt = new Date(parseInt(time.replace(/.*Date\([^\d]*(\d+)[^\d]*\).*/, '$1')))
    //if (dt == null) {
    //    return null
    //}
    return this.formatTime(time, format);
}

function formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
    if (time == null || time == "") {
        return time;
    }
    let dt = new Date(time)
    if (dt == null) {
        return null
    }
    return this.formateDate(dt, format);
}


function formateDate(dt, format = "yyyy-MM-dd HH:mm:ss") {
    let yyyy = dt.getFullYear()
    let MM = (dt.getMonth() + 1).toString().padStart(2, '0')
    let dd = dt.getDate().toString().padStart(2, '0')
    let HH = dt.getHours().toString().padStart(2, '0')
    let mm = dt.getMinutes().toString().padStart(2, '0')
    let ss = dt.getSeconds().toString().padStart(2, '0')
    let timeStr = format.replace("yyyy", yyyy).replace("MM", MM).replace("dd", dd)
        .replace("HH", HH).replace("mm", mm).replace("ss", ss)
    return timeStr
}

_titleFont = ["正楷体", "普惠体"];
_subtitleFont = ["思源黑体", "思源宋体"];
_subtitleFontSize = [
    { label: "小", value: "22" },
    { label: "标准", value: "26" },
    { label: "大", value: "30" },
    { label: "特大", value: "34" },
];

//生成图片时，字体大小
_fontSizeObj = {
    "S_22": 0,
    "S_26": 33,
    "S_30": 66,
    "S_34": 99
}

//type == 2 是主标题 type ==3 是寄语
function getImage(CBase_Url, type, text, year = "", fontType = "", fontSize = "", textAlign = "", verticalAlign = "", func) {
    text = text.replace(/\r/g, '').replace(/\n/g, '<br/>');
    var data = {
        type: type,
        text: encodeURIComponent(text),
        year: year,
        fontType: fontType,
        fontSize: fontSize,
        WCTextAlign: textAlign,
        WCVerticalAlign: verticalAlign
    }
    $.ajax({
        type: "POST",
        url: CBase_Url + "api/dawn/puppeteer/h5screenshot",
        data: {
            url: CBase_Url + "a/view/shopping/showImg?data=" + encodeURIComponent(JSON.stringify(data)),
            className: "part" + type
        },
        success: function (res) {
            if (res.m != 1) {
                App.showTips("生成失败");
                return;
            }
            func(res.d)

        }, error: function () {
            App.showTips("获取图片错误");
        }

    })
}

//判断一个字符串类型的变量是否为空
function isNullOrEmpty(str) {
    if (str == undefined || str == null || str == "") {
        return true;
    }
    return false;
}
//判断一个字符串类型的变量是否不为空
function isNotNullOrEmpty(str) {
    return !isNullOrEmpty(str);
}

/* ------------------企业微信组件 start------------------ */
//组件文档地址：http://wiki.mallcoo.cn/pages/viewpage.action?pageId=68354299
var qyUtil = {
    qyIframe: null,
    init: function (options) {
        $("#" + options.iframeId).modal("show");
        var iframe = $("#" + options.iframeId).find("iframe")[0];
        if (!$(iframe).attr("src")) {
            $(iframe).attr("src", options.iframeUrl);
            $("#" + options.confirmBtnId).click(function () {
                qyUtil.postMsg(qyUtil.qyIframe, "confirm");
            });
            qyUtil.getMsg("close", function (e) {
                options.confirm(e);
                $("#" + options.iframeId).modal("hide");
            });

        } else {
            qyUtil.qyIframe = iframe.contentWindow;
            qyUtil.postMsg(qyUtil.qyIframe, "open", options.data);
        }

        $(iframe)
            .off("load")
            .on("load", function () {
                qyUtil.qyIframe = iframe.contentWindow;
                qyUtil.postMsg(qyUtil.qyIframe, "open", options.data);
            });
    },
    postMsg: function (iframe, name, data) {
        iframe.postMessage(
            {
                type: "mp-wecom-" + name + "-message",
                data: data ? data : {},
            },
            "*"
        );
    },
    getMsg: function (name, cb) {
        window.addEventListener("message", function (event) {
            var type = event.data.type;
            var data = event.data.data;
            if (type == "mp-wecom-" + name + "-message") {
                cb && cb(data);
            }
        });
    },
};


//组件初始化
//mallid 商场ID
//defaultConfigId 默认选中值
//fuc 回调方法
initQyWxUtil= function(mallId,defaultConfigId,fuc) {
    // 初始化
    qyUtil.init({
        iframeId: 'modalID',
        iframeUrl: Menu.siteUrl_MP + 'a/commpage/wecom/selectcode?mallID=' + mallId,  // 测试环境，企微码弹窗内嵌url（动态传入）
        confirmBtnId: 'btnConfirm',
        data: {
            businessConfigId: defaultConfigId, // 首次配置没有值；配置过后，如果有值，要赋值，否则弹窗内部无法展示选中的项
            businessCode: 4,// mp后台配置 https://mp-t.mallcoo.cn/a/home/basic/datalist
            openType: 1 // 限定码种类，不支持切换，  1：联系人二维码   2：群码  （可选）
        },
        confirm: function (e) {
            fuc(e.businessConfigId)
        }
    });
}

//使用demo
//initQyWxUtil(10008, that.qyWxConfigID, function (configId) {
//    that.qyWxConfigID = configId;
//    todo 其他操作
//});

/* ------------------企业微信组件 end------------------ */


/* ---------------企业微信客服组件 start------------- */

var qyKfUtil = {
    qyIframe: null,
    init: function (options) {
        $("#" + options.iframeId).modal("show");
        var iframe = $("#" + options.iframeId).find("iframe")[0];
        if (!$(iframe).attr("src")) {
            $(iframe).attr("src", options.iframeUrl);
            $("#" + options.confirmBtnId).click(function () {
                qyKfUtil.postMsg(qyKfUtil.qyIframe, "4-confirm");
            });
            qyKfUtil.getMsg("4-close", function (e) {
                options.confirm(e);
                $("#" + options.iframeId).modal("hide");
            });
        }
        else {
            qyKfUtil.qyIframe = iframe.contentWindow;
            qyKfUtil.postMsg(qyKfUtil.qyIframe, "4-open", options.data);
        }

        $(iframe)
            .off("load")
            .on("load", function () {
                qyKfUtil.qyIframe = iframe.contentWindow;
                qyKfUtil.postMsg(qyKfUtil.qyIframe, "4-open", options.data);
            });
    },
    postMsg: function (iframe, name, data) {
        iframe.postMessage(
            {
                type: "mp-wecom-" + name + "-message",
                data: data ? data : {},
            },
            "*"
        );
    },
    getMsg: function (name, cb) {
        window.addEventListener("message", function (event) {
            var type = event.data.type;
            var data = event.data.data;
            if (type == "mp-wecom-" + name + "-message") {
                cb && cb(data);
            }
        });
    },
};

//组件初始化
//mallid 商场ID
//defaultConfigId 默认选中值
//fuc 回调方法
initQyKfWxUtil = function (mallId,shopId, selectId, fuc) {
    // 初始化
    qyKfUtil.init({
        iframeId: 'qyKfID',
        iframeUrl: Menu.siteUrl_MP + 'a/commpage/wecom/selectservice?mallID=' + mallId,  // 测试环境，企微码弹窗内嵌url（动态传入）
        confirmBtnId: 'btnConfirm',
        data: {
            id: selectId,
            shopId: shopId
        },
        confirm: function (e) {
            fuc(e.id)
        }
    });
}

/* ---------------企业微信客服组件 end------------- */

xmlHttpPost = function (url,fromData,func) {
    var xhr = new XMLHttpRequest();

    // 配置请求类型、URL 以及是否异步处理
    xhr.open('post', url, true);

    // 设置请求完成后的回调函数
    xhr.onreadystatechange = function () {
        // readyState 为 4 表示请求已完成
        if (xhr.readyState === 4) {
            // status 为 200 表示请求成功
            if (xhr.status === 200) {
                func(JSON.parse(xhr.responseText)); // 在控制台输出响应文本
            } else {
                console.error('Error: ' + xhr.status); // 输出错误信息
            }
        }
    };

    // 发送请求
    xhr.send(fromData);
}


//ajax 统一封装
ajaxPost = function (url, data, suc,fail) {
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        contentType: "application/json",
        dataType: "json",
        url: url,
        success: function (res) {
            suc(res);
        },
        error: function (res) {
            fail(res);
        }
    })

}
