/**
 * 商户列表视图渲染
 * 从 ShopListView.cshtml 转换而来
 */

/**
 * 渲染商户列表视图
 * @param {Array} shopList - 商户列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderShopListView(shopList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>编号</th>\n';
    html += '                <th>商户名称</th>\n';
    html += '                <th>业态</th>\n';
    html += '                <th>楼层/铺位号</th>\n';
    html += '                <th>Logo</th>\n';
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
            html += '                <td>' + (shop.commercialTypeName || '') + '</td>\n';
            html += '                <td>\n';
            
            // 处理楼层铺位信息
            if (shop.shopFloorList && shop.shopFloorList.length > 0) {
                for (var j = 0; j < shop.shopFloorList.length; j++) {
                    var sf = shop.shopFloorList[j];
                    if (!sf.floorName && !sf.doorNo) {
                        continue;
                    } else if (!sf.floorName) {
                        html += '                    ' + sf.doorNo + '<br />\n';
                    } else if (!sf.doorNo) {
                        html += '                    ' + sf.floorName + '<br />\n';
                    } else {
                        html += '                    ' + sf.floorName + '<span>/</span> ' + sf.doorNo + '<br />\n';
                    }
                }
            }
            
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <img src="' + getShopLogoUrl(shop.logo, 50, 50) + '" style="width:50px;height:50px;" />\n';
            html += '                </td>\n';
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
 * 获取商户Logo图片URL
 */
function getShopLogoUrl(url, width, height) {
    // 简化处理，实际使用时可根据需要添加尺寸处理逻辑
    if (!url) return '';
    // 如果已经包含尺寸参数，则直接返回
    if (url.indexOf('?') > -1) {
        return url;
    }
    return url + '?width=' + width + '&height=' + height;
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