var List = function () {
    var form = $('#formList');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "groupId=" + $("#groupId").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallGroup/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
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
    var handleForm = function () {
        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData();
                return false;
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }
    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        }
    };
}();