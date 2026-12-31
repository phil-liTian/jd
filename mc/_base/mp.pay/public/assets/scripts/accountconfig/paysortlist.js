var PaySortList = function () {
    var searchList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val()
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/PaySort/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        dataList: res.d.PaySortModel.GroupSorts || []
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data
                    });
                    // 模板渲染完成后，加载listview.js并初始化
                    loadListviewAndInit();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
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

    var changeSort = function (obj, gid, sort) {
        var objParentTr = $(obj).parent().parent();
        var prevTr;
        if (sort == -1)
            prevTr = objParentTr.prev();
        else
            prevTr = objParentTr.next();
        if (prevTr.length > 0) {
            sort == -1 ? prevTr.insertAfter(objParentTr) : prevTr.insertBefore(objParentTr);
            var postData = {
                mallID: $("#mallID").val(),
                groupId: gid,
                sort: sort
            }

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json",
                url: mpGlobalUtils.createRequestPath("/PaySort/UpdateSort"),
                success: function (res) {
                    if (res && res.m !== 1) {
                        alert(res.e || '排序失败');
                    }
                },
                error: function () {
                    alert("排序失败");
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
        },
        searchList: searchList,
        changeSort: changeSort
    }
}();
