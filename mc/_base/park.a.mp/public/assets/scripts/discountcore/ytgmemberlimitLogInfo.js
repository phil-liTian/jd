var ytgLimitLogInfo = function () {
    var dateTime = function () {
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
            "startDate": moment(),
            "endDate": moment(),
            "opens": 'left',
            "ranges": {
                '今日': [moment().startOf('day'), moment()],
                '昨日': [moment().subtract('days', 1).startOf('day'), moment().subtract('days', 1).endOf('day')],
                '最近7日': [moment().subtract('days', 6), moment()],
                '最近30日': [moment().subtract('days', 29), moment()]
            },
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '清空',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        });
        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    function validateParameters(getStartTime, getEndTime, plateNo, uid) {
        // 判断两个时间是否都为空（null 或 undefined）
        const isTimeEmpty = getStartTime == null && getEndTime == null;
        console.log(isTimeEmpty)
        if (isTimeEmpty) {
            // 检查 plateNo 是否有效（非 null/undefined/空串/纯空白）
            const isPlateNoValid = typeof plateNo === 'string' && plateNo.trim() !== '';
            // 检查 uid 是否有效（假设有效 uid 为非 0 的数字，根据业务调整）
            const isUidValid = !!uid;
            console.log(isPlateNoValid, isUidValid)
            // 若两者都无效，返回 false
            if (isPlateNoValid || isUidValid) {
                return false;
            }
        }
        else {
            return false;
        }

        // 其他情况返回 true
        return true;
    }

    //获取分页列表
    var getLimitInfoList = function (pageIndex) {

        var pageContent = $('#divList');
      
        var startTime = null;
        var endTime = null;
        if ($("#TimeRange").val().split('~').length > 1) {
            startTime = $("#TimeRange").val().split('~')[0];
            endTime = $("#TimeRange").val().split('~')[1];
        }
        // 判断
        if (validateParameters(startTime, endTime, $("#plateNo").val(), $("#uid").val())) {
            alert("车牌号，用户与时间必须选填一个");
            return;
        }
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            parkId: $("#parkID").val(),
            plateNo: $("#plateNo").val(),
            uid: $("#uid").val(),
            getStartTime: startTime,
            getEndTime: endTime,
            jsFunc: "ytgLimitLogInfo.getLimitInfoList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/YTGMemberLimitLogInfoView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    

    var handle = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        
        $("#btnSearch").click(function () {
            getLimitInfoList();
        });

        $(document).on("click", "#PlateNoConfig_Btn", function () {
            $('#bindsettingModal').modal();
        });

        $("[data-name='btnPlateNoSave']").click(function () {
            var dataType = $(this).attr("data-type");
            if (0 == dataType) {
                var userId = $("#userId").val();
                if (!!userId) {
                    limitFix("", userId, dataType);
                } else {
                    var tipString = "【UID】不能为空"
                    App.showTips(tipString, 3000);
                    return
                }
            } else if (1 == dataType) {
                var plateNo = $("#plateNoView").val();
                if (!!plateNo) {
                    limitFix(plateNo, 0, dataType);
                } else {
                    var tipString = "【车辆号】不能为空"
                    App.showTips(tipString, 3000);
                    return
                }
            }
        });

        $("#btn_delate").click(function () {
            $("#userId").val("");
            $("#plateNoView").val("");
            $('#bindsettingModal').modal('hide');
        });


    }

    var limitFix = function (plateNo, uid, dataType) {
        var mallID = $("#mallID").val();
        var parkID = $("#parkID").val();
        if (1 == dataType) {
            if (confirm("确认要清除车牌号【" + plateNo + "】的限制吗？")) {
                var postdata = {
                    mallID: mallID,
                    parkID: parkID,
                    plateNo: plateNo,
                    uid: 0
                };
                App.blockUI($(".form-body"), false);
                $.ajax({
                    type: "POST",
                    data: postdata,
                    url: mpGlobalUtils.createRequestPath("/DiscountCore/YTGMemberPlateNoLimitReset"),
                    success: function (res) {
                        console.log(res);
                        if (res.success) {
                            App.showTips('操作成功!');
                            getLimitInfoList();
                        } else {
                            if (!!res.err) {
                                App.showTips(res.err);
                            } else {
                                App.showTips('操作失败，请稍后重试!');
                            }
                        }
                        App.unblockUI($(".form-body"), false);
                    },
                    error: function (res) {
                    }
                });
            }
        } else if (0 == dataType) {
            if (confirm("确认要清除用户UID为【" + uid + "】的限制吗？")) {
                var postdata = {
                    mallID: mallID,
                    parkID: parkID,
                    uid: uid,
                    plateNo: ""
                };
                App.blockUI($(".form-body"), false);
                $.ajax({
                    type: "POST",
                    data: postdata,
                    url: mpGlobalUtils.createRequestPath("/DiscountCore/YTGMemberPlateNoLimitReset"),
                    success: function (res) {
                        console.log(res);
                        if (res.success) {
                            App.showTips('操作成功!');
                            getLimitInfoList();
                        } else {
                            if (!!res.err) {
                                App.showTips(res.err);
                            } else {
                                App.showTips('操作失败，请稍后重试!');
                            }
                        }
                        App.unblockUI($(".form-body"), false);
                    },
                    error: function (res) {
                    }
                });
            }
        }


    }

    return {
        //main function to initiate the module
        init: function () {
            dateTime();
            handle();
            getLimitInfoList();
            fixedTableColumn();
        },

        getLimitInfoList: getLimitInfoList,
    };

}();