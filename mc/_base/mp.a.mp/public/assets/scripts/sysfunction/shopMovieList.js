/**
 * 商户电影列表视图渲染
 * 从 ShopMovieListView.cshtml 转换而来
 */

/**
 * 渲染商户电影列表视图
 * @param {Array} shopList - 商户列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderShopMovieListView(shopList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>商户名称</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (shopList && shopList.length > 0) {
        for (var i = 0; i < shopList.length; i++) {
            var shop = shopList[i];
            var title = encodeURIComponent(shop.name);
            
            html += '            <tr>\n';
            html += '                <td>' + shop.id + '</td>\n';
            html += '                <td>' + shop.name + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm ' + getStatusCss(shop.status) + '">' + getStatusName(shop.status) + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + shop.id + ', \'' + title + '\',\'' + (shop.photo || '') + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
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