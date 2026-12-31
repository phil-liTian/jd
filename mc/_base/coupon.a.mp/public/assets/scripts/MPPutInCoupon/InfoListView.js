/**
 * MPPutInCoupon Info List View Template Renderer
 * 发券详情列表模板渲染器 - 前后端分离实现
 */

var MPPutInCouponInfoListView = (function() {

    /**
     * XSS 防护 - HTML转义
     * @param {string} text - 需要转义的文本
     * @returns {string} 转义后的文本
     */
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    /**
     * 获取表格HTML
     * @param {Array} list - 列表数据
     * @param {Object} config - 配置信息
     * @returns {string} 表格HTML
     */
    function getTableHtml(list, config) {
        var html = '<table id="table_PageData" class="table table-hover">';
        html += '<thead>';
        html += '<tr>';
        html += '<th>用户ID</th>';
        html += '<th>会员卡号</th>';
        html += '<th>手机号</th>';
        html += '<th>券编号</th>';
        html += '<th>券名称</th>';
        html += '<th>异常用户</th>';
        html += '<th>发券状态</th>';
        html += '<th>描述</th>';
        html += '</tr>';
        html += '</thead>';
        html += '<tbody id="tbody_Data">';

        if (!list || list.length === 0) {
            html += '<tr>';
            html += '<td colspan="999" style="text-align: center;">暂无数据</td>';
            html += '</tr>';
        } else {
            for (var i = 0; i < list.length; i++) {
                var item = list[i];
                html += '<tr>';
                // 用户ID
                html += '<td>' + (item.UserID > 0 ? escapeHtml(String(item.UserID)) : '--') + '</td>';
                // 会员卡号
                html += '<td>' + escapeHtml(item.CardNumber || '') + '</td>';
                // 手机号
                html += '<td>' + escapeHtml(item.PhoneNumber || '') + '</td>';
                // 券编号
                html += '<td>' + escapeHtml(item.CouponRuleNo || '') + '</td>';
                // 券名称
                html += '<td>' + escapeHtml(item.CouponName || '') + '</td>';
                // 异常用户
                html += '<td>' + (item.IsEnable ? '否' : '是') + '</td>';
                // 发券状态
                html += '<td>' + (item.IsSuccess ? '成功' : '失败') + '</td>';
                // 描述
                if (item.IsSuccess) {
                    html += '<td></td>';
                } else {
                    html += '<td title="' + escapeHtml(item.Desc || '') + '" style="max-width: 180px;min-width: 100px;overflow: hidden;white-space: nowrap;text-overflow: ellipsis;">' + escapeHtml(item.Desc || '') + '</td>';
                }
                html += '</tr>';
            }
        }

        html += '</tbody>';
        html += '</table>';
        return html;
    }

    /**
     * 获取列表视图HTML
     * @param {Object} data - 列表数据对象
     * @param {Array} data.list - 列表数据数组
     * @param {Object} data.pager - 分页信息
     * @param {Object} config - 配置信息
     * @returns {string} 生成的HTML字符串
     */
    function getListView(data, config) {
        // 使用传入的数据，如果没有则使用mock数据
        var list = data && data.List ? data.List : mockModelData.list;
        console.log('list',list)
        var html = getTableHtml(list, config);

        // 如果有分页信息，添加分页容器
        // if (data && data.pager) {
        html += '<div id="pager"></div>';
        // }

        return html;
    }

    /**
     * 初始化分页组件
     * @param {Object} pager - 分页信息
     * @param {Function} callback - 分页回调函数
     */
    function initPager(pager, callback) {
        if (!pager) return;

        $("#pager").mcPager({
            pageIndex: pager.pageIndex || 1,
            pageSize: pager.pageSize || 10,
            totalPageCount: pager.totalCount || 0,
            className: "pagination",
            ajaxProviderFormat: callback ? callback.toString() : "List.getList({0})"
        });
    }

    // Mock 配置数据 - 来自 cshtml 中的权限配置
    var mockConfig = {
        hasExportPermission: true,
        groupID: '1'
    };

    // Mock Model数据 - 来自 cshtml 中的 @Model 数据
    var mockModelData = {
        list: [
            {
                UserID: 1001,
                CardNumber: 'CARD001',
                PhoneNumber: '13800138000',
                CouponRuleNo: 'CV001',
                CouponName: '满100减20券',
                IsEnable: true,
                IsSuccess: true,
                Desc: ''
            },
            {
                UserID: 1002,
                CardNumber: 'CARD002',
                PhoneNumber: '13800138001',
                CouponRuleNo: 'CV002',
                CouponName: '满200减50券',
                IsEnable: false,
                IsSuccess: false,
                Desc: '用户不存在'
            }
        ],
        pager: {
            pageIndex: 1,
            pageSize: 10,
            totalCount: 2
        }
    };

    // 公共API
    return {
        getListView: getListView
    };
})();