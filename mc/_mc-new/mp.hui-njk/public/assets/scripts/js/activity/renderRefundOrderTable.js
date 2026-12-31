var renderRefundOrderTable = function (response, groupID) {
    // 如果返回的是HTML字符串，直接返回
    if (typeof response === 'string') {
        return response;
    }
    
    // 如果返回的是JSON数据，生成HTML表格并处理分页
    if (response && response.d && response.d.RefundOrderList) {
        var tableHtml = generateRefundOrderTableHTML(response.d.RefundOrderList, response.d.RefundSessionList || [], groupID);
        
        // 渲染分页 - 使用公共工具函数
        if (window.PaginationUtils && window.PaginationUtils.renderPagination) {
            window.PaginationUtils.renderPagination(response.d.totalCount, response.d.page, response.d.pageSize, '#dataTables_paginate ul', '#dataTables_info', 'List.getRefundOrderList');
        } else {
            // 如果公共工具函数不可用，使用内联实现
            renderRefundOrderPaginationInline(response.d.totalCount, response.d.page, response.d.pageSize);
        }
        
        return tableHtml;
    }
    
    // 如果返回的是数组数据，生成HTML
    if (response && Array.isArray(response)) {
        return generateRefundOrderTableHTML(response, [], groupID);
    }
    
    return '<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>';
};

var generateRefundOrderTableHTML = function (data, sessionList, groupID) {
    var html = [];
    
    html.push('<div class="tableinner" style="overflow-x:scroll;">');
    html.push('<table class="table table-bordered fixed_table table-responsive">');
    html.push('<thead>');
    html.push('<tr>');
    html.push('<th>订单号</th>');
    html.push('<th>退单号</th>');
    html.push('<th>活动ID</th>');
    html.push('<th>活动名称</th>');
    html.push('<th>活动主办方</th>');
    html.push('<th>主办方名称</th>');
    html.push('<th>用户名</th>');
    html.push('<th>手机号</th>');
    html.push('<th>场次时间</th>');
    html.push('<th>退款时间</th>');
    html.push('<th>退款审核通过时间</th>');
    html.push('<th>退款金额</th>');
    html.push('<th>退还积分</th>');
    html.push('<th>支付方式</th>');
    html.push('<th>退单状态</th>');
    html.push('<th>退单说明</th>');
    html.push('<th>退款原因</th>');
    html.push('<th>操作</th>');
    html.push('</tr>');
    html.push('</thead>');
    html.push('<tbody>');
    
    if (data && data.length > 0) {
        for (var i = 0; i < data.length; i++) {
            var order = data[i];
            var color = "";
            
            html.push('<tr style="' + color + '">');
            html.push('<td>' + (order.OrderNo || '') + '</td>');
            html.push('<td>' + (order.RefundOrderNo || '') + '</td>');
            html.push('<td>' + (order.PromotionID || '') + '</td>');
            html.push('<td>' + (order.PromotionName || '') + '</td>');
            html.push('<td>' + (order.IsMerchantCreation ? '商户' : '项目') + '</td>');
            html.push('<td>' + (order.IsMerchantCreation ? (order.ShopName || '') : (order.MallName || '--')) + '</td>');
            html.push('<td>' + (order.UserName || '') + '</td>');
            html.push('<td>' + (order.Mobile || '') + '</td>');
            
            // 场次时间
            var orderSessionTime = "";
            if (sessionList && sessionList.length > 0) {
                var refundSessionEn = null;
                for (var j = 0; j < sessionList.length; j++) {
                    if (sessionList[j].ID === order.SessionID) {
                        refundSessionEn = sessionList[j];
                        break;
                    }
                }
                if (refundSessionEn && refundSessionEn.ID > 0) {
                    var startTime = new Date(refundSessionEn.SessionStartTime);
                    var endTime = new Date(refundSessionEn.SessionEndTime);
                    orderSessionTime = formatDateTime(startTime, 'yyyy-MM-dd HH:mm') + '~' + formatDateTime(endTime, 'HH:mm');
                }
            }
            html.push('<td>' + orderSessionTime + '</td>');
            
            html.push('<td>' + formatDateTime(new Date(order.RefundTime), 'yyyy-MM-dd HH:mm:ss') + '</td>');
            html.push('<td>' + (order.RefundAuditPassTime ? formatDateTime(new Date(order.RefundAuditPassTime), 'yyyy-MM-dd HH:mm:ss') : '') + '</td>');
            html.push('<td>' + (order.Amount || 0).toFixed(2) + '</td>');
            html.push('<td>' + (order.Bonus || 0) + '</td>');
            
            // 支付方式
            var payTypeDesc = '';
            // if (order.PayType) {
            //     var payTypeMap = {
            //         1: '微信支付',
            //         2: '支付宝',
            //         3: '积分支付',
            //         4: '混合支付'
            //     };
            //     payTypeDesc = payTypeMap[order.PayType] || '';
            // }
            html.push('<td>' + order.PayTypeDesc + '</td>');
            
            // 退单状态
            var refundStatusDesc = '';
            // if (order.RefundOrderStatus) {
                
            // }

            var refundStatusMap = {
                40: '退款审核中',
                70: '退款审核驳回',
                10: '退款中',
                30: '退款失败',
                20: '退款成功',
                30: '退单失败',
                50: '取消退款',
                60: '待退款',
                0: '待退款',
            };
            refundStatusDesc = refundStatusMap[order.RefundOrderStatus] || '';
            html.push('<td>' + refundStatusDesc + '</td>');
            
            // 退单说明
            var refundDesc = "--";
            if (order.BonusStatus === 40) {
                refundDesc = "退还积分失败";
            }
            if (order.RefundStatus === 60) {
                refundDesc = "退还金额失败";
            }
            if ((order.RefundOrderStatus === 70 || order.RefundOrderStatus === 10) && order.Desc) {
                refundDesc = order.Desc;
            }
            html.push('<td>' + refundDesc + '</td>');
            
            html.push('<td>' + (order.Reason || '') + '</td>');
            
            // 操作按钮
            html.push('<td>');
            html.push('<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.showRefundOrderLog(\'' + (order.RefundOrderNo || '') + '\');"><i class="icon-edit"></i>查看日志</a>');
            
            // 退钱退积分
            if (order.RefundOrderStatus === 30) { // 退款失败
                if (order.RefundStatus === 60) { // 退款失败
                    html.push('<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.retreatMoney(\'' + (order.OrderID || '') + '\',' + (order.MallID || 0) + ')"><i class="icon-edit"></i>手动退款</a>');
                } else if (order.BonusStatus === 40) { // 返还失败
                    html.push('<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.retreatBonus(\'' + (order.OrderID || '') + '\',' + (order.MallID || 0) + ')"><i class="icon-edit"></i>手动退还积分</a>');
                }
            }
            
            if (order.RefundOrderStatus === 40) { // 退款审核中
                // 同意
                html.push('<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.agreeOrder(\'' + (order.ID || '') + '\',' + (order.OrderID || 0) + ',' + (order.PromotionID || 0) + ')"><i class="icon-edit"></i>同意</a>');
                // 驳回
                html.push('<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.rejectOrder(\'' + (order.ID || '') + '\',' + (order.OrderID || 0) + ',' + (order.PromotionID || 0) + ')"><i class="icon-edit"></i>驳回</a>');
            }
            
            if (order.RefundOrderStatus === 60 && order.IsRepeat) { // 退款审核通过且可重试
                // 手动重试
                html.push('<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.repeatOrder(\'' + (order.ID || '') + '\',' + (order.OrderID || 0) + ',' + (order.PromotionID || 0) + ')"><i class="icon-edit"></i>退还重试</a>');
            }
            
            html.push('</td>');
            html.push('</tr>');
        }
    } else {
        html.push('<tr>');
        html.push('<td colspan="18" style="text-align: center;">暂无数据</td>');
        html.push('</tr>');
    }
    
    html.push('</tbody>');
    html.push('</table>');
    html.push('</div>');
    
    return html.join('');
};

// 日期时间格式化函数
var formatDateTime = function (date, fmt) {
    if (!date) return '';
    
    var o = {
        "M+": date.getMonth() + 1, //月份
        "d+": date.getDate(), //日
        "H+": date.getHours(), //小时
        "m+": date.getMinutes(), //分
        "s+": date.getSeconds(), //秒
        "q+": Math.floor((date.getMonth() + 3) / 3), //季度
        "S": date.getMilliseconds() //毫秒
    };
    
    if (/(y+)/.test(fmt)) {
        fmt = fmt.replace(RegExp.$1, (date.getFullYear() + "").substr(4 - RegExp.$1.length));
    }
    
    for (var k in o) {
        if (new RegExp("(" + k + ")").test(fmt)) {
            fmt = fmt.replace(RegExp.$1, (RegExp.$1.length == 1) ? (o[k]) : (("00" + o[k]).substr(("" + o[k]).length)));
        }
    }
    
    return fmt;
};

/**
 * 内联分页渲染函数（当公共工具函数不可用时使用）
 * @param {number} totalCount - 总记录数
 * @param {number} currentPage - 当前页码
 * @param {number} pageSize - 每页记录数
 */
function renderRefundOrderPaginationInline(totalCount, currentPage, pageSize) {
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
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getRefundOrderList(1)"') + ' title="转到首页">首页</a></li>';
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getRefundOrderList(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>';
    
    // 页码显示
    for (var i = iFirst; i <= iLast; i++) {
        if (i == currentPage) {
            html += '<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>';
        } else {
            html += '<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="List.getRefundOrderList(' + i + ')">' + i + '</a></li>';
        }
    }
    
    // 下一页和尾页
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getRefundOrderList(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>';
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getRefundOrderList(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>';
    
    ul.html(html);
};