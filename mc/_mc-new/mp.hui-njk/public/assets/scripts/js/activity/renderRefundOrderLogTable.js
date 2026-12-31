/**
 * 渲染退款订单日志表格
 * @param {Object} response - 接口响应数据
 * @param {string} groupID - 分组ID
 */
function renderRefundOrderLogTable(response, groupID) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        $('#divLogList').html(response);
        return;
    }
    console.log('data', response);
    
    // 如果返回的是JSON数据，生成HTML表格
    if (response && response.d && response.d.RefundOrderLogList) {
        var data = response.d.RefundOrderLogList;
        
        var html = [];
        
        html.push('<div class="tableinner">');
        html.push('<table class="table table-striped table-bordered table-hover">');
        html.push('<thead>');
        html.push('<tr>');
        html.push('<th>说明</th>');
        html.push('<th>操作人(用户)</th>');
        html.push('<th>时间</th>');
        html.push('</tr>');
        html.push('</thead>');
        html.push('<tbody>');
        
        if (data && data.length > 0) {
            for (var i = 0; i < data.length; i++) {
                var entity = data[i];
                html.push('<tr>');
                html.push('<td class="td_large">' + (entity.OperateDesc || entity.remark || entity.action || '') + '</td>');
                html.push('<td>' + (entity.UserID || entity.operator || '') + '</td>');
                html.push('<td>' + formatDateTime(entity.CreateTime || entity.createTime || '') + '</td>');
                html.push('</tr>');
            }
        } else {
            html.push('<tr>');
            html.push('<td colspan="14" style="text-align: center;">暂无数据</td>');
            html.push('</tr>');
        }
        
        html.push('</tbody>');
        html.push('</table>');
        html.push('</div>');
        
        $('#divLogList').html(html.join(''));
        return;
    }
    
    // 如果返回的是数组数据，生成HTML
    if (response && Array.isArray(response)) {
        var html = [];
        
        html.push('<div class="tableinner">');
        html.push('<table class="table table-striped table-bordered table-hover">');
        html.push('<thead>');
        html.push('<tr>');
        html.push('<th>说明</th>');
        html.push('<th>操作人(用户)</th>');
        html.push('<th>时间</th>');
        html.push('</tr>');
        html.push('</thead>');
        html.push('<tbody>');
        
        if (response.length > 0) {
            for (var i = 0; i < response.length; i++) {
                var entity = response[i];
                html.push('<tr>');
                html.push('<td class="td_large">' + (entity.OperateDesc || entity.remark || entity.action || '') + '</td>');
                html.push('<td>' + (entity.UserID || entity.operator || '') + '</td>');
                html.push('<td>' + formatDateTime(entity.CreateTime || entity.createTime || '') + '</td>');
                html.push('</tr>');
            }
        } else {
            html.push('<tr>');
            html.push('<td colspan="14" style="text-align: center;">暂无数据</td>');
            html.push('</tr>');
        }
        
        html.push('</tbody>');
        html.push('</table>');
        html.push('</div>');
        
        $('#divLogList').html(html.join(''));
        return;
    }
    
    // 默认情况
    $('#divLogList').html('<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>');
}

/**
 * 格式化日期时间
 * @param {string|Date} dateTime - 日期时间字符串或对象
 * @returns {string} 格式化后的日期时间字符串
 */
function formatDateTime(dateTime) {
    if (!dateTime) return '';
    
    try {
        var date = new Date(dateTime);
        if (isNaN(date.getTime())) return dateTime;
        
        // 转换为本地时间并格式化
        return date.getFullYear() + '-' +
               String(date.getMonth() + 1).padStart(2, '0') + '-' +
               String(date.getDate()).padStart(2, '0') + ' ' +
               String(date.getHours()).padStart(2, '0') + ':' +
               String(date.getMinutes()).padStart(2, '0') + ':' +
               String(date.getSeconds()).padStart(2, '0');
    } catch (e) {
        return dateTime;
    }
}

// 将函数挂载到全局window对象上，供其他模块调用
window.renderRefundOrderLogTable = renderRefundOrderLogTable;