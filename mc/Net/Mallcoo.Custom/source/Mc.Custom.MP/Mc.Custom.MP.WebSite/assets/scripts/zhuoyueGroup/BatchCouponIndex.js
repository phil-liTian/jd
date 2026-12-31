var List = function () {

    var Initial = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
        $("#btnOk").click(function () {
            if ($("#btnOk").data("type") == "Create") {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                let postData = {
                    mallid: $("#MallID").val(),
                    count: $("#Count").val()
                }
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/zhuoyueGroup/CreateZhuoYueCoupon",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips(res.err);
                        GetList()
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                    }
                });
            } else if ($("#btnOk").data("type") == "exportexcel") {
                window.open(`/zhuoyueGroup/ZhuoyueCoupondownload?MallID=${$("#MallID").val()}&CouponNo=${$("#CouponNo").val()}&status=${$("#status").val()}&count=${$("#Count").val()}`)
            }
            $('#NumDialog').modal('hide');
        })
    };

    var GetList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();

        App.blockUI(pageContent, false);

        postData.jsFunc = "List.GetList";
        postData.pageIndex = (pageIndex === null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;
         
        $.ajax({
            type: "POST",
            data: postData,
            url: "/zhuoyueGroup/ZhuoyueCouponListView",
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
    };


    var ShowNumDialog = function (type) {
        $("#btnOk").data("type", type)
        $("#Count").val("");
        $('#NumDialog').modal('show');
    }
    var unLock = function () {

        $.ajax({
            type: "POST",
            url: "/zhuoyueGroup/unLock",
            success: function (res) {
                App.showTips(res.err);
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }
    return {
        init: function () {
            Initial();
            GetList();
        },
        GetList: GetList,
        ShowNumDialog: ShowNumDialog,
        unLock: unLock
    };
}();