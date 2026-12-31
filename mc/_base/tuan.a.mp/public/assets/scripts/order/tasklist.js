var List = function () {

    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#startExportTime").val();
        //var startTime = inputmaskHMS($("#startExportTime_HH").val());
        var endDate = $("#endExportTime").val();
       // var endTime = inputmaskHMS($("#endExportTime_HH").val());

        //if (startDate == "" && startTime != "00:00:00") {
        //    $("#divMsg").html("选择导出开始时间前请先选择导出开始日期");
        //    $("#divTipsForm").modal('show');
        //    return false;
        //}

        //if (endDate == "" && endTime != "00:00:00") {
        //    $("#divMsg").html("选择导出结束时间前请先选择导出结束日期");
        //    $("#divTipsForm").modal('show');
        //    return false;
        //}

        if (endDate!=""&&startDate > endDate) {
            $("#divMsg").html("创建结束时间必须大于导出开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    //查询
    var getlist = function (pageIndex) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                searchModel: {
                    MallID: $("#mallID").val(),
                    Type: $("#sel_ExportTaskType").val(),
                    Status: $("#sel_ExportTaskState").val(),
                    StartExportTime: $("#startExportTime").val(),//== "" ? "" : $("#startExportTime").val() + " " + $("#startExportTime_HH").val(),
                    EndExportTime: $("#endExportTime").val(),// == "" ? "" : $("#endExportTime").val() + " " + $("#endExportTime_HH").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                url: "/api/tuan/Order/TaskListView",
                contentType: "application/json; charset=UTF-8",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        // 使用doT模板渲染数据
                        if (typeof res === 'object' && res.d && res.d.data) {
                            // var strHtml = doT.template($("#TaskListTemplate").html())(res.d);
                            var strHtml = nunjucks.renderString($("#TaskListTemplate").html(), res.d);
                            
                            $('#tbTaskList').html(strHtml);
                            
                            // 初始化分页控件
                            $("#pageContainer").mcPager({
                                pageIndex: postData.pageIndex,
                                pageSize: postData.pageSize,
                                className: "pagination",
                                totalPageCount: res.d.totalCount,
                                ajaxProviderFormat: "List.getlist({0})"
                            });
                        } else if (typeof res === 'string') {
                            // 兼容旧格式，直接显示HTML
                            $('#divList').html(res);
                        }
                    } else {
                        $('#divList').html("暂无数据");
                    }
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        }
    }

    var handForm = function () {

        $(".startForm_Date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn',
        });

        $(".endForm_Date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn',
        });

        //查询
        $("#btnSearch").click(function () {
            getlist();
        });
        //导出
        $(document).delegate("a[name=downLoad]", 'click', function () {
            var url = $(this).data("url");
            if (url.indexOf('download') != -1) {
                window.location.href = url;
            } else {
                window.location.href = "/api/tuan/Order/OssDownload?mallID=" + Tools.GetParam("mallid") +"&url=" + url;
            }
        });

        getlist();
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }
}();