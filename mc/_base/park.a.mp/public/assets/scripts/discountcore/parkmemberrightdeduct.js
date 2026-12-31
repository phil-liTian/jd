var listMP = function () {

    //日期判断
    function DateDiff(startDate, endDate) {
        if (startDate == "" || endDate == "") {
            alert("请选择订单时间!");
            return 0;//表示结束日
        }
        var startTime = (new Date(startDate)).getTime();//传过来的开始时间转换为毫秒
        var endTime = (new Date(endDate)).getTime()

        if (endTime < startTime) {
            alert("结束日期不能小于开始日期!");
            return 0;//表示结束日期不能小于开始日期
        }
        if (parseInt(Math.abs(startTime - endTime) / 1000 / 60 / 60 / 24) > 365) {
            alert("订单时长查询条件最长仅支持92天跨度的时间段，请更改后重新查询!");
            return 1;
        }
        return 2;
    }

    //获取分页列表
    var getList = function (pageIndex) {
        if (DateDiff($("#TimeRange").val().split('~')[0], $("#TimeRange").val().split('~')[1]) != 2)
            return;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            plateNo: $.trim($("#plateNo").val()),
            mobile: $.trim($("#mobile").val()),
            status: $.trim($("#DeductType").val()),
            startTime: $("#TimeRange").val().split('~')[0],
            endTime: $("#TimeRange").val().split('~')[1],
            jsFunc: "listMP.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/ParkMemberRightListView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#divList').html(res);
                    const mockData = {
                        list: res.d.List || [],
                        pageIndex,
                        pageSize: App.PageSize,
                        totalCount: res.d.TotalCount
                    }

                    // 表格模板
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'list-template',
                        data: mockData,
                    });

                    // 表格分页
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: mockData.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "listMP.getList({0})"
                    });

                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    var handle = function (placeholder) {

        $("#mobileBindTips").html("").hide();
        $("#plateNoBindTips").html("").hide();

        listMP.placeholder = placeholder;

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnDeduct").click(function () {
            // 检查车牌号，手机号
            var plateNo = $("#plateNoBind").val();
            var mobile = $("#mobileBind").val();
            if (mobile == undefined || mobile == "") {
                App.showTips('检查手机号，请重试!');
                return false;
            }
            if (plateNo == undefined || plateNo == "") {
                App.showTips('检查车牌号，请重试!');
                return false;
            } else {
                if (!isValidPlateNumber(plateNo)) {
                    App.showTips('不是合法的车牌号，请重试!!');
                    return false;
                }
            }
            
            deductMp(plateNo, mobile);
        });

    }

    var deductMp = function (plateNo, mobile) {

        $("#mobileBindTips").html("").hide();
        $("#plateNoBindTips").html("").hide();

        var rqData = {
            mallID: $("#mallID").val(),
            parkID: $("#parkID").val(),
            plateNo: plateNo,
            mobile: mobile
        };
        var pageContent = $('#divDeduct');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/DeductParkMemberRight"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('核销成功!');
                    getList();
                } else {
                    if (res.typeNum == 1) {
                        $("#mobileBindTips").html(res.err).show();
                    } else {
                        App.showTips('核销失败:' + res.err)
                    }
                }

            },
            error: function (res) {
                App.showTips('核销失败，请重试!');
            }
        });
    }

    var isValidPlateNumber = function (plateNumber) {
        const plateNumberRegex = /^[京津沪渝冀晋蒙辽吉黑苏浙皖闽赣鲁豫鄂湘粤桂琼川贵云藏陕甘青宁新使领A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳]{1}$/;
        return plateNumberRegex.test(plateNumber);
    }

    var gotoUserCenter = function (mallID, uid) {
        var href = '//user.mp' + listMP.placeholder + '.mallcoo.cn/Member/UserList?mallID=' + mallID + '&groupID=5&uid=' + uid;
        window.open(href);
    }

    var dateTime = function () {
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
            "startDate": moment().subtract('days', 29),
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
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "dateLimit": {
                days: 365
            }, //起止时间的最大间隔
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

    return {
        //main function to initiate the module
        placeholder: '-t',
        init: function (placeholder) {
            handle(placeholder);
            dateTime();
            getList();
            fixedTableColumn();
        },
        getList: getList,
        gotoUserCenter: gotoUserCenter
    };

}();