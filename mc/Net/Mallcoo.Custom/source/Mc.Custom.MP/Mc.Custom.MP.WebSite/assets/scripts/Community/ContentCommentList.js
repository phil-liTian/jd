
var List = function () {
    var _sortType;
    var pageContent = $('#divList');
    //获取分页列表
    var getContentCommentList = function (pageIndex) {


        App.blockUI(pageContent, false);
        var communityContentID = App.getURLParameter("communityContentID");
        var nickName = $("#NicName").val();
        var postData = {
            mallID: Menu.mallID,
            communityContentID: communityContentID,
            nickName: nickName,
            sortType: _sortType,
            jsFunc: "List.getContentCommentList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
            auditStatus: $("#AuditStatus").val()

        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Community/ContentCommentListView",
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

    var DeleteCommentItem = function (id, index) {
        //var data = JSON.parse($("#hidCommentModel").val());
        //$.each(data.Comments, function (index, item) {
        //    item.IsDel = true;
        //})
        if (confirm("确定删除吗?")) {
            $.ajax({
                type: "Post",
                url: "/Community/DeleteCommentItem",
                data: { mallid: Menu.mallID, id: id, commentIndex: index },
                success: function (res) {
                    if (res.success) {
                        //App.showTips("删除回复成功");
                        //App.unblockUI(pageContent);
                        //getContentCommentList();
                        //$("#divShowCommentItem").modal("hide");
                        App.showTips('删除回复成功', 2000, function () {
                            ShowCommentItem(id)
                        });
                    } else {
                        App.showTips("删除回复失败");
                        App.unblockUI(pageContent);
                    }
                },
                error: function (res) {
                    App.showTips('删除回复失败');
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    var DeleteContentComment = function (id) {
        if (confirm("确定删除吗?")) {
            $.ajax({
                type: "Post",
                url: "/Community/DeleteCommentContent",
                data: { mallid: Menu.mallID, id: id },
                success: function (res) {
                    if (res.success) {
                        //App.showTips("删除回复成功");
                        //App.unblockUI(pageContent);
                        //getContentCommentList();
                        //$("#divShowCommentItem").modal("hide");
                        App.showTips('删除评论成功', 2000, function () {
                            getContentCommentList();
                        });
                    } else {
                        App.showTips("删除评论成功");
                        App.unblockUI(pageContent);
                    }
                },
                error: function (res) {
                    App.showTips('删除评论成功');
                    App.unblockUI(pageContent);
                }
            });
        }
    }



    var ShowCommentItem = function (id) {
        $.ajax({
            type: "POST",
            url: "/Community/ReplyCommentList?mallid=" + Menu.mallID + "&id=" + id,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#commentListDialogBody').html(res);
                } else {
                    $('#commentListDialogBody').html("暂无数据");
                }
                $("#divShowCommentList").modal("show")
            },
            error: function (res) {
                $('#commentListDialogBody').html("暂无数据");
            }
        });
        //var comments = data.Comments;
        //if (comments == null || comments.length <= 0 ) { return; }
        //$.each(comments, function (index, item) {
        //    if (!item.IsDel) {
        //        $("#NickName").val(item.NickName);
        //        $("#UserAvatar").attr('src', App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.UserAvatar, 300, 1));
        //        $("#Mobile").val(item.Mobile);
        //        $("#CardNo").val(item.CardNo);
        //        $("#Comment").val(item.Comment);
        //        $("#CreateTime").val(new Date(item.CreateTime).Format("yyyy-MM-dd hh:mm:ss"));
        //        $("#hidCommentModel").val(JSON.stringify(data));
        //        $("#divShowCommentItem").modal("show");

        //    }
        //})

    }
    var sort = function (type) {
        //偶数倒序，奇数正序
        _sortType = type % 3 == 2 ? type + 1 : type - 1;;
        getContentCommentList();
    }
    //审核
    var changeAuditStatus = function (id) {
        $("#auditId").val(id)
        $("#divChangeAuditStatus").modal("show");
    }
    //确认审核
    var doChangeAuditStatus = function () {
        var auditId = $("#auditId").val();
        var auditStatus = $("#auditStatus").val();
        var auditRemarks = $("#auditRemarks").val();
        if (!auditId) {
            App.showTips('参数异常！');
        }
        if (auditStatus != -1 && auditStatus != 1) {
            App.showTips('请选择审核状态！');
        }
        if (auditStatus == -1 && !auditRemarks) {
            App.showTips('请填写审核备注！');
        }
        $.ajax({
            url: "/Community/AuditComment",
            type: "POST",
            async: false,
            data:
            {
                mallId: Menu.mallID,
                id: auditId,
                status: auditStatus,
                remarks: auditRemarks
            },
            success: function (res) {
                if (res.IsSuccess) {
                    App.showTips('操作成功', 1500, function () {
                        getContentCommentList();
                        $("#divChangeAuditStatus").modal("hide");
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
    var ChangeStatus = function (that) {
        var status = $(that).attr("data-type") == 0 ? 1 : 0;
        var showtext = $(that).attr("data-type") == 0 ? "显示" : "隐藏"
        var id = $(that).data("id");
        if (confirm("确定" + showtext + "吗?")) {
            $.ajax({
                url: "/Community/UpdateCommentStatus",
                type: "POST",
                data:
                {
                    mallID: Menu.mallID,
                    id: id,
                    status: status
                },
                success: function (res) {
                    if (res.success) {
                        App.showTips(showtext + '成功', 1500, function () {
                            getContentCommentList();
                        });
                    }
                    else {
                        App.showTips(res.message || (showtext + '失败'));
                    }
                },
                error: function () {
                    App.showTips(showtext + '失败，请重试！');
                }
            });
        }
    }
    return {
        init: function () {
            getContentCommentList();
        },
        getContentCommentList: getContentCommentList,
        showCommentItem: ShowCommentItem,
        sort: sort,
        deleteCommentItem: DeleteCommentItem,
        deleteContentComment: DeleteContentComment,
        changeAuditStatus: changeAuditStatus,
        doChangeAuditStatus: doChangeAuditStatus,
        changeStatus: ChangeStatus
    };

}();