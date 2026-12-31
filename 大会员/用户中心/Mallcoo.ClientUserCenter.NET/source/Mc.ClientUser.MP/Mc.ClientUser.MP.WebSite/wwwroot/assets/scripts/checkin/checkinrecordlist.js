var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "nickName=" + $('#formInfo #NickName').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&cardno=" + $('#CardNo').val();
        rqData += "&checkInTime=" + $('#CheckInTime').val(); 
        rqData += "&giveStatus=" + $('#GiveStatus').val();
        rqData += "&checkintimestart=" + $('#CheckinTimeStart').val();
        rqData += "&checkintimeend=" + $('#CheckinTimeEnd').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&GetStatus=" + $('#GetStatus').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Checkin/CheckInRecordListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                    
                    initOperate();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "nickName=" + $('#formInfo #NickName').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&cardno=" + $('#CardNo').val();
        rqData += "&checkInTime=" + $('#CheckInTime').val();
        rqData += "&giveStatus=" + $('#GiveStatus').val();
        rqData += "&checkintimestart=" + $('#CheckinTimeStart').val();
        rqData += "&checkintimeend=" + $('#CheckinTimeEnd').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&GetStatus=" + $('#GetStatus').val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/Checkin/ExportCheckInRecordByCondition?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }


    //处理表单
    var handleForm = function () {

        //$('#CheckInTime').daterangepicker({
        //    format: 'YYYY-MM-DD',
        //    separator: '~',
        //    locale: {
        //        applyLabel: '确定',
        //        cancelLabel: '取消',
        //        fromLabel: '起始时间',
        //        toLabel: '结束时间',
        //        customRangeLabel: '自定义',
        //        daysOfWeek: ['日', '一', '二', '三', '四', '五', '六'],
        //        monthNames: ['一月', '二月', '三月', '四月', '五月', '六月',
        //                '七月', '八月', '九月', '十月', '十一月', '十二月'],
        //    }
        //}, function (start, end) {
        //    //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        //});

        //$('#CheckInTime').on('apply.daterangepicker', function (ev, picker) {
        //    $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        //});

        //$('#CheckInTime').on('cancel.daterangepicker', function (ev, picker) {
        //    $(this).val('');
        //});

        ///* 活动展示时间 */
        //$('#CheckInTime').daterangepicker({
        //    "autoUpdateInput": false,
        //    "timePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "locale": {
        //        "separator": " ~ ",
        //        "applyLabel": "确认",
        //        "cancelLabel": "取消",
        //        "format": "YYYY-MM-DD"
        //    },
        //}).on('apply.daterangepicker', function (ev, picker) {
        //    $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        //});


        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: false,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $('#exportexcel').click(function () {
            showExport();
        });
    }

    var initOperate = function () {
        $("a[name='Resend']").click(function () {
            if (confirm("确认要重发该记录的奖励吗？")) {
                var checkInId = $(this).attr("data-ID");
                var mallId = $(this).attr("data-MallID");

                var rqData = "mallId=" + mallId;
                rqData += "&checkInId=" + checkInId;

                var pageContent = $('#list').closest('.portlet');
                App.blockUI(pageContent, false);

                $.ajax({
                    type: "POST",
                    //data: rqData,
                    url: "/Checkin/CheckInReward?" + rqData,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res != "") {
                            App.showTips(res.success ? "奖励重发成功！" : res.err, 1500, function () {
                                searchData();
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips(res.err, 5000);
                    }
                });
            }
        });

        $("a[name='LockOverErrMessage']").click(function () {
            var message = $(this).attr("data-Message");

            $("#divErrMsg").html("发放失败原因：" + message);
            $("#showMsg").modal('show');
        }); 

        $("a[name='OppUserBonusAdd']").click(function () { 
            var rqData = "mallID=" + $("#MallID").val();
            rqData += "&groupID=5";//+ App.getQueryStringByName('groupID');
            window.open("/Bonus/UserBonusAdd?"+rqData);
        }); 
    }; 

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            //window.showExport = showExport;
        }
    };
}();