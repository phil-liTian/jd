

var getVisitPageData = function () {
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
        url: "/api/AnalysisApi/GetVisitPage",
        success: function (res) {
            console.log(res);
            //App.unblockUI(pageContent);
            var strHtml = doT.template($("#pageVisitListTemplate").html())(res.d);
            $('#tbVisitPageList').html(strHtml);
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
            getVisitPageData();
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
        getVisitPageData();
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

var VisitPage = {
    //初始化
    init: function () {
        initEvent();
        initData();
    }
};