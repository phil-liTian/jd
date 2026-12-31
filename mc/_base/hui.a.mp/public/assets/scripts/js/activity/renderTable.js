/**
 * 商户活动列表表格渲染函数
 * 支持 JSON 数据和 HTML 字符串两种格式
 * @param {Object|string} response - 接口返回的数据（JSON对象或HTML字符串）
 * @param {string} groupID - 组织ID（可选）
 */
function renderTable(response, groupID) {
    // 如果返回的是 HTML 字符串，直接插入
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }
    
    // 如果返回的是 JSON 数据，使用表格模板渲染
    if (response && response.m === 1 && response.d.ActList && response.d.ActList.length > 0) {
        var html = generateTableHTML(response.d.ActList, groupID);
        $('#divList').html('<div class="tableinner table-scroll-wrapper"><table class="table table-striped table-bordered table-hover"><thead>' +
            getTableHeader() + '</thead><tbody id="tableBody">' + html + '</tbody></table></div>');
        
        // 渲染分页 - 使用公共工具函数（分页信息在 d.Pager 中）
        var pager = response.d.Pager || {};
        if (window.PaginationUtils && window.PaginationUtils.renderPagination) {
            window.PaginationUtils.renderPagination(pager.TotalCount, pager.PageIndex, pager.PageSize, undefined, undefined, pager.JsFunc);
        } else {
            // 如果公共工具函数不可用，使用内联实现
            renderPaginationInline(pager.TotalCount, pager.PageIndex, pager.PageSize);
        }
    } else {
        $('#divList').html('<div class="tableinner table-scroll-wrapper"><table class="table table-striped table-bordered table-hover"><thead>' +
            getTableHeader() + '</thead><tbody><tr><td colspan="16" style="text-align: center;">暂无数据</td></tr></tbody></table></div>');
        $('#dataTables_info').text('');
        $('#dataTables_paginate ul').html('');
    }
}

/**
 * 生成表格头部
 */
function getTableHeader() {
    return '<tr>' +
        '<th>活动ID</th>' +
        '<th class="esip-250">活动名称</th>' +
        '<th>一级分类</th>' +
        '<th>二级分类</th>' +
        '<th>列表展示</th>' +
        '<th>活动阶段</th>' +
        '<th>排序权重</th>' +
        '<th>活动起止时间</th>' +
        '<th>展示起止时间</th>' +
        '<th>需要报名</th>' +
        '<th>场次类型</th>' +
        '<th>需要审核</th>' +
        '<th>商户名称</th>' +
        '<th>更新时间</th>' +
        '<th style="text-align: center;">商户审核状态</th>' +
        '<th>操作</th>' +
        '</tr>';
}

/**
 * 生成表格HTML
 */
function generateTableHTML(data, groupID) {
    var html = '';
    for (var i = 0; i < data.length; i++) {
        var item = data[i];
        var stage = getActivityStage(item.StartTime, item.EndTime);
        var sessionTypeDesc = getSessionTypeDesc(item.SessionType);
        var state = getMerchantReviewStatus(item.MerchantReviewStatus);
        var actionButtons = getActionButtons(item);
        var operationButtons = getOperationButtons(item, groupID);
        
        html += '<tr>' +
            '<td>' + item.ID + '</td>' +
            '<td class="esip-250" title="' + (item.Name || '') + '">' + (item.Name || '') + '</td>' +
            '<td>' + (item.CategoryName || '') + '</td>' +
            '<td>' + (item.SubCategoryName || '') + '</td>' +
            '<td>' + (item.NotShowInList ? '隐藏' : '展示') + '</td>' +
            '<td>' + stage + '</td>' +
            '<td>' + (item.Rank || 0) + '</td>' +
            '<td>' + (item.StartTime || '') + '<br/>' + (item.EndTime || '') + '</td>' +
            '<td>' + (item.ShowStartTime || '') + '<br/>' + (item.ShowEndTime || '') + '</td>' +
            '<td>' + (item.IsNeedSign ? '是' : '否') + '</td>' +
            '<td>' + sessionTypeDesc + '</td>' +
            '<td>' + (item.IsAudit ? '是' : '否') + '</td>' +
            '<td>' + (item.ShopName || '') + '</td>' +
            '<td>' + (item.UpdateTime || '') + '，' + (item.Updator || item.Creator || '') + '</td>' +
            '<td style="text-align: center;">' + state + actionButtons + '</td>' +
            '<td>' + operationButtons + '</td>' +
            '</tr>';
    }
    return html;
}

/**
 * 获取活动阶段
 */
function getActivityStage(startTime, endTime) {
    if (!startTime || !endTime) return '';
    var now = new Date();
    var start = new Date(startTime);
    var end = new Date(endTime);
    
    if (start > now) return '即将开始';
    if (end < now) return '已结束';
    if (start <= now && end > now) return '进行中';
    return '';
}

/**
 * 获取场次类型描述
 */
function getSessionTypeDesc(sessionType) {
    switch (sessionType) {
        case 1: return '单场次';
        case 2: return '多场次';
        case 3: return '周期性';
        default: return '';
    }
}

/**
 * 获取商户审核状态
 */
function getMerchantReviewStatus(status) {
    switch (status) {
        case 2: return '待审核';
        case 5: return '审核驳回';
        case 10: return '已上线';
        case 15: return '已下线';
        default: return '--';
    }
}

/**
 * 获取操作按钮
 */
function getActionButtons(item) {
    var buttons = '';
    
    if (item.MerchantReviewStatus == 2) { // 待审核
        buttons += '<br/><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="MerchantList.changePass(' + item.ID + ');"><i class="icon-edit"></i>审核通过</a>';
        buttons += '<a href="javascript:void(0)" class="btn default btn-xs purple" onclick="MerchantList.changeRefund(' + item.ID + ');"><i class="icon-edit"></i>审核驳回</a>';
    } else if (item.MerchantReviewStatus == 5) { // 审核驳回
        buttons += '<br/><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="MerchantList.showRefundRemark(' + item.ID + ',\'' + encodeURIComponent(item.RejectRemark || '') + '\');"><i class="icon-edit"></i>驳回理由</a>';
    }
    
    return buttons;
}

/**
 * 获取操作列按钮
 */
function getOperationButtons(item, groupID) {
    var buttons = '';
    
    if (item.IsNeedSign) {
        var signUrl = '/a/hui/Activity/SignList?mallID=' + item.MallID + '&activityId=' + item.ID;
        buttons += '<a data-href="' + signUrl + '" target="_blank" class="btn default btn-xs purple">报名列表</a>';
    }
    
    var editUrl = '/a/hui/Activity/ActivityEdit?ID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + (groupID || '');
    buttons += '<a href="' + editUrl + '" class="btn default btn-xs purple">查看</a>';
    
    var qrUrl = '/a/mp/PQR/PQRCode/PQRSceneEdit?mallID=' + item.MallID + '&activityId=' + item.ID + 
               '&activityName=' + encodeURIComponent(item.Name || '') + '&activityEndTime=' + item.EndTime + 
               '&activityStartTime=' + item.StartTime + '&activityType=1&appid=5&_its=4&groupID=1';
    buttons += '<a href="' + qrUrl + '" class="btn default btn-xs purple">生成二维码</a>';
    
    var orderUrl = '/a/hui/Activity/OrderList?acitivityID=' + item.ID + '&mallID=' + item.MallID + '&groupID=' + (groupID || '');
    buttons += '<a href="' + orderUrl + '" class="btn default btn-xs purple" target="_blank">查看订单</a>';
    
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
    
    // if (totalPages <= 1) {
    //     ul.html('');
    //     return;
    // }
    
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
    console.log('html', html, ul);
    
    ul.html(html);
}

/**
 * 跳转到指定页面
 */
function goToPage(page) {
    console.log('window.MerchantList', window.MerchantList);

    if (window.MerchantList && window.MerchantList.getList) {
        window.MerchantList.getList(page);
    }
}

/**
 * 表格区域内横向滚动样式
 * 使表格只在 .table-scroll-wrapper 容器内水平滚动，不影响外部布局
 */
(function injectTableScrollStyle() {
    if (typeof document === 'undefined') return;
    var STYLE_ID = 'render-table-scroll-style';
    if (document.getElementById(STYLE_ID)) return;
    var css = [
        '.table-scroll-wrapper{',
        '  width:100%;',
        '  max-width:100%;',
        '  overflow-x:auto;',
        '  overflow-y:visible;',
        '  -webkit-overflow-scrolling:touch;',
        '}',
        '.table-scroll-wrapper>.table{',
        '  width:max-content;',
        '  min-width:100%;',
        '  margin-bottom:0;',
        '  table-layout:auto;',
        '}',
        '.table-scroll-wrapper>.table>thead>th,',
        '.table-scroll-wrapper>.table>tbody>td{',
        '  white-space:nowrap;',
        '  word-break:keep-all;',
        '}'
    ].join('\n');
    var style = document.createElement('style');
    style.id = STYLE_ID;
    style.type = 'text/css';
    style.appendChild(document.createTextNode(css));
    document.head.appendChild(style);
})();