var List = function () {

    var pageContent = $('#divList');

    var GetRecordList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.GetRecordList",
            mallId: $("#MallID").val(),
        };
        if ($("#UID").val()) {
            postData.uid = $("#UID").val();
        }
        if ($("#CarNo").val()) {
            postData.carNo = $("#CarNo").val();
        }
        if ($("#State").val()) {
            postData.state = $("#State").val();
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/GHHL/UpdownListView",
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

    var handleForm = function () {

        $("#btnSearch").click(function () {
            GetRecordList();
        });

    }
    //导出
    var ShowExport = function () {

        var rqData = "";
        var formJson = $('#formList').serializeObject();
        $.each(formJson, function (i, v) {
            rqData += i + "=" + v + "&";
        });
        rqData += Math.random();
        location.href = "/GHHL/ExporUpdownLockRecordData?" + rqData;

    }

    return {
        init: function () {
            handleForm();
            GetRecordList();
        },
        GetRecordList: GetRecordList,
        ShowExport: ShowExport,

    };
}();