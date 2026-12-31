var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "ActivityName=" + $('#ActivityName').val().trim();
        rqData += "&status=" + $('#status').val().trim();
        rqData += "&begin=" + $('#begin').val();
        rqData += "&end=" + $('#end').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CustomTask/CustomTaskList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var handleForm = function () {

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

    }

    var DelRow = function (id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {  "id": id },
            url: "/CustomTask/DelTaskActivity?id=" + id+"groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("删除成功", 500, function () {
                        searchData()
                    });
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

    }
    var changeStatus = function (status, id) {
        if (status == 0) {
            status = 1
        } else {
            status=0
        }
        var msg = status == 1 ? "确定启用吗?" : "确定禁用吗?";
        if (confirm(msg)) {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { "status": status, "id": id },
                url: "/CustomTask/PublishCustomTaskActivity?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        searchData()
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }


    var CopyUrl = function (then) {
        $(then).children("span").addClass("hide")
        $(then).children("input").attr("type", "text");
        $(then).children("input")[0].select();
        document.execCommand("Copy");
    }
    var reduction = function (then) {
        var _this = $(then).parent("a")
        _this.children("input").attr("type", "hidden");
        _this.children("span").removeClass("hide");

    }
     
    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData:searchData,
        DelRow: DelRow,
        changeStatus: changeStatus,
        CopyUrl: CopyUrl,
        reduction: reduction
    };
}();