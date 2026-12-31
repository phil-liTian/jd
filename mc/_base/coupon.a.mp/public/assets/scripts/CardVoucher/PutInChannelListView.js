var PICListView = (function () {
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
            var year = date.getFullYear();
            var month = pad2(date.getMonth() + 1);
            var day = pad2(date.getDate());
            var hours = pad2(date.getHours());
            var minutes = pad2(date.getMinutes());
            var seconds = pad2(date.getSeconds());
            return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
        } catch (e) {
            return escapeHtml(raw);
        }
    }

    function getChannelTypeText(item) {
        return item.ChannelTypeDesc || item.ChannelTypeText || item.ChannelTypeName || item.ChannelType || '';
    }

    function getMallIDListText(item) {
        if (item.MallIDListText) return item.MallIDListText;
        if (item.MallIDList && Array.isArray(item.MallIDList)) return item.MallIDList.join(',');
        return '';
    }

    function getStateText(item) {
        if (item.StateDesc) return item.StateDesc;
        if (item.StateText) return item.StateText;
        if (item.State === 3 || item.State === '3' || item.State === 'Normal') return '正常';
        if (item.State === 2 || item.State === '2' || item.State === 'Freezed') return '冻结';
        return item.State || '';
    }

    function isNormalState(item) {
        return item.State === 3 || item.State === '3' || item.State === 'Normal' || getStateText(item) === '正常';
    }

    function getOperationHtml(item, config) {
        if (!config.hasPermission) {
            return '';
        }

        var id = item.Id || 0;
        var html = '';
        html += '<a href="/CardVoucher/PutInChannelEdit?picid=' + encodeURIComponent(id) +'&mallID='+Tools.GetParam('mallID')+ '" role="button"><i class="icon-edit"></i> 编辑</a> ';
        if (isNormalState(item)) {
            html += '<a href="javascript:void(0);" class="btn default btn-xs black" onclick="PIC.changeDisabledStatus(' + id + ');"><i class="icon-lock"></i>禁用 </a>';
        } else {
            html += '<a href="javascript:void(0);" class="btn default btn-xs black" onclick="PIC.changeEnabledStatus(' + id + ');"><i class="icon-ok"></i>启用 </a>';
        }
        return html;
    }

    function getTableHeader() {
        var html = '<div class="x-responsive">';
        html += '<table class="table table-hover">';
        html += '<tr>';
        html += '<th>编号</th>';
        html += '<th>渠道编号</th>';
        html += '<th>渠道名称</th>';
        html += '<th>渠道类型</th>';
        html += '<th>对应项目ID</th>';
        html += '<th>描述</th>';
        html += '<th>最后修改人</th>';
        html += '<th>最后修改时间</th>';
        html += '<th>状态</th>';
        html += '<th>操作</th>';
        html += '</tr>';
        return html;
    }

    function getTableBody(list, config) {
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
            html += '<td>' + escapeHtml(item.ChannelNo) + '</td>';
            html += '<td>' + escapeHtml(item.Name) + '</td>';
            html += '<td>' + escapeHtml(getChannelTypeText(item)) + '</td>';
            html += '<td>' + escapeHtml(getMallIDListText(item)) + '</td>';
            html += '<td>' + escapeHtml(item.Desc) + '</td>';
            html += '<td>' + escapeHtml(item.UpdateName) + '</td>';
            html += '<td>' + formatDateTime(item.UpdateTime) + '</td>';
            html += '<td>' + escapeHtml(getStateText(item)) + '</td>';
            html += '<td>' + getOperationHtml(item, config) + '</td>';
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

    function getListView(data, config) {
        data = data || {};
        config = config || data.config || {};
        if (config.hasPermission === undefined) {
            config.hasPermission = true;
        }

        var list = data.list || data.List || [];
        var html = '';
        html += getTableHeader();
        html += getTableBody(list, config);
        html += getTableFooter(data);
        return html;
    }

    return {
        getListView: getListView
    };
})();