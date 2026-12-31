/**
 * 功能列表视图渲染
 * 从 FunListView.cshtml 转换而来
 */

/**
 * 格式化日期时间
 * @param {Date} dateTime - 日期时间对象
 * @returns {String} - 返回格式化后的字符串 yyyy-MM-dd HH:mm:ss
 */
function formatFunDateTime(dateTime) {
    if (!dateTime) return '';
    var year = dateTime.getFullYear();
    var month = ('0' + (dateTime.getMonth() + 1)).slice(-2);
    var day = ('0' + dateTime.getDate()).slice(-2);
    var hour = ('0' + dateTime.getHours()).slice(-2);
    var minute = ('0' + dateTime.getMinutes()).slice(-2);
    var second = ('0' + dateTime.getSeconds()).slice(-2);
    return year + '-' + month + '-' + day + ' ' + hour + ':' + minute + ':' + second;
}

/**
 * 渲染功能列表视图
 * @param {Array} list - 功能列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderFunListView(list) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>类型</th>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>名称</th>\n';
    html += '                <th>是否次日清零</th>\n';
    html += '                <th>有效期</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (list && list.length > 0) {
        for (var i = 0; i < list.length; i++) {
            var t = list[i];
            var title = encodeURIComponent(t.name);
            
            var isDailyClearedText = t.isDailyCleared ? '是' : '否';
            var periodText = formatFunDateTime(new Date(t.startTime)) + ' - ' + formatFunDateTime(new Date(t.endTime));
            
            html += '                <tr>\n';
            html += '                    <td>' + (t.typeStr || '') + '</td>\n';
            html += '                    <td>' + t.id + '</td>\n';
            html += '                    <td>' + (t.name || '') + '</td>\n';
            html += '                    <td>' + isDailyClearedText + '</td>\n';
            html += '                    <td>' + periodText + '</td>\n';
            html += '                    <td>\n';
            html += '                        <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + t.id + ', \'' + title + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                    </td>\n';
            html += '                </tr>\n';
        }
    } else {
        html += '                <tr>\n';
        html += '                    <td colspan="6" style="text-align: center;">暂无数据</td>\n';
        html += '                </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}