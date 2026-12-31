/**
 * 退款订单列表表格渲染函数
 * 用于处理JSON数据并生成HTML表格
 */
function renderRefundOrderTable(response) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        $('#divList').html(response);
        return;
    }
    
    // 如果返回的是JSON数据，生成HTML表格
    if (response && response.d && response.d.data) {
        var data = response.d.data;
        var html = [];
        
        html.push('<div class="tableinner fixed_table">');
        html.push('<table class="table table-striped table-bordered table-hover dataTable">');
        html.push('<thead>');
        html.push('<tr>');
        html.push('<th><input type="checkbox" id="selectAll" /></th>');
        html.push('<th style="text-align: center" width="45px">订单单号</th>');
        html.push('<th style="text-align: center" width="45px">退款单号</th>');
        html.push('<th style="text-align: center" width="45px">退款内容</th>');
        html.push('<th style="text-align: center" width="45px">团购类型</th>');
        html.push('<th style="text-align: center" width="45px">团购ID</th>');
        html.push('<th style="text-align: center" width="200px">订单名称</th>');
        html.push('<th style="text-align: center" width="100px">用户名</th>');
        html.push('<th style="text-align: center" width="100px">手机号</th>');
        html.push('<th style="text-align: center" width="150px">申请时间</th>');
        html.push('<th style="text-align: center" width="150px">退款金额(元)</th>');
        html.push('<th style="text-align: center" width="150px">退还积分</th>');
        html.push('<th style="text-align: center" width="150px">退款时间</th>');
        html.push('<th style="text-align: center" width="150px">支付渠道</th>');
        html.push('<th style="text-align: center" width="170px">退款原因</th>');
        html.push('<th style="text-align: center" width="70px">状态</th>');
        html.push('<th style="text-align: center" width="70px">审批人账号</th>');
        html.push('<th style="text-align: center">操作</th>');
        html.push('</tr>');
        html.push('</thead>');
        html.push('<tbody>');
        
        if (data && data.length > 0) {
            for (var i = 0; i < data.length; i++) {
                var t = data[i];
                var statusCss = getStatusCss(t.RefundStatus);
                var RefundStatusDesc = getRefundStatusDesc(t.RefundStatus);
                
                
                html.push('<tr>');
                html.push('<td class="text-align: center">');
                if (t.RefundStatus == 10) { // 退款审核中
                    html.push('<input type="checkbox" name="refund" data-id="' + t.ID + '" />');
                }
                html.push('</td>');
                html.push('<td style="text-align: center">' + t.OrderId + '</td>');
                html.push('<td style="text-align: center">' + t.ID + '</td>');
                html.push('<td style="text-align: center">');
                html.push('<a onclick="List.getCouponsView(\'' + t.OrderId + '\',\'\',\'' + t.ID + '\')" class="btn default btn-xs purple"><i class="icon-search"></i>查看全部</a>');
                html.push('</td>');
                html.push('<td style="text-align: center">' + getTuanTypeDesc(t.TuanType) + '</td>');
                html.push('<td style="text-align: center">' + t.TuanId + '</td>');
                html.push('<td style="text-align: center">' + t.TuanName + '</td>');
                html.push('<td style="text-align: center">' + t.NickName + '</td>');
                html.push('<td style="text-align: center">' + t.UserMobile + '</td>');
                html.push('<td style="text-align: center">' + t.ApplyTime + '</td>');
                html.push('<td style="text-align: center">' + t.Cash + '</td>');
                html.push('<td style="text-align: center">' + t.Score + '</td>');
                html.push('<td style="text-align: center">' + (t.RefundTime || '') + '</td>');
                html.push('<td style="text-align: center">');
                if (t.Cash > 0) {
                    html.push(t.ChannelDesc);
                } else {
                    html.push('--');
                }
                html.push('</td>');
                html.push('<td style="text-align: center" title="' + t.RefundReason + '">');
                if (t.RefundReason.length > 30) {
                    html.push(t.RefundReason.substring(0, 28));
                } else {
                    html.push(t.RefundReason);
                }
                html.push('</td>');

                html.push('<td style="text-align: center;">');
                if (t.Score > 0) {
                    if (t.RefundStatus == 40 || (t.RefundStatus == 60 && t.ScoreRefundStatus != 110)) {
                        html.push('<div style="text-align:left;display: flex;align-items: center;font-size:12px;">');
                        html.push('积分:' + t.ScoreRefundStatusDesc);
                        if (t.ScoreRefundStatus == 120) { // 积分退还失败
                            html.push('<a onclick="List.reTryReturnScore(\'' + t.ID + '\')" class="btn default btn-xs purple">重试</a>');
                        }
                        html.push('</div>');
                        html.push('<div style="text-align:left;font-size:12px;">金额:' + RefundStatusDesc + '</div>');
                    } else {
                        html.push(RefundStatusDesc);
                    }
                } else {
                    html.push(RefundStatusDesc);
                }
                html.push('</td>');
                html.push('<td style="text-align: center">' + (t.AuditUser || '') + '</td>');
                html.push('<td style="text-align: center">');
                
                // 检查权限
                // if (window.hasRefundOrderEditPermission) {
                    if (t.RefundStatus == 10) { // 退款审核中
                        if (t.RefundFlow == 1) { // PayCenter
                            html.push('<a onclick="List.doRefundAudit(\'' + t.ID + '\',\'40\')" class="btn default btn-xs purple"><i class="icon-ok"></i>同意退款</a>');
                        } else if (t.RefundFlow == 3) { // FullScore
                            html.push('<a onclick="List.doRefundAudit(\'' + t.ID + '\',\'40\')" class="btn default btn-xs purple"><i class="icon-ok"></i>同意退款</a>');
                        } else {
                            html.push('<a onclick="List.doRefundAudit(\'' + t.ID + '\',\'60\')" class="btn default btn-xs purple"><i class="icon-ok"></i>已退款</a>');
                        }
                        html.push('<a onclick="List.doRefundAudit(\'' + t.ID + '\',\'30\')" class="btn default btn-xs purple"><i class="icon-undo"></i>驳回</a>');
                    } else if (t.RefundStatus == 40) { // 退款审核成功
                        html.push('<a onclick="List.doSignReturnResult(\'' + t.ID + '\')" class="btn default btn-xs purple">标记</a>');
                        html.push('<a href="' + window.siteDomainPayCenter + 'RefundOrder/List/?MallId=' + t.MallId + '&groupID=3&orderno=' + t.OrderId + '" class="btn default btn-xs purple" target="_blank">处理</a>');
                    } else if (t.RefundStatus == 60 && t.Score > 0 && t.ScoreRefundStatus != 110) {
                        html.push('<a onclick="List.doSignReturnResult(\'' + t.ID + '\')" class="btn default btn-xs purple">标记</a>');
                        html.push('<a href="' + window.siteDomainPayCenter + 'RefundOrder/List/?MallId=' + t.MallId + '&groupID=3&orderno=' + t.OrderId + '" class="btn default btn-xs purple" target="_blank">处理</a>');
                    } else {
                        html.push('<span style="color: gray">无</span>');
                    }
                // } else {
                //     html.push('<span style="color: gray">无</span>');
                // }
                html.push('</td>');
                html.push('</tr>');
            }
        } else {
            html.push('<tr><td colspan="18" style="text-align: center;">暂无数据</td></tr>');
        }
        
        html.push('</tbody>');
        html.push('</table>');
        html.push('</div>');
        
        // 渲染分页
        if (response.d && response.d.totalCount > 0) {
            html.push(renderPagination(response.d.totalCount, response.d.pageIndex, response.d.pageSize));
        }
        
        $('#divList').html(html.join(''));
        
        // 绑定事件
        bindTableEvents();
    } else {
        // 默认情况
        $('#divList').html('<div class="tableinner fixed_table"><table class="table"><tbody><tr><td colspan="18" style="text-align: center;">暂无数据</td></tr></tbody></table></div>');
    }
}

/**
 * 获取状态CSS类名
 */
function getStatusCss(status) {
    switch (status) {
        case 10: return 'label-warning'; // 退款审核中
        case 20: return 'label-default'; // 取消退款
        case 30: return 'label-danger'; // 退款审核失败
        case 40: return 'label-info'; // 退款审核成功
        case 50: return 'label-primary'; // 等待退款
        case 60: return 'label-success'; // 退款成功
        case 70: return 'label-danger'; // 退款失败
        case 80: return 'label-default'; // 手动退款
        default: return 'label-default';
    }
}

/**
 * 获取退款状态描述
 */
function getRefundStatusDesc(status) {
    switch (status) {
        case 10: return '退款审核中';
        case 20: return '取消退款';
        case 30: return '退款审核失败';
        case 40: return '退款审核成功';
        case 50: return '等待退款';
        case 60: return '退款成功';
        case 70: return '退款失败';
        case 80: return '手动退款';
        case '0-130': return '积分退还中';
        case '0-140': return '积分退还成功';
        case '0-150': return '积分退还失败';
        default: return '未知状态';
    }
}

/**
 * 获取团购类型描述
 */
function getTuanTypeDesc(type) {
    switch (type) {
        case 1: return '普通团购';
        case 2: return '拼团';
        case 3: return '秒杀';
        case 4: return '优惠券';
        default: return '未知类型';
    }
}

/**
 * 渲染分页控件
 */
function renderPagination(totalCount, currentPage, pageSize) {
    var totalPages = Math.ceil(totalCount / pageSize);
    
    if (totalPages < 1) return '';
    
    var html = [];
    html.push('<div class="row"><div class="col-md-5"><div class="dataTables_info" id="dataTables_info">');
    html.push('共' + totalCount + '条数据，共' + totalPages + '页');
    html.push('</div></div><div class="col-md-7"><div class="dataTables_paginate paging_bootstrap">');
    html.push('<ul class="pagination">');
    
    // 首页和上一页
    var isFirst = currentPage <= 1;
    html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '>');
    if (!isFirst) {
        html.push('<a href="javascript:void(0);" onclick="goToPage(1)">首页</a>');
    } else {
        html.push('<a href="javascript:void(0);">首页</a>');
    }
    html.push('</li>');
    
    html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '>');
    if (!isFirst) {
        html.push('<a href="javascript:void(0);" onclick="goToPage(' + (currentPage - 1) + ')">«</a>');
    } else {
        html.push('<a href="javascript:void(0);">«</a>');
    }
    html.push('</li>');
    
    // 页码显示
    var iFirst = Math.max(1, currentPage - 2);
    var iLast = Math.min(totalPages, currentPage + 2);
    if (currentPage < 3) iLast = Math.min(5, totalPages);
    if (currentPage > totalPages - 2) iFirst = Math.max(1, totalPages - 4);
    
    for (var i = iFirst; i <= iLast; i++) {
        if (i === currentPage) {
            html.push('<li class="active"><a href="javascript:void(0);">' + i + '</a></li>');
        } else {
            html.push('<li><a href="javascript:void(0);" onclick="goToPage(' + i + ')">' + i + '</a></li>');
        }
    }
    
    // 下一页和尾页
    var isLast = currentPage >= totalPages;
    html.push('<li ' + (isLast ? 'class="disabled"' : '') + '>');
    if (!isLast) {
        html.push('<a href="javascript:void(0);" onclick="goToPage(' + (currentPage + 1) + ')">»</a>');
    } else {
        html.push('<a href="javascript:void(0);">»</a>');
    }
    html.push('</li>');
    
    html.push('<li ' + (isLast ? 'class="disabled"' : '') + '>');
    if (!isLast) {
        html.push('<a href="javascript:void(0);" onclick="goToPage(' + totalPages + ')">尾页</a>');
    } else {
        html.push('<a href="javascript:void(0);">尾页</a>');
    }
    html.push('</li>');
    
    html.push('</ul></div></div></div>');
    console.log('html', html);
    
    
    return html.join('');
}

/**
 * 绑定表格事件
 */
function bindTableEvents() {
    // 全选/取消全选
    $('#selectAll').click(function() {
        $('input[name="refund"]').prop('checked', $(this).prop('checked'));
    });
    
    // 单个复选框点击事件
    $('input[name="refund"]').click(function() {
        var allChecked = $('input[name="refund"]:checked').length === $('input[name="refund"]').length;
        $('#selectAll').prop('checked', allChecked);
    });
}

// 将函数挂载到全局window对象
window.renderRefundOrderTable = renderRefundOrderTable;