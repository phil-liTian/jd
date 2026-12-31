var ParkList = function () {

    //获取分页列表
    var getParkList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            status: $("#status").val(),
            keyword: $("#keyword").val(),
            jsFunc: "ParkList.getParkList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Park/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Park/ChangeParkStatus"),
            success: function (res) {
                getParkList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handle = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getParkList();
            }
        });

        $("#btnSearch").click(function () {
            getParkList();
        });

        $("#divList").on("click", "#selectAll", function () {
            $("input[name='IdsCheckbox']").each(function () {
                $(this).prop("checked", true);
            });
        });

        $(".batchedit").click(function () {
            var ids = [];
            $("input[name='IdsCheckbox']:checked").each(function () {
                ids.push($(this).val());
            });
            if (ids.length < 1) {
                alert('请先选择车场');

                return false;
            }
            var param = window.location.search;
            window.location.href = mpGlobalUtils.createPageRoutePath("/Park/ParkFeeEdit" + param + "&ids=" + ids.join(','));
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getParkList();
            window.changeStatus = changeStatus;
            fixedTableColumn();
        },

        getParkList: getParkList,
        //,showModal: showModal
    };

}();