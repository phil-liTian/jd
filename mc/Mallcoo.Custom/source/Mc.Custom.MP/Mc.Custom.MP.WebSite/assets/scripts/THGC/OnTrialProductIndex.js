var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "Name=" + $('#Name').val().trim();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&Status=" + $('#Status').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/THGC/OnTrialProductList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var ChangeStatus = function (id, status) {
        messgae = "";
        if (status == 0) {
            messgae = "确定冻结该试用商品吗？";
        } else {
            messgae = "确定启用该试用商品吗？";
        }
        if (confirm(messgae)) {
            var pageContent = $('#list').closest('.portlet');
            rqData = {
                mallid: $('#MallID').val(),
                id: id,
                status: status
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/THGC/OnTrialProductChangeStatus",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('状态修改成功', 300, function () {
                            searchData()
                        });
                    } else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }


    var DelItem = function (id,no) {

        if (confirm("确定删除试用编号为：" + no+"的试用商品吗？")) {
            var pageContent = $('#list').closest('.portlet');
            rqData = {
                mallid: $('#MallID').val(),
                id: id
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/THGC/DelOnTrialProduct",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('删除成功', 300, function () {
                            searchData()
                        });
                    } else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }

    var CopyUrl = function (then) {
        $(then).children("span").addClass("hide")
        $(then).children("input").attr("type", "text");
        $(then).children("input")[0].select();
        document.execCommand("Copy");
    }
    var reduction = function (then) {
        var _this = $(then).parent("a")
        _this.children("input").attr("type", "hidden");
        _this.children("span").removeClass("hide");

    }

    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData()
        });
        $("#btndownload").click(function () {
            var rqData = "Name=" + $('#Name').val().trim();
            rqData += "&mallId=" + $('#MallID').val();
            rqData += "&Status=" + $('#Status').val();
            window.open("/THGC/OnTrialProductListDownLoad?" + rqData)
        })
    }
    var ChangeWeight = function (then, id, weight) {
        weight = $(then).text()
        tr = $(then).parent()
        tr.html("<input type='number' class='form-control' data-id='" + id + "' value='" + weight + "' onblur='List.ChangeWeightonblur(this)'>")
        tr.find("input").focus()
    }
    var ChangeWeightonblur = function (then) {
        let val = $(then).val();
        let id = $(then).data("id");
        if (parseInt(val) != NaN) {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { mallId: $('#MallID').val(), weight: val, id: id },
                url: "/THGC/ChangeWeight",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('权重修改成功', 500, function () {
                            $(then).parent().html("<a href=\"javascript: void (0); \" onclick=\"List.ChangeWeight(this," + $(then).data("id") + ")\" >" + val + "</a>");
                        });
                    } else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
        else {
            App.showTips('权重必须为数值', 300, function () {
                $(then).focus()
            });
        }
    }
     
    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData,
        ChangeStatus: ChangeStatus,
        DelItem: DelItem,
        CopyUrl: CopyUrl,
        reduction: reduction,
        ChangeWeight: ChangeWeight,
        ChangeWeightonblur: ChangeWeightonblur
    };
}();