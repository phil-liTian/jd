var List = function () {

    //获取分页列表
    var getKeywordsList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            //startTime: $("#StartTime").val(),
            //endTime: $("#EndTime").val(),
            status: $("#Status").val(),
            keyword: $("#Keyword").val(),
            jsFunc: "List.getKeywordsList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Weixin/KeywordsListView?groupID=" + App.getQueryStringByName('groupID'),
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


    //执行启用操作
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click",function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Weixin/ChangeEnabledStatus",
                success: function (res) {
                    App.showTips(res.success ? "启用成功！" : res.err);
                    getKeywordsList();
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").one("click",function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Weixin/ChangeDisabledStatus",
                success: function (res) {
                    App.showTips(res.success ? "禁用成功！" : res.err);
                    getKeywordsList();
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        });
    }

    //执行删除操作
    var deleteKeyWord = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").click(function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Weixin/DeleteKeyWord",
                success: function (res) {
                    App.showTips(res.success ? "删除成功！" : res.err);
                    getKeywordsList();
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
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
            url: "/Weixin/KeywordsChangeStatus",
            success: function (res) {
                getKeywordsList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handleECard = function () {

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
                getKeywordsList();
            }
        });

        $("#btnSearch").click(function () {
            getKeywordsList();
        });


        //$("#btnSearchAct").click(function () {
        //    getUserECardList();
        //});

        //$(".date-reset").click(function () {
        //    setTimeout(function () {
        //        $(".datepicker-dropdown").css("display", "none");
        //    }, 1);
        //    $(this).parent().parent().find("input").val("");
        //});
    }

    return {
        //main function to initiate the module
        init: function () {
            handleECard();
            getKeywordsList();
            window.changeStatus = changeStatus;
        },

        getKeywordsList: getKeywordsList,
        deleteKeyWord: deleteKeyWord,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus
        //,showModal: showModal
    };

}();