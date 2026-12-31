var AppAccountList = function () {
    var searchList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            Id: isNaN(parseInt($("input[name='ID']").val())) ? 0 : parseInt($("input[name='ID']").val()),
            Name: $("input[name='Name']").val(),
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/AppAccount/ListView"),
            contentType: "application/json",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    // 表格数据
                    var data = {
                        dataList: res.d.List || [],
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'list-template',
                        data: data,
                    });
                    // 模板渲染完成后，加载listview.js并初始化
                    loadListviewAndInit();
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "AppAccountList.searchList({0})"
                    });
                    fixedTableColumn('', '', 1);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                console.log(res);
                 App.unblockUI(pageContent);
                //alert("获取列表失败");
                 $('#divList').html("暂无数据");
            }
        });
    }

    // 动态加载listview.js并执行init
    var listviewLoaded = false;
    var loadListviewAndInit = function () {
        if (listviewLoaded) {
            // 已加载过脚本，直接调用init
            listview.init();
            return;
        }
        var script = document.createElement('script');
        script.src = '/assets/scripts/listview.js';
        script.onload = function () {
            listviewLoaded = true;
            listview.init();
        };
        document.body.appendChild(script);
    }

    var deleteById = function (id) {
        if (confirm("确定删除该条记录?")) {
            var postData = {};
            postData.id = id;
            $.ajax({
                type: "POST",
                url: mpGlobalUtils.createRequestPath("/AppAccount/Delete"),
                data: JSON.stringify(postData),
                contentType: "application/json",
                success: function (res) {
                    if (res.m == 1 && res.d && res.d.Code === 1) {
                        App.showTips(res.d.Message, 1500, function () {
                            setTimeout(function () {
                                window.location.reload(true);
                            });
                        })
                    }
                    else {
                        res.d && App.showTips(res.d.Message);
                    }
                }
            });
        }
    }

    var handleForm = function () {
        searchList();
    }

    return {
        init: function () {
            handleForm();
            // 全局deleteById，供模板中onclick调用
            window.deleteById = deleteById;
        },
        searchList: searchList,
    }
}();