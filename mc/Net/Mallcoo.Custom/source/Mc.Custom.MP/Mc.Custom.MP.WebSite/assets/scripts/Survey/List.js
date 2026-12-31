var List = function () {

    var init = function () {
        $('#StartTime,#EndTime').daterangepicker({
            "timePicker": true,
            "singleDatePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#StartTime,#EndTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#StartTime,#EndTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $(document).on("click", "#linkBtn", function (event) {
            const input = $(this).siblings("input");
            input.removeAttr("disabled");
            input.select();
            if (document.execCommand('copy')) {
            }
            input.attr("disabled", "disabled");
        });
        $(document).on("click", "#surveyDataList td .promotion", function (event) {
            var qrcoreurl = $(this).data("qrcoreurl");
            var linkurl = $(this).data("linkurl");
            if (linkurl == null || qrcoreurl == "" || !linkurl) {
                return;
            }
            var p = $(this).offset();
            $("#link-qrcode").attr("src", qrcoreurl);
            $("#link-input").val(linkurl);
            $("#promotion").show().css({
                left: p.left - 328,
                top: p.top - 111
            });
            event.stopPropagation();
        });
        $(document).on("click", function (e) {
            var target = $(e.target);
            if (target.closest("#promotion").length == 0) {//点击id为sibader之外的地方触发
                $("#promotion").hide();
            }
        })
    }
    //获取分页列表
    var getInviteList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: Menu.mallID,
            status: $("#Status").val(),
            name: $("#Name").val(),
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val(),
            jsFunc: "List.getInviteList",
            SurveyID: $("#SurveyID").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Survey/SurveyListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }
    var ChangeStatus = function (id, status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定冻结吗?" : "确定删除吗?");
        if (confirm(msg)) {
            $.ajax({
                url: "/Keyword/UpdateKeywordStatus",
                type: "POST",
                data: { id: id, status: status },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getInviteList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    return {
        init: function () {
            init();
            getInviteList();
        },
        ChangeStatus: ChangeStatus,
        getInviteList: getInviteList
    };

}();