var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val(),
            appMallID: $("#AppMallID").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/WeixinShareApp/ListView?groupID=" + App.getQueryStringByName('groupID'),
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
                App.showTips('操作失败，请重试！');
            }
        });
    }


    //执行启用操作
    var changeEnabledStatus = function (id, appMallID) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click", function () {
            changeStatus(id, appMallID, 1);
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (id, appMallID) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").one("click", function () {
            changeStatus(id, appMallID, 0);
        });
    }

    //执行删除操作
    var deleteOne = function (id, appMallID) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").click(function () {
            changeStatus(id, appMallID, -1);
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, appMallID, status) {

        var rqData = {
            id: id,
            appMallID: appMallID,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/WeixinShareApp/ChangeStatus",
            success: function (res) {
                getList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handleList = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });


        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

    }

    return {
        init: function () {
            handleList();
            getList();
            window.changeStatus = changeStatus;
        },

        getList: getList,
        deleteOne: deleteOne,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus
    };

}();