var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            startTime: $("#StartTime").val() || "",
            endTime: $("#EndTime").val() || "",
            mobile: $("#Mobile").val() || "",
            status: $("#Status").val() || "",
            mallID: $("#MallID").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/GHHL/MemberTypeUpListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var form = $("#formList");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });
        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        $("#btnSearch").click(function () {
            getList();
        });
    }

    //var deleteConfig = function (id) {
    //    var message = "确认要删除该配置信息吗？";
    //    if (confirm(message)) {
    //        App.blockUI(pageContent, false);
    //        $.ajax({
    //            url: "/MallExtentionConfig/DeleteConfig",
    //            data: { ID: id },
    //            type: "POST",
    //            success: function (result) {
    //                if (result && result.success) {
    //                    getList();
    //                }
    //                else {
    //                    App.showTips(result.message);
    //                }
    //            },
    //            error: function () {
    //                App.unblockUI(pageContent);
    //                App.showTips('操作失败，请重试！');
    //            }
    //        });
    //    }
    //}

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList
        //deleteConfig: deleteConfig
    };
}();