var list = function () {

    var getList = function (pageIndex) {
      
        var postData = $("#form1").ToMVCData();
        var timeType = parseInt($("#txtTimeType").val());
        if (timeType == 3) {
            postData.orderDate = $("#orderDateForMouth").val();
        } else if (timeType == 4) {
            postData.orderDate = $("#orderDateForDay").val();
        } else if (timeType == 5) {
            postData.orderDate = $("#StartTime").val();
            postData.completeDate = $("#EndTime").val();
            var startDate = new Date(postData.orderDate);
            var endDate = new Date(postData.completeDate);
            let dateDiff = endDate.getTime() - startDate.getTime();//时间差的毫秒数
            if (dateDiff < 0) {
                App.showTips("开始时间必须小于结束时间");
                return;
            }
            let dayDiff = Math.floor(dateDiff / (24 * 3600 * 1000));
            if (dayDiff > 90) {
                App.showTips("统计周期仅限90天以内");
                return;
            }
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        postData.pageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.pageSize = 10;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/OrderStatistics/List",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                        getTotal();
                    } else {
                        $('#divList').html("暂无数据");
                    }
                   
                }
                $('[data-toggle="tooltip"]').tooltip();
            },
            error: function (res) {
            }
        });
    }
    var getTotal = function () {
        var tds = $("#orderTableInfo tbody tr:last td");
        if (tds) {
            $("#totalAmount0").html($(tds[1]).text());
            $("#totalAmount1").html($(tds[10]).text());
            $("#totalAmount2").html($(tds[5]).text());
            $("#totalAmount3").html($(tds[8]).text());
        }
    }
    function getDay(day) {
        var doHandleMonth= function(month) {
            var m = month;
            if (month.toString().length == 1) {
                m = "0" + month;
            }
            return m;
        }
        var today = new Date();
        var targetday_milliseconds = today.getTime() + 1000 * 60 * 60 * 24 * day;
        today.setTime(targetday_milliseconds); //注意，这行是关键代码
        var tYear = today.getFullYear();
        var tMonth = today.getMonth();
        var tDate = today.getDate();
        tMonth = doHandleMonth(tMonth + 1);
        tDate = doHandleMonth(tDate);
        return tYear + "-" + tMonth + "-" + tDate;
    }
   
    function getTimeTypechange() {
        $("#selectMouthDiv").css("display", "none");
        $("#selectDayDiv").css("display", "none");
        $("#selectShowDiv").css("display", "none");
        $("#selectAutoDayDiv").css("display", "none");
        $(".autoDate").css("display", "none");
        var timeType = parseInt($("#txtTimeType").val());
        if (timeType == 3) {
            $("#selectMouthDiv").css("display", "block");
        } else if (timeType == 4) {
            $("#selectDayDiv").css("display", "block");
        } else if (timeType== 5) {
            $("#selectAutoDayDiv").css("display", "block");
            $(".autoDate").css("display", "block");

        }
        else {
            $("#selectShowDiv").css("display", "block");
            if (timeType == 1) {
                $("#selectShowDiv").html(getDay(-7) + " 至 " + getDay(-1));
            } else if (timeType == 2) {
                $("#selectShowDiv").html(getDay(-30) + " 至 " + getDay(-1));
            }
        }
    }
   
    return {
        init: function () {
           
            $('#orderDateForMouth').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 3,
                minView: 3,
                forceParse: 0,
            });

            $('#orderDateForDay').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 2,
                forceParse: 0
            }).on('click', function (e) {
                
            });
            $('#StartTime').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 2,
                forceParse: 0
            }).on('click', function (e) {
               
            });
            $('#EndTime').datetimepicker({
                language: 'zh-CN',
                todayBtn: 1,
                autoclose: 1,
                todayHighlight: 1,
                startView: 2,
                minView: 2,
                forceParse: 0
            }).on('click', function (e) {
               
            });


            $("#btnSearch").click(function () {
                getList(1);
            })
            getList(1);

            $("#txtTimeType").change(function () {
                getTimeTypechange();
            })
            getTimeTypechange();
        },
        getList: getList,
    };

}();