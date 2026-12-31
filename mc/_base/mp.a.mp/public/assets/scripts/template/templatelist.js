var TemplateList = function () {

    var searchTemplate = function (pageIndex) {
        pageIndex = (pageIndex == null) ? 1 : pageIndex;
        var formJson = {};
        formJson.title = $("#title").val();
        if (formJson.title == "undefined") {
            formJson.title = "";
        }
        formJson.pageIndex = pageIndex;
        formJson.pageSize = 20;
        var pageContent = $('.table-responsive');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: formJson,
            url: "/api/mp/Template/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.list) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#TemplateListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#divList').html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: pageIndex,
                            pageSize: 20,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "searchTemplate({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.err, 2500);
            }
        });
    }

    //删除
    var delTemplate = function (id) {
        if (confirm("删除后将不能恢复,确删除该模板？")) {
            updateStatus(id);
        }
    }

    //执行删除操作
    var updateStatus = function (id) {
        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Template/UpdateStatus",
            success: function (res) {
                if (res.m === 1) {
                    App.showTips("删除成功");
                    searchTemplate();
                } else {
                    App.showTips(res.e || "删除失败");
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }


    return {
        init: function () {
            searchTemplate();
            window.searchTemplate = searchTemplate;
            window.delTemplate = delTemplate;
        },
    };

}();