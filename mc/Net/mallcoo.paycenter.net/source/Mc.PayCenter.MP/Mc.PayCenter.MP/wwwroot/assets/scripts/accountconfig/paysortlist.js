

var PaySortList = function () {
    var searchList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PaySort/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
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