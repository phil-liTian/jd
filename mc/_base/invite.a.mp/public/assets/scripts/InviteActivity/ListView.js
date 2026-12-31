/**
 * InviteActivity List View Template Renderer
 * 邀请活动列表模板渲染器 - 前后端分离实现
 */

var InviteActivityListView = (function() {
    
    /**
     * XSS 防护 - HTML转义
     * @param {string} text - 需要转义的文本
     * @returns {string} 转义后的文本
     */
    function escapeHtml(text) {
        if (!text) return '';
        var div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    /**
     * 格式化日期时间
     * @param {string} dateStr - 日期字符串
     * @returns {string} 格式化后的日期时间
     */
    function formatDateTime(dateStr) {
        if (!dateStr) return '';
        try {
            var date = new Date(dateStr);
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            var hours = String(date.getHours()).padStart(2, '0');
            var minutes = String(date.getMinutes()).padStart(2, '0');
            var seconds = String(date.getSeconds()).padStart(2, '0');
            return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
        } catch (e) {
            return dateStr;
        }
    }

    /**
     * 获取邀新方式显示文本
     * @param {number} activityType - 活动类型
     * @returns {string} 显示文本
     */
    function getActivityTypeText(activityType) {
        // 0: 邀请注册拉新, 1: 邀请关注企微
        return activityType === 1 ? '邀请关注企微' : '邀请注册拉新';
    }

    /**
     * 获取状态显示文本
     * @param {number} status - 状态值
     * @returns {string} 显示文本
     */
    function getStatusText(status) {
        // 1: 已下线, 2: 已上线
        return status === 2 ? '已上线' : '已下线';
    }

    /**
     * 获取操作按钮文本
     * @param {number} status - 状态值
     * @returns {string} 按钮文本
     */
    function getActionText(status) {
        return status === 2 ? '查看' : '编辑';
    }

    /**
     * 获取上线/下线按钮文本
     * @param {number} status - 状态值
     * @returns {string} 按钮文本
     */
    function getChangeStatusText(status) {
        return status === 2 ? '下线' : '上线';
    }

    /**
     * 获取上线/下线图标
     * @param {number} status - 状态值
     * @returns {string} 图标类名
     */
    function getChangeStatusIcon(status) {
        return status === 2 ? 'icon-arrow-down' : 'icon-arrow-up';
    }

    /**
     * 获取编辑URL
     * @param {string} id - 活动ID
     * @param {string} mallID - 项目ID
     * @param {string} groupID - 分组ID
     * @returns {string} 编辑URL
     */
    function getEditUrl(id, mallID, groupID) {
        return Menu.sitePath + '/InviteActivity/EditInvite?id=' + id + '&mallID=' + mallID + '&groupID=' + groupID;
    }

    /**
     * 获取查看邀请记录URL
     * @param {string} id - 活动ID
     * @param {string} mallID - 项目ID
     * @param {string} groupID - 分组ID
     * @returns {string} 查看邀请记录URL
     */
    function getRecordListUrl(id, mallID, groupID) {
        return Menu.sitePath + '/InviteActivity/RecordList?iid=' + id + '&mallid=' + mallID + '&groupID=' + groupID;
    }

    /**
     * 获取表头HTML
     * @param {Object} config - 配置信息
     * @param {boolean} config.hasFriendsReward - 是否有被邀请人奖励权限
     * @returns {string} 表头HTML
     */
    function getTableHeader(config) {
        var html = '<div class="tableinner fixed_table" style="overflow:auto;">';
        html += '<table class="table table-striped table-bordered table-hover">';
        html += '<thead>';
        html += '<tr>';
        html += '<th>邀请活动名称</th>';
        html += '<th>有效期</th>';
        html += '<th>邀新方式</th>';
        html += '<th>设置奖励</th>';
        if (config.hasFriendsReward) {
            html += '<th>被邀请人设置奖励</th>';
        }
        html += '<th>状态</th>';
        html += '<th>最后修改</th>';
        html += '<th>操作</th>';
        html += '</tr>';
        html += '</thead>';
        return html;
    }

    /**
     * 获取表格主体HTML
     * @param {Array} list - 列表数据
     * @param {Object} config - 配置信息
     * @returns {string} 表格主体HTML
     */
    function getTableBody(list, config) {
        if (!list || list.length === 0) {
            var colspan = config.hasFriendsReward ? 8 : 7;
            return '<tbody><tr><td colspan="' + colspan + '" style="text-align: center;">暂无数据</td></tr></tbody>';
        }

        var html = '<tbody>';
        for (var i = 0; i < list.length; i++) {
            var item = list[i];
            html += '<tr>';
            html += '<td>' + escapeHtml(item.Name || '') + '</td>';
            
            // 有效期
            var startTime = formatDateTime(item.StartTime);
            var endTime = formatDateTime(item.EndTime);
            html += '<td>' + escapeHtml(startTime) + '~' + escapeHtml(endTime) + '</td>';
            
            // 邀新方式
            html += '<td>' + escapeHtml(getActivityTypeText(item.ActivityType)) + '</td>';
            
            // 设置奖励
            html += '<td>' + escapeHtml(item.txtRewardContent || '') + '</td>';
            
            // 被邀请人设置奖励（根据权限显示）
            if (config.hasFriendsReward) {
                html += '<td>' + escapeHtml(item.txtRewardContentFriends || '') + '</td>';
            }
            
            // 状态
            html += '<td>' + escapeHtml(getStatusText(item.Status)) + '</td>';
            
            // 最后修改
            var updateTime = formatDateTime(item.UpdateTime);
            var operator = escapeHtml(item.Updator || item.Creator || '');
            html += '<td class="tac">' + escapeHtml(updateTime) + '，' + operator + '</td>';
            
            // 操作
            html += '<td>';
            var editUrl = getEditUrl(item.ID, item.MallID, config.groupID);
            var recordListUrl = getRecordListUrl(item.ID, item.MallID, config.groupID);
            
            html += '<a data-href="' + editUrl + '" class="btn default btn-xs purple"><i class="icon-edit"></i>' + getActionText(item.Status) + '</a>';
            html += '<a class="btn default btn-xs purple" data-status="' + item.Status + '" onclick="List.ChangeStatus(\'' + item.ID + '\',this)" href="javascript:void(0);"><i class="' + getChangeStatusIcon(item.Status) + '"></i>' + getChangeStatusText(item.Status) + '</a>';
            html += '<a data-href="' + recordListUrl + '" class="btn btn-xs default black" onclick=""><i class="icon-eye-open"></i>查看邀请记录</a>';
            
            html += '</td>';
            html += '</tr>';
        }
        html += '</tbody>';
        return html;
    }

    /**
     * 获取表格尾部HTML
     * @returns {string} 表格尾部HTML
     */
    function getTableFooter() {
        var html = '</table></div>';
        html += '<div id="pager"></div>';
        return html;
    }

    /**
     * Mock 数据 - 非Model数据（配置信息）
     * 来自 ListView.cshtml 中的权限配置和ViewBag
     */
    var mockConfig = {
        // 是否有配置被邀请人获取奖励的权限
        hasFriendsReward: true,
        // 分组ID
        groupID: 'default_group'
    };

    /**
     * Mock 数据 - Model数据
     * 来自 ListView.cshtml 中的 @Model 数据
     */
    var mockModelData = {
        list: [
            {
                ID: 'INV001',
                MallID: 'M001',
                Name: '测试邀请活动',
                ActivityType: 0,
                Status: 1,
                StartTime: '2025-01-01T00:00:00',
                EndTime: '2025-12-31T23:59:59',
                UpdateTime: '2025-01-15T10:30:00',
                Creator: 'admin',
                Updator: 'admin',
                txtRewardContent: '优惠券:满100减20',
                txtRewardContentFriends: '优惠券:满50减10'
            },
            {
                ID: 'INV002',
                MallID: 'M001',
                Name: '企微邀请活动',
                ActivityType: 1,
                Status: 2,
                StartTime: '2025-02-01T00:00:00',
                EndTime: '2025-03-31T23:59:59',
                UpdateTime: '2025-01-20T15:45:00',
                Creator: 'user001',
                Updator: 'user002',
                txtRewardContent: '积分:1000',
                txtRewardContentFriends: '积分:500'
            }
        ],
        pager: {
            pageIndex: 1,
            pageSize: 10,
            totalCount: 2
        }
    };

    /**
     * 获取列表视图HTML
     * @param {Object} data - 列表数据对象
     * @param {Array} data.list - 列表数据数组
     * @param {Object} data.pager - 分页信息
     * @param {Object} config - 配置信息
     * @returns {string} 生成的HTML字符串
     */
    function getListView(data, config) {
        // 开发阶段：使用 mock 数据替代
        data = mockModelData;
        config = mockConfig;
        
        var html = '';
        html += getTableHeader(config);
        html += getTableBody(data.list, config);
        html += getTableFooter();
        
        return html;
    }

    // 公共API
    return {
        getListView: getListView
    };
})();