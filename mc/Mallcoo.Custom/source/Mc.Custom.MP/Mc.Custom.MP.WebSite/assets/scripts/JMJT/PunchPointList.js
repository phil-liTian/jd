var List = function () {
    let delId = 0;
    var handleForm = function () {
        $("#btnConfirm").click(function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            let rqData = {
                id: delId
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/JMJT/DeleteClockInPalce",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        delId = 0;
                        App.showTips('删除成功！', 1500, function () {
                            if (res.success) {
                                searchData();
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        });

    }
    var Delete = function (id) {
        delId = id
        $("#divConfirm").modal('show');
    }

    return {
        init: function () {
            handleForm();
        },
        Delete: Delete
    };
}();