var List = function () {

    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&bonusAction=" + $("#BonusAction").val();
        rqData += "&expTimeStart=" + $("#ExpTimeStart").val();
        rqData += "&expTimeEnd=" + $("#ExpTimeEnd").val();
        rqData += "&cardConfig=" + $("#cardConfig").val();
        rqData += "&status=" + $("#Status").val();
        rqData += "&id=" + $("#id").val().trim();
        rqData += "&status=" + $("#Status").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Member/ActiveBonusRuleListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    //删除明细
    var changeDeleteStatus = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Member/ChangeDeleteStatus?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.showTips(res.success ? "删除成功！" : res.err);
                    searchData();
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        }));
    }

    //执行启用操作
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Member/ChangeEnabledStatus?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.showTips(res.success ? "启用成功！" : res.err);
                    searchData();
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        }));
    }

    //执行禁用操作
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Member/ChangeDisabledStatus?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.showTips(res.success ? "禁用成功！" : res.err);
                    searchData();
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        }));
    }


    var handleEdit = function () {
        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn',
        });

    }

    $('#btnSearch').click(function () {
        searchData();
    });

    return {
        //main function to initiate the module
        init: function () {
            handleEdit();
            window.searchData = searchData;
            window.changeDeleteStatus = changeDeleteStatus;
            window.changeDisabledStatus = changeDisabledStatus;
            window.changeEnabledStatus = changeEnabledStatus;
            searchData();
        }
    };

}();
