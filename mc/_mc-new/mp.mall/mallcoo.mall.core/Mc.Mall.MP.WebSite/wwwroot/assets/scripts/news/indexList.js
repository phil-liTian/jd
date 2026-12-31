
var IndexList = function () {

    var handleForm = function () {
        $(".page-sidebar-menu").hide();//左侧菜单栏隐藏
    }
    //加载数据
    var searchData = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: Tools.GetParam("mallID"),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/News/IndexListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("");
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.err, 2500);
            }
        });
    }
    return {
        init: function () {
            handleForm();
            searchData();//加载数据
            window.searchData = searchData;
        },
    };
}();



