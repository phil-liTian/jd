var CustomerCategory = function () {
    //获取分页列表
    var getCustomerCategoryList = function (pageIndex, type = 0) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.Sort = sortList;
        if (type > 0) {
            postData.Type = type;
        } else {
            postData.Type = $(".tab_li.active").attr("data-type");
        }
        changeShowTab(postData.Type);
        var url = "/CustomerCategory/CustomerCategorys";
        if (productSource == 4) {   //公共商品库
            url = "/PCL/CustomerCategory/CustomerCategorysPCL";
        }
        if (isGroup) {
            url = "/PCL/CustomerCategory/CustomerCategorysGroup";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: url,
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
    function changeShowTab(type) {
        if (type == 0) { return; }
        $(".tab_li").removeClass("active");
        $(".tab_" + type).addClass("active");
    }
    function statusChange(id, status) {
        var msgKey = "";
        if (status == 1) {  //启用
            msgKey = "启用";
        }
        else if (status == 0) {  //禁用
            msgKey = "禁用"
        }

        App.showConfirm({
            msg: "确认" + msgKey + "该商品分类吗？", yesBtnShow: true, yesBtnCallback: function () {
                postStatusChange(id, status);
            }, cancelBtnShow: true
        })
    };

    function postStatusChange(id, status) {
        var pageContent = $('#orderTableInfo');
        App.blockUI(pageContent, false);
        var url = "/CustomerCategory/StatusChange";
        if (productSource == 4) {   //公共商品库
            url = "/PCL/CustomerCategory/StatusChangePCL";
        }
        if (isGroup) {
            url = "/PCL/CustomerCategory/StatusChangeGroup";
        }
        $.ajax({
            type: "post",
            url: url,
            data: {
                id: id,
                status: status,
                mallId: $("#txtMallId").val(),
                groupId: groupId
            },
            traditional: true,
            success: function (result) {
                App.unblockUI(pageContent);
                $('#modal_tip').modal('hide');
                getCustomerCategoryList();
                if (result.AlertMessage) {
                    App.showTips(result.AlertMessage, 2500);
                }
            }
        });
    }


    var handleCustomerCategory = function () {
        $("#btnSearch").click(function () {
            getCustomerCategoryList();
        });
    }

    /*排序相关*/
    var sortList = [];
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");
        var result = $.grep(sortList, function (item) {
            return (item.sortField === name);
        });
        var sortObj = {};
        if (result.length == 0) {
            sortObj = {
                "sortField": name,
                "sortType": "",
                "sortCount": 0
            };
            sortList.push(sortObj);
        } else {
            sortObj = result[0];
        }
        sortObj.sortCount = sortObj.sortCount + 1;
        //根据当前操作以及排序方式来判断本次排序方式
        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc sorting_disabled");
            sortObj.sortType = "asc";

        } else {
            $(elem).attr("class", "sorting_desc sorting_disabled");
            sortObj.sortType = "desc";
        }
        if (sortObj.sortCount == 3) {
            sortObj.sortType = "";
            $(elem).attr("class", "sorting sorting_disabled");
            sortObj.sortCount = 0;
        }

        getCustomerCategoryList(1);
    }


    return {
        init: function () {
            handleCustomerCategory();
            getCustomerCategoryList();
            window.toggleSort = toggleSort;
        },
        getCustomerCategoryList: getCustomerCategoryList,
        statusChange: statusChange
    };
}();