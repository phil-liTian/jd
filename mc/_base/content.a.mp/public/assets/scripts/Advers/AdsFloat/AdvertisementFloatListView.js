/**
 * AdvertisementFloat List View Template Renderer
 * 浮动广告列表模板渲染器 - 前后端分离实现
 */

var AdvertisementFloatListView = (function() {
    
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
     * @returns {string} 格式化后的日期时间 (yyyy-MM-dd HH:mm:ss)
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
     * 格式化日期时间（到分钟）
     * @param {string} dateStr - 日期字符串
     * @returns {string} 格式化后的日期时间 (yyyy-MM-dd HH:mm)
     */
    function formatDateTimeMin(dateStr) {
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
     * 获取状态描述
     * @param {number} status - 状态值
     * @returns {string} 状态描述
     */
    function getStatusDesc(status) {
        var statusMap = {
            1: '正常',
            0: '冻结',
        };
        return statusMap[status] || '';
    }

    /**
     * 获取适用人群描述
     * @param {number} userGroup - 用户组类型
     * @returns {string} 描述
     */
    function getUserGroupDesc(userGroup) {
        var groupMap = {
            0: '',
            1: '普通用户',
            2: '会员',
            3: 'VIP'
        };
        return groupMap[userGroup] || '';
    }

    /**
     * 获取触发条件描述
     * @param {number} trigger - 触发条件
     * @returns {string} 描述
     */
    function getTriggerDesc(trigger) {
        var triggerMap = {
            0: '',
            1: '进入页面',
            2: '滚动',
            3: '点击'
        };
        return triggerMap[trigger] || '';
    }

    /**
     * 获取展示环境描述
     * @param {string} environment - 环境字符串
     * @returns {string} 描述
     */
    function getEnvironmentDesc(environment) {
        if (!environment) return '';
        if (environment === '1,2,3') return '全部环境';
        if (environment === '') return '';
        
        var environmentDesc = {
            1: '微信',
            2: 'APP',
            3: '其他环境'
        };
        
        var envArr = environment.split(',');
        var result = [];
        for (var i = 0; i < envArr.length; i++) {
            var key = parseInt(envArr[i]);
            if (environmentDesc[key]) {
                result.push(environmentDesc[key]);
            }
        }
        return result.join(', ');
    }

    /**
     * 获取表头HTML
     * @returns {string} 表头HTML
     */
    function getTableHeader() {
        var html = '<div class="tableinner fixed_table">';
        html += '<table class="table table-striped table-bordered table-hover table-responsive">';
        html += '<thead>';
        html += '<tr>';
        html += '<th style="text-align:left">编号</th>';
        html += '<th style="text-align:left">标题</th>';
        html += '<th style="text-align:left">展示时间</th>';
        html += '<th style="text-align:left">展示位置</th>';
        html += '<th style="text-align:left">适用人群</th>';
        html += '<th style="text-align:left">触发条件</th>';
        html += '<th style="text-align:left">打开内容</th>';
        html += '<th style="text-align:left">展示环境</th>';
        html += '<th style="text-align:left">权重</th>';
        html += '<th style="text-align:left">状态</th>';
        html += '<th style="text-align:left">最后修改</th>';
        html += '<th style="text-align:left">操作</th>';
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
            return '<tbody><tr><td colspan="13" style="text-align: left;">暂无数据</td></tr></tbody>';
        }

        var html = '<tbody>';
        for (var i = 0; i < list.length; i++) {
            var item = list[i];
            html += '<tr>';
            html += '<td style="text-align:left">' + escapeHtml(item.ID || '') + '</td>';
            html += '<td style="text-align:left">' + escapeHtml(item.Title || '') + '</td>';
            html += '<td style="text-align:left">' + formatDateTimeMin(item.StartTime) + '至' + formatDateTimeMin(item.EndTime) + '</td>';
            html += '<td style="text-align:left">' + escapeHtml(item.PageName || '') + '</td>';
            html += '<td style="text-align:left">' + getUserGroupDesc(item.UserGroup) + '</td>';
            html += '<td style="text-align:left">' + getTriggerDesc(item.Trigger) + '</td>';
            html += '<td style="text-align:left">' + escapeHtml(item.SysfunctionResText || '') + '</td>';
            html += '<td style="text-align:left">' + getEnvironmentDesc(item.Environment) + '</td>';
            html += '<td style="text-align:left">' + escapeHtml(item.Rank || '') + '</td>';
            html += '<td style="text-align:left">' + getStatusDesc(item.Status) + '</td>';
            html += '<td style="text-align:left">' + formatDateTime(item.UpdateTime) + '，' + escapeHtml(item.Updator || item.Creator || '') + '</td>';
            html += '<td style="text-align:left">';
            
            // 编辑按钮
            if (config && config.permiss_edit) {
                html += '<a data-href="/a/content/Advers/AdsFloat/AdvertisementFloatEdit?mallID=' + (config.mallID || '') + '&groupID=7&id=' + item.ID + '" href="javascript:void(0)" class="btn default btn-xs blue "><i class="icon-edit"></i>编辑</a>';
            }
            
            // 状态切换按钮
            if (config && config.permiss_disabled) {
                var newStatus = item.Status === 0 ? 1 : 0; // 0=正常, 1=冻结
                var iconClass = item.Status === 1 ? 'icon-lock' : 'icon-unlock';
                var statusText = item.Status === 1 ? '冻结' : '正常';
                html += '<a href="javascript:void(0)" class="btn default btn-xs blue " onclick="List.changeStatus(' + item.ID + ',' + newStatus + ')">';
                html += '<i class="' + iconClass + '"></i>';
                html += statusText;
                html += '</a>';
            }
            
            // 删除按钮
            if (config && config.permiss_del) {
                html += '<a href="javascript:void(0)" class="btn default btn-xs blue " onclick="List.delFloat(' + item.ID + ')">';
                html += '<i class="fa fa-trash-o fa-lg"></i>';
                html += '删除';
                html += '</a>';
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
     * 来自 ListView.cshtml 中的权限配置和ViewBag
     */
    var mockConfig = {
        mallID: 'M001',
        permiss_edit: true,
        permiss_del: true,
        permiss_disabled: true
    };

    /**
     * Mock 数据 - Model数据
     * 来自 ListView.cshtml 中的 @Model 数据
     */
    var mockModelData = {
        list: [
            {
                ID: '1',
                Title: '示例浮动广告',
                StartTime: '2026-03-01T10:00:00',
                EndTime: '2026-03-31T23:59:59',
                PageName: '首页',
                UserGroup: 0,
                Trigger: 1,
                SysfunctionResText: '跳转到活动页',
                Environment: '1,2',
                Rank: '10',
                Status: 0,
                UpdateTime: '2026-03-24T10:30:00',
                Updator: '管理员',
                Creator: '测试用户'
            }
        ],
        pager: {
            pageIndex: 1,
            pageSize: 10,
            totalCount: 1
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
        
        var html = '';
        html += getTableHeader();
        html += getTableBody(data.list, config);
        html += getTableFooter();
        
        return html;
    }

    // 公共API
    return {
        getListView: getListView
    };
})();