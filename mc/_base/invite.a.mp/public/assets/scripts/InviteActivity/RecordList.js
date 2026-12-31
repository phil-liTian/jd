/**
 * Record List Page Logic
 * 邀请记录列表页面逻辑
 */

var List = (function() {
    var pageContent = '#divList';
    var getting = false;

    /**
     * 初始化页面
     */
    function init() {
        // 初始化日期选择器
        initDateRangePicker();
        
        // 首次加载数据
        getRecordList();
    }

    /**
     * 初始化日期选择器
     */
    function initDateRangePicker() {
        // 假设项目中已经有日期选择器的初始化逻辑
        // 这里保持与原 RecordList.cshtml 中的 daterangepicker-biglarge 类名一致
    }

    /**
     * 获取邀请记录列表
     * @param {number} pageIndex - 页码（可选，用于分页）
     */
    function getRecordList(pageIndex) {
        if (getting) {
            return;
        }

        // 显示加载中状态
        App.blockUI(pageContent);
        getting = true;

        var postData = {
            IID: $('#IID').val(),
            Name: $('#Name').val(),
            InviteUID: $('#InviteUID').val(),
            InviteMobile: $('#InviteMobile').val(),
            RewardStatus: $('#RewardStatus').val(),
            StartDate: $('#StartDate').val(),
            EndDate: $('#EndDate').val(),
            InviteType: $('#InviteType').val(),
            PageIndex: pageIndex || 1,
            PageSize: 10
        };

        $.ajax({
            type: 'POST',
            data: postData,
            url: '/InviteActivity/ListView',
            success: function(res) {
                App.unblockUI(pageContent);
                getting = false;

                if (res != null && res !== '') {
                    // 使用模板渲染器生成HTML
                    var html = RecordListView.getListView(res.data, res.config);
                    $('#divList').html(html);
                    
                    // 初始化分页组件
                    if (res.pager) {
                        $("#pager").mcPager({
                            pageIndex: res.pager.pageIndex || 1,
                            pageSize: res.pager.pageSize || 10,
                            totalPageCount: res.pager.totalCount || 0,
                            className: 'pagination',
                            ajaxProviderFormat: 'List.getRecordList({0})'
                        });
                    }
                } else {
                    $('#divList').html('暂无数据');
                }
            },
            error: function(res) {
                App.unblockUI(pageContent);
                getting = false;
                $('#divList').html('数据加载失败');
            }
        });
    }

    /**
     * 导出邀请记录列表
     */
    function exportRecordList() {
        var postData = {
            IID: $('#IID').val(),
            Name: $('#Name').val(),
            InviteUID: $('#InviteUID').val(),
            InviteMobile: $('#InviteMobile').val(),
            RewardStatus: $('#RewardStatus').val(),
            StartDate: $('#StartDate').val(),
            EndDate: $('#EndDate').val(),
            InviteType: $('#InviteType').val()
        };

        // 导出逻辑
        var exportUrl = '/InviteActivity/ExportRecordList?' + $.param(postData);
        window.location.href = exportUrl;
    }

    // 公共API
    return {
        init: init,
        getRecordList: getRecordList,
        exportRecordList: exportRecordList
    };
})();