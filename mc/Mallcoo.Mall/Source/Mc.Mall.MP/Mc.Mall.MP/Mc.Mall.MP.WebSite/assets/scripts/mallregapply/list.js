var List = function () {

    //获取分页列表
    var getMallApplyList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            applystate: $("#ApplyState").val(),
            mallname: $("#MallName").val(),
            mallcity: $("#MallCity").val(),
            begintime: $("#BeginTime").val(),
            endtime: $("#EndTime").val(),
            jsFunc: "List.getMallApplyList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallRegApply/ListView",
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
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    //删除
    var deletePromotion = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").click(function () {
            doDeletePromotion(id);
        });
    }

    //执行删除操作
    var doDeletePromotion = function (id) {

        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Promotion/DeletePromotion",
            success: function (res) {
                App.showTips(res.success ? "删除成功！" : res.err);
                getMallApplyList();
            },
            error: function (res) {
                App.showTips('删除失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handlePromotion = function () {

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
                getMallApplyList();
            }
        });

        $("#btnSearch").click(function () {
            getMallApplyList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            getMallApplyList();
            handlePromotion();

            window.getMallApplyList = getMallApplyList;
        },
        getMallApplyList: getMallApplyList,
        deletePromotion: deletePromotion,
    };

}();