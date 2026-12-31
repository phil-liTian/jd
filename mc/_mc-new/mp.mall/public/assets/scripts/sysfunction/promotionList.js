/**
 * 促销活动列表视图渲染
 * 从 PromotionListView.cshtml 转换而来
 */

/**
 * 渲染促销活动列表视图
 * @param {Array} promotionList - 促销活动列表
 * @param {String} sf - 当前排序字段
 * @param {String} sd - 当前排序方向
 * @param {Number} usedForType - 使用类型: 1=活动, 2=优惠
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderPromotionListView(promotionList, sf, sd, usedForType) {
    var typeString = usedForType === 1 ? "活动" : "优惠";
    
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th class="' + (sf === "_id" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this,\'_id\')"><span>编号&nbsp;&nbsp;<i class="sorticon"></i></span></th>\n';
    html += '                <th class="' + (sf === "Name" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this, \'Name\')"><span>' + typeString + '名称<i class="sorticon"></i></span></th>\n';
    html += '                <th class="' + (sf === "StartTime" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this, \'StartTime\')"><span>' + typeString + '时间<i class="sorticon"></i></span></th>\n';
    html += '                <th class="' + (sf === "PublishStartTime" ? "sorting_" + sd : "sorting") + '" onclick="List.toggleSort(this, \'PublishStartTime\')"><span>展示时间<i class="sorticon"></i></span></th>\n';
    
    if (usedForType === 1) {
        html += '                <th>需报名</th>\n';
    }
    
    html += '                <th>最后修改</th>\n';
    html += '                <th>状态</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (promotionList && promotionList.length > 0) {
        for (var i = 0; i < promotionList.length; i++) {
            var promotion = promotionList[i];
            var title = encodeURIComponent(promotion.name);
            var startTime = formatPromotionDate(promotion.publishStartTime);
            var endTime = formatPromotionDate(promotion.publishEndTime);
            
            html += '            <tr>\n';
            html += '                <td>' + promotion.id + '</td>\n';
            html += '                <td>' + promotion.name + '</td>\n';
            html += '                <td>\n';
            html += '                    ' + formatPromotionDateSimple(promotion.startTime) + '<br />\n';
            html += '                    ' + formatPromotionDateSimple(promotion.endTime) + '\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    ' + formatPromotionDateSimple(promotion.publishStartTime) + '<br />' + formatPromotionDateSimple(promotion.publishEndTime) + '\n';
            html += '                </td>\n';
            
            if (usedForType === 1) {
                html += '                <td>\n';
                html += '                    ' + (promotion.isNeedSign ? "是" : "否") + '\n';
                html += '                </td>\n';
            }
            
            html += '                <td>' + formatPromotionDateSimple(promotion.updateTime) + ' ，' + promotion.updator + '</td>\n';
            html += '                <td>\n';
            html += '                    <span class="label label-sm ' + getPromotionStatusCss(promotion.status) + '">' + getPromotionStatusName(promotion.status) + '</span>\n';
            html += '                </td>\n';
            html += '                <td>\n';
            html += '                    <a href="javascript:void(0);" class="btn default btn-xs " onclick=\'choose(' + promotion.id + ', "' + title + '", "' + (promotion.photo || "") + '","","' + startTime + '","' + endTime + '","' + encodeURIComponent(promotion.pact || "") + '","' + (promotion.categoryId || "") + '","","' + (promotion.subCategoryId || "") + '","");\'><i class="icon-edit"></i>选择</a>\n';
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
 * 格式化日期（完整格式）
 */
function formatPromotionDate(date) {
    var d = new Date(date);
    return d.getFullYear() + '-' + 
           String(d.getMonth() + 1).padStart(2, '0') + '-' + 
           String(d.getDate()).padStart(2, '0') + ' ' + 
           String(d.getHours()).padStart(2, '0') + ':' + 
           String(d.getMinutes()).padStart(2, '0') + ':' + 
           String(d.getSeconds()).padStart(2, '0');
}

/**
 * 格式化日期（简单格式）
 */
function formatPromotionDateSimple(date) {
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
function getPromotionStatusCss(status) {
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
function getPromotionStatusName(status) {
    var nameMap = {
        1: '正常',
        0: '冻结',
        '-1': '删除'
    };
    return nameMap[status] || '未知';
}