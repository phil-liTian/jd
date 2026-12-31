var ArticleComment = function () {

    var pageContent = $('#divList');

    var sortBy = 1;
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            userName: $("#UserName").val(),
            pageSize: 10,
            jsFunc: "ArticleComment.getList",
            keyword: $("#Keyword").val() || "",
            mallId: Menu.mallID,
            type: $("#Type").val(),
            publishStartTime: $("#StartTime").val(),
            publishEndTime: $("#EndTime").val(),
            sortBy: sortBy,
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/api/content/article/articleComment/listView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res?.d?.data) {
                    const { pager, sortBy, type } = res.d.data
                    var container = document.getElementById('divList');
                    var template = document.getElementById('b-template');
                    if(pager.data?.length) {
                        pager.data.forEach(f => {
                            f.avatarUrl = f.Avatar ? Menu.GetImageUrl(f.Avatar, 200, 200) : ''
                            if(f.PhotoList?.length) {
                                f.PhotoList = f.PhotoList.map(m => Menu.GetImageUrl(m, 200, 200))
                            }
                        })
                    }
                    container.innerHTML = nunjucks.renderString(template.innerHTML, {
                        dataList: Menu.toCamelCaseKeys(pager.data),
                        sortBy: sortBy,
                        type: type
                    });
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: 10,
                        totalPageCount: pager.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "ArticleComment.getList({0})"
                    });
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
                url: "/api/content/article/articleComment/delete",
                contentType: 'application/json',
                data: JSON.stringify({ commentId: commentId, type: type }),
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result?.d?.bizCode == 1) {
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
    ///置顶/取消置顶
    var toppingArticleComment = function (_this,commentId,istopping) {
        //var showTips = "确认要置顶本条评论吗？";
        //if (!istopping) {
        //    showTips = "确认要取消置顶本条评论吗？";
        //}
        //    if (confirm(showTips)) {
        //        App.blockUI(pageContent, false);
        //        $.ajax({
        //            url: "/Article/ArticleComment/ToppingArticleComment",
        //            data: { commentId: commentId, isTopping: istopping },
        //            type: "POST",
        //            success: function (result) {
        //                App.unblockUI(pageContent);
        //                if (result?.d?.bizCode == 1) {
        //                    App.showTips(result.mess);
        //                    if (istopping) {
        //                        $(_this).parents(".operations").parents(".form-group").find(".wonderfultopping").css("display", "inline");
        //                        $(_this).css("display", "none");
        //                        $(_this).next(".CancelTopping").css("display", "inline");
        //                       /* $(_this).parents(".operations").find(".ConfirmTopping").css("display", "inline");
        //                        $(_this).parents(".operations").find(".CancelTopping").css("display", "none");*/
        //                    } else {
        //                        $(_this).parents(".operations").parents(".form-group").find(".wonderfultopping").css("display", "none");
        //                        $(_this).css("display", "none");
        //                        $(_this).prev(".ConfirmTopping").css("display", "inline");
        //                    }
        //                }
        //                else {
        //                    App.showTips('操作失败，请重试！');
        //                }
        //            },
        //            error: function () {
        //                App.unblockUI(pageContent);
        //                App.showTips('操作失败，请重试！');
        //            }
        //        });
        //    };
        App.blockUI(pageContent, false);
        $.ajax({
            url: "/api/content/article/articleComment/toppingArticleComment",
            contentType: 'application/json',
            data: JSON.stringify({ commentId: commentId, isTopping: istopping }),
            type: "POST",
            success: function (result) {
                App.unblockUI(pageContent);
                if (result?.d?.bizCode == 1) {
                    //App.showTips(result.mess);
                    if (istopping) {
                        $(_this).parents(".operations").parents(".form-group").find(".wonderfultopping").css("display", "inline");
                        $(_this).css("display", "none");
                        $(_this).next(".CancelTopping").css("display", "inline");
                        /* $(_this).parents(".operations").find(".ConfirmTopping").css("display", "inline");
                         $(_this).parents(".operations").find(".CancelTopping").css("display", "none");*/
                    } else {
                        $(_this).parents(".operations").parents(".form-group").find(".wonderfultopping").css("display", "none");
                        $(_this).css("display", "none");
                        $(_this).prev(".ConfirmTopping").css("display", "inline");
                    }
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
            ids: ids,
            type:type
        }

        if (confirm("确认要删除吗？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/api/content/article/articleComment/batchDelete",
                contentType: 'application/json',
                data: JSON.stringify(postData),
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result?.d?.bizCode == 1) {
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
            url: "/api/content/article/articleComment/updateIsSelection",
            contentType: 'application/json',
            data: JSON.stringify({ commentId: obj.commentId, isSelection: obj.isSelection }),
            type: "POST",
            success: function (result) {
                App.unblockUI(pageContent);
                if (result?.d?.bizCode == 1) {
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
        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    language: 'cn'
        //});


        $('#demo3').daterangepicker({
            // "autoApply": true,
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "format": "YYYY-MM-DD",
                "applyLabel": "确认",
                "cancelLabel": "删除",
            },
            "startDate": new Date(),
            "endDate": new Date(),
           // "startDate": "2017-02-01",
            //"endDate": "2017-02-20"
        });

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            $("#StartTime").val(picker.startDate.format('YYYY-MM-DD'));
            $("#EndTime").val(picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $("#StartTime").val('');
            $("#EndTime").val('');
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
            $(_this).parents(".operations").parents(".form-group").find(".wonderful").css("display", "inline");


            $(_this).parents(".operations").find(".ConfirmTopping").css("display", "inline");
            $(_this).parents(".operations").find(".CancelTopping").css("display", "none");

        }
        UpdateIsSelection(data, callback);
    }

    //取消加精
    var cancellSelection = function (_this, commentId) {

        var data = { commentId: commentId, isSelection: false };
        var callback = function () {
            $(_this).css("display", "none");
            $(_this).next(".ConfirmSelection").css("display", "inline");
            $(_this).parents(".operations").siblings(".wonderful").css("display", "none");
            $(_this).parents(".operations").siblings(".wonderfultopping").css("display", "none");

            $(_this).parents(".operations").find(".ConfirmTopping").css("display", "none");
            $(_this).parents(".operations").find(".CancelTopping").css("display", "none");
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
        cancellSelection: cancellSelection,
        toppingArticleComment: toppingArticleComment
    };
}();