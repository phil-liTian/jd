/**
 * Record List View Template Renderer
 * 邀请记录列表模板渲染器 - 前后端分离实现
 */

var RecordListView = (function() {
    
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
     * 获取表头HTML
     * @param {Object} config - 配置信息
     * @returns {string} 表头HTML
     */
    function getTableHeader(config) {
        var html = '<div class="tableinner fixed_table" style="overflow:auto;">';
        html += '<table class="table table-striped table-bordered table-hover">';
        html += '<thead>';
        html += '<tr>';
        html += '<th>邀请活动名称</th>';
        html += '<th>邀请成功时间</th>';
        html += '<th>邀请人ID</th>';
        html += '<th>邀请人手机号</th>';
        html += '<th>被邀请人ID</th>';
        html += '<th>被邀请人手机号</th>';
        html += '<th>已获奖励</th>';
        html += '<th>邀新方式</th>';
        html += '<th>奖励发放状态</th>';
        html += '<th>操作</th>';
        html += '</tr>';
        html += '</thead>';
        return html;
    }

    /**
     * 获取邀新方式文本
     * @param {number} inviteType - 邀请类型
     * @returns {string} 邀新方式文本
     */
    function getInviteTypeText(inviteType) {
        // 对应原始代码中的: record.InviteType == InviteRecordType.WXInvite ? "邀请关注企微" :"邀请注册拉新"
        // 假设 4 代表 WXInvite，0 代表注册拉新
        if (inviteType == 4) {
            return '邀请关注企微';
        }
        return '邀请注册拉新';
    }

    /**
     * 获取奖励发放状态描述
     * @param {number} rewardStatus - 奖励状态
     * @returns {string} 状态描述
     */
    function getRewardStatusDesc(rewardStatus) {
        // 对应原始代码中的: record.RewardStatus.GetDesc()
        var statusMap = {
            '-2': '发放失败',
            '0': '未发放',
            '2': '发放成功',
            '3': '部分成功'
        };
        return statusMap[rewardStatus] || '-';
    }

    /**
     * 获取已获奖励文本
     * @param {Object} record - 记录对象
     * @returns {string} 奖励文本
     */
    function getRewardText(record) {
        // 对应原始代码中的奖励拼接逻辑
        var reward = '';
        if (record.IsRewardBonus) {
            reward += '积分+';
        }
        if (record.IsRewardGame) {
            reward += '抽奖机会+';
        }
        if (record.IsRewardCoupon) {
            reward += '券+';
        }
        if (record.IsRewardTuan) {
            reward += '团购+';
        }
        if (record.IsRewardManZeng) {
            reward += '满赠';
        }
        return reward.length > 0 ? reward.replace(/\+$/, '') : '-';
    }

    /**
     * 获取表格主体HTML
     * @param {Array} list - 列表数据
     * @param {Object} config - 配置信息
     * @returns {string} 表格主体HTML
     */
    function getTableBody(list, config) {
        if (!list || list.length === 0) {
            return '<tbody><tr><td colspan="10" style="text-align: center;">暂无邀请记录</td></tr></tbody>';
        }

        var html = '<tbody>';
        for (var i = 0; i < list.length; i++) {
            var item = list[i];
            html += '<tr>';
            html += '<td>' + escapeHtml(item.ActivityName || '') + '</td>';
            html += '<td>' + formatDateTime(item.InviteTime) + '</td>';
            html += '<td>' + escapeHtml(item.InviteUID || '') + '</td>';
            html += '<td>' + escapeHtml(item.InviteMobile || '') + '</td>';
            html += '<td>' + escapeHtml(item.BeInviteUID || '') + '</td>';
            html += '<td>' + escapeHtml(item.BeInviteMobile || '') + '</td>';
            
            // 奖励发放状态为 0 (NotReward) 时显示 "-"
            if (item.RewardStatus == 0) {
                html += '<td>-</td>';
            } else {
                html += '<td>' + getRewardText(item) + '</td>';
            }
            
            html += '<td>' + getInviteTypeText(item.InviteType) + '</td>';
            html += '<td>' + (item.RewardStatus == 0 ? '-' : getRewardStatusDesc(item.RewardStatus)) + '</td>';
            
            // 操作列 - 当 RewardStatus != 0 (NotReward) 时显示查看按钮
            html += '<td>';
            if (item.RewardStatus != 0) {
                var rewardUrl = '/InviteActivity/Reward?rid=' + encodeURIComponent(item.ID) + 
                               '&mallId=' + encodeURIComponent(item.MallID) + 
                               '&groupid=' + encodeURIComponent(config.groupID);
                html += '<a class="btn btn-xs default black" href="' + rewardUrl + '"><i class="icon-eye-open"></i>查看</a>';
            }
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
     * 来自 RecordListView.cshtml 中的 ViewBag.groupID
     */
    var mockConfig = {
        groupID: 'group001'
    };

    /**
     * Mock 数据 - Model数据
     * 来自 RecordListView.cshtml 中的 @Model 数据
     */
    var mockModelData = {
        list: [
            {
                ID: 'REC001',
                MallID: 'M001',
                ActivityName: '春节邀请活动',
                InviteTime: '2024-01-15 10:30:00',
                InviteUID: 'U001',
                InviteMobile: '138****1234',
                BeInviteUID: 'U002',
                BeInviteMobile: '139****5678',
                IsRewardBonus: true,
                IsRewardGame: false,
                IsRewardCoupon: true,
                IsRewardTuan: false,
                IsRewardManZeng: false,
                InviteType: 0,
                RewardStatus: 2
            },
            {
                ID: 'REC002',
                MallID: 'M001',
                ActivityName: '春节邀请活动',
                InviteTime: '2024-01-15 11:20:00',
                InviteUID: 'U003',
                InviteMobile: '137****9012',
                BeInviteUID: 'U004',
                BeInviteMobile: '136****3456',
                IsRewardBonus: false,
                IsRewardGame: true,
                IsRewardCoupon: false,
                IsRewardTuan: true,
                IsRewardManZeng: false,
                InviteType: 4,
                RewardStatus: 3
            },
            {
                ID: 'REC003',
                MallID: 'M001',
                ActivityName: '春节邀请活动',
                InviteTime: '2024-01-15 14:00:00',
                InviteUID: 'U005',
                InviteMobile: '135****7890',
                BeInviteUID: 'U006',
                BeInviteMobile: '134****2345',
                IsRewardBonus: false,
                IsRewardGame: false,
                IsRewardCoupon: false,
                IsRewardTuan: false,
                IsRewardManZeng: false,
                InviteType: 0,
                RewardStatus: 0
            }
        ],
        pager: {
            pageIndex: 1,
            pageSize: 10,
            totalCount: 3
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