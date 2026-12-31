var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "uid=" + $('#formInfo #UID').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&syncstate=" + $('#SyncState').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/AddMemberListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // $('#list').html(res);
                    const { Data, PageIndex, PageSize, TotalCount} = res.Data
                    const mockData = {
                        addmemberlist: Data,
                        totalCount: TotalCount,
                        pageSize: PageSize,
                        pageIndex: PageIndex,
                        hasEdit: window.checkPermission && window.checkPermission(['AddMemberEdit']),
                        DataSourceDict
                    }
                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: mockData
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex || mockData.pageIndex,
                        pageSize: mockData.pageSize || 10,
                        totalPageCount:mockData.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });

                }
                fixedTableColumn();
                $("#btnBatch").click(function () {
                    if (checkboxIsChecked()) {
                        $("#divUpdateStatus").modal("show");
                        var checkedList = $("table#addmembertable tbody tr td input[type='checkbox'][name='item']:checked");
                        var dataIdString = "";
                        for (var i = 0; i < checkedList.length; i++) {
                            if (i != 0) {
                                dataIdString += ",";
                            }
                            dataIdString += $(checkedList[i]).val();
                        }
                        if (dataIdString) {
                            $("#selID").val(dataIdString);
                        }

                    }
                })

                $("#btnBatchDelete").click(function () {
                    if (checkboxIsChecked()) {
                        $("#divConfirm").modal("show");
                        var checkedList = $("table#addmembertable tbody tr td input[type='checkbox'][name='item']:checked");
                        var dataIdString = "";
                        for (var i = 0; i < checkedList.length; i++) {
                            if (i != 0) {
                                dataIdString += ",";
                            }
                            dataIdString += $(checkedList[i]).val();
                        }
                        if (dataIdString) {
                            $("#selID").val(dataIdString);
                        }

                    }
                })
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });
    }

    //修改状态
    var showChangeStatus = function (id) {
        $("#selID").val(id);
        $("#divUpdateStatus").modal("show");
    }

    //删除明细
    var changeDeleteStatus = function (id) {
        $("#selID").val(id);
        $('#divConfirm').modal('show');
    }

    //checkbox全选
    var checkAll = function (obj) {
        $("table#addmembertable tbody tr td input[type='checkbox'][name='item']").prop('checked', $(obj).prop('checked'));

        $("table#addmembertable tbody tr td input[type='checkbox'][name='item']").click(function () {
            initCheckBoxAction(this);
        });
    }

    var initCheckBoxAction = function (checkbox) {
        var tbody = $(checkbox).parent().parent().parent();
        var size = $(tbody).find("tr td input[type='checkbox'][name='item']").size();
        var checkedSize = $(tbody).find("tr td input[type='checkbox'][name='item']:checked").size();
        var checkboxAll = $(tbody).parent().find("thead tr th input[type='checkbox'][name='all']");
        if (size == checkedSize) {
            $(checkboxAll).prop("checked", true);
        }
        else {
            $(checkboxAll).prop("checked", false);
        }
    }


    //验证是否勾选数据并取值
    var checkboxIsChecked = function () {
        var checkedList = $("table#addmembertable tbody tr td input[type='checkbox'][name='item']:checked");
        if (checkedList.length == 0) {
            $("#divNoDataTip").modal('show');
            return false;
        }
        return true;
    }

    //重新开卡
    function UpdateStatus(ids) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var rqData = {
            mallid:$("#Mall_ID").val(),
            ids: ids,
            //syncstate: $('#ChangeSyncState').val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/UpdateStatus"),
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.Message);
                    if (res.success) {
                        $("#divUpdateStatus").modal("hide");
                        searchData();
                    }
                }

            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }
    //修改状态--删除
    function UpdateStatus_Delete(ids) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var rqData = {
            mallid: $("#Mall_ID").val(),
            ids: ids,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/ChangeDeleteStatus_AddMem"),
            success: function (res) {
                App.showTips(res.success ? "删除成功！" : res.Message);
                searchData();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('删除失败，请重试!');
            }
        });
    }

    //处理表单
    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnPost").click(function () {
            //if ($("#ChangeSyncState").val()!="") {
            //    UpdateStatus($("#selID").val());
            //}
            UpdateStatus($("#selID").val());
        });

        $("#btnConfirm").click(function () {
            UpdateStatus_Delete($("#selID").val());
        });
    }


    return {
        init: function () {
            handleForm();
            searchData();
            // window.searchData = searchData;
            // window.showChangeStatus = showChangeStatus;
            // window.initCheckBoxAction = initCheckBoxAction;
            // window.checkAll = checkAll;
            // window.changeDeleteStatus = changeDeleteStatus;
        },
        searchData: searchData,
        showChangeStatus: showChangeStatus,
        initCheckBoxAction: initCheckBoxAction,
        checkAll: checkAll,
        changeDeleteStatus: changeDeleteStatus

    };
}();