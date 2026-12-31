var List = function () {
    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            Title: $("#Title").val(),
            Provider: $("#Provider").val(),
            mallID: $("#MallID").val(),
            exportCodeStatus: $("#IsExport").val() || null,
            //StartTime: $("#StartTime").val(),
            //EndTime: $("#EndTime").val(),
            sortBy: sortBy,
            sortDirection: sortDirection
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Redeem/RedeemCode/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var sortBy = "";
    var sortDirection = "";
    var SortBy = function (target, type) {
        sortDirection = target.className;
        // 清除其余排序
        $("#headTitle th[class^='sorting']").removeClass().addClass("sorting");
        // type 1:积分 2：库存 3：权重
        sortBy = type;
        if (sortDirection == "sorting" || sortDirection == "sorting_asc") {
            target.className = "sorting_desc";
            sortDirection = "desc";
        }
        else if (sortDirection == "sorting_desc") {
            target.className = "sorting_asc";
            sortDirection = "asc";
        }
        getList();
    }

    var handleForm = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    var Export = function (mallid,id)
    {
        var message = "确认导出兑换码吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Redeem/RedeemCode/Export",
                data: { MallID: mallid, ID: id },
                type: "POST",
                success: function (result) {
                    if (result && result.success) {
                        App.showTips('操作失成功！');
                    }
                    else {
                        App.showTips('操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        Export: Export
    };
}();