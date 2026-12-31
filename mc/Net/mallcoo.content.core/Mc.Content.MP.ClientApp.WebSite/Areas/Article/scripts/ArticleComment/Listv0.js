var ArticleComment = function () {

    var pageContent = $('#divList');

    var sortBy = "";
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            userName: $("#UserName").val(),
            pageSize: 10,
            jsFunc: "ArticleComment.getList",
            keyword: $("#Keyword").val() || "",
            mallId: $("#MallID").val(),
            type: $("#Type").val(),
            publishStartTime: $("#StartTime").val(),
            publishEndTime: $("#EndTime").val(),
            sortBy: sortBy,
            articleId: $("#articleId").val()
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Article/ArticleComment/ListView",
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

        $("#divList").off().on('click', '.tab-list .tab-con', function () {
            $('.tab-list .tab-con').css({ "color": "" });
            $(this).css({ "color": "blue" });
            sortBy = $(this).attr("orderBy");
            getList();
        })
    };

    var deleteArticleComment = function (commentId) {
        var type = $("#Type").val();

        if (confirm("确认要删除吗？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Article/ArticleComment/Delete",
                data: { commentId: commentId, type: type },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功');
                        getList();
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
        };
    };

    //批量删除
    var batchDeleteArticleComment = function () {
        var type = $("#Type").val();
        var ids = [];
        $(".CheckComment:checked").each(function (index, item) {
            var temp = $(item);
            ids.push(temp.attr("data-commentid"));
        });

        if (!ids || ids.length == 0) {
            App.showTips("请选择要删除的项");
            return false;
        }

        var postData = {
            ids: JSON.stringify(ids),
            type:type
        }

        if (confirm("确认要删除吗？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Article/ArticleComment/BatchDelete",
                data: postData,
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功');
                        getList();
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
        };
    }

    var UpdateIsSelection = function (obj, callback) {

        App.blockUI(pageContent, false);
        $.ajax({
            url: "/Article/ArticleComment/UpdateIsSelection",
            data: { commentId: obj.commentId, isSelection: obj.isSelection },
            type: "POST",
            success: function (result) {
                App.unblockUI(pageContent);
                if (result && result.success) {
                    callback();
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
    };

    var handleForm = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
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

    //加精
    var confirmSelection = function (_this, commentId) {

        var data = { commentId: commentId, isSelection: true };
        var callback = function () {
            $(_this).prev(".CancelSelection").css("display", "inline");
            $(_this).css("display", "none");
            $(_this).parents(".operations").parents(".form-group").find("p").css("display", "inline");
        }
        UpdateIsSelection(data, callback);
    }

    //取消加精
    var cancellSelection = function (_this, commentId) {

        var data = { commentId: commentId, isSelection: false };
        var callback = function () {
            $(_this).css("display", "none");
            $(_this).next(".ConfirmSelection").css("display", "inline");
            $(_this).parents(".operations").siblings("p").css("display", "none");
        }
        UpdateIsSelection(data, callback);
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        deleteArticleComment: deleteArticleComment,
        batchDeleteArticleComment: batchDeleteArticleComment,
        confirmSelection: confirmSelection,
        cancellSelection: cancellSelection
    };
}();