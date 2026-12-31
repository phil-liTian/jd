var Edit = function () {

    var showBuyList = function (userId) {
        $.ajax({
            type: "POST",
            data: "mallID=" + Menu.mallID + "&userId=" + userId,
            url: "/MemberPlusOrder/SomeOneListView",
            success: function (res) {
                if (res) {
                    $('#divBuyList').html(res);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var enableList = function (id) {
        $.ajax({
            type: "POST",
            data: "ID=" + id,
            url: "/MemberPlus/EnableListView",
            success: function (res) {
                if (res) {
                    $('#divEnableList').html(res);
                    $('[data-toggle="tooltip"]').tooltip();
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    //退款记录
    var refundList = function (userID) {
        $.ajax({
            type: "POST",
            data: "userID=" + userID + "&mallID=" + Menu.mallID,
            url: "/MemberPlus/RefundListView",
            success: function (res) {
                if (res) {
                    $('#divRefundList').html(res);
                    $('[data-toggle="tooltip"]').tooltip();
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    return {
        init: function () {
            var id = $("#ID").val();
            var userId = $("#UserID").val();
            showBuyList(userId);
            enableList(id);
            refundList(userId);
        },
    };

}();