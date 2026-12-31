var List = function () {

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            Phone: $("#txt_phone").val(),
            JsFunc: "List.getlist",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/Contact/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var contactList = res.d.ContactList || [];
                    var notifyConList = res.d.NotifyConList || [];
                    var mallNameList = res.d.MallNameList || {};
                    var user = res.d.User || {};

                    var dataList = contactList.map(function (item) {
                        var mallName = mallNameList[item.ID] || '';
                        var tzsd = '', tzpl = '', tzcs = '';
                        var notifyCEN = null;
                        for (var i = 0; i < notifyConList.length; i++) {
                            if (notifyConList[i] && notifyConList[i].ContactId === item.ID) {
                                notifyCEN = notifyConList[i];
                                break;
                            }
                        }
                        if (notifyCEN) {
                            tzsd = notifyCEN.NotifyHour || '';
                            if (notifyCEN.NotifyInterval) {
                                var interval = notifyCEN.NotifyInterval;
                                var dw = '';
                                if (interval.lastIndexOf('h') > 0) {
                                    dw = '时';
                                } else if (interval.lastIndexOf('m') > 0) {
                                    dw = '分';
                                } else if (interval.lastIndexOf('s') > 0) {
                                    dw = '秒';
                                }
                                tzpl = interval.substring(0, interval.length - 1) + ' ' + dw;
                            }
                            tzcs = (notifyCEN.TotalCount || 0) + ' 次';
                        }

                        var isModify = true;
                        if (user.IdentityType === 'OperatingUser' || user.IdentityType === 6) {
                            var userMallIDList = user.MallIDList || [];
                            var itemMallIDList = item.MallIDList || [];
                            var intersectCount = itemMallIDList.filter(function (mid) {
                                return userMallIDList.indexOf(mid) !== -1;
                            }).length;
                            if (intersectCount !== itemMallIDList.length) {
                                isModify = false;
                            }
                        }

                        return {
                            ID: item.ID,
                            NickName: item.NickName,
                            Phone: item.Phone,
                            mallName: mallName,
                            tzsd: tzsd,
                            tzpl: tzpl,
                            tzcs: tzcs,
                            isModify: isModify
                        };
                    });

                    var data = {
                        dataList: dataList
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data,
                    });
                    // 模板渲染完成后，加载listview.js并初始化
                    loadListviewAndInit();
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: res.d.PageSize || 10,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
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
        if (!window.confirm('确定删除吗？')) {
            return;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { 'id': id },
            url: mpGlobalUtils.createRequestPath("/Contact/DelByID"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    alert("删除成功！");
                    getlist();
                } else {
                    alert(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    var handForm = function () {
        $("#btnSearch").click(function () {
            getlist();
        })
        getlist();
    }

    return {
        init: function () {
            handForm();
        },
        deleteById: deleteById
    }
}();