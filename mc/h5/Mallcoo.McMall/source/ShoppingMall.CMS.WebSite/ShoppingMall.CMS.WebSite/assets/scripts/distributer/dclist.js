
var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/Distributer/DCListView";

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

    var clearStartTime = function () {
        $("#SPayTime").val("");
    };

    var clearEndTime = function () {
        $("#EPayTime").val("");
    };

    var handle = function () {

        $('#SPayTime,#EPayTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }

    var unbind = function (id) {
        App.showConfirm({
            msg: "是否确定解绑？", yesBtnShow: true, yesBtnText: "确定解绑", yesBtnCallback: function () {
                $("#modal_tip").modal("hide");

                doUnbind(id);
            }, cancelBtnShow: true
        });
    }

    var doUnbind = function (id) {
        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };
        
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Distributer/DoUnbind"),
            success: function (res) {
                if (res.success) {
                    App.showTips("解绑成功！", 1500, function () {
                        getList(0);
                    });
                }
                else {
                    App.showTips('解绑失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
            window.unbind = unbind;
        },
        getList: getList,
        clearStartTime: clearStartTime,
        clearEndTime: clearEndTime,
        unbind: unbind
    };
}();