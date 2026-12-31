/**
 * 团购列表视图渲染
 * 从 TuanListView.cshtml 转换而来
 */

/**
 * 团购类型描述映射
 */
var tuanTypeMap = {
    1: '团购',
    2: '拼团',
    3: '秒杀'
};

/**
 * 渲染团购列表视图
 * @param {Array} tuanList - 团购列表
 * @param {Array} categoryList - 分类列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderTuanListView(tuanList, categoryList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>团购名称</th>\n';
    html += '                <th>团购分类</th>\n';
    html += '                <th>团购类型</th>\n';
    html += '                <th>团购价</th>\n';
    html += '                <th>当前库存</th>\n';
    html += '                <th>团购时间</th>\n';
    html += '                <th>最后修改</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>上下架</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (tuanList && tuanList.length > 0) {
        for (var i = 0; i < tuanList.length; i++) {
            var tuan = tuanList[i];
            var title = encodeURIComponent(tuan.name);
            
            // 获取分类名称
            var categoryName = '';
            if (categoryList) {
                for (var j = 0; j < categoryList.length; j++) {
                    if (categoryList[j].id === tuan.categoryId) {
                        categoryName = categoryList[j].name;
                        break;
                    }
                }
            }
            
            // 获取团购类型描述
            var tuanTypeDesc = tuanTypeMap[tuan.type] || '';
            
            // 获取上下架状态
            var shelfStatusText = tuan.shelfStatus === 1 ? '已上架' : '已下架';
            
            html += '            <tr>\n';
            html += '                <td>' + tuan.id + '</td>\n';
            html += '                <td>' + tuan.name + '</td>\n';
            html += '                <td>' + categoryName + '</td>\n';
            html += '                <td>' + tuanTypeDesc + '</td>\n';
            html += '                <td>' + tuan.price + '</td>\n';
            html += '                <td>' + tuan.stock + '</td>\n';
            html += '                <td>\n';
            html += '                    ' + formatDateSimple(tuan.showBeginTime) + '<br />\n';
            html += '                    ' + formatDateSimple(tuan.showEndTime) + '\n';
            html += '                </td>\n';
            html += '                <td>' + formatDateSimple(tuan.updateTime) + ' ，' + tuan.updator + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm ' + getStatusCss(tuan.status) + '">' + getStatusName(tuan.status) + '</span>\n';
            html += '                </td>\n';
            html += '                <td>' + shelfStatusText + '</td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + tuan.id + ', \'' + title + '\',\'' + (tuan.bigImage || '') + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                </td>\n';
            html += '            </tr>\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="12" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}

/**
 * 格式化日期（简单格式）
 */
function formatDateSimple(date) {
    var d = new Date(date);
    return d.getFullYear() + '-' + 
           String(d.getMonth() + 1).padStart(2, '0') + '-' + 
           String(d.getDate()).padStart(2, '0') + ' ' + 
           String(d.getHours()).padStart(2, '0') + ':' + 
           String(d.getMinutes()).padStart(2, '0');
}

/**
 * 获取状态CSS类名
 */
function getStatusCss(status) {
    var cssMap = {
        1: 'label-success',
        0: 'label-warning',
        '-1': 'label-danger'
    };
    return cssMap[status] || 'label-default';
}

/**
 * 获取状态名称
 */
function getStatusName(status) {
    var nameMap = {
        1: '正常',
        0: '冻结',
        '-1': '删除'
    };
    return nameMap[status] || '未知';
}