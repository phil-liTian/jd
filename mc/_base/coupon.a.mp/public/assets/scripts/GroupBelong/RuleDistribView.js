var GroupBelongRuleDistribView = (function () {
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
    }

    function getTableHeader() {
        var html = '<div class="x-responsive">';
        html += '<table id="table_belongMall" class="table table-hover">';
        html += '<tr>';
        html += '<th>序号</th>';
        html += '<th>mallid</th>';
        html += '<th>项目名</th>';
        html += '<th>已分配至项目库存</th>';
        html += '<th>项目剩余可用库存</th>';
        html += '<th>券库存新增分配</th>';
        html += '</tr>';
        return html;
    }

    function getTableBody(list) {
        var html = '<tbody>';

        if (!list || list.length === 0) {
            html += '<tr><td colspan="999" style="text-align: center;">暂无数据</td></tr>';
            html += '</tbody>';
            return html;
        }

        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            html += '<tr name="tr_content" data-ruleid="' + escapeHtml(item.RuleID) + '" data-mallid="' + escapeHtml(item.MallID) + '">';
            html += '<td>' + escapeHtml(item.RuleID) + '</td>';
            html += '<td>' + escapeHtml(item.MallID) + '</td>';
            html += '<td>' + escapeHtml(item.MallName) + '</td>';
            html += '<td>' + escapeHtml(item.StoreCount) + '</td>';
            html += '<td>' + escapeHtml(item.StoreOverCount) + '</td>';
            html += '<td><input type="number" value="' + escapeHtml(item.AddStoreCount || '') + '" name="txt_addStoreCount" data-integer="positiveInteger" class="form-control" /></td>';
            html += '</tr>';
        }

        html += '</tbody>';
        return html;
    }

    function getTableFooter(pagerHtml) {
        var html = '</table></div>';
        html += pagerHtml || '';
        return html;
    }

    function getListView(data) {
        data = data || {};
        var list = data.list || data.List && data.List.data || [];
        var pagerHtml = data.pagerHtml || data.Page || data.pager || '';

        var html = '';
        html += getTableHeader();
        html += getTableBody(list);
        html += getTableFooter(pagerHtml);
        return html;
    }

    return {
        getListView: getListView
    };
})();