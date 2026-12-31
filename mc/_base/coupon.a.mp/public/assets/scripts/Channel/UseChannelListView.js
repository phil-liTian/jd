var UCListView = (function () {

    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
    }

    function getTableHeader() {
        var html = '<div class="x-responsive">';
        html += '<table class="table table-hover">';
        html += '<tr>';
        html += '<th>编号</th>';
        html += '<th>渠道名称</th>';
        html += '<th>渠道类型</th>';
        html += '<th>对应项目ID</th>';
        html += '<th>描述</th>';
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
            html += '<tr>';
            html += '<td>' + escapeHtml(item.Id) + '</td>';
            html += '<td>' + escapeHtml(item.Name) + '</td>';
            html += '<td>' + escapeHtml(item.ChannelTypeDesc) + '</td>';
            html += '<td>' + escapeHtml(item.MallIDListText) + '</td>';
            html += '<td>' + escapeHtml(item.Desc) + '</td>';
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
        var list = data || [];
        var pagerHtml = data.pagerHtml || '';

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