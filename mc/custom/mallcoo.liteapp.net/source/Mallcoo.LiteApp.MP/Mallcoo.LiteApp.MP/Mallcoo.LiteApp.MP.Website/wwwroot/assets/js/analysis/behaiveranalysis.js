var indexs = [
    { id: '1', name: '累计访问人数', prefix: "指标-", color:'#48cda6' },
    { id: '2', name: '分享次数', prefix: "分享-", color: '#fd87fb'  },
    { id: '3', name: '分享人数', prefix: "分享-", color: '#11abff' },
    { id: '4', name: '打开次数', prefix: "指标-", color: '#ffdf6f'  },
    { id: '5', name: '访问次数', prefix: "指标-", color: '#968bde'  },
    { id: '6', name: '访问人数', prefix: "指标-", color: '#8E8E8E'  },
    { id: '7', name: '新添加人数', prefix: "添加-", color: '#B03060'  },
    { id: '9', name: '次均停留时长', prefix: "指标-", color: '#00B2EE' },
    { id: '10', name: '平均访问深度', prefix: "指标-", color: '#CD2990'  }
];
var getIndexNames = function (indexsParam) {
    var resultArray = [];
    $.each(indexsParam, function (indexParam, itemParam) {
        $.each(indexs, function (index, item) {
            if (item.id == itemParam) {
                resultArray.push({ id: item.id, name: item.name, prefix: item.prefix });
                return false;
            }
        });
    });
    return resultArray;
};

var getIndexName = function (index) {
    var resultName = "";
    $.each(indexs, function (i, item) {
        if (item.id == index) {
            resultName = item.name;
            return false;
        }
    });
    return resultName;
};

var getIndexColor = function (index) {
    var resultColor = "";
    $.each(indexs, function (i, item) {
        if (item.id == index) {
            resultColor = item.color;
            return false;
        }
    });
    return resultColor;
};

var getLegendDatas = function (indexsParam) {
    var resultArray = [];
    $.each(indexsParam, function (indexParam, itemParam) {
        $.each(indexs, function (index, item) {
            if (item.id == itemParam) {
                resultArray.push(item.name);
                return false;
            }
        });
    });
    return resultArray;
};

var getTimeLegendDatas = function (indexParam) {
    var resultArray = [];
    var indexName;
    $.each(indexs, function (index, item) {
        if (item.id == indexParam) {
            indexName = item.name;
            return false;
        }
    });
    var dateRangeType = $('#dateRangeTypeTime').val();
    resultArray.push(getTimeIndexName(dateRangeType, 0, indexName));
    resultArray.push(getTimeIndexName(dateRangeType, 1, indexName));
    return resultArray;
};

var getTimeIndexName = function (dataType, index, indexName) {
    if (dataType == "1") {
        if (index == 0) {
            return "上周" + indexName;
        }
        else {
            return "本周" + indexName;
        }
    } else if (dataType == "2") {
        if (index == 0) {
            return "上月" + indexName;
        }
        else {
            return "本月" + indexName;
        }
    }
};

var getLegendColors = function (indexsParam) {
    var resultArray = [];
    $.each(indexsParam, function (indexParam, itemParam) {
        $.each(indexs, function (index, item) {
            if (item.id == itemParam) {
                resultArray.push(item.color);
                return false;
            }
        });
    });
    return resultArray;
};

var getFormatIndexData = function (indexData) {
    var resultArray = [];
    var isLongDataType = true;
    if (indexData.Index == "9" || indexData.Index == "10") {
        isLongDataType = false;
    }
    $.each(indexData.IndexValues, function (i, indexValue) {
        if (isLongDataType) {
            var floatValue = parseFloat(indexValue);
            resultArray.push(floatValue);
        }
        else {
            var intValue = parseInt(indexValue);
            resultArray.push(intValue);
        }
    });
    return resultArray;
};

var getSeries = function (indexDataList) {
    var resultArray = [];
    $.each(indexDataList, function (i, item) {
        resultArray.push({ name: getIndexName(item.Index), type: 'line',  smooth: true, lineStyle: { normal: { color: getIndexColor(item.Index) } }, itemStyle: { normal: { areaStyle: { color: getIndexColor(item.Index), type: 'default' } } },data: getFormatIndexData(item) });
    });
    return resultArray;
};

var getTimeSeries = function (indexDataList) {
    var resultArray = [];
    $.each(indexDataList, function (i, item) {
        resultArray.push({ name: getTimeIndexName($('#dateRangeTypeTime').val(), i, getIndexName(item.Index)), type: 'line',  smooth: true, lineStyle: { normal: { color: timeColors[i] } }, itemStyle: { normal: { areaStyle: { color: timeColors[i] , type: 'default' } } }, data: getFormatIndexData(item) });
    });
    return resultArray;
};

var indexCompareLineChart = null;
var createIndexCompareLine = function (indexDataList, dateList, indexs) {
    indexCompareLineChart && indexCompareLineChart.clear();
    indexCompareLineChart = echarts.init(document.getElementById('divIndexCompareLine'));

    var option = {
        tooltip: {
            trigger: 'axis'
        },
        color: getLegendColors(indexs),
        legend: {
            data: getLegendDatas(indexs)
        },
        toolbox: {
            show: false
        },
        calculable: true,
        xAxis: [
            {
                type: 'category',
                boundaryGap: false,
                data: dateList
            }
        ],
        yAxis: [
            {
                type: 'value'
            }
        ],
        series: getSeries(indexDataList)
        //    [
        //    {
        //        name: '邮件营销',
        //        type: 'line',
        //        stack: '总量',
        //        data: [120, 132, 101, 134, 90, 230, 210]
        //    },
        //    {
        //        name: '联盟广告',
        //        type: 'line',
        //        stack: '总量',
        //        data: [220, 182, 191, 234, 290, 330, 310]
        //    },
        //    {
        //        name: '视频广告',
        //        type: 'line',
        //        stack: '总量',
        //        data: [150, 232, 201, 154, 190, 330, 410]
        //    },
        //    {
        //        name: '直接访问',
        //        type: 'line',
        //        stack: '总量',
        //        data: [320, 332, 301, 334, 390, 330, 320]
        //    },
        //    {
        //        name: '搜索引擎',
        //        type: 'line',
        //        stack: '总量',
        //        data: [820, 932, 901, 934, 1290, 1330, 1320]
        //    }
        //]
    };   
    indexCompareLineChart.setOption(option);
}

var timeColors = ['#48cda6', '#00B2EE'];
var timeCompareLineChart = null;
var createTimeCompareLine = function (indexDataList, dateList, index) {
    timeCompareLineChart && timeCompareLineChart.clear();
    timeCompareLineChart = echarts.init(document.getElementById('divTimeCompareLine'));

    var option = {
        tooltip: {
            trigger: 'axis'
        },
        color: timeColors,
        legend: {
            data: getTimeLegendDatas(index)
        },
        toolbox: {
            show: false
        },
        calculable: true,
        xAxis: [
            {
                type: 'category',
                boundaryGap: false,
                data: dateList
            }
        ],
        yAxis: [
            {
                type: 'value'
            }
        ],
        series: getTimeSeries(indexDataList)
        //    [
        //    {
        //        name: '邮件营销',
        //        type: 'line',
        //        stack: '总量',
        //        data: [120, 132, 101, 134, 90, 230, 210]
        //    },
        //    {
        //        name: '联盟广告',
        //        type: 'line',
        //        stack: '总量',
        //        data: [220, 182, 191, 234, 290, 330, 310]
        //    },
        //    {
        //        name: '视频广告',
        //        type: 'line',
        //        stack: '总量',
        //        data: [150, 232, 201, 154, 190, 330, 410]
        //    },
        //    {
        //        name: '直接访问',
        //        type: 'line',
        //        stack: '总量',
        //        data: [320, 332, 301, 334, 390, 330, 320]
        //    },
        //    {
        //        name: '搜索引擎',
        //        type: 'line',
        //        stack: '总量',
        //        data: [820, 932, 901, 934, 1290, 1330, 1320]
        //    }
        //]
    };
    timeCompareLineChart.setOption(option);
}


var getBehaiverAnalysisData = function () {
    var appId = $('#selectLiteApps').val();
    if (!appId) {
        alert("必须选择小程序！");
        return;
    }
    if (curTabIndex == 0) {//指标对比
        var indexList = $('#indexSelect').val();
        if (!indexList || indexList.length == 0) {
            alert("至少选择一个指标！");
            return;
        }
        var dateRangeType = $('#dateRangeType').val();
        var beginDate = "";
        var endDate = "";
        if (dateRangeType == "3") {
            var beginDate = $('#beginDate').val();
            var endDate = $('#endDate').val();
            if (!beginDate || !endDate) {
                alert("自定义事件必须选择日期段！");
                return;
            }
        }
        var postData = { AppId: appId, DateRangeType: dateRangeType, BeginDate: beginDate, EndDate: endDate, IndexList: indexList };
        //var pageContent = $('#divContainer');
        //App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AnalysisApi/GetBehaiverAnalysis",
            success: function (res) {
                console.log(res);
                //App.unblockUI(pageContent);
                if (res && res.d) {
                    createIndexCompareLine(res.d.IndexDataList, res.d.DateList, $('#indexSelect').val());
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);
            }
        });
    }
    else {//时间对比
        var index = $('#indexSelectTime').val();
        if (!index) {
            alert("请选择一个指标！");
            return;
        }
        var indexList = [];
        indexList.push(index);
        var dateRangeType = $('#dateRangeTypeTime').val();
        var beginDate = "";
        var endDate = "";
        
        var postData = { AppId: appId, DateRangeType: dateRangeType, BeginDate: beginDate, EndDate: endDate, IndexList: indexList };
        //var pageContent = $('#divContainer');
        //App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/AnalysisApi/GetTimeBehaiverAnalysis",
            success: function (res) {
                console.log(res);
                //App.unblockUI(pageContent);
                if (res && res.d) {
                    createTimeCompareLine(res.d.IndexDataList, res.d.DateList, $('#indexSelectTime').val());
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);
            }
        });
    }
};

var getLiteApps = function () {
    $.ajax({
        type: "POST",
        url: "/api/WxMiniAppApi/GetLiteAppMalls?mallId=",
        success: function (res) {
            var strHtml = doT.template($("#LiteAppsTemplate").html())(res.d);
            strHtml = '<option value="">全部</option>' + strHtml;
            $('#selectLiteApps').html(strHtml);
            //getBehaiverAnalysisData();
        },
        error: function (res) {
        }
    });
};

var getCurrentTabIndex = function () {
    var $tabs = $('#myTab').children('li');
    var i = 0;
    $tabs.each(function () {
        var $tab = $(this);
        if ($tab.hasClass('active')) {
            return false;
        } else {
            i++;
        }
    });
    return i;
};

var initData = function () {
    getLiteApps();
};
var curTabIndex;
var initEvent = function () {
    initDateRange();
    $('#myTab a:first').tab('show');//初始化显示哪个tab
    curTabIndex = 0;
    $('#myTab a').click(function (e) {
        e.preventDefault();//阻止a链接的跳转行为
        $(this).tab('show');//显示当前选中的链接及关联的content
        curTabIndex = getCurrentTabIndex();
        if (curTabIndex == 0) {//指标对比
            $("#divIndexSelect").show();
            $("#divIndexSelectTime").hide();
         
            $("#divDateRangeType").show();
            $("#divDateRangeTypeTime").hide();

            $("#divIndexCompareLine").show();
            $("#divTimeCompareLine").hide();
        }
        else {//时间对比
            $("#divIndexSelect").hide();
            $("#divIndexSelectTime").show();
           
            $("#divDateRangeType").hide();
            $("#divDateRangeTypeTime").show();

            $("#divIndexCompareLine").hide();
            $("#divTimeCompareLine").show();
        }
    });
 
    $("#btnSearch").click(function () {
        getBehaiverAnalysisData();
    });
    dataRangeTypeChange();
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

var getYesterdayDate = function () {
    return new Date(new Date().getTime() - 24 * 60 * 60 * 1000); 
};

var initDateRange = function () {
    initDateRangeCommon("datarange");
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

var addIndexs = function(indexs) {
    $.each(indexs, function (index, item) {
        $("#indexContainer").append('<span class="iptdiv" style=" border:1px solid gray;margin-left:10px"><span>' + item.prefix + item.name + '</span><span style="margin-right:5px"></span><a href="#" onclick="deleteIndex(this,' + item.id + ')" name="rmlink">x</a></span>');
    });
};

var deleteAllIndex = function () {
    $("#indexContainer").children().remove();
};

var deleteIndex = function (obj, index) {
    //移除界面元素
    $(obj).parent().remove();
    //下拉选择也要删除
    var selectedIndexValues = $('#indexSelect').val();
    selectedIndexValues.splice($.inArray(index, selectedIndexValues), 1);
    $('#indexSelect').selectpicker('val', selectedIndexValues).trigger("change");
};
var BehaiverAnalysis = {
    //初始化
    init: function () {
        initEvent();
        initData();
    }
};