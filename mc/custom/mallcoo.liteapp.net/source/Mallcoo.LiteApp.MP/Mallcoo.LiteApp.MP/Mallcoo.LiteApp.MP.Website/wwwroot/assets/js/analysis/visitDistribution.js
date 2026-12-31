var getSourceType = function () {
    return [
        "小程序历史列表",
        "搜索",
        "会话",
        "扫一扫二维码",
        "公众号主页",
        "聊天顶部",
        "系统桌面",
        "小程序主页",
        "附近的小程序",
        "模板消息",
        "客服消息",
        "公众号菜单",
        "APP分享",
        "支付完成页",
        "长按识别二维码",
        "相册选取二维码",
        "公众号文章",
        "钱包",
        "卡包",
        "小程序内卡券",
        "其他小程序",
        "其他小程序返回",
        "卡券适用门店列表",
        "搜索框快捷入口",
        "小程序客服消息",
        "公众号下发",
        "系统会话菜单",
        "任务栏-最近使用",
        "长按小程序菜单圆点",
        "连wifi成功页",
        "城市服务",
        "微信广告",
        "其他移动应用",
        "发现入口-我的小程序",
        "任务栏-我的小程序",
        "微信圈子",
        "手机充值",
        "H5",
        "插件",
        "大家在用",
        "发现页",
        "浮窗",
        "附近的人",
        "看一看",
        "朋友圈",
        "企业微信",
        "视频",
        "收藏",
        "微信红包",
        "微信游戏中心",
        "摇一摇",
        "公众号导购消息",
        "识物",
        "小程序订单",
        "小程序直播",
        "群工具",
        "群待办",
        "第三方APP",
        "视频号",
        "其他"
    ]
}
var color = ['#48cda6', '#fd87fb', '#11abff', '#ffdf6f', '#968bde', '#8E8E8E', '#B03060', '#00B2EE', '#CD2990', '#5D478B', '#9BCD9B', '#FF0000',
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000",
    "#FF0000"
];

var getSourceData = function (data) {
    var sourceTypeArray = getSourceType();
    var resultArray = [];
    $.each(sourceTypeArray, function (index, item) {
        if (!data || index + 1 > data.length) {
            resultArray.push({ value: 0, name: item });
        }
        else {
            resultArray.push({ value: data[index], name: item });
        }

    });
    return resultArray;
};
var pieChart = null;
var createChartSourcePie = function (data) {
    pieChart && pieChart.clear();
    pieChart = echarts.init(document.getElementById('divSourceChartPie'));

    var option = {
        title: {
            text: '访问来源',
            subtext: '单位：pv',
            left: '0px',//标题的位置 默认是left，其余还有center、right属性
            textStyle: {
                //color: "#436EEE",
                fontSize: 17
            }
        },
        tooltip: {
            trigger: 'item',
            formatter: "{a} <br/>{b} : {c} ({d}%)"
        },
        color: color,
        legend: {
            orient: 'vertical',  //布局  纵向布局 图例标记居文字的左边 vertical则反之
            width: 400,      //图行例组件的宽度,默认自适应
            x: 'right',   //图例显示在右边
            y: 'center',   //图例在垂直方向上面显示居中
            itemWidth: 18,  //图例标记的图形宽度
            itemHeight: 18, //图例标记的图形高度
            textStyle: {    //图例文字的样式
                color: '#333',  //文字颜色
                fontSize: 14    //文字大小
            },
            x: '60%',
            data: getSourceType()
        },
        series: [
            {
                name: '访问来源',
                type: 'pie',
                radius: ['48%', '72%'],

                itemStyle: {
                    normal: {
                        label: {
                            show: true,
                            formatter: function (param) {
                                console.log(param);
                                if (!param || param.value == 0) {
                                    return "0 (0%)";
                                }
                                if (!param.percent) return ''
                                var f = Math.round(param.percent * 100) / 100;
                                var s = f.toString();
                                var rs = s.indexOf('.');
                                if (rs < 0) {
                                    rs = s.length;
                                    s += '.';
                                }
                                while (s.length <= rs + 1) {
                                    s += '0';
                                }
                                return param.value + " (" + s + '%)';
                            },
                            textStyle: {

                                fontSize: 12
                            }
                        },
                        labelLine: {
                            show: false
                        }
                    },
                    emphasis: {
                        label: {
                            show: true,
                            position: 'center',
                            textStyle: {
                                fontSize: '13',
                                fontWeight: 'bold'
                            }
                        }
                    }
                },
                labelLine: {
                    normal: {
                        show: true
                    }
                },
                data: getSourceData(data)
            }
        ]
    };


    pieChart.setOption(option);
}
var sourceBarChart = null;
var createChartSourceBar = function (data) {
    sourceBarChart && sourceBarChart.clear();
    sourceBarChart = echarts.init(document.getElementById('divSourceChartBar'));
    var option = {
        title: {
            text: '',
            subtext: ''
        },
        tooltip: {
            trigger: 'axis'
        },
        color: ['#48cda6'],
        toolbox: {
            show: false,
            feature: {
                mark: { show: true },
                dataView: { show: true, readOnly: false },
                magicType: { show: true, type: ['line', 'bar'] },
                restore: { show: true },
                saveAsImage: { show: true }
            }
        },
        calculable: true,
        xAxis: [
            {
                type: 'category',
                data: getSourceType()
            }
        ],
        yAxis: [
            {
                name: "单位: pv",
                type: 'value'
            }
        ],
        series: [
            {
                name: '',
                type: 'bar',
                label: {   // 图形上的文本标签
                    show: true,
                    position: 'insideTop', // 相对位置
                    rotate: 0,  // 旋转角度
                    color: function (params) {//显示不同谍有
                        return color[params.dataIndex]
                    }
                },
                itemStyle: {    // 图形的形状

                    barBorderRadius: [18, 18, 0, 0]
                },
                barWidth: 37,  // 柱形的宽度
                itemStyle: {
                    normal: {
                        label: {
                            show: true,
                            position: 'top',
                            textStyle: {
                                color: '#48cda6'
                            }
                        },
                        color: function (params) {//显示不同谍有
                            return color[params.dataIndex]
                        },
                    },
                },
                data: data//[335,310, 234, 310, 234, 310, 234, 310, 234, 310, 234, 310],//data

            }
        ]
    };
    sourceBarChart.setOption(option);
}

var barStayTimeChart = null;
var createBarCharStayTime = function (data) {
    barStayTimeChart && barStayTimeChart.clear();
    barStayTimeChart = echarts.init(document.getElementById('divStayTimeChartBar'));

    var option = {
        title: {
            text: '访问时长',
            subtext: ''
        },
        tooltip: {
            trigger: 'axis'
        },
        legend: {
            data: []
        },
        color: ['#968bde'],
        toolbox: {
            show: false,
            feature: {
                mark: { show: true },
                dataView: { show: true, readOnly: false },
                magicType: { show: true, type: ['line', 'bar'] },
                restore: { show: true },
                saveAsImage: { show: true }
            }
        },
        calculable: true,
        xAxis: [
            {
                type: 'value',
                name: "单位: pv",
                //boundaryGap: [0, 0.01]
            }
        ],
        yAxis: [
            {
                name: "单位：秒",
                type: 'category',
                data: ['0-2', '3-5', '6-10', '11-20', '20-30', '30-50', '50-100', '>100']
            }
        ],
        series: [
            {
                name: '',
                type: 'bar',
                barWidth: 37,  // 柱形的宽度
                itemStyle: {
                    normal: {
                        label: {
                            show: true,
                            position: 'right',
                            textStyle: {
                                color: '#968bde'
                            }
                        }
                    },
                },
                data: data//[150, 250, 350, 450, 550, 650, 750, 850]
            }
        ]
    };

    barStayTimeChart.setOption(option);
}

var barDepthChart = null;
var createBarCharDepth = function (data) {
    barDepthChart && barDepthChart.clear();
    barDepthChart = echarts.init(document.getElementById('divDepthChartBar'));

    var option = {
        title: {
            text: '访问深度',
            subtext: ''
        },
        tooltip: {
            trigger: 'axis'
        },
        color: ['#B03060'],
        legend: {
            data: ["访问深度"]
        },
        toolbox: {
            show: false,
            feature: {
                mark: { show: true },
                dataView: { show: true, readOnly: false },
                magicType: { show: true, type: ['line', 'bar'] },
                restore: { show: true },
                saveAsImage: { show: true }
            }
        },
        calculable: true,
        xAxis: [
            {
                type: 'value',
                name: "单位: pv",
            }
        ],
        yAxis: [
            {
                name: "单位：页",
                type: 'category',
                data: ['1', '2', '3', '4', '5', '6-10', '>10']
            }
        ],
        series: [
            {
                name: '',
                type: 'bar',
                barWidth: 37,  // 柱形的宽度
                itemStyle: {
                    normal: {
                        label: {
                            show: true,
                            position: 'right',
                            textStyle: {
                                color: '#B03060'
                            }
                        }
                    },
                },
                data: data//[100, 200, 300, 400, 500, 600, 700]
            }
        ]
    };
    barDepthChart.setOption(option);
}

var getDistributionData = function () {
    var appId = $('#selectLiteApps').val();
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
    var postData = { AppId: appId, DateRangeType: dateRangeType, BeginDate: beginDate, EndDate: endDate };
    //var pageContent = $('#divContainer');
    //App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/AnalysisApi/GetVisitDistribution",
        success: function (res) {
            console.log(res);
            //App.unblockUI(pageContent);
            createChartSourcePie(res.d.AccessSourceSessionCnt);
            createChartSourceBar(res.d.AccessSourceSessionCnt);
            createBarCharStayTime(res.d.AccessStaytimeInfo);
            createBarCharDepth(res.d.AccessDepthInfo);
        },
        error: function (res) {
            //App.unblockUI(pageContent);
        }
    });
};

var getLiteApps = function () {
    $.ajax({
        type: "POST",
        url: "/api/WxMiniAppApi/GetLiteAppMalls?mallId=",
        success: function (res) {
            var strHtml = doT.template($("#LiteAppsTemplate").html())(res.d);
            strHtml = '<option value="">全部</option>' + strHtml;
            $('#selectLiteApps').html(strHtml);
            getDistributionData();
        },
        error: function (res) {
        }
    });
}

var initData = function () {
    getLiteApps();
};

var initEvent = function () {
    initDateRange();
    $("#btnSearch").click(function () {
        getDistributionData();
    });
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

var initDateRange = function (inputId, startName, endName) {
    inputId = inputId || "datarange";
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
        $("#datarange").val(start.format(format) + '  ~  ' + start.format(format));

    });
    $('#datarange').on('apply.daterangepicker', function (ev, picker) {
        $("#datarange").val(picker.startDate.format(format) + ' ~ ' + picker.endDate.format(format));
        $("input[name=" + startName + "]").val(picker.startDate.format(valueFormat));
        $("input[name=" + endName + "]").val(picker.endDate.format(valueFormat));

    });
    $('#datarange').on('cancel.daterangepicker', function (ev, picker) {
        if ($("#datarange").val() == "") {
            $("#datarange").focus().trigger("click");
            alert("必须选择日期范围");
        }
    });
}

var VisitDistribution = {
    //初始化
    init: function () {
        initEvent();
        initData();
    }
};