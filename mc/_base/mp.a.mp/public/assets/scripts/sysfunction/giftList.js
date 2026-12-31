/**
 * 礼品列表视图渲染
 * 从 GiftListView.cshtml 转换而来
 */

/**
 * 渲染礼品列表视图
 * @param {Array} commonList - 礼品列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderGiftListView(commonList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>礼品名称</th>\n';
    html += '                <th>归属分类</th>\n';
    html += '                <th>剩余库存数</th>\n';
    html += '                <th>库存来源</th>\n';
    html += '                <th>支付方式</th>\n';
    html += '                <th>所需积分</th>\n';
    html += '                <th>需支付金额</th>\n';
    html += '                <th>物流方式</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (commonList && commonList.length > 0) {
        for (var i = 0; i < commonList.length; i++) {
            var item = commonList[i];
            var title = encodeURIComponent(item.name);
            
            html += '            <tr>\n';
            html += '                <td>' + item.id + '</td>\n';
            html += '                <td>' + item.name + '</td>\n';
            html += '                <td>' + (item.giftCategoryName || '') + '</td>\n';
            html += '                <td>' + (item.stockCount || 0) + '</td>\n';
            html += '                <td>' + (item.giftTypeName || '') + '</td>\n';
            html += '                <td>' + (item.payTypeName || '') + '</td>\n';
            html += '                <td>' + (item.bonus || 0) + '</td>\n';
            html += '                <td>' + (item.payMoney || 0) + '</td>\n';
            html += '                <td>' + (item.expressTypeName || '') + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm label-success">' + (item.statusName || '') + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + item.id + ', \'' + title + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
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