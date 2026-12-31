/**
 * 订单列表表格渲染函数
 * 支持 JSON 数据和 HTML 字符串两种格式
 * @param {Object|string} response - 接口返回的数据（JSON对象或HTML字符串）
 * @param {string} groupID - 组织ID（可选）
 */
function renderOrderTable(response, groupID) {
    // 如果返回的是 HTML 字符串，直接插入
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }
    
    // 如果返回的是 JSON 数据，使用表格模板渲染
    if (response && response.d && response.d.OrderList.length > 0) {
        var html = generateOrderTableHTML(response.d.OrderList, groupID);
        $('#divList').html('<div class="tableinner" style="overflow-x:scroll;"><table class="table table-bordered fixed_table table-responsive"><thead>' +
            getOrderTableHeader() + '</thead><tbody id="tableBody">' + html + '</tbody></table></div>');
        
        // 渲染分页 - 使用公共工具函数
        if (window.PaginationUtils && window.PaginationUtils.renderPagination) {
            window.PaginationUtils.renderPagination(response.d.totalCount, response.d.pageIndex, response.d.pageSize);
        } else {
            // 如果公共工具函数不可用，使用内联实现
            renderOrderPaginationInline(response.d.totalCount, response.d.pageIndex, response.d.pageSize);
        }
    } else {
        $('#divList').html('<div class="tableinner" style="overflow-x:scroll;"><table class="table table-bordered fixed_table table-responsive"><thead>' +
            getOrderTableHeader() + '</thead><tbody><tr><td colspan="25" style="text-align: center;">暂无数据</td></tr></tbody></table></div>');
        $('#dataTables_info').text('');
        $('#dataTables_paginate ul').html('');
    }
}

/**
 * 生成订单表格头部
 */
function getOrderTableHeader() {
    return '<tr>' +
        '<th>订单号</th>' +
        '<th>合单单号</th>' +
        '<th>活动ID</th>' +
        '<th>活动名称</th>' +
        '<th>活动主办方</th>' +
        '<th>主办方名称</th>' +
        '<th>用户名</th>' +
        '<th>手机号</th>' +
        '<th>场次名称</th>' +
        '<th>场次时间</th>' +
        '<th>下单时间</th>' +
        '<th>支付时间</th>' +
        '<th>报名审核通过时间</th>' +
        '<th>金额小计</th>' +
        '<th>券优惠</th>' +
        '<th>实付金额</th>' +
        '<th>支付积分</th>' +
        '<th>支付方式</th>' +
        '<th>支付渠道</th>' +
        '<th>交易状态</th>' +
        '<th>报名状态</th>' +
        '<th>发券状态</th>' +
        '<th>退款状态</th>' +
        '<th>退款金额</th>' +
        '<th>退还积分</th>' +
        '<th>操作</th>' +
        '</tr>';
}

/**
 * 生成订单表格HTML
 */
function generateOrderTableHTML(data, groupID) {
    var html = '';
    for (var i = 0; i < data.length; i++) {
        var order = data[i];
        var color = getOrderRowColor(order);
        var sessionInfo = getSessionInfo(order.SessionID, order.PSessionList);
        var desensitizationModel = window.__PAGE_DATA__ ? window.__PAGE_DATA__.DesensitizationModel : {};
        
        html += '<tr style="' + color + '">' +
            '<td>' + (order.OrderNo || '') + '</td>' +
            '<td>' + (order.ParentOrderNo || '--') + '</td>' +
            '<td>' + (order.PromotionID || '') + '</td>' +
            '<td>' + (order.PromotionName || '') + '</td>' +
            '<td>' + (order.IsMerchantCreation ? '商户' : '项目') + '</td>' +
            '<td>' + getOrganizerName(order) + '</td>' +
            '<td>' + replaceWithSpecialChars(order.UserName, 1, 0, desensitizationModel.IsSName) + '</td>' +
            '<td>' + replaceWithSpecialChars(order.Mobile, 3, 4, desensitizationModel.IsSMobile) + '</td>' +
            // '<td>' + sessionInfo.name + '</td>' +
            // '<td>' + sessionInfo.time + '</td>' +
            '<td>' + order.SessionName + '</td>' +
            '<td>' + order.SessionStartTime + ' ~ ' + order.SessionEndTime + '</td>' +
            '<td>' + formatDateTime(order.CreateTime) + '</td>' +
            '<td>' + formatDateTime(order.PayTime) + '</td>' +
            '<td>' + formatDateTime(order.SignAuditPassTime) + '</td>' +
            '<td>' + formatAmount(order.Amount) + '</td>' +
            '<td>' + getDiscountAmount(order) + '</td>' +
            '<td>' + getActualPayAmount(order) + '</td>' +
            '<td>' + (order.Bonus || 0) + '</td>' +
            '<td>' + order.PayTypeDesc + '</td>' +
            '<td>' + order.PayChannelDesc + '</td>' +
            '<td>' + getOrderStatusName(order.OrderStatus) + '</td>' +
            '<td>' + getSignStatusName(order.SignStatus) + '</td>' +
            '<td>' + (getCouponStatusName(order.CouponStatus) || '无需发券') + '</td>' +
            '<td>' + getRefundStatusName(order.RefundStatus) + '</td>' +
            '<td>' + getRefundAmount(order) + '</td>' +
            '<td>' + getRefundBonus(order) + '</td>' +
            '<td>' + getOrderActionButtons(order, groupID) + '</td>' +
            '</tr>';
    }
    return html;
}

/**
 * 获取订单行颜色
 */
function getOrderRowColor(order) {
    var color = "";
    //积分扣减异常(粉)
    if (order.verifyStatus == 3) { // VerifyStatus.BounsVerifyFail
        color = "background-color:#f2a0c3!important";
    }
    //券核销异常(蓝)
    if (order.verifyStatus == 4) { // VerifyStatus.CouponVerifyFail
        color = "background-color:#36d5d5!important";
    }
    return color;
}

/**
 * 获取主办方名称
 */
function getOrganizerName(order) {
    if (order.IsMerchantCreation) {
        return order.ShopName || '';
    } else {
        return order.MallName || '--';
    }
}

/**
 * 获取场次信息
 */
function getSessionInfo(sessionID, sessionList) {
    var info = { name: '', time: '' };
    if (sessionList && sessionList.length > 0 && sessionID > 0) {
        var session = sessionList.find(function(x) { return x.ID == sessionID; });
        if (session) {
            info.name = session.Name || '';
            info.time = formatDateTime(session.SessionStartTime) + '~' + formatTime(session.SessionEndTime);
        }
    }
    return info;
}

/**
 * 格式化日期时间
 */
function formatDateTime(dateTime) {
    if (!dateTime) return '';
    var date = new Date(dateTime);
    return date.getFullYear() + '-' + 
           String(date.getMonth() + 1).padStart(2, '0') + '-' + 
           String(date.getDate()).padStart(2, '0') + ' ' +
           String(date.getHours()).padStart(2, '0') + ':' +
           String(date.getMinutes()).padStart(2, '0') + ':' +
           String(date.getSeconds()).padStart(2, '0');
}

/**
 * 格式化时间
 */
function formatTime(dateTime) {
    if (!dateTime) return '';
    var date = new Date(dateTime);
    return String(date.getHours()).padStart(2, '0') + ':' +
           String(date.getMinutes()).padStart(2, '0');
}

/**
 * 格式化金额
 */
function formatAmount(amount) {
    return amount ? parseFloat(amount).toFixed(2) : '0.00';
}

/**
 * 获取优惠金额
 */
function getDiscountAmount(order) {
    if (order.BenefitAmout > 0) {
        var discountAmount = order.Amount - order.ActualPayAmount;
        return formatAmount(discountAmount);
    }
    return '0.00';
}

/**
 * 获取实付金额
 */
function getActualPayAmount(order) {
    if (order.BenefitAmout > 0) {
        return formatAmount(order.ActualPayAmount);
    }
    return formatAmount(order.Amount);
}

/**
 * 获取支付方式描述
 */
function getPayTypeDesc(payType) {
    var payTypeDict = {
        1: '免费',
        2: '线上支付',
        3: '线下支付',
        4: '积分支付'
    };
    return payTypeDict[payType] || '';
}

/**
 * 获取支付渠道描述
 */
function getPayChannelDesc(payChannel) {
    var payChannelDict = {
        1: '微信',
        2: '支付宝',
        3: '其他'
    };
    return payChannelDict[payChannel] || '';
}

/**
 * 获取交易状态描述
 */
function getOrderStatusDesc(orderStatus) {
    var orderStatusDict = {
        0: '未支付',
        1: '已支付',
        2: '支付失败',
        3: '报名审核失败',
        4: '已过期',
        5: '已取消'
    };
    return orderStatusDict[orderStatus] || '';
}

/**
 * 获取报名状态描述
 */
function getSignStatusDesc(signStatus) {
    var signStatusDict = {
        0: '未报名',
        1: '待审核',
        2: '已通过',
        3: '已拒绝'
    };
    return signStatusDict[signStatus] || '';
}

/**
 * 获取发券状态描述
 */
function getCouponStatusDesc(order) {
    if (order.OrderStatus == 0 || order.OrderStatus == 1 || order.OrderStatus == 2 || order.OrderStatus == 4 || order.OrderStatus == 5) {
        if (order.CouponStatus == 0) {
            return '无需发券';
        } else {
            var couponStatusDict = {
                1: '待发券',
                30: '发券中',
                10: '发券成功',
                20: '发券失败',
            };
            return couponStatusDict[order.CouponStatus] || '';
        }
    }
    return '';
}

/**
 * 获取退款状态描述
 */
function getRefundStatusDesc(order) {
    var refundStatusDict = {
        0: '未退款',
        1: '退款中',
        2: '退款审核中',
        3: '已退款'
    };
    return refundStatusDict[order.RefundStatus] || '未退款';
}

/**
 * 获取退款金额
 */
function getRefundAmount(order) {
    if (order.RefundStatus == 3) { // 已退款
        var refundAmount = order.IsUseDiscount ? order.ActualPayAmount : order.Amount;
        return formatAmount(refundAmount);
    }
    return '0.00';
}

/**
 * 获取退还积分
 */
function getRefundBonus(order) {
    if (order.RefundStatus == 3) { // 已退款
        return order.Bonus || 0;
    }
    return 0;
}

/**
 * 获取订单操作按钮
 */
function getOrderActionButtons(order, groupID) {
    var buttons = '';
    
    // 查看日志按钮
    buttons += '<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.showOrderLog(\'' + order.OrderNo + '\');"><i class="icon-edit"></i>查看日志</a>';
    
    // 查看退单按钮（不是免费且交易失败）
    if (order.PayType != 1 && (order.OrderStatus == 3 || order.OrderStatus == 4)) {
        var refundUrl = '/a/hui/Activity/RefundOrderList?orderNo=' + order.OrderNo + '&mallID=' + order.MallID + '&groupID=' + (groupID || '');
        buttons += '<a href="' + refundUrl + '" class="btn default btn-xs purple" target="_blank">查看退单</a>';
    }
    
    // 手动补券和取消订单按钮
    if (order.OrderStatus == 1 && order.CouponStatus == 4) { // 已支付且发券失败
        buttons += '<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.replenishCoupon(\'' + order.ID + '\',' + order.MallID + ')"><i class="icon-edit"></i>手动补券</a>';
        buttons += '<a href="javascript:void(0);" class="btn default btn-xs purple" onclick="List.cancelOrder(\'' + order.ID + '\',' + order.MallID + ')"><i class="icon-edit"></i>取消订单</a>';
    }
    
    return buttons;
}

/**
 * 替换特殊字符（脱敏处理）
 */
function replaceWithSpecialChars(str, startLen, endLen, isReplace) {
    if (!str) return '';
    if (isReplace) {
        var len = str.length;
        var replaceLen = len - startLen - endLen;
        if (replaceLen > 0) {
            return str.substring(0, startLen) + '*'.repeat(replaceLen) + str.substring(len - endLen);
        }
    }
    return str;
}

/**
 * 内联分页渲染函数（当公共工具函数不可用时使用）
 * @param {number} totalCount - 总记录数
 * @param {number} currentPage - 当前页码
 * @param {number} pageSize - 每页记录数
 */
function renderOrderPaginationInline(totalCount, currentPage, pageSize) {
    console.log('totalCount, currentPage, pageSize', totalCount, currentPage, pageSize);
    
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
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="goToOrderPage(1)"') + ' title="转到首页">首页</a></li>';
    html += '<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="goToOrderPage(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>';
    
    // 页码显示
    for (var i = iFirst; i <= iLast; i++) {
        if (i == currentPage) {
            html += '<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>';
        } else {
            html += '<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="goToOrderPage(' + i + ')">' + i + '</a></li>';
        }
    }
    
    // 下一页和尾页
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="goToOrderPage(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>';
    html += '<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="goToOrderPage(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>';
    
    ul.html(html);
}

/**
 * 跳转到指定页面
 */
function goToOrderPage(page) {
    if (window.List && window.List.getList) {
        window.List.getList(page);
    }
}