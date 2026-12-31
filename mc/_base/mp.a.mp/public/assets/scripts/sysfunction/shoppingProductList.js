/**
 * 购物商品列表视图渲染
 * 从 ShoppingProductListView.cshtml 转换而来
 */

/**
 * 渲染购物商品列表视图
 * @param {Array} productList - 商品列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderShoppingProductListView(productList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th style="width:10%;text-align:center;">商品编号</th>\n';
    html += '                <th style="width:20%;text-align:center;">商品名称</th>\n';
    html += '                <th style="width:10%;text-align:center;">商户名称</th>\n';
    html += '                <th style="width:10%;text-align:center;">商品库</th>\n';
    html += '                <th style="width:15%;text-align:center;">售价</th>\n';
    html += '                <th style="width:15%;text-align:center;">规格</th>\n';
    html += '                <th style="width:10%;text-align:center;">库存</th>\n';
    html += '                <th style="width:10%;text-align:center;">状态</th>\n';
    html += '                <th style="width:10%;text-align:center;">操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '        <tbody>\n';
    
    if (productList && productList.length > 0) {
        for (var i = 0; i < productList.length; i++) {
            var item = productList[i];
            var title = encodeURIComponent(item.productName);
            
            // 截断商品名称
            var displayName = item.productName;
            if (item.productName.length > 10) {
                displayName = item.productName.substring(0, 10) + '...';
            }
            
            html += '            <tr>\n';
            html += '                <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                    ' + (item.productCode || '') + '\n';
            html += '                </td>\n';
            html += '                <td style="vertical-align:middle;text-align:center;" title="' + item.productName + '">\n';
            html += '                    ' + displayName + '\n';
            html += '                </td>\n';
            html += '                <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                    ' + (item.shopName || '') + '\n';
            html += '                </td>\n';
            html += '                <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                    ' + (item.channelName || '') + '\n';
            html += '                </td>\n';
            html += '                <td colspan="3"  style="vertical-align:middle;text-align:center;">\n';
            html += '                    <table style="width: 100%;">\n';
            
            if (item.productSkus && item.productSkus.length > 0) {
                for (var j = 0; j < item.productSkus.length; j++) {
                    var it = item.productSkus[j];
                    var priceText = it.price + '元';
                    if (it.points > 0) {
                        priceText += '+' + it.points + '积分';
                    }
                    
                    html += '                                <tr>\n';
                    html += '                                    <td style="width:36.67%;border-top: 0px;text-align:center;">\n';
                    html += '                                        ' + priceText + '\n';
                    html += '                                    </td>\n';
                    html += '                                    <td style="width:30%;border-top: 0px;text-align:center;">\n';
                    html += '                                        ' + (it.propertyValueNames || '') + '\n';
                    html += '                                    </td>\n';
                    html += '                                    <td style="width:33.33%;border-top: 0px;text-align:center;">\n';
                    html += '                                        ' + (it.storeCount || 0) + '\n';
                    html += '                                    </td>\n';
                    html += '                                </tr>\n';
                }
            }
            
            html += '                            </table>\n';
            html += '                        </td>\n';
            html += '                        <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                            ' + (item.statusName || '') + '\n';
            html += '                        </td>\n';
            html += '                        <td  style="vertical-align:middle;text-align:center;">\n';
            html += '                            <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + item.productId + ', "' + title + '","","","","","","","","","");"><i class="icon-edit"></i>选择</a>\n';
            html += '                        </td>\n';
            html += '\n';
            html += '                    </tr>\n';
            html += '\n';
            html += '\n';
        }
    } else {
        html += '            <tr>\n';
        html += '                <td colspan="9" style="text-align: center;">暂无数据</td>\n';
        html += '            </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}