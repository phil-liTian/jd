var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var appTypes = [];
        $("#cbAppTypes input:checkbox:checked").each(function () {
            appTypes.push($(this).val());
        });

        var postData = {
            mallId: $("#tMallID").val(),
            isvAccount: $("#ISVAccount").val(),
            status: $("#Status").val(),
            keyword: $("#Keyword").val(),
            appTypes: appTypes,
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/AliAppAuth/ListView?groupID=" + App.getQueryStringByName('groupID'),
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
            }
        });
    }

    //执行启用操作
    var changeEnabledStatus = function (id, authAppID) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click", function () {
            changeStatus(id, authAppID, 1);
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (id, authAppID) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").one("click", function () {
            changeStatus(id, authAppID, 0);
        });
    }

    //执行删除操作
    var deleteOne = function (id, authAppID) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").click(function () {
            changeStatus(id, authAppID, -1);
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, authAppID, status) {

        var rqData = {
            id: id,
            authAppID: authAppID,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/AliAppAuth/ChangeStatus",
            success: function (res) {
                getList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    // 弹窗显示支付宝商圈授权地址
    var showAlipayAppAuthorizationUrl = function () {
        $('#divAlipayAppAuthorizationUrlConfirm').modal('show');
    }

    // 弹窗显示支付宝商圈授权地址2
    var showAlipayAppAuthorizationUrl2 = function () {
        $('#divAlipayAppAuthorizationUrlConfirm2').modal('show');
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
        changeEnabledStatus: changeEnabledStatus,
        showAlipayAppAuthorizationUrl: showAlipayAppAuthorizationUrl,
        showAlipayAppAuthorizationUrl2: showAlipayAppAuthorizationUrl2
    };
}();