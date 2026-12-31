var List = function () {
    var apiBase = window.bzLogApiBase || '/api/mp';
    var logNew = "";
    var logOld = "";
    var i = 0;

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val() || Tools.GetParam("mallID") || 0,
            tableName: Tools.GetParam("tableName") == null ? "" : Tools.GetParam("tableName"),
            bzRefId: Tools.GetParam("bzRefID") == null ? "" : Tools.GetParam("bzRefID"),
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val(),
            operator: $("#Operator").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(postData),
            dataType: "json",
            url: apiBase + "/bzLog/logList",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.m === 1 && res.d) {
                    var html = nunjucks.renderString($('#BzLogLogListTemplate').html(), res.d);
                    if (html != null && html != "") {
                        $('#divList').html(html);
                    } else {
                        $('#divList').html("暂无数据");
                    }

                    //分页控件
                    if (res.d && res.d.data) {
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.getList({0})"
                        });
                    }
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#divList').html("获取列表异常");
            }
        });
    };

    //初始时间控件
    var loadTime = function (d, options) {
        if (options == null || options == undefined) {
            $(d).daterangepicker({
                "timePicker": true,
                "singleDatePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date()
            });
            $(d).on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
        } else {
            var rangeInited = false;
            var onApply = function (start, end) {
                var startStr = start.format('YYYY-MM-DD HH:mm:ss');
                var endStr = end.format('YYYY-MM-DD HH:mm:ss');
                $(d).val(startStr + ' ~ ' + endStr);
                $(options.startTime).val(startStr);
                $(options.endTime).val(endStr);
                if (rangeInited) {
                    getList();
                }
                rangeInited = true;
            };
            $(d).daterangepicker({
                "ranges": {
                    '今天': [moment().startOf('day'), moment().endOf('day')],
                    '昨天': [moment().subtract(1, 'days').startOf('day'), moment().subtract(1, 'days').endOf('day')],
                    '前7天': [moment().subtract(7, 'days').startOf('day'), moment().endOf('day')],
                    '前30天': [moment().subtract(30, 'days').startOf('day'), moment().endOf('day')],
                    '这个月': [moment().startOf('month'), moment().endOf('month')]
                },
                "timePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "direction": "ltr timeBtnRight",
                    "customRangeLabel": "自定义",
                    "separator": "~",
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": moment().add(-7, 'days'),
                "endDate": moment()
            }, onApply);
            $(d).on('apply.daterangepicker', function (ev, picker) {
                onApply(picker.startDate, picker.endDate);
            });
            $(d).on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
                $(options.startTime).val('');
                $(options.endTime).val('');
            });
        }
    };

    var isJSON = function (str) {
        if (typeof str == 'string') {
            try {
                JSON.parse(str);
                return true;
            } catch (e) {
                return false;
            }
        }
        return false;
    };

    //格式化展示：能解析为 JSON 则美化输出，否则按原文本返回
    var formatJSON = function (str) {
        if (!str) return "";
        if (isJSON(str)) {
            return JSON.stringify(JSON.parse(str), null, 2);
        }
        return str;
    };

    //取日志展示内容：优先 content，为空则回退 jsonDoc
    var getContent = function (log) {
        if (!log) return "";
        return (log.content && log.content !== "") ? log.content : (log.jsonDoc || "");
    };

    //日志对比
    var compare = function (params) {
        //无参数时：读取选中的两条 checkbox 进行对比
        if (!params) {
            var sels = $('input[name="SId"]:checked');
            if (sels.length != 2) {
                alert("请选择两条数据进行对比");
                return;
            }
            $('.bs-example-modal-lg').modal('show');
            params = {
                firstId: sels[0].value,
                secondId: sels[1].value,
                queryType: 1
            };
        } else {
            //行内"操作明细"按钮：与临近上一条对比
            params.queryType = 2;
        }

        $("#mallName").text("");
        $("#bzTypeName").text("");
        $("#bzRefID").text("");
        $("#operatorID").text("");
        $("#operator").text("");
        $("#operatorTime").text("");
        $('#content_a').text("暂无数据");
        $('#title_a').text("暂无数据");
        $('#content_b').text("暂无数据");
        $('#title_b').text("暂无数据");
        $("#compare_result").text("暂无数据");

        $.ajax({
            type: "GET",
            data: params,
            url: apiBase + "/bzLog/compareDetails",
            success: function (res) {
                if (res && res.m === 1 && res.d && res.d.bzLogs) {
                    logNew = res.d.bzLogs[0];
                    logOld = res.d.bzLogs[1];
                    if (logNew != null) {
                        var contentNew = getContent(logNew);
                        $('#content_a').text(formatJSON(contentNew));
                        $('#title_a').text("[新]" + (logNew.strOperaTime || ""));
                        $("#mallName").text(logNew.mallId);
                        $("#bzTypeName").text(logNew.bzTypeName);
                        $("#bzRefID").text(logNew.bzRefId);
                        $("#operatorID").text(logNew.operatorId);
                        $("#operator").text(logNew.operator);
                        $("#operatorTime").text(logNew.strOperaTime);
                    }
                    if (logOld != null) {
                        var contentOld = getContent(logOld);
                        $('#content_b').text(formatJSON(contentOld));
                        $('#title_b').text("[旧]" + (logOld.strOperaTime || ""));
                    }
                    if (logNew != null && logOld != null) {
                        changed($("#compare_result")[0], formatJSON(getContent(logNew)), formatJSON(getContent(logOld)));
                    }
                }
            },
            error: function (res) {
                alert("获取对比数据异常");
            }
        });
    };

    //切换视图（Content / JsonDoc）
    var switchView = function () {
        i++;
        if (i % 2 != 0) {
            //JsonDoc 视图
            if (logNew != null && logNew != "") {
                $('#title_a').text("[新]" + (logNew.strOperaTime || ""));
                $('#content_a').text(formatJSON(logNew.jsonDoc || ""));
            } else {
                $('#title_a').text("暂无数据");
                $('#content_a').text("暂无数据");
            }
            if (logOld != null && logOld != "") {
                $('#title_b').text("[旧]" + (logOld.strOperaTime || ""));
                $('#content_b').text(formatJSON(logOld.jsonDoc || ""));
            } else {
                $('#title_b').text("暂无数据");
                $('#content_b').text("暂无数据");
            }
            if (logNew != null && logOld != null) {
                changed($("#compare_result")[0], formatJSON(logNew.jsonDoc || ""), formatJSON(logOld.jsonDoc || ""));
            } else {
                $("#compare_result").text("暂无数据");
            }
        } else {
            //Content 视图
            if (logNew != null && logNew != "") {
                $('#title_a').text("[新]" + (logNew.strOperaTime || ""));
                $('#content_a').text(formatJSON(getContent(logNew)));
            } else {
                $('#title_a').text("暂无数据");
                $('#content_a').text("暂无数据");
            }
            if (logOld != null && logOld != "") {
                $('#title_b').text("[旧]" + (logOld.strOperaTime || ""));
                $('#content_b').text(formatJSON(getContent(logOld)));
            } else {
                $('#title_b').text("暂无数据");
                $('#content_b').text("暂无数据");
            }
            if (logNew != null && logOld != null) {
                changed($("#compare_result")[0], formatJSON(getContent(logNew)), formatJSON(getContent(logOld)));
            } else {
                $("#compare_result").text("暂无数据");
            }
        }
    };

    var handleEdit = function () {
        //初始化时间区间选择器，默认前7天
        var startDateTime = moment().add(-7, 'days').format('YYYY-MM-DD HH:mm:ss');
        var endDateTime = moment().format('YYYY-MM-DD HH:mm:ss');
        $("#StartTime").val(startDateTime);
        $("#EndTime").val(endDateTime);
        $("#txt_ActivityTime").val(startDateTime + ' ~ ' + endDateTime);

        loadTime($("#txt_ActivityTime"), { startTime: $("#StartTime"), endTime: $("#EndTime") });

        $("#btnSearch").click(function () {
            getList();
        });
        $("#switchView").click(function () {
            switchView();
        });

        //tab 切换
        $('.nav-tabs a').click(function (e) {
            e.preventDefault();
            $(this).tab('show');
        });

        $('[data-toggle="tooltip"]').tooltip();
    };

    //解决form表单中只有一个input时按回车自动提交的问题
    document.onkeypress = function () {
        if (event.keyCode === 13) {
            getList();
            return false;
        }
        return true;
    };

    return {
        init: function () {
            // mallID / groupID 从 URL 查询参数获取，拿不到则不展示
            var mallId = Tools.GetParam("mallID");
            var groupId = Tools.GetParam("groupID");
            if (!mallId || !groupId) {
                $('#divList').html('<div style="text-align:center;padding:20px;">缺少 mallID 或 groupID 参数</div>');
                return;
            }
            $("#mallID").val(mallId);
            $("#groupID").val(groupId);

            handleEdit();
            getList();
        },
        getList: getList,
        compare: compare
    };
}();
