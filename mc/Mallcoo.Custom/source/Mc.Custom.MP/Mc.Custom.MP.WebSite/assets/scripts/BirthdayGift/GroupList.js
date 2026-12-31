var GroupList = function () {
    var form = $('#formSearch');

    var Initial = function () {
       

        
    }

    var GetGiftCouponGroupList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            couponChannel: $("#CouponChannel").val(),
            cardID: $("#CardID").val(),
            jsFunc: "GroupList.GetGiftCouponGroupList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/GroupListView?groupID=" + App.getQueryStringByName('groupID'),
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
    };

    var DeleteGroupRow = function (gid) {

        var msg = "确认要删除该分组吗？";
        if (!confirm(msg)) {
            return;
        }

        var pageContent = $('divList');
        var postData = {
            MallID: $("#MallID").val(),
            GID: gid,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/DeleteGroupRow",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips('操作成功！');
                        window.location.reload();
                    } else {
                        App.showTips(res.err);
                    }
                }
         
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }

        });

    }

    var LogModal = function (ruleid) {
        console.log("logModal = " + ruleid);
        $logContent = $('#logModalContent');
        $logContent.html('');
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { mallId: $("#MallID").val(), ruleID: ruleid },
            url: "/BirthdayGift/OperationLog",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    console.log(res);
                    $.each(res.data, function (i) {
                        $_tr = $('<tr>');
                        $_tr.append($('<td>').html(i + 1));
                        $_tr.append($('<td>').html(this.UpdateTime));
                        $_tr.append($('<td>').html(this.Operation));
                        $_tr.append($('<td>').html(this.PutInCount));
                        $_tr.append($('<td>').html(this.RewardCount == 0 ? "不限制" : this.RewardCount));
                        $_tr.append($('<td>').html(this.Updator));
                        $logContent.append($_tr);
                    });
                    $('#logModal').modal('show');
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');

            }
        });

    };

    return {
        init: function () {
            Initial();
            GetGiftCouponGroupList();

        },
        GetGiftCouponGroupList: GetGiftCouponGroupList,
        DeleteGroupRow: DeleteGroupRow,

        LogModal: LogModal,

    };
}();