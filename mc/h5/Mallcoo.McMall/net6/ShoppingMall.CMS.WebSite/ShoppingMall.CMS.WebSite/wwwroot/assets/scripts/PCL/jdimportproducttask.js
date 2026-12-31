var JDImportProductTask = function () {
    var searchJDProductImpoartTask = function (PageNo) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        if (PageNo != null) {
            $("#PageNo").val(PageNo);
        }
        postData.PageNo = $("#PageNo").val();
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange("/JDImportProductTask/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                } else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    var importRetry = function (taskID) {
        App.showConfirm({
            msg: "我们会根据您上次选择的商品sku，重新导入（已经导入的SKU，将会进行更新）", yesBtnShow: true, yesBtnText: "确定重试", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");

             
                var Data = {
                    taskID: taskID
                }
                $.ajax({
                    type: "POST",
                    url: "/JDImportProductTask/ImportRetry",
                    data: Data,
                    success: function (res) {
                        if (res) {
                            location.reload();
                        }
                    },
                    error: function (res) {
                    }
                });
            }, cancelBtnShow: true
        });
    }

    //查看导入异常的sku
    var GetImportFailList = function(taskId) {
        $("#JDImportTaskId").val(taskId);

        var url = "/JDImportProductTask/GetJDImportTask";

        $.ajax({
            type: "POST",
            timeout: 2000,
            data: { taskID: taskId },
            url: url,
            success: function (res) {
                LoadImportTaskFailList(res.model);
            },
            error: function (res) {
                App.showTips("操作失败");
            }
        });
    }

    //Load
    function LoadImportTaskFailList(model) {

        $("#JDImportTaskList").html("");

        var html_Sec1 = '';

        //循环加载列表
        $(model.FailedSkuList).each(function (index, item) {

            var html_Sec = ' <tr><td style="text-align: center;width:128px;">' + item.SkuID + '</td><td>' + item.FailReason + '</td></tr>';

            $("#JDImportTaskList").append(html_Sec);
        });
    }

    var handleForm = function () {
        $("#btnSearch").click(function () {
            $("#PageNo").val("1");
            searchJDProductImpoartTask();
        });

        searchJDProductImpoartTask();

        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    };
    return {
        init: function () {
            handleForm();
            window.searchJDProductImpoartTask = searchJDProductImpoartTask;
            window.importRetry = importRetry;
            window.GetImportFailList = GetImportFailList;
        }
    };
}();