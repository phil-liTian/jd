var PartakeEdit = function () {

    /* 补赠积分 */
    var SupplementScore = function (mallId, orderId, sendId, userId) {
        var pageContent = $('#tbody_Gift_List');
        App.blockUI(pageContent, false);

        var param = {
            MallID: mallId,
            OrderID: orderId,
            SendID: sendId,
            UserID: userId
        };
        var postData = {};
        postData.param = param;

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData.param),
            contentType: 'application/json',
            url: "/api/incentive/Incentive/SupplementScore",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code==1) {
                    $("#divMsg").html("补赠成功！");
                    $('#divShow').modal('show');
                    window.location.reload();
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divShow').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 补赠抽奖 */
    var SupplementLottery = function (mallId, biid, orderId, sendId, userId) {
        var pageContent = $('#tbody_Gift_List');
        App.blockUI(pageContent, false);

        var param = {
            MallID: mallId,
            BIID: biid,
            OrderID: orderId,
            SendID: sendId,
            UserID: userId
        };
        var postData = {};
        postData.param = param;

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData.param),
            contentType: 'application/json',
            url: "/api/incentive/Incentive/SupplementLottery",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code==1) {
                    $("#divMsg").html("补赠成功！");
                    $('#divShow').modal('show');
                    window.location.reload();
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divShow').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 补赠券 */
    var SupplementCoupon = function (mallId, orderId, picmid, sendId, userId) {
        var pageContent = $('#tbody_Gift_List');
        App.blockUI(pageContent, false);

        var param = {
            MallID: mallId,
            OrderID: orderId,
            PICMID: picmid,
            SendID: sendId,
            UserID: userId
        };

        var postData = {};
        postData.param = param;

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData.param),
            contentType: 'application/json',
            url: "/api/incentive/Incentive/SupplementCoupon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code==1) {
                    $("#divMsg").html("补赠成功！");
                    $('#divShow').modal('show');
                    window.location.reload();
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divShow').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 一键补赠 */
    var SupplementAll = function (mallId, orderId, userId) {
        var pageContent = $('#tbody_Gift_List');
        App.blockUI(pageContent, false);

        var param = {
            MallID: mallId,
            OrderID: orderId,
            UserID: userId
        };

        var postData = {};
        postData.param = param;

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData.param),
            contentType: 'application/json',
            url: "/api/incentive/Incentive/SupplementAll",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code==1) {
                    $("#divMsg").html("补赠成功！");
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divShow').modal('show');                    
                }
                setTimeout(TimeAgain, 20000);
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    /* 几秒 */
    var TimeAgain = function () {
        window.location.reload();
    };

    return {
        init: function () {
            // handForm();
        },
        SupplementScore: SupplementScore,
        SupplementLottery: SupplementLottery,
        SupplementCoupon: SupplementCoupon,
        SupplementAll: SupplementAll
    }
}();