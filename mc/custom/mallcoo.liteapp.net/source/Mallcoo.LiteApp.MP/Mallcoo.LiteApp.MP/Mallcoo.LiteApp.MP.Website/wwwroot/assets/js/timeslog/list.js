;
//初始化页面的点击事件
var initEvent = function () {
    // initDateRange();
    //点击查询
    $("#btnSearch").click(function () {
        getWxMiniAppLogList(1);
    });
    dataRangeTypeChange();

    $("#btnClearTracing").click(function () {
        $("#txt_traceId").val("");
        $(this).hide();
        $("#btnSearch").click();
    });
}

var initData = function () {
    var now = new Date();
    var year = now.getFullYear();
    var month = now.getMonth() + 1;
    var date = now.getDate();
    var formatDate = year + "-" + prefixInteger(month, 2) + "-" + prefixInteger(date,2);
    $('#txt_date').val(formatDate);
    $('#txt_beginTime').val("00:00:00");
    $('#txt_endTime').val("23:59:59");
};

var prefixInteger = function(num, n) {
    return (Array(n).join(0) + num).slice(-n);
}
var initDateRange = function () {
    initDateRangeCommon("datarange");
};

var dataRangeTypeChange = function () {
    $('#dateRangeType').on('change',
        function () {
            if ($(this).val() == "3") {
                $("#datarange").show();
                initDateRange();
                $("#datarange").focus().trigger("click");

                var yesterdayDateValue = getYesterdayDate();
                var yesterdayDate = yesterdayDateValue.Format("yyyy-MM-dd");
                var yesterdayDateShow = yesterdayDateValue.Format("yyyy年MM月dd日");
                $("#beginDate").val(yesterdayDate);
                $("#endDate").val(yesterdayDate);
                $("#datarange").val(yesterdayDateShow + " ~ " + yesterdayDateShow);
            } else {
                $("#beginDate").val("");
                $("#endDate").val("");
                $("#datarange").val("");
                $("#datarange").hide();
            }
        });
};

var timeFormatCheck = function (str) {
    var re = /^(?:[01]\d|2[0-3])(?::[0-5]\d){2}$/;
    var result = re.test(str);
    return result;

}

var dateFormatCheck = function (str) {
    var re = /^((?:19|20)\d\d)-(0[1-9]|1[012])-(0[1-9]|[12][0-9]|3[01])$/;
    var result = re.test(str);
    return result;

}

var getWxMiniAppLogList = function (pageIndex) {
    if (!pageIndex) {
        //如果没有传值，刷新当前页面
        pageIndex = List.currentPageIndex;
    } else {
        List.currentPageIndex = pageIndex;
    }

    var logDate = $('#txt_date').val();
    if (!logDate) {
        App.showTips("日期不能为空");
        return false;
    }

    if (!dateFormatCheck(logDate)) {
        App.showTips("日期格式不对，格式为yyyy-mm-dd");
        return false;
    }

    var beginTime = $('#txt_beginTime').val();
    if (!beginTime) {
        App.showTips("开始时间不能为空");
        return false;
    }
    if (!timeFormatCheck(beginTime)) {
        App.showTips("开始时间格式不对，格式为HH:mm:ss");
    }
    var endTime = $('#txt_endTime').val();
    if (!endTime) {
        App.showTips("结束时间不能为空");
        return false;
    }
    if (!timeFormatCheck(endTime)) {
        App.showTips("结束时间格式不对，格式为HH:mm:ss");
        return false;
    }

    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        Id: $("#hidID").val(),
        LogDate: logDate,
        BeginTime: beginTime,
        EndTime: endTime,
        OpenId: $("#txt_openId").val(),
        WxNumber: $("#txt_wxnumber").val(),
        FilterMsg: $("#txt_filterMsg").val(),
        ErrorType: $("#txt_errorType").val(),
        Level: $("#txt_level").val(),
        TraceId: $("#txt_traceId").val(),
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppLogApi/GetTimesLogs",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (res.m == 1) {
                var resultData = restructData(res.d.MiniAppTimesLogs.Data);
                var strHtml = doT.template($("#liteLogTemplate").html())(resultData);
                $('#tbLogList').html(strHtml);
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.d.MiniAppTimesLogs.TotalCount,
                    ajaxProviderFormat: "List.getWxMiniAppLogList({0})"
                });
            }
            else {
                App.showTips(res.e);
            }

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//重新将返回的数据进行结构整理
var restructData = function (data) {
    var resultData = [];
    data.forEach(function (item) {
        var msgJson = JSON.parse(item.Msg);
        if (Array.isArray(msgJson)) {
            msgJson.forEach(function (msgItem) {
                var msgResult = restructMsg(msgItem.msg, msgItem.level);
                if ($.trim($("#txt_filterMsg").val()) == "visit" && msgResult.type != "页面访问") {
                    return;
                }

                if ($.trim($("#txt_filterMsg").val()) == "request" && msgResult.type != "接口调用") {
                    return;
                }

                resultData.push({
                    ClientVersion: item.ClientVersion,
                    Id: item.Id,
                    LibraryVersion: item.LibraryVersion,
                    Msg: HTMLEncode(JSON.stringify(msgResult.data, null, 2)),
                    OccurrenceTime: new Date(msgItem.time * 1000).Format("yyyy/MM/dd hh:mm:ss"),
                    Platform: item.Platform,
                    level: levelColor(msgResult.level),
                    color: msgResult.color,
                    type: msgResult.type,
                    Traceid: item.Traceid,
                    Url: item.Url,
                    H5Url: msgResult.url,
                    ShortH5Url: shortUrl(msgResult.url)
                });
            });
        }
    });
    return resultData.sort(function (item1, item2) {
        return (new Date(item2.OccurrenceTime).getTime() - new Date(item1.OccurrenceTime).getTime());
    });;
}

var levelColor = function (level) {
    var color = "black";
    switch (level) {
        case 8: color = "red"; break;
        case 4: color = "darkorange"; break;
        case 2: color = "black"; break;
        default: color = "black";
    }
    return color;
}

//对应的内容
const types = [
    { name: "systemError", value: "系统异常", color: "red" },
    { name: "invokeError", value: "接口异常", color: "red" },
    { name: "webviewError", value: "网页出错", color: "red" },
    { name: "log", value: "普通日志", color: "black" },
    { name: "visit", value: "页面访问", color: "black" },
    { name: "request", value: "网络请求", color: "black" },
    { name: "memory", value: "内存不足", color: "darkorange" }
];

//重组msg
var restructMsg = function (msg, level) {
    var result = {};
    var tempMsg = msg;
    result.level = level;
    try {
        tempMsg = JSON.parse(msg);
        var type = "";
        result.url = tempMsg[0];
        result.data = tempMsg[1];
        result.color = "black";
        result.type = "页面访问";
        types.forEach(function (item) {
            if (item.name == tempMsg[2]) {
                result.color = item.color;
                result.type = item.value;
            }
        })
        return result;
    } catch (e) { }

    result.url = Array.isArray(tempMsg) ? tempMsg[0] : tempMsg;
    result.data = Array.isArray(tempMsg) ? tempMsg[0] : tempMsg;
    return result;

}

//只取URl的path
var shortUrl = function (url) {
    if (!url) {
        return url;
    }
    if (url.indexOf("?") < 0) {
        return url;
    }
    return url.substring(0, url.indexOf("?"))
}

var copyTraceId = function (traceId) {
    $("#txt_traceId").val(traceId);
    $("#btnClearTracing").show();
    $("#btnSearch").click();
};

var initDateRangeCommon = function (inputId, startName, endName) {
    startName = startName || "beginDate";
    endName = endName || "endDate";
    var yesterdayDateValue = getYesterdayDate();
    var format = "YYYY年MM月DD日";
    var valueFormat = "YYYY-MM-DD"
    $('#' + inputId).daterangepicker({
        "timePicker": false,
        "timePicker24Hour": false,
        "timePickerSeconds": false,
        "autoUpdateInput": false,
        "locale": {
            "separator": "~",
            "applyLabel": "确认",
            "cancelLabel": "取消",
            "format": format,
        },
        "startDate": yesterdayDateValue,
        "endDate": yesterdayDateValue
    }, function (start, end, label) {
        $("input[name=" + startName + "]").val(start.format(valueFormat));
        $("input[name=" + endName + "]").val(end.format(valueFormat));
        //alert('开始日期: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        $('#' + inputId).val(start.format(format) + '  ~  ' + start.format(format));

    });
    $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
        $('#' + inputId).val(picker.startDate.format(format) + ' ~ ' + picker.endDate.format(format));
        $("input[name=" + startName + "]").val(picker.startDate.format(valueFormat));
        $("input[name=" + endName + "]").val(picker.endDate.format(valueFormat));

    });
    $('#' + inputId).on('cancel.daterangepicker', function (ev, picker) {
        if ($('#' + inputId).val() == "") {
            $('#' + inputId).focus().trigger("click");
            alert("必须选择日期范围");
        }
    });
};

//展示内容
var showContent = function (item) {
    $("#logContent").html($(item).attr("data-title"));
    $("#divlogContent").modal("show");

}

function HTMLEncode(str) {
    var s = "";
    if (!str || str.length == 0) return "";
    s = str.replace(/&/g, "&amp;");
    s = s.replace(/</g, "&lt;");
    s = s.replace(/>/g, "&gt;");
    s = s.replace(/ /g, "&nbsp;");
    s = s.replace(/\'/g, "&#39;");
    s = s.replace(/\"/g, "&quot;");
    return s;
}

function initAutoComplete(complete) {
    complete.input.select2({
        ajax: {
            url: complete.url,
            dataType: 'json',
            quietMillis: 250,
            delay: 250,
            type: "POST",
            data: function (params) {
                complete.textChanged && complete.textChanged(params);
                return complete.data(params);
            },
            results: function (data, page) { // parse the results into the format expected by Select2.
                // since we are using custom formatting functions we do not need to alter the remote JSON data
                //这边一个注意事项：data中必须含有id的字段
                return { results: data.data };
            },
            cache: true
        },
        //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
        minimumInputLength: 0,
        initSelection: function (element, callback) {
            // the input tag has a value attribute preloaded that points to a preselected repository's id
            // this function resolves that id attribute to an object that select2 can render
            // using its formatResult renderer - that way the repository name is shown preselected
            var id = $(element).val();
        },
        formatResult: complete.formatResult,
        formatSelection: complete.formatSelection,
        dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
        escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
    });
};

function initAutoCompleteForPage() {
    initAutoComplete({
        input: $("#txt_filterMsg"),
        url: "/Service/AutoCompleteTracingId",
        data: function (params) {
            return {
                fieldValue: params
            };
        },
        formatResult: function (repo) {
            if (repo.id == "-1") {
                if (repo.name == "") {
                    return "【全部】";
                }
                return "搜索：" + repo.name;
            }
            var markup = repo.name;
            return markup;
        },
        formatSelection: function (repo) {
            debugger;
            if (repo.id == "-1") {
                repo.id = repo.name;
            }
            $("#txt_filterMsg").val(repo.id);
            if (repo.name == "") {
                repo.name = "全部";
            }
            return repo.name;
        }
    });
}

var List = {
    currentPageIndex: 1, //当前页面
    init: function (id) {
        $("#hidID").val(id);
        $("[data-toggle='popover']").popover();
        initEvent();
        initData();
        $("#btnSearch").click();
        initAutoCompleteForPage();
    },

    getWxMiniAppLogList: getWxMiniAppLogList,
    copyTraceId: copyTraceId,
    showContent: showContent
};