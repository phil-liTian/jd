var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var startTime = $('#startTime').val();
        var endTime = $('#endTime').val();
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallID: Menu.mallID,
            title: $("#title").val(),
            refPageId: $('#refPage').val(),
            userGroup: $('#userGroup').val(),
            startTime: startTime ? `${startTime} 00:00:00` : '',
            endTime: endTime ? `${endTime} 23:59:59` : '',
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            contentType: 'application/json',
            data: JSON.stringify(postData),
            async: false,
            url: "/api/content/advers/advertisementFloatListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res?.d?.data) {
                    // 使用新的视图渲染器
                    var html = AdvertisementFloatListView.getListView({
                        list: res.d.data,
                        pager: {
                            pageIndex: pageIndex,
                            pageSize: 10,
                            totalCount: res.d.totalCount || 0
                        }
                    }, {
                        mallID: Menu.mallID,
                        permiss_edit: true,
                        permiss_del: true,
                        permiss_disabled: true
                    });
                    setTimeout(() => {
                        $("#divList").html(html);
                        $("#pager").mcPager({
                            pageIndex: pageIndex,
                            pageSize: 10,
                            totalPageCount: res.d.totalCount || 0,
                            className: "pagination",
                            ajaxProviderFormat: "List.getList({0})"
                        });
                    }, 300)
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var getFloat = function () {
        $.ajax({
            type: "POST",
            data: {
                mallID: Number(Menu.mallID)
            },
            async: false,
            url: "/api/content/advers/advertisementFloatList",
            success: function (res) {
                if (res?.d?.data) {
                    var container = document.getElementById('open');
                    var template = document.getElementById('open-template');
                    container.innerHTML = nunjucks.renderString(template.innerHTML, {
                        IsOpenAdsFloat: res.d.data.IsOpenAdsFloat
                    });
                    $('.make-switch').bootstrapSwitch()
                    $('#IsOpenAdsFloat').change(function () {
                        IsOpenAdsFloat();
                    });
                }
            },
            error: function (res) {
                
            }
        });
    }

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
            },1);
            $(this).parent().parent().find("input").val("");
        });

        $('#IsOpenAdsFloat').change(function () {
            IsOpenAdsFloat();
        });
    }
    //删除
    var delFloat = function (id) {
        $('#divConfirmFloat').modal('show');
        $("#btnConfirm").one("click", function () {
            $.ajax({
                type: "POST",
                data: {id:id},
                url: "/api/content/advers/del",
                success: function (res) {
                    if (res?.d) {
                        if (res.d?.data) {
                            getList();
                        }
                        else {
                            App.showTips(res.d.msg);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('状态修改失败，请重试!');
                }
            });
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
            url: "/api/content/advers/advertisementFloatChangeStatus",
            success: function (res) {
                if (res?.d?.data) {
                    getList();
                }
                else {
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
            url: "/api/content/advers/pageLocationGetAllListData/v2",
            type: "POST",
            data: {},
            success: function (res) {
                if (res?.d?.data) {
                    $.each(res.d.data, function (index, item) {
                        $("#refPage").append("<option value='" + item.id + "'>" + item.pageName + "</option>");
                    });
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }

    //是否开启浮动广告
    var IsOpenAdsFloat = function () {

        var rqData = {
            mallId: Menu.mallID,
            isOpenAdsFloat: $("#IsOpenAdsFloat").is(':checked'),
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/content/advers/isOpenAdsFloat",
            success: function (res) {
            },
            error: function (res) {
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

    return {
        init: function () {
            
            handleForm();
            //$('.make-switch').bootstrapSwitch();
            getFloat();
            
            getPageLocationListData();
            getList(); 
        },
        //getPageLocationListData: getPageLocationListData,
        getList: getList,
        changeStatus: changeStatus,
        delFloat: delFloat,
    };
}();