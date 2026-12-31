var GroupBelongListView = (function () {
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
    }

    function escapeJsSingleQuote(text) {
        return String(text || '').replace(/\\/g, '\\\\').replace(/'/g, "\\'");
    }

    function formatDateTime(value) {
        if (!value) return '';
        var raw = String(value);
        if (raw.indexOf('0001-01-01') > -1) return '';
        try {
            var d = new Date(raw);
            if (isNaN(d.getTime())) return escapeHtml(raw);
            var pad = function (n) { return n < 10 ? ('0' + n) : ('' + n); };
            return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes()) + ':' + pad(d.getSeconds());
        } catch (e) {
            return escapeHtml(raw);
        }
    }

    function getTableHeader() {
        var html = '<div class="x-responsive table-responsive">';
        html += '<table class="table table-hover">';
        html += '<tr>';
        html += '<th>编号</th>';
        html += '<th>集团券模板编号</th>';
        html += '<th>项目券模板编号</th>';
        html += '<th>券名称</th>';
        html += '<th>有效期</th>';
        html += '<th>接受分配项目</th>';
        html += '<th>集团券模板总库存</th>';
        html += '<th>集团券模板可用库存</th>';
        html += '<th>已分配至项目库存</th>';
        html += '<th>项目剩余可用库存</th>';
        html += '<th>最后修改</th>';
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
            var updateName = item.UpdateName || '';
            var updateTime = formatDateTime(item.UpdateTime || item.UpdateDateTime || '');
            var updateDesc = updateTime;
            if (updateName) {
                updateDesc = updateDesc ? (updateDesc + ',' + updateName) : updateName;
            }

            var nameEscaped = escapeJsSingleQuote(item.Name || '');
            var groupRuleNoEscaped = escapeJsSingleQuote(item.GroupRuleNo || 'k');

            html += '<tr>';
            html += '<td>' + escapeHtml(item.ID) + '</td>';
            html += '<td>' + escapeHtml(item.GroupRuleNo) + '</td>';
            html += '<td>' + escapeHtml(item.RuleNo) + '</td>';
            html += '<td>' + escapeHtml(item.Name) + '</td>';
            html += '<td>' + escapeHtml(item.UseSpanDsc) + '</td>';
            html += '<td>' + escapeHtml(item.MallName) + '</td>';
            html += '<td>' + escapeHtml(item.GroupStoreCount) + '</td>';
            html += '<td>' + escapeHtml(item.GroupStoreOverCount) + '</td>';
            html += '<td>' + escapeHtml(item.StoreCount) + '</td>';
            html += '<td>';
            html += escapeHtml(item.StoreOverCount);
            html += " <i class='icon-edit mouseHand' onclick='BL.ShowUpdateStoreCountDiv(" +
                Number(item.MallID || 0) + "," +
                Number(item.ID || 0) + "," +
                Number(item.GroupRuleID || 0) + ",\"" +
                nameEscaped + "\",\"" +
                groupRuleNoEscaped + "\"," +
                Number(item.GroupStoreCount || 0) + "," +
                Number(item.GroupStoreOverCount || 0) + "," +
                Number(item.StoreCount || 0) + "," +
                Number(item.StoreOverCount || 0) +
                ")'></i>";
            html += '</td>';
            html += '<td>' + escapeHtml(updateDesc) + '</td>';
            html += '</tr>';
        }

        html += '</tbody>';
        return html;
    }

    function getTableFooter(pagerHtml) {
        var html = '</table></div>';
        html += '<div id="groupbelong-listview-pager"></div>' || '';
        return html;
    }

    function getListView(data) {

        data = data || {};
        var list = data.list || data.List || [];
        var listData = list.data
        var pagerHtml = data.pagerHtml || data.Page || data.pager || '';
        console.log("list", listData)
        var html = '';
        html += getTableHeader();
        html += getTableBody(listData);
        html += getTableFooter(pagerHtml);
        return html;
    }

    return {
        getListView: getListView
    };
})();