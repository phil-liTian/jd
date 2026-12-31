
var List = function () {
    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/DepositConfig/ListView";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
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

    var handle = function () {

        $("#btnSearch").click(function () {
            getList();
        });       
    }
    var expressForm = {
        id:0,
        expressWay:1
    }
    var selectExpress = function (expressWay, id) {
        expressForm.id = id;
        expressForm.expressWay = expressWay;
        if (expressWay == 2) {
            $("input[type=radio][name='ExpressWay'][value=2]").click();
            
        } else {
            $("input[type=radio][name='ExpressWay'][value=1]").click();
        }
        $.uniform.update($(':radio[name="ExpressWay"]'));
        $("#configDialog").modal("show");
    }
    var saveExpressWay = function () {
        var expressWay = $("input[type=radio][name='ExpressWay']:checked").val();
        expressForm.expressWay = expressWay;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: null,
            url: "/DepositConfig/SaveExpressWay?id=" + expressForm.id + "&expressWay=" + expressForm.expressWay,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res.Code == 1) {
                    App.showTips("保存成功");
                    $("#configDialog").modal("hide");
                    getList(0);
                } else {
                    App.showTips("保存失败");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
            window.selectExpress = selectExpress;
            window.saveExpressWay = saveExpressWay;
        },
        getList: getList,
    };
}();