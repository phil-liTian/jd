var Exportlist = function () {
    var formName = $("#formName");
    //获取分页列表
    var getExportTaskList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            exportStatus: $("#Status").val(),
            jsFunc: "getExportTaskList",
            id: $("#id").val(),
            customName: $("#Name").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/OrderExport/ExportTaskListView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#divList').html(res);
                    var _data = {
                        list: res.d.ExportTaskList,
                        totalCount: res.d.TotalCount,
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: _data,
                    });

                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: _data.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "Exportlist.getExportTaskList({0})"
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

    //执行下载操作
    var downloadAction = function (id) {
        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/OrderExport/DownloadAction"),
            success: function (res) {
                if (res != null) {
                    if (res?.e == 'success') {
                        if (res.url.indexOf('download') != -1) {
                            window.location.href = res.url;
                        } else {
                            window.location.href = mpGlobalUtils.createPageRoutePath("OssDownload?url=" + res.url);
                        }
                    } else {
                        App.showTips(res.err);
                    }
                }
                else {
                    App.showTips('获取下载链接失败，请重试!');
                }
            },
            error: function (res) {
               App.showTips('获取下载链接失败，请重试!');
           }
        });
    }
    //重试按钮
    var retryAction = function (id) {
        var postData = {
            id: id,
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/OrderExport/RetryAction"),
            success: function (res) {
                if (res != null && res != "") {
                    if (res?.e == 'success') {
                        getExportTaskList();
                    }
                }
            },
            error: function (res) {
                App.showTips('重试异常:' + res.err);
            }
        });
    }

    var updateName = function (id, name) {
        $("#UpdateName").val(name)
        $("#divShowName").modal("show");

        $("#btnUpdateName").unbind("click").bind("click", function () {
            doUpdateName(id);
        });
    }

    //编辑自定义名称
    var doUpdateName = function (id) {
        if (formName.validate().form()) {

            var postData = {
                mallID: $("#mallID").val(),
                id: id,
                name: $("#UpdateName").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/OrderExport/UpdateName"),
                success: function (res) {
                    if (res != null && res != "") {
                        if (res?.e == 'success') {
                            App.showTips(res?.e == 'success' ? "自定义名称修改成功！" : res.err);
                            getExportTaskList();
                            $("#divShowName").modal("hide");
                        } else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    var handleExportTask = function () {

        var error = $('.alert-danger', formName);
        var success = $('.alert-success', formName);

        formName.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    required: true
                }
            },

            messages: {
                Rank: {
                    required: "请输入自定义名称"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });
    }

    $("#btnSearch").click(function () {
        getExportTaskList();
    });

    return {
        //main function to initiate the module
        init: function () {
            getExportTaskList();
            handleExportTask();
        },
        getExportTaskList: getExportTaskList,
        downloadAction: downloadAction,
        updateName: updateName,
        retryAction: retryAction
    };

}();