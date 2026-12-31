/**
 * 抽奖列表视图渲染
 * 从 LotteryListView.cshtml 转换而来
 */

/**
 * 获取状态对应的CSS类名
 * @param {Number} status - 状态值
 * @returns {String} - 返回CSS类名
 */
function getLotteryStatusExtCss(status) {
    switch (status) {
        case 0: // 未开始
            return 'label-default';
        case 1: // 进行中
            return 'label-success';
        case 2: // 已结束
            return 'label-warning';
        default:
            return 'label-default';
    }
}

/**
 * 格式化日期时间
 * @param {Date} dateTime - 日期时间对象
 * @returns {String} - 返回格式化后的字符串 yyyy-MM-dd HH:mm
 */
function formatLotteryDateTime(dateTime) {
    if (!dateTime) return '';
    var year = dateTime.getFullYear();
    var month = ('0' + (dateTime.getMonth() + 1)).slice(-2);
    var day = ('0' + dateTime.getDate()).slice(-2);
    var hour = ('0' + dateTime.getHours()).slice(-2);
    var minute = ('0' + dateTime.getMinutes()).slice(-2);
    return year + '-' + month + '-' + day + ' ' + hour + ':' + minute;
}

/**
 * 渲染抽奖列表视图
 * @param {Array} list - 抽奖列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderLotteryListView(list) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>抽奖名称</th>\n';
    html += '                <th>抽奖类型</th>\n';
    html += '                <th>开始时间</th>\n';
    html += '                <th>结束时间</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (list && list.length > 0) {
        for (var i = 0; i < list.length; i++) {
            var t = list[i];
            var title = encodeURIComponent(t.name);
            
            html += '                <tr>\n';
            html += '                    <td>' + t.id + '</td>\n';
            html += '                    <td>' + t.name + '</td>\n';
            html += '                    <td>' + (t.typeStr || '') + '</td>\n';
            html += '                    <td>' + formatLotteryDateTime(new Date(t.displayTimeBegin)) + '</td>\n';
            html += '                    <td>' + formatLotteryDateTime(new Date(t.displayTimeEnd)) + '</td>\n';
            html += '                    <td>\n';
            html += '                        <span class="label label-sm ' + getLotteryStatusExtCss(t.status) + '">' + (t.statusStr || '') + '</span>\n';
            html += '                    </td>\n';
            html += '                    <td>\n';
            html += '                        <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + t.id + ', "' + title + '","","","","","","","","","");"><i class="icon-edit"></i>选择</a>\n';
            html += '                    </td>\n';
            html += '                </tr>\n';
        }
    } else {
        html += '                <tr>\n';
        html += '                    <td colspan="7" style="text-align: center;">暂无数据</td>\n';
        html += '                </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}