/**
 * 报名字段列表表格渲染函数
 * 用于处理 PromotionSignFieldListView 接口返回的 JSON 数据并生成 HTML 表格
 */

function renderPromotionSignFieldListTable(response, groupID) {
    console.log('response', response);
    
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        return response;
    }
    
    // 如果返回的是JSON数据，生成HTML表格
    if (response && response.d && response.d.list) {
        return $('#divList').html(generatePromotionSignFieldListTableHTML(response.d, groupID));
    }
    
    // 如果返回的是数组数据，生成HTML
    if (response && Array.isArray(response)) {
        return generatePromotionSignFieldListTableHTML({ data: response, totalCount: response.length, page: 1, pageSize: response.length }, groupID);
    }
    
    return '<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>';
}

function generatePromotionSignFieldListTableHTML(data, groupID) {
    const { list, totalCount, pageIndex, pageSize } = data;
    
    
    if (!list || list.length === 0) {
        return '<div class="tableinner fixed_table"><table class="table table-striped table-bordered table-hover table-responsive"><tbody><tr><td colspan="13" style="text-align: left;">暂无数据</td></tr></tbody></table></div>';
    }
    
    let html = [];
    
    // 表格开始
    html.push('<div class="tableinner fixed_table">');
    html.push('<table class="table table-striped table-bordered table-hover table-responsive">');
    html.push('<thead>');
    html.push('<tr>');
    html.push('<th style="text-align:left" class="sorting" onclick="List.toggleSort(this,\'_id\')"><span>字段ID<i class="sorticon"></i></span></th>');
    html.push('<th style="text-align:left">字段名称</th>');
    html.push('<th style="text-align:left">字段类型</th>');
    html.push('<th style="text-align:left">选项</th>');
    html.push('<th style="text-align:left">输入提示</th>');
    html.push('<th style="text-align:left">字数限制</th>');
    html.push('<th style="text-align:left" class="sorting" onclick="List.toggleSort(this,\'Rank\')"><span>默认排序权重<i class="sorticon"></i></span></th>');
    html.push('<th style="text-align:left">是否默认勾选</th>');
    html.push('<th style="text-align:left">最后修改</th>');
    html.push('<th style="text-align:left">状态</th>');
    html.push('<th style="text-align:left">操作</th>');
    html.push('</tr>');
    html.push('</thead>');
    html.push('<tbody>');
    
    // 数据行
    for (let i = 0; i < list.length; i++) {
        const pl = list[i];
        const statusCss = getStatusCss(pl.Status);
        
        html.push('<tr>');
        html.push('<td style="text-align:left">' + pl.ID + '</td>');
        html.push('<td style="text-align:left">' + (pl.Desc || '') + '</td>');
        html.push('<td style="text-align:left">' + getFieldType(pl.Type) + '</td>');
        
        // 选项列
        html.push('<td style="text-align:left">');
        const fieldOptionStr = getFieldOptionStr(pl.RefID, '');
        const fieldOptionAll = getFieldOptionStr(pl.RefID, 'all');
        if (fieldOptionStr) {
            html.push('<a href="javascript:void(0)" class="tooltips" data-placement="bottom" data-original-title="' + fieldOptionAll + '" style="width:150px;display:block;text-overflow:ellipsis;overflow:hidden;white-space:nowrap;">');
            html.push(fieldOptionStr);
            html.push('</a>');
        } else {
            html.push('');
        }
        html.push('</td>');
        
        html.push('<td style="text-align:left">' + (pl.PlaceHolder || '') + '</td>');
        html.push('<td style="text-align:left">' + getLimitLength(pl.MinLength, pl.MaxLength) + '</td>');
        html.push('<td style="text-align:left">' + pl.Rank + '</td>');
        html.push('<td style="text-align:left">' + (pl.IsChecked ? '是' : '否') + '</td>');
        
        // 最后修改列
        if (pl.FieldSource === 2) {
            html.push('<td style="text-align:left">' + pl.UpdateTime + '，' + (pl.Updator || pl.Creator || '') + '</td>');
        } else {
            html.push('<td style="text-align:left"></td>');
        }
        
        // 状态列
        html.push('<td style="text-align:left">');
        if (pl.FieldSource === 2) {
            html.push('<div class="btn-group">');
            html.push('<button type="button" class="btn btn-xs ' + statusCss + ' dropdown-toggle" data-toggle="dropdown" data-hover="dropdown" data-delay="1000" data-close-others="true">');
            html.push(pl.StatusDesc || '');
            html.push('<i class="icon-angle-down"></i>');
            html.push('</button>');
            html.push('<ul class="dropdown-menu pull-right" role="menu">');
            html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + pl.ID + ',1,\'' + (pl.Desc || '') + '\')"><i class=" icon-ok"></i>启用</a></li>');
            html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + pl.ID + ', 0,\'' + (pl.Desc || '') + '\')"><i class=" icon-lock"></i>禁止</a></li>');
            html.push('</ul>');
            html.push('</div>');
        } else {
            html.push('<span class="label label-sm ' + statusCss + '">' + (pl.StatusDesc || '') + '</span>');
        }
        html.push('</td>');
        
        // 操作列
        html.push('<td style="text-align:left">');
        html.push('<a href="javascript:void(0)" class="btn default btn-xs blue " onclick="List.edit(' + pl.ID + ')"><i class="icon-edit"></i>编辑</a>');

        // if (window.hasPMS_Edit && pl.FieldSource === 2) {
        // } else {
        //     html.push('<span></span>');
        // }
        html.push('</td>');
        
        html.push('</tr>');
    }
    
    html.push('</tbody>');
    html.push('</table>');
    html.push('</div>');
    
    // 分页控件
    html.push(generatePromotionSignFieldListPaginationHTML(totalCount, pageIndex, pageSize));
    
    return html.join('');
}

/**
 * 获取字段类型描述
 */
function getFieldType(type) {
    const fieldTypeDict = {
        1: '文本',
        2: '数字',
        3: '日期',
        4: '单选',
        5: '多选',
        6: '下拉',
        7: '文本域',
        8: '图片',
        9: '文件'
    };
    return fieldTypeDict[type] || '';
}

/**
 * 获取字数限制描述
 */
function getLimitLength(min, max) {
    if (min === 0 && max === 0) {
        return '不限';
    }
    return min + '至' + max + '之间';
}

/**
 * 获取选项字符串
 */
function getFieldOptionStr(refID, type) {
    // 这里应该从basicDict获取数据，暂时返回模拟数据
    const mockOptions = {
        101: ['男', '女'],
        102: [],
        103: ['男', '女'],
        104: [],
        105: ['运动', '音乐', '阅读', '旅行', '摄影', '美食'],
        106: ['北京', '上海', '广州', '深圳', '杭州'],
        107: [],
        108: []
    };
    
    const options = mockOptions[refID] || [];
    
    if (type === 'all') {
        return options.join('<br/>');
    } else {
        if (options.length > 5) {
            return options.slice(0, 5).join('，') + '...';
        }
        return options.join('，');
    }
}

/**
 * 获取状态样式
 */
function getStatusCss(status) {
    return status === 1 ? 'label-success' : 'label-default';
}

/**
 * 渲染分页
 */
function generatePromotionSignFieldListPaginationHTML(totalCount, currentPage, pageSize) {
    const totalPages = Math.ceil(totalCount / pageSize);
    // if (totalPages <= 1) {
    //     return '';
    // }
    
    let html = [];
    html.push('<nav class="pagination-container">');
    html.push('<div class="dataTables_info">');
    html.push(`共${totalCount}条数据，共${totalPages}页`);
    html.push('</div>');
    html.push('<div class="dataTables_paginate">');
    html.push('<ul class="pagination">');
    
    // 首页
    html.push(`<li class="${currentPage <= 1 ? 'disabled' : ''}">`);
    if (currentPage > 1) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(1)">首页</a>`);
    } else {
        html.push('<a href="javascript:void(0)">首页</a>');
    }
    html.push('</li>');
    
    // 上一页
    html.push(`<li class="${currentPage <= 1 ? 'disabled' : ''}">`);
    if (currentPage > 1) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(${currentPage - 1})">«</a>`);
    } else {
        html.push('<a href="javascript:void(0)">«</a>');
    }
    html.push('</li>');
    
    // 页码
    const startPage = Math.max(1, currentPage - 2);
    const endPage = Math.min(totalPages, currentPage + 2);
    
    for (let i = startPage; i <= endPage; i++) {
        if (i === currentPage) {
            html.push(`<li class="active"><a href="javascript:void(0)">${i}</a></li>`);
        } else {
            html.push(`<li><a href="javascript:void(0)" onclick="List.getList(${i})">${i}</a></li>`);
        }
    }
    
    // 下一页
    html.push(`<li class="${currentPage >= totalPages ? 'disabled' : ''}">`);
    if (currentPage < totalPages) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(${currentPage + 1})">»</a>`);
    } else {
        html.push('<a href="javascript:void(0)">»</a>');
    }
    html.push('</li>');
    
    // 尾页
    html.push(`<li class="${currentPage >= totalPages ? 'disabled' : ''}">`);
    if (currentPage < totalPages) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(${totalPages})">尾页</a>`);
    } else {
        html.push('<a href="javascript:void(0)">尾页</a>');
    }
    html.push('</li>');
    
    html.push('</ul>');
    html.push('</div>');
    html.push('</nav>');
    
    return html.join('');
}

// 将函数挂载到全局window对象上
if (typeof window !== 'undefined') {
    window.renderPromotionSignFieldListTable = renderPromotionSignFieldListTable;
}