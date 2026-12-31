var List = function () {
    function showUploadModal()
    {
        $("#divFileUploadModal").modal('show');
    }

    function getList() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Picks/IconListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    return {
        init: function () {
            getList();
        },
        showUploadModal: showUploadModal,
    };
}();