/**
 * 分页渲染工具函数
 * @param {number} totalCount - 总记录数
 * @param {number} currentPage - 当前页码
 * @param {number} pageSize - 每页记录数
 * @param {string} containerSelector - 分页容器选择器（可选，默认为 '#dataTables_paginate ul'）
 * @param {string} infoSelector - 分页信息选择器（可选，默认为 '#dataTables_info'）
 * @param {function} goToPageCallback - 跳转页面回调函数（可选，默认为全局 goToPage 函数）
 */
function renderPagination(totalCount, currentPage, pageSize, containerSelector, infoSelector, goToPageCallback) {
    var totalPages = Math.ceil(totalCount / pageSize);
    var ul = $(containerSelector || '#dataTables_paginate ul');
    
    // 显示分页信息
    $(infoSelector || '#dataTables_info').text('共' + totalCount + '条数据，共' + totalPages + '页');
    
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
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback ? goToPageCallback : 'goToPage') + '(1)"') + ' title="转到首页">首页</a></li>';
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback ? goToPageCallback : 'goToPage') + '(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>';
    
    // 页码显示
    for (var i = iFirst; i <= iLast; i++) {
        if (i === currentPage) {
            html += '<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>';
        } else {
            html += '<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="' + (goToPageCallback ? goToPageCallback : 'goToPage') + '(' + i + ')">' + i + '</a></li>';
        }
    }
    
    // 下一页和尾页
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback ? goToPageCallback : 'goToPage') + '(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>';
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="' + (goToPageCallback ? goToPageCallback : 'goToPage') + '(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>';
    
    ul.html(html);
}

/**
 * 跳转到指定页面（默认实现）
 * @param {number} page - 目标页码
 */
function goToPage(page) {
    if (window.MerchantList && window.MerchantList.getList) {
        window.MerchantList.getList(page);
    }
}

// 导出函数供其他模块使用
if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        renderPagination: renderPagination,
        goToPage: goToPage
    };
} else if (typeof window !== 'undefined') {
    window.PaginationUtils = {
        renderPagination: renderPagination,
        goToPage: goToPage
    };
}