var CustomerCategory = function () {
    //获取分页列表
    var getCustomerCategoryList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ShopCustomerCategory/CustomerCategorys",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
            }
        });
    }


    var handleCustomerCategory = function () {
        $("#btnSearch").click(function () {
            getCustomerCategoryList();
        });  
    }

    return {
        init: function () {
            handleCustomerCategory();
            getCustomerCategoryList();
        },
        getCustomerCategoryList: getCustomerCategoryList,
    };
}();