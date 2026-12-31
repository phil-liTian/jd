
var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/DisOrder/ListView";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var releaseRetry = function (dTradeID) {
        App.showConfirm({
            msg: "佣金发放失败，确认重试？", yesBtnShow: true, yesBtnText: "确定重试", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");
                
                var Data = {
                    dTradeID: dTradeID,
                    mallID: $("#MallID").val()
                }
                $.ajax({
                    type: "POST",
                    url: "/DisOrder/ReleaseRetry",
                    data: Data,
                    success: function (res) {
                        if (res) {
                            location.reload();
                        }
                    },
                    error: function (res) {
                    }
                });
            }, cancelBtnShow: true
        });
    }

    var handle = function () {
        $("#btnSearch").click(function () {
            getList();
        });
    }

    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
        },
        getList: getList,
        releaseRetry: releaseRetry
    };
}();