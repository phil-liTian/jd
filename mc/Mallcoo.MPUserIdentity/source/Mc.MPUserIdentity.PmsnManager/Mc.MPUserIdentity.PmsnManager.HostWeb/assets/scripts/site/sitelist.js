var SiteList = function () {

    //搜索所有
    var searchData = function ()
    {
        var pageIndex = pageIndex || 1;

        var rqData = {
            keyword: $('#Name').val(),
            status: $("#status").val(),
            jsFunc: "searchData",
            pageIndex: pageIndex,
            pageSize: 10
        };

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Site/SiteListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {

                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //初始化
    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });
        searchData();
    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
        }
    };


}();