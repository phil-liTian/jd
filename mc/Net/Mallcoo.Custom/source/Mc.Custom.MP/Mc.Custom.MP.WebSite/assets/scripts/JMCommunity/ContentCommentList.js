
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

        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/JMCommunity/ContentCommentListView",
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
                url: "/JMCommunity/DeleteCommentItem",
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
                url: "/JMCommunity/DeleteCommentContent",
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
            url: "/JMCommunity/ReplyCommentList?mallid=" + Menu.mallID + "&id=" + id,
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

    return {
        init: function () {
            getContentCommentList();
        },
        getContentCommentList: getContentCommentList,
        showCommentItem: ShowCommentItem,
        sort: sort,
        deleteCommentItem: DeleteCommentItem,
        deleteContentComment: DeleteContentComment
    };

}();