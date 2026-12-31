var list = function () {
    var isFold = true;
    var getTabList = function (type) {
        isFold = type == 1;
        getList(1)
        $('#select-all').prop('checked', false);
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
                initCheckBox();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    var initCheckBox = function () {
        $("#select-all").click(function () {
            var isChecked = $(this).prop('checked');
            $('.item-checkbox').prop('checked', isChecked);
        })

        $('.item-checkbox').click(function () {
            // 如果有任何一个子复选框未被选中，则取消全选复选框的选中状态
            if ($('.item-checkbox:checked').length !== $('.item-checkbox').length) {
                $('#select-all').prop('checked', false);
            } else {
                // 如果所有子复选框都被选中，则选中全选复选框
                $('#select-all').prop('checked', true);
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
    var batchOnline = function () {
        batchOperation(true);
    }

    var batchOffline = function () {
        batchOperation(false);
    }
    var flag_batch = false;
    var batchOperation = function (isOnline) {
        if (flag_batch) {
            return;
        }
        var selectedValues = $('.item-checkbox:checked').map(function () {
            return $(this).val();
        }).get(); // 使用 .get() 将 jQuery 对象转换为普通数组
        if (selectedValues.length == 0) {
            App.showTips("请选择活动", 2000);
            return;
        }
        var url = "/PromotionCoupon/BatchOnline";
        if (!isOnline) {
            url = "/PromotionCoupon/BatchOffline";
        }
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);
        flag_batch = true;
        $.ajax({
            type: "POST",
            data: { mallId, actIDList: selectedValues },
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    getList(1);
                } else {
                    App.showTips(res.Message);
                }
                flag_batch = false;
            },
            error: function (res) {
                App.unblockUI(pageContent);
                flag_batch = false;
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
        getTabList: getTabList,
        batchOnline: batchOnline,
        batchOffline: batchOffline
    }
}();