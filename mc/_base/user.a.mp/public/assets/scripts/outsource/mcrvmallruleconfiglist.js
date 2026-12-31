var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        let mallID = $('#MallID').val() || ''
        var rqData = "mallID=" + mallID;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/McRVMallRuleConfigListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    const { RvMallRuleConfigList, TotalCount } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: RvMallRuleConfigList
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                    document.querySelectorAll('.ocr-template-btn').forEach(function(el) {
                        checkPermission(['OCRTemplateList'], el);
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //修改上线状态
    var showChangeEnable = function (id, type) {
        $("#selMallRuleID").val(id);
        $("#isEnable").val(type);
        if (type == 0) {
            $("#isEnableTips").text("禁用");
        } else {
            $("#isEnableTips").text("启用");
        }

        $("#divIsEnable").modal("show");
    }

    var changeEnable = function () {
        var rqData = "id=" + $("#selMallRuleID").val();
        rqData += "&type=" + $("#isEnable").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/UpdateMallRuleIsEnable",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.Message);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }
    var initOCRShopTemplate = function (mallId) {
        $('#divInitConfirm').modal('show');
        $("#btnInitConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                mallId: mallId
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/InitOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "初始化完成！" : res.mess || res.Message);
                    searchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    }

    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnConfirm").click(function () {
            changeEnable();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showChangeEnable = showChangeEnable;
            window.initOCRShopTemplate = initOCRShopTemplate;
        },
        searchData: searchData
    };
}();