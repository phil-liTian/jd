function getAjax(url, data, func) {
    data = data || {};
    $.ajax({
        type: "get",
        url: url,
        data: data,
        dataType: "JSON",
        success: function (res) {
            if (res.Code == 1) {
                func(res.Data);
            }
            else {
                App.showTips(res.msg);
            }
        },
        error: function (e) {
            App.showTips("获取失败");
        }
    })
}

function postAjax(url, data, func) {
    $.ajax({
        type: "post",
        url: url,
        data: data,
        dataType: "JSON",
        success: function (res) {
            if (res.Code == 1) {
                func(res.Data);
            }
            else {
                App.showTips(res.msg);
            }
        },
        error: function () {
            App.showTips("获取失败");
        }
    })
}

function showModal(obj, func) {
    var objdef = {
        title: "确认",
        content: "是否确认",
        btn1: true,
        btn2: true,
    };
    obj = obj || objdef;
    if ($("#divCommonModal").length != 0) {
        $("#divCommonModal").remove();
    }
    var str = '<div id="divCommonModal" class="modal fade" tabindex="-1" data-backdrop="static" data-keyboard="false"> <div class="modal-dialog"> <div class="modal-content"> <div class="modal-header"> <button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button> ';
    str += '<h4 class="modal-title">' + obj.title + '</h4> </div> <div class="modal-body"> <p>' + obj.content + '</p> </div>';
    if (obj.btn1 || obj.btn2) {
        str += ' <div class="modal-footer">';
        if (obj.btn1)
            str += '<button type="button" data-dismiss="modal" class="btn green" id="divCommonModalClick">确定</button> ';
        if (obj.btn2)
            str += '<button type="button" data-dismiss="modal" class="btn default">取消</button> ';
        str += '</div> ';
    }
    str += '</div> </div> </div>';
    $("body").append(str);
    if (obj.btn1)
        $("#divCommonModalClick").click(function () {
            func();
        })
    $("#divCommonModal").modal("show");
    if (!obj.btn1 && !obj.btn2) {
        setTimeout(function () { $("#divCommonModal").modal("hide"); }, 1500)
    }
}

function GetUrlParam(paraName) {
    var url = document.location.toString();
    var arrObj = url.split("?");
    if (arrObj.length > 1) {
        var arrPara = arrObj[1].split("&");
        var arr;
        for (var i = 0; i < arrPara.length; i++) {
            arr = arrPara[i].split("=");

            if (arr != null && arr[0].toLowerCase() == paraName.toLowerCase()) {
                return arr[1];
            }
        }
        return "";
    }
    else {
        return "";
    }
}

function initTips(id, title) {
    $(id).contip({
        align: 'top',
        html: title
    });
}

////HTML转义
//function HTMLEncode(html) {
//    var temp = document.createElement("div");
//    (temp.textContent != null) ? (temp.textContent = html) : (temp.innerText = html);
//    var output = temp.innerHTML;
//    temp = null;
//    return output;
//}

////HTML反转义
//function HTMLDecode(text) {
//    var temp = document.createElement("div");
//    temp.innerHTML = text;
//    var output = temp.innerText || temp.textContent;
//    temp = null;
//    return output;
//} 

function html_encode(str) {
    var s = "";
    if (str.length == 0) return "";
    s = str.replace(/&/g, "&amp;");
    s = s.replace(/</g, "&lt;");
    s = s.replace(/>/g, "&gt;");
    s = s.replace(/ /g, "&nbsp;");
    s = s.replace(/\'/g, "&#39;");
    s = s.replace(/\"/g, "&quot;");
    s = s.replace(/\n/g, "<br/>");
    return s;
}

function html_decode(str) {
    var s = "";
    if (str.length == 0) return "";
    s = str.replace(/&amp;/g, "&");
    s = s.replace(/&lt;/g, "<");
    s = s.replace(/&gt;/g, ">");
    s = s.replace(/&nbsp;/g, " ");
    s = s.replace(/&#39;/g, "\'");
    s = s.replace(/&quot;/g, "\"");
    s = s.replace(/<br\/>/g, "\n");
    return s;
}

function getPageClass(type) {
    var className = "";
    switch (type) {
        case "101":
            className = "temp1";
            break;
        case "105":
        case "119":
        case "120":
        case "121":
        case "126":
            className = "temp5";
            break;
        case "107":
            className = "temp7";
            break;
        case "108":
            className = "temp8";
            break;
        case "109":
            className = "temp9";
            break;
        case "112":
            className = "temp14";
            break;
        case "114":
            className = "temp22";
            break;
        case "115":
            className = "temp20";
            break;
        case "116":
            className = "temp16";
            break;
        case "118":
            className = "temp15";
            break;
        case "122":
            className = "temp_title1";
            break;
        case "123":
            className = "temp_title2";
            break;
        case "125":
            className = "temp23";
            break;
        case "127":
            className = "temp24";
            break;
        case "128":
            className = "temp25";
            break;
        case "129":
            className = "temp_lgraph";
            break;
        default:
            return "";
    }
    return className + " temp_" + className;
}

function formatDate(time, format = "yyyy-MM-dd HH:mm:ss") {
    let d = new Date(time)
    let year = d.getFullYear()
    let month = getHandledValue(d.getMonth() + 1)
    let date = getHandledValue(d.getDate())
    let hours = getHandledValue(d.getHours())
    let minutes = getHandledValue(d.getMinutes())
    let second = getHandledValue(d.getSeconds())
    let resStr = ''
    resStr = format.replace(/yyyy/g, year).replace(/MM/g, month).replace(/dd/g, date).replace(/HH/g, hours).replace(/mm/g, minutes).replace(/ss/g, second);
    return resStr;
}
function getHandledValue(num) {
    return num < 10 ? '0' + num : num
}

var sysfuncOptionType = {
    /// <summary>
    /// 自定义链接
    /// </summary>
    CustomUrl: 0,
    /// <summary>
    /// 标签
    /// </summary>
    Label: 1,
    /// <summary>
    /// url，包括C端列表及其他页面
    /// </summary>
    Url: 2,
    /// <summary>
    /// js事件，如微信扫一扫、拍照等
    /// </summary>
    JsEvent: 3,

    /// <summary>
    /// 一级分类
    /// </summary>
    Category: 4,
    /// <summary>
    /// 二级分类
    /// </summary>
    SubCategory: 5,
    /// <summary>
    /// 详情（表示列表中某一个详情）
    /// </summary>
    Detail: 6,

}