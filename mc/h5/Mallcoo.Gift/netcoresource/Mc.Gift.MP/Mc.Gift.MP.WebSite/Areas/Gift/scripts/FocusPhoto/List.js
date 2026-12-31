var FocusPhotoList = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "FocusPhotoList.getList",
            mallId: $("#MallID").val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/FocusPhoto/ListView",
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

    var Delete = function (ID) {
        var message = "确认要删除该推荐位吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Gift/FocusPhoto/Remove",
                data: { ID: ID},
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips(status == 1 ? "已启用" : "已删除");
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
        }
    }

    var Open = function(url)
    {
        // window.location.href = url;
        var regex = /^((ht|f)tps?):\/\/([\w\-]+(\.[\w\-]+)*\/)*[\w\-]+(\.[\w\-]+)*\/?(\?([\w\-\.,@?^=%&:\/~\+#]*)+)?/;
        if (!regex.test(url))
        {
            App.showTips('跳转地址不合法！');
            return false;
        }
        window.open(url, "_blank");
    }

    var UpdateRank = function(ID,Rank)
    {
        $("#ID").val(ID);
        $("#Rank").val(Rank);
        $('#divUpdateRank').modal('show');
    }

    $("#btnUpdateConfirm").click(function () {
        var id = $("#ID").val();
        var count = $("#Rank").val();
        // 判断数值为正整数
        if (!/^-?\d+$/.test(count)) {
            App.showTips('操作失败，请输入整数');
            return false;
        }
        if (parseInt(count)<0)
        {
            App.showTips('操作失败，权重应该大于等于0');
            return false;
        }

        var message = "确认要修改权重吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Gift/FocusPhoto/UpdateRank",
                data: { MallID: $("#MallID").val(), id: id, rank: count },
                type: "POST",
                success: function (result) {
                    if (result && result.success) {
                        $('#divUpdateRank').modal('hide');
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
        }
    });

    return {
        init: function () {
            getList();
            App.handleTooltips();
        },
        getList: getList,
        Delete: Delete,
        Open: Open,
        UpdateRank: UpdateRank
    };
}();