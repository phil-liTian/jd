// 渲染列表表格函数
function renderGrantRecordTable(response) {
    console.log('response', response);
    
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }

    // 如果返回的是JSON数据，使用Nunjucks模板渲染
    if (response.Code === 1) {
        var template = $('#GrantRecordListTemplate').html();
        const data = {
            data: response.Data.list,
        }
        var strHtml = nunjucks.renderString(template, data);
        console.log('strHtml', strHtml);
        
        $('#tbGrantRecordList').html(strHtml);  // 只渲染tbody内容

        // 初始化分页控件
        $("#pageContainer").mcPager({
            pageIndex: response.Data.pageIndex,
            pageSize: response.Data.pageSize,
            className: "pagination",
            totalPageCount: response.Data.totalCount,
            ajaxProviderFormat: "searchData({0})"
        });
        
        // 初始化tooltip
        $('[data-toggle="tooltip"]').tooltip();
        return;
    }

    $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align:center;">暂无数据</td></tr></tbody></table></div>');
}

var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&cardNo=" + $('#CardNo').val();
        rqData += "&mobile=" + $('#Mobile').val();
        rqData += "&startCreateTime=" + $('#StartCreateTime').val();
        rqData += "&endCreateTime=" + $('#EndCreateTime').val();
        rqData += "&useChannel=" + $('#UseChannel').val();
        rqData += "&privilegeType=" + $('#PrivilegeType').val();
        rqData += "&privilegeGrantType=" + $('#PrivilegeGrantType').val();
        rqData += "&privilegeID=" + $('#PrivilegeID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/memberPlusPrivilege/grantRecordListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    // 使用新的渲染函数处理响应数据
                    if (typeof renderGrantRecordTable === 'function') {
                        renderGrantRecordTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                        $('[data-toggle="tooltip"]').tooltip();
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //处理表单
    var handleForm = function () {
        initDatePicker($("#CreateTime"), { startTime: $("#StartCreateTime"), endTime: $("#EndCreateTime") });

        $("#btnSearch").click(function () {
            searchData();
        });
    }

    var initDatePicker = function (d, options) {
        $(d).daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),// '2018-02-20 00:00:00',
            "endDate": new Date()//"2017-02-21 00:00:00"
        });
        $(d).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            if (options) {
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.endTime).val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            }
        });
        $(d).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            if (options) {
                $(options.startTime).val('');
                $(options.endTime).val('');
            }
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();

            window.searchData = searchData;
        }
    };
}();