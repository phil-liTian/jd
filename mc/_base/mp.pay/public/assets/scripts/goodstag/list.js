var List = function () {

    var _currentPageIndex = 0;
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        _currentPageIndex = pageIndex;
        var postData = {
            model: {
                GoodsTag: $("#txt_goodstag").val(),
                Name: $("#txt_name").val(),
                Status: $("#selStatus").val(),
                BeginTime: $("#beginTime").val(),
                EndTime: $("#endTime").val(),
            },
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/GoodsTag/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "" && res.m === 1) {
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            goodsTagList: res.d.GoodsTagList,
                            GoodsTagEdit: window.checkPermission ? window.checkPermission(['GoodsTagEdit']) : false
                        }
                    });

                    $("#pager").mcPager({
                        pageIndex: pageIndex || 1,
                        pageSize: res.d.PageSize || 10,
                        totalPageCount: res.d.TotalCount || 0,
                        className: 'pagination',
                        ajaxProviderFormat: 'List.getlist({0})'
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });

    }




    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        var text = "";
        if (status == 2) {
            text = "确定要删除该GoodsTag？"
        }
        else if (status == 1) {
            text = "确定要上线该GoodsTag？";
        }
        else {
            text = "确定要下线该GoodsTag？";
        }

        if (confirm(text)) {
            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/GoodsTag/ChangeStatus"),
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.d.success) {
                            getlist(_currentPageIndex);
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('状态修改失败，请重试!');
                }
            });
        }
    }

    var timer = {
        initTimer: function (inputId, startName, endName, isNeedClear, cancelLabel) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            cancelLabel = cancelLabel || "清除";

            var initStartDate = new Date().dateAdd("d", -6);
            var initEndDate = new Date().dateAdd("d", 1);
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": cancelLabel,
                    "format": "YYYY-MM-DD HH:mm:ss",
                },
                "startDate": initStartDate,
                "endDate": initEndDate
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(end.format('YYYY-MM-DD HH:mm:ss'));
                $("#" + inputId).val(start.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + start.format('YYYY-MM-DD HH:mm:ss'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                if (isNeedClear) {
                    $("#" + inputId).val('');
                    $("input[name=" + startName + "]").val('');
                    $("input[name=" + endName + "]").val('');
                }
                else {
                    $("input[name=" + startName + "]").val(initStartDate.Format('yyyy-MM-dd hh:mm:ss'));
                    $("input[name=" + endName + "]").val(initEndDate.Format('yyyy-MM-dd hh:mm:ss'));
                    $("#" + inputId).val(initStartDate.Format('yyyy-MM-dd hh:mm:ss') + " 至 " + initEndDate.Format('yyyy-MM-dd hh:mm:ss'));
                }
            });
        }
    }


    var handForm = function () {

        timer.initTimer("time", "beginTime", "endTime", true, "清除");
        //搜索按键点击事件
        $("#btnAdd").click(function () {
            location.href = mpGlobalUtils.createPageRoutePath("/GoodsTag/Add");
        });

        $("#btnSearch").click(function () {
            getlist();
        });
    }

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist,
        changeStatus: changeStatus
    }
}()