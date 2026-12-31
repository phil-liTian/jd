var AdvertisementMaskListView = (function() {
    /**
     * 生成遮罩广告列表 HTML
     * @param {Array} data - 广告数据列表
     * @param {Object} config - 配置对象
     * @returns {string} HTML 字符串
     */
    var getListView = function(data, config) {
        config = config || {};
        var mallID = config.mallID || '';
        var hasPermission = config.hasPermission !== false;
        var html = '';
        
        if (!data || data.length === 0) {
            html += '<div class="tableinner fixed_table">' +
                    '<table class="table table-striped table-bordered table-hover table-responsive">' +
                    '<thead>' +
                    '<tr>' +
                    '<th style="text-align:left">编号</th>' +
                    '<th style="text-align:left">标题</th>' +
                    '<th style="text-align:left">展示时间</th>' +
                    '<th style="text-align:left">展示位置</th>' +
                    '<th style="text-align:left">适用人群</th>' +
                    '<th style="text-align:left">触发条件</th>' +
                    '<th style="text-align:left">权重</th>' +
                    '<th style="text-align:left">状态</th>' +
                    '<th style="text-align:left">最后修改</th>' +
                    '<th style="text-align:left">操作</th>' +
                    '</tr>' +
                    '</thead>' +
                    '<tbody>' +
                    '<tr>' +
                    '<td colspan="10" style="text-align: left;">暂无数据</td>' +
                    '</tr>' +
                    '</tbody>' +
                    '</table>' +
                    '</div>';
        } else {
            html += '<div class="tableinner fixed_table">' +
                    '<table class="table table-striped table-bordered table-hover table-responsive">' +
                    '<thead>' +
                    '<tr>' +
                    '<th style="text-align:left">编号</th>' +
                    '<th style="text-align:left">标题</th>' +
                    '<th style="text-align:left">展示时间</th>' +
                    '<th style="text-align:left">展示位置</th>' +
                    '<th style="text-align:left">适用人群</th>' +
                    '<th style="text-align:left">触发条件</th>' +
                    '<th style="text-align:left">权重</th>' +
                    '<th style="text-align:left">状态</th>' +
                    '<th style="text-align:left">最后修改</th>' +
                    '<th style="text-align:left">操作</th>' +
                    '</tr>' +
                    '</thead>' +
                    '<tbody>';
            
            for (var i = 0; i < data.length; i++) {
                var item = data[i];
                html += '<tr>' +
                    '<td style="text-align:left">' + (item.ID || '') + '</td>' +
                    '<td style="text-align:left">' + (item.Title || '') + '</td>' +
                    '<td style="text-align:left">' + 
                        formatDateTime(item.StartTime) + ' 至 ' + formatDateTime(item.EndTime) + 
                    '</td>' +
                    '<td style="text-align:left">' + (item.PageName || '') + '</td>' +
                    '<td style="text-align:left">' + getUserGroupDesc(item.UserGroup) + '</td>' +
                    '<td style="text-align:left">' + getTriggerDesc(item.Trigger) + '</td>' +
                    '<td style="text-align:left">' + (item.Rank || 0) + '</td>' +
                    '<td style="text-align:left">' + getStatusDesc(item.Status) + '</td>' +
                    '<td style="text-align:left">' + 
                        formatFullDateTime(item.UpdateTime) + '，' + (item.Updator || item.Creator || '') + 
                    '</td>' +
                    '<td style="text-align:left">';
                
                if (hasPermission) {
                    var editUrl = '/a/content/Advers/AdsMask/AdvertisementMaskEdit?mallID=' + mallID + '&groupID=7&id=' + item.ID;
                    var newStatus = item.Status === 1 ? 0 : 1;
                    var statusIcon = item.Status === 1 ? 'icon-unlock' : 'icon-lock';
                    var statusText = item.Status === 1 ? '禁用' : '启用';
                    
                    html += '<a data-href="' + editUrl + '" href="javascript:void(0)" class="btn default btn-xs blue"><i class="icon-edit"></i>编辑</a>' +
                        '<a href="javascript:void(0)" class="btn default btn-xs blue" onclick="List.changeStatus(' + item.ID + ',' + newStatus + ')">' +
                        '<i class="' + statusIcon + '"></i>' + statusText +
                        '</a>';
                } else {
                    html += '<span>空</span>';
                }
                
                html += '</td></tr>';
            }
            
            html += '</tbody></table></div>';
        }
        
        return html;
    };
    
    /**
     * 格式化日期时间（yyyy-MM-dd HH:mm）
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
            return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes;
        } catch (e) {
            return dateStr;
        }
    }
    
    /**
     * 格式化完整日期时间（yyyy-MM-dd HH:mm:ss）
     */
    function formatFullDateTime(dateStr) {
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
        getListView: getListView
    };
})();