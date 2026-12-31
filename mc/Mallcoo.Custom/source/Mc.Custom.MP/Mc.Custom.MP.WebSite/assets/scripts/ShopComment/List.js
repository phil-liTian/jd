var CommentList = function () {
    //获取分页列表
    var GetShopCommentList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var aid = App.getQueryStringByName('activityid');
        var postData = {
            mallID: $("#mallID").val(),
            shopID: $("#ShopID").val(),
            shopName: $("#ShopName").val(),
            jsFunc: "CommentList.GetShopCommentList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShopComment/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    handleFancybox();

                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }

    var Initial = function () {

        $('#btnSearch').click(function () {
            GetShopCommentList();
        });

    };
    //添加评论
    var AddComment = function () {
        location.href = "/ShopComment/AddComment?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');
    }
    //编辑评论
    var EditComment = function (commentID) {
        location.href = "/ShopComment/AddComment?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID') + "&commentID=" + commentID;
    }
    //删除评论
    var DeleteCommentRow = function (commentID) {
        console.log("comment ID = " + commentID);

        var msg = "确认要删除改评论吗？";
        if (!confirm(msg)) {
            return;
        }

        var pageContent = $('divList');
        var postData = {
            mallID: $("#mallID").val(),
            commentID: commentID,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShopComment/DeleteComment",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {

                    App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                        if (res.success) {
                            window.location.reload();
                        }
                    });

                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }

        });

    }
    //导出
    var showExport = function () {

        console.log("showExport showExport ");

        var rqData = "mallId=" + $('#mallID').val();
        rqData += "&shopId=" + $('#ShopID').val();
        rqData += "&shopName=" + $('#ShopName').val();
        rqData += "&" + Math.random();

        location.href = "/ShopComment/ExportShopCommentByCondition?" + rqData;

    }
    var showSysFuncModal = function() {
        $('#sysfuncModal').modal('show');
    }

    // Handles Image Preview using jQuery Fancybox plugin
    var handleFancybox = function () {
        if (!jQuery.fancybox) {
            return;
        }
        if (jQuery(".fancybox-button").size() > 0) {
            jQuery(".fancybox-button").fancybox({
                groupAttr: 'data-rel',
                prevEffect: 'none',
                nextEffect: 'none',
                closeBtn: true,
                helpers: {
                    title: {
                        type: 'inside'
                    }
                }
            });
        }
    }


    return {
        init: function () {
            GetShopCommentList();
            Initial();
            handleFancybox(); // handle fancy box
            uploadifive();
        },
        GetShopCommentList: GetShopCommentList,
        AddComment: AddComment,
        EditComment: EditComment,
        DeleteCommentRow: DeleteCommentRow,
        showSysFuncModal: showSysFuncModal,
        showExport: showExport,
    };

}();


function uploadifive() {
    var formData = {
        mallID: $("#mallID").val(),
    }
    $('#modal_file').uploadifive({
        'auto': true,
        'multi': false,
        'buttonText': "选择Excel文件并导入",
        'buttonClass': 'button-size',//自定义样式
        'width': 135,
        'height': 38,
        'removeCompleted': true,
        'formData': formData,
        'uploadScript': '/ShopComment/ImportComment',//?mallID=' + mallID,// '@Url.Action("Import", "QRNavigator",new { ViewBag.MallID })',
        'onSelect': function () {
        },
        'onError': function () {
            if (arguments[3] != null) {
                window.alert('上传错误请重试，代码：' + arguments[3].info);
            }
        },
        'onUploadComplete': function (file, data) {
            if (data != null) {
                data = JSON.parse(data);
                if (data.IsSuccess) {
                    if (data.err) {
                        App.showTips("导入成功</br>" + data.err, 5000);
                        //var html = "";
                        //$(data.data).each(function () {
                        //    html += this + "<br />";
                        //})
                        //$('#modal_err').html(html);
                    }
                    else {
                        App.showTips("导入成功", 3000, List.hideSysFuncModal());
                    }

                    CommentList.GetShopCommentList();
                }
                else {
                    App.showTips("导入失败-" + data.err, 5000);
                }
            }
        }
    });
}