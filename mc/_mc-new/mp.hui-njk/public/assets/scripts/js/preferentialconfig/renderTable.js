/**
 * 优惠配置列表表格渲染函数
 * 支持 JSON 数据和 HTML 字符串两种格式
 * @param {Object|string} response - 接口返回的数据（JSON对象或HTML字符串）
 */
function renderTable(response) {
    // 如果返回的是 HTML 字符串，直接插入
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }
    
    // 如果返回的是 JSON 数据，使用表格模板渲染
    if (response && response.d && response.d.List && response.d.List.length > 0) {
        var html = generateTableHTML(response.d.List);
        $('#divList').html('<div class="tableinner" style="overflow-x:scroll;margin-top:8px;margin-left:25px;margin-right:5px;width:90%;">' +
            '<table class="table table-bordered fixed_table table-responsive">' +
            '<thead style="color: #909399;font-weight:500;">' + getTableHeader() + '</thead>' +
            '<tbody>' + html + '</tbody></table></div>');
        
        // 渲染分页 - 使用公共工具函数
        if (window.PaginationUtils && window.PaginationUtils.renderPagination) {
            window.PaginationUtils.renderPagination(response.d.totalCount, response.d.page, response.d.pageSize);
        } else {
            // 如果公共工具函数不可用，使用内联实现
            renderPaginationInline(response.d.totalCount, response.d.page, response.d.pageSize);
        }
    } else {
        $('#divList').html('<div class="tableinner" style="overflow-x:scroll;margin-top:8px;margin-left:25px;margin-right:5px;width:90%;">' +
            '<table class="table table-bordered fixed_table table-responsive">' +
            '<thead style="color: #909399;font-weight:500;">' + getTableHeader() + '</thead>' +
            '<tbody><tr><td colspan="5" style="text-align: center;">暂无数据</td></tr></tbody></table></div>');
        $('#dataTables_info').text('');
        $('#dataTables_paginate ul').html('');
    }
}

/**
 * 生成表格头部
 */
function getTableHeader() {
    return '<tr>' +
        '<th>规则属性</th>' +
        '<th>优惠规则名称</th>' +
        '<th>活动规则类型</th>' +
        '<th>启用状态</th>' +
        '<th>操作</th>' +
        '</tr>';
}

/**
 * 生成表格HTML
 */
function generateTableHTML(data) {
    var html = '';
    for (var i = 0; i < data.length; i++) {
        var item = data[i];
        var statusInfo = getStatusInfo(item, item.Status);
        var actionButtons = getActionButtons(item);
        
        html += '<tr style="border-bottom: 1px solid #e4e7ed;background-color: #fff;color: #606266;">' +
            '<td>' + (item.TypeName || '') + '</td>' +
            '<td>' + (item.RightName || '') + '</td>' +
            '<td>' + (item.RightTypeName || '') + '</td>' +
            '<td>' + statusInfo + '</td>' +
            '<td>' + actionButtons + '</td>' +
            '</tr>';
    }
    return html;
}

/**
 * 获取状态信息和样式
 */
function getStatusInfo(item, status) {
    var statusText = status === 1 ? '启用' : '禁用';
    var statusCss = status === 1 ? 'label-success' : 'label-danger';
    // var statusValue = status === 1 ? 0 : 1; // 切换状态值
    var statusValue = status; // 切换状态值
    
    return '<span style="cursor:pointer" class="label label-sm ' + statusCss + '" ' +
           'onclick="Index.updateStatus(' + item.MallID + ',' + item.OrderRecord + ',' + statusValue + ',\'' + (item.RightName || '') + '\')">' +
           statusText + '</span>';
}

/**
 * 构造配置按钮的跳转地址
 * 1. 若 Href 前面没有斜杠，补一个斜杠
 * 2. 追加 mallId 参数（取自当前 location）
 */
function buildEditHref(href) {
    if (!href) {
        return '#';
    }

    // 前面没有斜杠时补一个斜杠
    if (href.charAt(0) !== '/') {
        href = '/a/hui/' + href;
    }

    // 取当前 location 中的 mallId
    var mallId = typeof getQueryParam === 'function'
        ? getQueryParam('mallID')
        : new URLSearchParams(window.location.search).get('mallID');

    if (mallId) {
        href += (href.indexOf('?') === -1 ? '?' : '&') + 'mallID=' + encodeURIComponent(mallId);
    }

    return href;
}

/**
 * 获取操作按钮
 */
function getActionButtons(item) {
    var buttons = '';
    
    // 配置按钮
    if (window.__PAGE_DATA__ && window.__PAGE_DATA__.IsHasEdit) {
    }
    
    buttons += '<a href="' + buildEditHref(item.Href) + '" class="btn default btn-xs purple"><i class="icon-edit"></i>配置</a>';

    return buttons;
}

/**
 * 内联分页渲染函数（当公共工具函数不可用时使用）
 * @param {number} totalCount - 总记录数
 * @param {number} currentPage - 当前页码
 * @param {number} pageSize - 每页记录数
 */
function renderPaginationInline(totalCount, currentPage, pageSize) {
    var totalPages = Math.ceil(totalCount / pageSize);
    var ul = $('#dataTables_paginate ul');
    
    // 显示分页信息
    $('#dataTables_info').text('共' + totalCount + '条数据，共' + totalPages + '页');
    
    if (totalPages <= 1) {
        ul.html('');
        return;
    }
    
    var html = '';
    
    // 计算分页范围
    var iFirst = currentPage - 2;
    var iLast = currentPage + 2;
    if (iFirst < 1) { iFirst = 1; }
    if (currentPage < 3) { iLast = 5; }
    if (iLast > totalPages) { iLast = totalPages; }
    
    var isFirst = currentPage <= 1;
    var isLast = currentPage >= totalPages;
    
    // 首页和上一页
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="goToPage(1)"') + ' title="转到首页">首页</a></li>';
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="goToPage(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>';
    
    // 页码显示
    for (var i = iFirst; i <= iLast; i++) {
        if (i == currentPage) {
            html += '<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>';
        } else {
            html += '<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="goToPage(' + i + ')">' + i + '</a></li>';
        }
    }
    
    // 下一页和尾页
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="goToPage(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>';
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="goToPage(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>';
    
    ul.html(html);
}

/**
 * 跳转到指定页面
 */
function goToPage(page) {
    if (window.Index && window.Index.getList) {
        window.Index.getList(page);
    }
}

/**
 * 初始化表格行点击事件
 */
function initTableEvents() {
    // 表格行点击效果
    $(document).on('click', 'tbody tr', function () {
        $('tbody tr').removeClass('tr-hover');
        $(this).addClass('tr-hover');
    });
}