var CardVoucherExportListView = (function () {
    function escapeHtml(text) {
        if (text === null || text === undefined) return '';
        var div = document.createElement('div');
        div.textContent = String(text);
        return div.innerHTML;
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

    function escapeJsSingleQuote(text) {
        return String(text || '').replace(/\\/g, '\\\\').replace(/'/g, "\\'");
    }

    function getStatusDesc(item) {
        return item.StatusDesc || item.StatusName || item.TaskStatusDesc || '';
    }

    function getName() {
        try {
            return $('#mpLayoutApp')[0].userInfo.Name
        } catch (error) {
            return ''
        }
     
    }

    function isExportSuccess(item) {
        var statusCode = item.StatusCode || item.Status || item.TaskStatus;
        var statusDesc = getStatusDesc(item);
        if (statusCode === 3 || statusCode === '3') return true;
        if (String(statusCode).toLowerCase() === 'exportsuccess') return true;
        return String(statusDesc).indexOf('成功') >= 0;
    }

    function getTableHeader() {
        var html = '<div class="x-responsive table-responsive">';
        html += '<table class="table table-bordered table-hover">';
        html += '<thead><tr>';
        html += '<th>*</th>';
        html += '<th>用户</th>';
        html += '<th>导出数据类型</th>';
        html += '<th>导出状态</th>';
        html += '<th>描述</th>';
        html += '<th>导出时间</th>';
        html += '<th>操作</th>';
        html += '</tr></thead>';
        return html;
    }

    function getTableBody(list, currentUserName) {
        var html = '<tbody>';

        if (!list || list.length === 0) {
            html += '<tr><td colspan="999" style="text-align: center;">暂无数据</td></tr>';
            html += '</tbody>';
            return html;
        }

        
        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var desc = item.Desc || item.Description || '';
            var canDownload = isExportSuccess(item) && desc !== '当前查询条件下无任何数据';
            var operationHtml = '--';
            if (canDownload) {
                var id = item.Id || 0;
                var downloadUrl = escapeJsSingleQuote(item.DownloadUrl || '');
                operationHtml = '<div class="btn-group"><a href="javascript:;" onclick="CardVoucherExport.download(' + id + ',\'' + downloadUrl + '\')">下载</a></div>';
            }

            html += '<tr>';
            html += '<td>' + escapeHtml(item.Id) + '</td>';
            html += '<td>' + escapeHtml(currentUserName || item.UserName 
.Name ||'') + '</td>';
            html += '<td>' + escapeHtml(item.ExportTaskTypeDesc || item.ExportTaskTypeName || item.ExportTypeDesc || '') + '</td>';
            html += '<td>' + escapeHtml(getStatusDesc(item)) + '</td>';
            html += '<td style="width:400px;" class="td_middle">' + escapeHtml(desc) + '</td>';
            html += '<td>' + (canDownload ? formatDateTime(item.ExportInTime || item.ExportTime) : '') + '</td>';
            html += '<td>' + operationHtml + '</td>';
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

    function getListView(data, config) {
        data = data || {};
        config = config || {};
        var list = data.list || data.List || data;
        var pagerHtml = data.pagerHtml || data.Page || data.pager || '';
        var currentUserName = config.currentUserName || config.CurrentUserName || data.currentUserName || data.CurrentUserName || getName();

        var html = '';
        html += getTableHeader();
        html += getTableBody(list, currentUserName);
        html += getTableFooter(pagerHtml);
        return html;
    }

    return {
        getListView: getListView
    };
})();