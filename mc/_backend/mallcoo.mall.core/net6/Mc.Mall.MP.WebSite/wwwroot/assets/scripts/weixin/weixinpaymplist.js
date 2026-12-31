var List = function () {
    /*排序相关*/
    var sortField = "";
    var sortDirection = "";

    return{
        init: function () {
            handle();

            getList();
        },
        showDiv: showDiv,
        add: add,
    };

    function handle() {
        $("#btnSearch").click(function () {
            getList();
        });
    }

    function showDiv() {
        $('#divShow').modal('show');
    }

    //授权
    function add() {
        $('#divShow').modal('hide');
        $.ajax({
            type: "POST",
            //data: "",
            url: "/Weixin/AddPayEmpower",
            success: function (res) {

                if (res != null && res != "") {
                    if (res.success) {

                        window.open(res.url);
                    } else {
                        App.showTips(res.err);
                    }
                } else {
                    App.showTips('跳转授权页失败!');
                }
            },
            error: function (res) {
            }
        });
    }

    //获取分页列表
    function getList(pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            appID: $("#AppID").val(),
            Status: $("#Status").val(),
            sf: sortField,
            sd: sortDirection,
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Weixin/WeixinPayMPListView",
            success: function (res) {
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
    };
}();