var List = function () {

    var pageContent = $('#divList');

    var GetLongList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.GetLongList",
            startTime: $("#ShowTimeStart").val() || "",
            endTime: $("#ShowTimeEnd").val() || "",
            Title: $("#Title").val() || "",
            ShopName: $("#ShopName").val() || "",
            mallID: $("#MallID").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/GHHL/LongListView",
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

    var form = $("#formSearch");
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
            GetLongList();
        });

    }

    var DeleteRow = function (id) {
        var message = "确认要删除该条信息吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/GHHL/DeleteRow",
                data: { MallID:$("#MallID").val(),
                    ID: id 
                },
                type: "POST",
                success: function (result) {
                    if (result && result.success) {
                        GetLongList();
                    }
                    else {
                        App.showTips(result.message);
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    return {
        init: function () {
            handleForm();
            GetLongList();
        },
        GetLongList: GetLongList,
        DeleteRow: DeleteRow
    };
}();