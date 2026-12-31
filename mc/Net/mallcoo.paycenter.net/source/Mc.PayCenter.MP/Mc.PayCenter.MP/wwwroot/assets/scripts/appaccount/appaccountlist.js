var AppAccountList = function () {
    var searchList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            id: isNaN(parseInt($("input[name='ID']").val())) ? 0 : parseInt($("input[name='ID']").val()),
            name: $("input[name='Name']").val(),
            jsFunc: "AppAccountList.searchList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/AppAccount/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                    fixedTableColumn('', '', 1);
                } else {
                    $('#divList').html("暂无数据");
                }

                
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var handleForm = function () {
        searchList();
    }

    return {
        init: function () {
            handleForm();
        },
        searchList: searchList
    }
}();