var PlateNoManage = function () {
    //执行解绑操作
    var changeStatus = function (id, reason) {
        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
            reason: reason
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/UnBindPlateNo"),
            success: function (res) {
                if (res && res.m === 1) {
                    getPlateNoList();
                } else {
                    App.showTips('解绑失败:' + res.e)
                }

            },
            error: function (res) {
                App.showTips('解绑失败，请重试!');
            }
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
    var getPlateNoList = function (pageIndex) {

        var pageContent = $('#divList');


        var startTime = null;
        var endTime = null;
        if ($("#TimeRange").val().split('~').length > 1) {
            startTime = $("#TimeRange").val().split('~')[0];
            endTime = $("#TimeRange").val().split('~')[1];
        }
        // 判断
        if (validateParameters(startTime, endTime, $("#plateNo").val(), $("#mobile").val())) {
            alert("车牌号，手机号与时间必须选填一个");
            return;
        }

        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            plateNo: $.trim($("#plateNo").val()),
            mobile: $.trim($("#mobile").val()),
            cardNo: $.trim($("#cardNo").val()),
            IsDel: $.trim($("#IsDel").val()),
            startTime: startTime,
            endTime: endTime,
            jsFunc: "PlateNoManage.getPlateNoList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/PlateNoListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    // 渲染页面
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            hasPlateNoManagePermission: window.checkPermission(['PlateNoManage']),
                            plateNoList: res.d.PlateNoList || [],
                        },
                    });
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "PlateNoManage.getPlateNoList({0})"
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

    var handle = function () {
        $("#btnSearch").click(function () {
            getPlateNoList();
        });
        
        $("#btn_delate").click(function () {
            $("#bindid").val(0);
            $("#reason").val("");
            $("#plateNoModel").html('');
            $('#unbindModal').modal('hide');
        });

        $("#btn_submit").click(function () {

            changeStatus($("#bindid").val(), $("#reason").val())

            $('#unbindModal').modal('hide');
        });

    }

    var setModal = function (id, reason,plateno) {
        $("#bindid").val(id);
        $("#reason").val(reason);
        $("#plateNoModel").html(plateno);
        $('#unbindModal').modal();
    }

    var getReason = function (reason, updator) {
        $("#reasonModel").html(reason);
        $("#updator").html(updator);
        $('#reasonModal').modal();
    }

    var gotoUserCenter = function (mallID, uid) {
        var href = Menu.$SiteDomain_MP_USER + 'Member/UserList?mallID=' + mallID + '&groupID=5&uid=' + uid;
        window.open(href);
    }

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

    return {
        //main function to initiate the module
        placeholder: '-t',
        init: function () {
            dateTime();
            handle();
            getPlateNoList();
            fixedTableColumn();
            window.changeStatus = changeStatus;
            window.setModal = setModal;
            window.getReason = getReason;
            window.gotoUserCenter = gotoUserCenter;
        },

        getPlateNoList: getPlateNoList,
        //,showModal: showModal
    };

}();