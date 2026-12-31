var list = function () {
    var isFold = true;
    var getTabList = function (type) {
        isFold = type == 1;
        getList(1)
    }

    var getList = function (index) {
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            IsFold: isFold,
            PageIndex: index,
            PageSize: 10,
            CouponName: $("#CouponName").val(),
            CouponCode: $("#CouponCode").val(),
            CouponType: $("#CouponType").val(),
            CouponStatus: $("#CouponStatus").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PromotionCoupon/DiscountCouponView?mallId=" + mallId,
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
    var updateStatus = function (id, status, tips, msg) {
        App.showConfirm({
            msg: tips,
            yesBtnShow: true,
            cancelBtnShow: true,
            yesBtnCallback: function () {
                changeStatus(id, status, msg)
            }


        })
    }
    var edit = function (id) {
        window.open("/PromotionCoupon/CouponSetting?mallId=" + mallId + "&id=" + id);
    }
    var changeStatus = function (id, status, msg) {
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { id, status },
            url: "/PromotionCoupon/UpdateStatus?mallId=" + mallId,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    App.showTips(msg);
                    setTimeout(function () {
                        getList(1);
                    }, 1000)
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    return {
        init: function () {
            getList(1);
            window.getList = getList;
        },
        updateStatus: updateStatus,
        edit: edit,
        isFold: isFold,
        getTabList: getTabList
    }
}();