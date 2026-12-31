var list = function () {

    var getCondition = function () {
        var postData = {
            MallId: $("#mallID").val(),
            ExportTaskType: $("#sel_ExportTaskType").val(),
            ExportTaskStatus: $("#sel_ExportTaskState").val(),
            ExportStartTime: $("#startExportTime").val(),
            ExportEndTime: $("#endExportTime").val()

        };
        return postData;
    }

    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#startExportTime").val();
        var endDate = $("#endExportTime").val();
        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("导出结束时间必须大于导出开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    var getList = function (pageIndex) {
        if (!declareDTime()) {
            return;
        }
        var pageContent = $('#tbExportTaskList');
        App.blockUI(pageContent, false);
        var postData = getCondition();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = App.PageSize;
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Export/QueryExportTask"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m === 1 && res.d) {
                    var strHtml = doT.template($("#ExportTaskTemplate").html())(res.d.data);
                    $('#tbExportTaskList').html(strHtml);
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        className: "pagination",
                        totalPageCount: res.d.totalCount,
                        ajaxProviderFormat: "list.getList({0})"
                    });
                }
            },
            error: function (res) {

            }
        });
    }

    /* 初始化 */
    var handForm = function () {
        $("#btnSearch").click(function () {
            getList(1);
        });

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

        $("#btnSearch").click();
        //导出
        $(document).delegate("a[name=downLoad]", 'click', function () {
            var url = $(this).data("url");
            if (url.indexOf('download') != -1) {
                window.location.href = url;
            } else {
                window.location.href = mpGlobalUtils.createRequestPath("/Export/OssDownload?url=" + url); // TODO
            }
        });


    }

    return {
        init: function () {
            handForm();
        },
        getList: getList
    }
}();