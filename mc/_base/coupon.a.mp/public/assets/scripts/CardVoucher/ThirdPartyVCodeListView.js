var TPVCLListView = (function () {
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
    }

    function pad2(value) {
        value = Number(value) || 0;
        return value < 10 ? ('0' + value) : String(value);
    }

    function formatDateTime(dateStr) {
        if (!dateStr) return '';
        var raw = String(dateStr);
        if (raw.indexOf('0001-01-01') > -1) return '';
        try {
            var date = new Date(raw);
            if (isNaN(date.getTime())) return escapeHtml(raw);
            return date.getFullYear() + '-' + pad2(date.getMonth() + 1) + '-' + pad2(date.getDate()) + ' '
                + pad2(date.getHours()) + ':' + pad2(date.getMinutes()) + ':' + pad2(date.getSeconds());
        } catch (e) {
            return escapeHtml(raw);
        }
    }

    function getMap(list, key) {
        var map = {};
        if (!list || !list.length) return map;
        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var itemKey = item[key];
            if (itemKey !== null && itemKey !== undefined && itemKey !== '') {
                map[String(itemKey)] = item;
            }
        }
        return map;
    }

    function getTypeText(item) {
        return item.TypeDesc || item.TypeText || item.TypeName || item.Type || '';
    }

    function getUseStateText(item) {
        return item.UseStateDesc || item.UseStateText || item.UseStateName || item.UseState || '';
    }

    function getStateText(item) {
        return item.StateDesc || item.StateText || item.StateName || item.State || '';
    }

    function getTableHeader() {
        var html = '<div class="x-responsive table-responsive">';
        html += '<table class="table table-hover">';
        html += '<tr>';
        html += '<th>券种类</th>';
        html += '<th>券模板编号</th>';
        html += '<th>券名称</th>';
        html += '<th>券码(验证码)</th>';
        html += '<th>使用状态</th>';
        html += '<th>导入日期</th>';
        html += '<th>状态</th>';
        html += '</tr>';
        return html;
    }

    function getTableBody(data) {
        var list = data.list || data.List || [];
        var cvrMap = getMap(data.cvrList || data.CVRList || [], 'ID');

        var html = '<tbody>';
        if (!list || list.length === 0) {
            html += '<tr><td colspan="999" style="text-align: center;">暂无数据</td></tr>';
            html += '</tbody>';
            return html;
        }

        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var cvr = cvrMap[String(item.CardVoucherRuleID || '')];

            html += '<tr>';
            html += '<td>' + escapeHtml(getTypeText(item)) + '</td>';
            html += '<td><a href="javascript:void(0)" onclick="TPVCL.GoToVoucherRule(\'' + escapeHtml(item.CardVoucherRuleID) + '\',' + escapeHtml(item.Type) + ')">' + escapeHtml(item.RuleNo) + '</a></td>';
            html += '<td>' + escapeHtml(cvr ? cvr.Name : '') + '</td>';
            html += '<td>' + escapeHtml(item.VCode) + '</td>';
            html += '<td>' + escapeHtml(getUseStateText(item)) + '</td>';
            html += '<td>' + formatDateTime(item.ImportTime) + '</td>';
            html += '<td>' + escapeHtml(getStateText(item)) + '</td>';
            html += '</tr>';
        }

        html += '</tbody>';
        return html;
    }

    function getTableFooter(data) {
        var html = '</table></div>';
        if (data.pagerHtml) {
            html += data.pagerHtml;
        } else {
            html += '<div id="pager"></div>';
        }
        return html;
    }

    function getListView(data) {
        data = data || {};
        var html = '';
        html += getTableHeader();
        html += getTableBody(data);
        html += getTableFooter(data);
        return html;
    }

    return {
        getListView: getListView
    };
})();