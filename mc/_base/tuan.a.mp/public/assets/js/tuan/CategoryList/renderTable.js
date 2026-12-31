/**
 * 分类列表表格渲染函数
 * @param {Object} data - 包含分类列表数据和分页信息的对象
 * @param {Array} data.data - 分类数据数组
 * @param {number} data.totalCount - 总记录数
 * @param {number} data.page - 当前页码
 * @param {number} data.pageSize - 每页记录数
 */
function renderCategoryTable(data) {
    var html = [];
    
    html.push('<div class="tableinner fixed_table">');
    html.push('<table class="table table-striped table-bordered table-hover">');
    html.push('<thead>');
    html.push('<tr>');
    html.push('<th style="text-align: center" width="50px">ID</th>');
    html.push('<th style="text-align: center" width="400px">分类名称</th>');
    html.push('<th style="text-align: center">团购数量</th>');
    html.push('<th style="text-align: center">排序权重</th>');
    html.push('<th style="text-align: center" width="70px">状态</th>');
    html.push('<th style="text-align: center">操作</th>');
    html.push('</tr>');
    html.push('</thead>');
    html.push('<tbody>');

    if (data.data && data.data.length > 0) {
        for (var i = 0; i < data.data.length; i++) {
            var cg = data.data[i];
            var inListCss = getStatusCss(cg.InList ? 1 : -1);
            var statusCss = getStatusCss(cg.Status);
            
            html.push('<tr>');
            html.push('<td style="text-align: center">' + cg.ID + '</td>');
            html.push('<td style="text-align: center">' + cg.Name + '</td>');
            html.push('<td style="text-align: center">' + cg.TuanCount + '</td>');
            html.push('<td style="text-align: center">' + cg.Weight + '</td>');
            html.push('<td style="text-align: center">');
            
            // 权限检查 - 使用原生JS权限检查方法
            html.push('<script>');
            html.push('checkPermission([\'category_Edit\'], document.getElementById(\'status-cell-' + cg.ID + '\'));');
            html.push('</script>');
            html.push('<div id="status-cell-' + cg.ID + '">');
            html.push('<div class="btn-group">');
            html.push('<button type="button" class="btn btn-xs ' + statusCss + ' dropdown-toggle" data-toggle="dropdown" data-hover="dropdown" data-delay="1000" data-close-others="true">');
            html.push(getStatusText(cg.Status));
            html.push('<i class="icon-angle-down"></i>');
            html.push('</button>');
            html.push('<ul class="dropdown-menu pull-right" role="menu">');
            html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + cg.ID + ',1)"><i class="icon-unlock"></i>' + getStatusText(1) + '</a></li>');
            html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + cg.ID + ',0)"><i class="icon-lock"></i>' + getStatusText(0) + '</a></li>');
            html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + cg.ID + ',-1)"><i class="icon-remove"></i>' + getStatusText(-1) + '</a></li>');
            html.push('</ul>');
            html.push('</div>');
            html.push('</div>');
            
            html.push('</td>');
            html.push('<td style="text-align: center">');
            
            // 权限检查 - 使用原生JS权限检查方法
            html.push('<script>');
            html.push('checkPermission([\'category_Edit\'], document.getElementById(\'action-cell-' + cg.ID + '\'));');
            html.push('</script>');
            html.push('<div id="action-cell-' + cg.ID + '">');
            html.push('<a data-href="/a/tuan/Tuan/CategoryEdit?id=' + cg.ID + '&mallID=' + $('#mallID').val() + '" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>');
            html.push('</div>');
            
            html.push('</td>');
            html.push('</tr>');
        }
    } else {
        html.push('<tr>');
        html.push('<td colspan="6" style="text-align: center;">暂无数据</td>');
        html.push('</tr>');
    }
    
    html.push('</tbody>');
    html.push('</table>');
    html.push('</div>');
    
    // 分页信息
    if (data.totalCount > 0) {
        html.push('<div class="row"><div class="col-md-5 col-sm-12"><div class="dataTables_info" id="dataTables_info">共' + data.totalCount + '条数据，共' + Math.ceil(data.totalCount / data.pageSize) + '页</div></div>');
        html.push('<div class="col-md-7 col-sm-12"><div class="dataTables_paginate paging_bootstrap"><ul class="pagination" style="visibility: visible;">');
        
        // 分页逻辑
        var totalPages = Math.ceil(data.totalCount / data.pageSize);
        
        var currentPage = data.pageIndex || 1;
        
        // 计算分页范围
        var iFirst = currentPage - 2;
        var iLast = currentPage + 2;
        if (iFirst < 1) { iFirst = 1; }
        if (currentPage < 3) { iLast = 5; }
        if (iLast > totalPages) { iLast = totalPages; }
        
        var isFirst = currentPage <= 1;
        var isLast = currentPage >= totalPages;
        
        // 首页和上一页
        html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(1)"') + ' title="转到首页">首页</a></li>');
        html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>');
        
        // 页码显示
        for (var j = iFirst; j <= iLast; j++) {
            if (j === currentPage) {
                html.push('<li class="active" title="第' + j + '页"><a href="####">' + j + '</a></li>');
            } else {
                html.push('<li><a title="转到第' + j + '页" href="javascript:void(0);" onclick="List.getCategoryList(' + j + ')">' + j + '</a></li>');
            }
        }
        
        // 下一页和尾页
        html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>');
        html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>');
        
        html.push('</ul></div></div></div>');
    }
    
    $('#divList').html(html.join(''));
}

/**
 * 获取状态样式
 * @param {number} status - 状态值
 * @returns {string} - CSS类名
 */
function getStatusCss(status) {
    switch (status) {
        case 1: return 'label-success';
        case 0: return 'label-warning';
        case -1: return 'label-danger';
        default: return 'label-default';
    }
}

/**
 * 获取状态文本
 * @param {number} status - 状态值
 * @returns {string} - 状态文本
 */
function getStatusText(status) {
    switch (status) {
        case 1: return '正常';
        case 0: return '冻结';
        case -1: return '删除';
        default: return '未知';
    }
}

// 将函数挂载到全局window对象上
window.renderCategoryTable = renderCategoryTable;