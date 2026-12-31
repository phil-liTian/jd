/**
 * 团购列表表格渲染函数
 * 用于处理TuanListView接口返回的JSON数据并渲染表格
 */
function renderTuanTable(response) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        $('#divList').html(response);
        return;
    }
    
    // 如果返回的是JSON数据，生成HTML表格
    if (response && response.d && response.d.TuanList?.data) {
        const res = response.d.TuanList;
        var data = res.data;
        var categoryList = response.d.CategoryList || [];
        var totalCount = res.totalCount || 0;
        var currentPage = res.pageIndex || 1;
        var pageSize = res.pageSize || 10;
        
        var html = [];
        
        html.push('<div class="tableinner fixed_table">');
        html.push('<table class="table table-striped table-bordered table-hover">');
        html.push('<thead>');
        html.push('<tr>');
        html.push('<th style="text-align: center"><input type="checkbox" id="selectAll" /></th>');
        html.push('<th style="text-align: center" width="45px">团购ID</th>');
        html.push('<th style="text-align: center" width="200px">团购名称</th>');
        html.push('<th style="text-align: center" width="100px">排序权重</th>');
        html.push('<th style="text-align: center" width="100px">团购分类</th>');
        html.push('<th style="text-align: center" width="150px">团购类型</th>');
        html.push('<th style="text-align: center" width="150px">团购价</th>');
        html.push('<th style="text-align: center" width="150px">是否支持积分抵扣</th>');
        html.push('<th style="text-align: center" width="150px">是否支持分账</th>');
        html.push('<th style="text-align: center" width="150px">当前库存</th>');
        html.push('<th style="text-align: center" width="150px">展示开始时间</th>');
        html.push('<th style="text-align: center" width="150px">展示结束时间</th>');
        html.push('<th style="text-align: center" width="150px">团购生效时间</th>');
        html.push('<th style="text-align: center" width="150px">团购失效时间</th>');
        html.push('<th style="text-align: center" width="70px">状态</th>');
        html.push('<th style="text-align: center" width="70px">上下架状态</th>');
        html.push('<th style="text-align: center">操作</th>');
        html.push('</tr>');
        html.push('</thead>');
        html.push('<tbody>');
        
        if (data && data.length > 0) {
            for (var i = 0; i < data.length; i++) {
                var t = data[i];
                var title = encodeURIComponent(t.Name.replace(/\s/g, ''));
                var statusCss = getStatusCss(t.Status);
                var shelfStatusCss = getStatusCss(t.ShelfStatus);
                
                // 查找分类名称
                var categoryName = '';
                for (var j = 0; j < categoryList.length; j++) {
                    if (categoryList[j].ID == t.CategoryId) {
                        categoryName = categoryList[j].Name;
                        break;
                    }
                }
                
                html.push('<tr>');
                html.push('<td style="text-align: center"><input type="checkbox" name="IdCheckbox" value="' + t.ID + '" /></td>');
                html.push('<td style="text-align: center">' + t.ID + '</td>');
                html.push('<td style="text-align: center">' + t.Name + '</td>');
                html.push('<td style="text-align: center">' + t.Weight);
                html.push('<i class="icon-edit mouseHand" onclick="List.setWeight(' + t.ID + ',' + t.Version + ',' + t.Weight + ',\'' + title + '\')"></i>');
                html.push('</td>');
                html.push('<td style="text-align: center">' + categoryName + '</td>');
                html.push('<td style="text-align: center">' + getTuanTypeDesc(t.Type) + '</td>');
                html.push('<td style="text-align: center">' + (t.Type == 1 ? t.GroupPrice : t.Price) + '</td>');
                html.push('<td style="text-align: center">' + (t.IsAllowScoreDeduct ? '是' : '否') + '</td>');
                html.push('<td style="text-align: center">' + (t.EnableShareProfit && t.EnableShareProfit == true ? '是' : '否') + '</td>');
                html.push('<td style="text-align: center">' + t.Stock);
                if (t.ShelfStatus == 0) {
                    html.push('<i class="icon-edit mouseHand" onclick="List.setStock(' + t.ID + ',' + t.Version + ',' + t.Stock + ')"></i>');
                }
                html.push('</td>');
                html.push('<td style="text-align: center">' + (t.IsNotShow ? '-' : t.ShowBeginTime) + '</td>');
                html.push('<td style="text-align: center">' + (t.IsNotShow ? '-' : t.ShowEndTime) + '</td>');
                html.push('<td style="text-align: center">' + t.BeginTime + '</td>');
                html.push('<td style="text-align: center">' + t.EndTime + '</td>');
                
                // 状态列
                html.push('<td style="text-align: center">');
                html.push('<script>');
                html.push('checkPermission([\'tuan_Edit\'], document.getElementById(\'status-cell-' + t.ID + '\'));');
                html.push('</script>');
                html.push('<div id="status-cell-' + t.ID + '">');
                if (window.permissionList && checkPermission(['tuan_Edit'], null)) {
                    html.push('<div class="btn-group">');
                    html.push('<button type="button" class="btn btn-xs ' + statusCss + ' dropdown-toggle" data-toggle="dropdown" data-hover="dropdown" data-delay="1000" data-close-others="true">');
                    html.push(getStatusText(t.Status));
                    html.push('<i class="icon-angle-down"></i>');
                    html.push('</button>');
                    html.push('<ul class="dropdown-menu pull-right" role="menu">');
                    html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + t.ID + ',1,' + t.MallId + ')"><i class=" icon-ok"></i>' + getStatusText(1) + '</a></li>');
                    html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + t.ID + ',0,' + t.MallId + ')"><i class=" icon-lock"></i>' + getStatusText(0) + '</a></li>');
                    if (t.Type == 2) {
                        html.push('<li><a href="javascript:;" onclick="List.isHasSpellingGroups(' + t.ID + ',' + t.MallId + ')"><i class=" icon-lock"></i>' + getStatusText(-1) + '</a></li>');
                    } else {
                        html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + t.ID + ',-1,' + t.MallId + ')"><i class=" icon-lock"></i>' + getStatusText(-1) + '</a></li>');
                    }
                    html.push('</ul>');
                    html.push('</div>');
                } else {
                    html.push('<span class="label label-sm ' + statusCss + '">' + getStatusText(t.Status) + '</span>');
                }
                html.push('</div>');
                html.push('</td>');
                
                // 上下架状态
                html.push('<td style="text-align: center">');
                html.push('<span class="label label-sm ' + shelfStatusCss + '">' + (t.ShelfStatus == 1 ? '已上架' : '已下架') + '</span>');
                html.push('</td>');
                
                // 操作列
                html.push('<td style="text-align: center">');
                html.push('<script>');
                html.push('checkPermission([\'tuan_Edit\'], document.getElementById(\'action-cell-' + t.ID + '\'));');
                html.push('</script>');
                html.push('<div id="action-cell-' + t.ID + '">');
                if (window.permissionList && checkPermission(['tuan_Edit'], null) && t.Status != -1) {
                    html.push('<a target="_blank" data-href="/a/tuan/Tuan/TuanEdit?id=' + t.ID + '&mallID=' + t.MallId + '&groupID=' + Tools.GetParam('groupID') + '" class="btn default btn-xs purple"><i class="icon-edit"></i>' + (t.ShelfStatus == 1 ? '查看' : '编辑') + '</a>');
                    if (t.ShelfStatus == 1) {
                        html.push('<a onclick="List.changeShelfStatus(' + t.ID + ',0)" class="btn default btn-xs purple"><i class="icon-arrow-down"></i>下架</a>');
                    } else {
                        html.push('<a onclick="List.changeShelfStatus(' + t.ID + ',1)" class="btn default btn-xs purple"><i class="icon-arrow-up"></i>上架</a>');
                    }
                    html.push('<a target="_blank" data-href="/a/tuan/Tuan/TuanCopy?id=' + t.ID + '&mallID=' + t.MallId + '" class="btn default btn-xs purple"><i class="icon-copy"></i>复制团购</a>');
                } else {
                    html.push('<text><span style="color: gray">无</span></text>');
                }
                html.push('</div>');
                html.push('</td>');
                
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
        
        // 添加分页信息
        if (totalCount > 0) {
            html.push('<div class="row">');
            html.push('<div class="col-md-5 col-sm-12">');
            html.push('<div class="dataTables_info" id="dataTables_info">');
            html.push('共 ' + totalCount + ' 条记录，当前第 ' + currentPage + ' 页，每页 ' + pageSize + ' 条');
            html.push('</div>');
            html.push('</div>');
            html.push('<div class="col-md-7 col-sm-12">');
            html.push('<div class="dataTables_paginate paging_bootstrap">');
            html.push('<ul class="pagination" style="visibility: visible;">');
            
            // 渲染分页控件
            var totalPages = Math.ceil(totalCount / pageSize);
            var isFirst = currentPage <= 1;
            var isLast = currentPage >= totalPages;
            
            // 计算分页范围
            var iFirst = currentPage - 2;
            var iLast = currentPage + 2;
            if (iFirst < 1) { iFirst = 1; }
            if (currentPage < 3) { iLast = 5; }
            if (iLast > totalPages) { iLast = totalPages; }
            
            // 首页和上一页
            html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.goToPage(1)"') + ' title="转到首页">首页</a></li>');
            html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.goToPage(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>');
            
            // 页码显示
            for (var i = iFirst; i <= iLast; i++) {
                if (i === currentPage) {
                    html.push('<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>');
                } else {
                    html.push('<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="List.goToPage(' + i + ')">' + i + '</a></li>');
                }
            }
            
            // 下一页和尾页
            html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.goToPage(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>');
            html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.goToPage(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>');
            
            html.push('</ul>');
            html.push('</div>');
            html.push('</div>');
            html.push('</div>');
        }
        
        $('#divList').html(html.join(''));
        
        // 初始化权限检查
        if (window.initPermissionSystem) {
            window.initPermissionSystem().then(function() {
                // 重新执行权限脚本
                $('#divList script').each(function() {
                    eval($(this).text());
                });
            });
        }
        
        return;
    }
    
    // 默认情况 - 显示完整的表头和暂无数据
    var defaultHtml = [];
    defaultHtml.push('<div class="tableinner fixed_table">');
    defaultHtml.push('<table class="table table-striped table-bordered table-hover">');
    defaultHtml.push('<thead>');
    defaultHtml.push('<tr>');
    defaultHtml.push('<th style="text-align: center"><input type="checkbox" id="selectAll" /></th>');
    defaultHtml.push('<th style="text-align: center" width="45px">团购ID</th>');
    defaultHtml.push('<th style="text-align: center" width="200px">团购名称</th>');
    defaultHtml.push('<th style="text-align: center" width="100px">排序权重</th>');
    defaultHtml.push('<th style="text-align: center" width="100px">团购分类</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">团购类型</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">团购价</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">是否支持积分抵扣</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">是否支持分账</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">当前库存</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">展示开始时间</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">展示结束时间</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">团购生效时间</th>');
    defaultHtml.push('<th style="text-align: center" width="150px">团购失效时间</th>');
    defaultHtml.push('<th style="text-align: center" width="70px">状态</th>');
    defaultHtml.push('<th style="text-align: center" width="70px">上下架状态</th>');
    defaultHtml.push('<th style="text-align: center">操作</th>');
    defaultHtml.push('</tr>');
    defaultHtml.push('</thead>');
    defaultHtml.push('<tbody>');
    defaultHtml.push('<tr>');
    defaultHtml.push('<td colspan="17" style="text-align: center;">暂无数据</td>');
    defaultHtml.push('</tr>');
    defaultHtml.push('</tbody>');
    defaultHtml.push('</table>');
    defaultHtml.push('</div>');
    
    $('#divList').html(defaultHtml.join(''));
}

// 辅助函数
function getStatusCss(status) {
    switch(status) {
        case 1: return 'label-success';
        case 0: return 'label-warning';
        case -1: return 'label-danger';
        default: return 'label-default';
    }
}

function getStatusText(status) {
    var statusDict = {
        1: '正常',
        0: '冻结',
        '-1': '删除'
    };
    return statusDict[status] || '未知';
}

function getTuanTypeDesc(type) {
    var typeDict = {
        1: '团购',
        2: '拼团',
        3: '秒杀'
    };
    return typeDict[type] || '未知';
}

// 将函数挂载到全局window对象上
window.renderTuanTable = renderTuanTable;