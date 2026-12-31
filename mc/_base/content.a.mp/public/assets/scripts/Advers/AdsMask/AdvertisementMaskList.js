var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {

        // 直接使用 JS 方式渲染列表
        var renderListView = function (data) {
            return AdvertisementMaskListView.getListView(data.dataList, {
                mallID: data.mallID,
                hasPermission: data.hasPermission
            });
        };
        var startTime = $('#startTime').val();
        var endTime = $('#endTime').val();
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallID: Menu.mallID || $("#mallID").val(),
            title: $("#title").val(),
            refPageId: $('#refPage').val(),
            userGroup: $('#userGroup').val(),
            startTime: startTime ? `${startTime} 00:00:00` : '',
            endTime: endTime ? `${endTime} 23:59:59` : '',
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            url: "/api/content/advers/advertisementMaskListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (res.d.bizCode==1) {
                        // 使用 nunjucks 渲染 JSON 数据
                        var data = res.d.data;
                        var html = renderListView({
                            dataList: data.data,
                            pager: { pageIndex: data.pageIndex, pageSize: data.pageSize, totalCount: data.totalCount },
                            mallID: postData.mallID,
                            hasPermission: res.hasPermission || true
                        });
                        setTimeout(() => {
                            $("#divList").html(html);
                            
                            // 初始化分页组件
                            if (data) {
                                $("#pager").mcPager({
                                    pageIndex: data.pageIndex || 1,
                                    pageSize: data.pageSize || 10,
                                    totalPageCount: data.totalCount || 0,
                                    className: "pagination",
                                    ajaxProviderFormat: "List.getList({0})"
                                });
                            }
                        }, 300)
                        
                    } else {
                        // 兼容旧版：直接显示返回的 HTML
                        $("#divList").html(res);
                    }
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handleForm = function () {
        $("#btnSearch").click(function () {
            getList();
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $('#isOpenAdsMask').change(function () {
            isOpenAdsMask();
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {
        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/content/advers/advertisementMaskChangeStatus",
            success: function (res) {
                if (res && res.d && res.d.data) {
                    getList();
                }else {
                    App.showTips(res?.d?.msg);
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    //加载页面位置配置数据
    var getPageLocationListData = function () {
        $.ajax({
            url: "/api/content/advers/pageLocationGetAllListData",
            type: "POST",
            data: {},
            success: function (res) {
                var dataList = res.d.data
                if (dataList != null) {
                    $.each(dataList, function (index, item) {
                        var id = item.id ;
                        var name = item.pageName;
                        $("#refPage").append("<option value='" + id + "'>" + name + "</option>");
                    });
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }

    //是否开启遮罩广告
    var isOpenAdsMask = function () {

        var rqData = {
            mallID: Menu.mallID || $("#mallID").val(),
            isOpenAdsMask: $("#isOpenAdsMask").is(':checked'),
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/content/advers/isOpenAdsMask",
            success: function (res) {
            },
            error: function (res) {
            }
        });
    }

    var getMask = function () {
        $.ajax({
            type: "POST",
            data: {
                mallID: Number(Menu.mallID)
            },
            async: false,
            url: "/api/content/advers/advertisementMaskList",
            success: function (res) {
                if (res?.d?.data) {
                    var container = document.getElementById('open');
                    var template = document.getElementById('open-template');
                    container.innerHTML = nunjucks.renderString(template.innerHTML, {
                        isOpenAdsMask: res.d.data.isOpenAdsMask
                    });
                    $('.make-switch').bootstrapSwitch()
                    $('#isOpenAdsMask').change(function () {
                        isOpenAdsMask();
                    });
                }
            },
            error: function (res) {
                
            }
        });
    }

    //同步多图片数据
    var updateAdsMaskPhoto = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            url: "/api/content/advers/updateAdsMaskPhoto",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("同步数据成功");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var sortBy = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        } else {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        }
        sortBy = name;

        getList();
    }

        
    /**
     * 获取用户群体描述
     * 1: 不限制, 2: 未登录用户, 3: 登录用户, 4: 非会员, 5: 会员
     */
    function getUserGroupDesc(userGroup) {
        var desc = {
            1: '不限制',
            2: '未登录用户',
            3: '登录用户',
            4: '非会员',
            5: '会员'
        };
        return desc[userGroup] || '';
    }
    
    /**
     * 获取触发条件描述
     * 1: 首次进入, 2: 每次进入
     */
    function getTriggerDesc(trigger) {
        var desc = {
            1: '首次进入',
            2: '每次进入'
        };
        return desc[trigger] || '';
    }
    
    /**
     * 获取状态描述
     * 1: 启用, 0: 禁用
     */
    function getStatusDesc(status) {
        var desc = {
            1: '启用',
            0: '禁用'
        };
        return desc[status] || '';
    }

    return {
        init: function () {
            //$('.make-switch').bootstrapSwitch(); UI3.0公共js已经初始化
            handleForm();
            getPageLocationListData();
            getList();
            getMask()
        },
        //getPageLocationListData: getPageLocationListData,
        getList: getList,
        changeStatus: changeStatus,
        updateAdsMaskPhoto: updateAdsMaskPhoto,
        handleForm: handleForm,
    };
}();