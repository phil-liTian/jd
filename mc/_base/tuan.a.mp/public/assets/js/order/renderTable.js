/**
 * 订单列表表格渲染函数
 * 处理JSON数据并生成HTML表格
 */

function renderOrderTable(response) {
    if (!response || !response.data) {
        $('#divList').html("暂无数据");
        return;
    }

    var html = [];
    html.push('<div class="tableinner fixed_table">');
    html.push('<table class="table table-striped table-bordered table-hover dataTable">');
    html.push('<thead>');
    html.push('<tr>');
    html.push('<th style="text-align: center" width="45px">订单单号</th>');
    html.push('<th style="text-align: center" width="45px">订单项</th>');
    html.push('<th style="text-align: center" width="45px">团购类型</th>');
    html.push('<th style="text-align: center" width="45px">团购ID</th>');
    html.push('<th style="text-align: center" width="200px">订单名称</th>');
    html.push('<th style="text-align: center" width="100px">用户名</th>');
    html.push('<th style="text-align: center" width="100px">用户Id</th>');
    html.push('<th style="text-align: center" width="100px">手机号</th>');
    html.push('<th style="text-align: center" width="150px">下单时间</th>');
    html.push('<th style="text-align: center" width="200px">买家留言</th>');
    html.push('<th style="text-align: center" width="150px">团购价(元)</th>');
    html.push('<th style="text-align: center" width="50px">购买数量</th>');
    html.push('<th style="text-align: center" width="150px">小计</th>');
    html.push('<th style="text-align: center" width="150px">会员等级优惠(元)</th>');
    html.push('<th style="text-align: center" width="150px">拼单优惠</th>');
    html.push('<th style="text-align: center" width="150px">支付积分</th>');
    html.push('<th style="text-align: center" width="150px">积分抵扣(元)</th>');
    html.push('<th style="text-align: center" width="150px">实付金额(元)</th>');
    html.push('<th style="text-align: center" width="150px">支付时间</th>');
    html.push('<th style="text-align: center" width="150px">支付渠道</th>');
    html.push('<th style="text-align: center" width="70px">支付状态</th>');
    html.push('<th style="text-align: center" width="70px">发券状态</th>');
    html.push('<th style="text-align: center" width="70px">发券数量</th>');
    html.push('<th style="text-align: center" width="70px">分账状态</th>');
    html.push('<th style="text-align: center" width="70px">扣积分状态</th>');
    html.push('<th style="text-align: center" width="70px">拼单状态</th>');
    html.push('<th style="text-align: center" width="70px">是否有退款</th>');
    html.push('<th style="text-align: center" width="70px">已退款金额(元)</th>');
    html.push('<th style="text-align: center" width="70px">已退还积分</th>');
    html.push('</tr>');
    html.push('</thead>');
    html.push('<tbody>');

    if (response.data && response.data.length > 0) {
        for (var i = 0; i < response.data.length; i++) {
            var t = response.data[i];
            html.push('<tr>');
            html.push('<td style="text-align: center">' + (t.id || t.ID || '') + '</td>');
            html.push('<td style="text-align: center"><a onclick="List.getCouponsView(\'' + (t.id || t.ID || '') + '\',\'\',\'\',\'' + (t.groupStatus || t.GroupStatus || 0) + '\')" class="btn default btn-xs purple"><i class="icon-search"></i>查看全部</a></td>');
            html.push('<td style="text-align: center">' + (t.tuanType || t.TuanType || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.tuanId || t.TuanId || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.tuanName || t.TuanName || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.nickName || t.NickName || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.userId || t.UserId || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.userMobile || t.UserMobile || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.createTime || t.CreateTime || '') + '</td>');
            
            // 买家留言处理
            var buyerMessage = t.buyerMessage || t.BuyerMessage || '';
            html.push('<td style="text-align: center" title="' + buyerMessage + '">');
            if (!buyerMessage) {
                html.push('<text>-</text>');
            } else {
                if (buyerMessage.length > 10) {
                    html.push('<text>' + buyerMessage.substring(0, 10) + '...</text>');
                } else {
                    html.push('<text>' + buyerMessage + '</text>');
                }
            }
            html.push('</td>');
            
            html.push('<td style="text-align: center">' + (t.tuanPrice || t.TuanPrice || 0) + '</td>');
            html.push('<td style="text-align: center">' + (t.buyCount || t.BuyCount || 0) + '</td>');
            html.push('<td style="text-align: center">' + (t.totalAmount || t.TotalAmount || 0) + '</td>');
            html.push('<td style="text-align: center">' + (t.memberLevelDiscount || t.MemberLevelDiscount || 0) + '</td>');
            
            // 拼单优惠
            var isGroupMaster = t.isGroupMaster || t.IsGroupMaster || false;
            var groupDiscount = t.groupDiscount || t.GroupDiscount || '';
            if (isGroupMaster) {
                html.push('<td style="text-align: center">' + groupDiscount + '(拼主)</td>');
            } else {
                html.push('<td style="text-align: center">' + groupDiscount + '</td>');
            }
            
            html.push('<td style="text-align: center">' + (t.usedScore || t.UsedScore || 0) + '</td>');
            html.push('<td style="text-align: center">' + (t.scorePrice || t.ScorePrice || 0) + '</td>');
            html.push('<td style="text-align: center">' + (t.payCash || t.PayCash || 0) + '</td>');
            
            // 支付时间
            var payTime = t.payTime || t.PayTime || '';
            if (payTime && payTime !== '0001-01-01T00:00:00' && payTime !== '1900-01-01T00:00:00') {
                html.push('<td style="text-align: center">' + payTime + '</td>');
            } else {
                html.push('<td style="text-align: center"></td>');
            }
            
            // 支付渠道
            var payCash = t.payCash || t.PayCash || 0;
            var channelDesc = t.channelDesc || t.ChannelDesc || '--';
            html.push('<td style="text-align: center">' + (payCash > 0 ? channelDesc : '--') + '</td>');
            
            html.push('<td style="text-align: center">' + (t.orderStatusDesc || t.OrderStatusDesc || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.sendCouponStatusDesc || t.SendCouponStatusDesc || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.sendCouponDesc || t.SendCouponDesc || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.shareStatusDesc || t.ShareStatusDesc || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.scoreStatusDesc || t.ScoreStatusDesc || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.groupStatusDesc || t.GroupStatusDesc || '') + '</td>');
            
            // 是否有退款
            var refundDesc = t.refundDesc || t.RefundDesc || '否';
            var orderId = t.id || t.ID || '';
            if (refundDesc === '是') {
                html.push('<td style="text-align: center"><a target="_blank" data-href="/a/tuan/Order/RefundOrderList?orderId=' + orderId + '&mallID=' + (response.mallID || response.MallID || 0) + '" class="btn default btn-xs purple">是</a></td>');
            } else {
                html.push('<td style="text-align: center"><span>否</span></td>');
            }
            
            html.push('<td style="text-align: center">' + (t.refundCash || t.RefundCash || 0) + '</td>');
            html.push('<td style="text-align: center">' + (t.returnScore || t.ReturnScore || 0) + '</td>');
            html.push('</tr>');
        }
    } else {
        html.push('<tr><td colspan="29" style="text-align: center;">暂无数据</td></tr>');
    }
    
    html.push('</tbody>');
    html.push('</table>');
    html.push('</div>');
    
    // 渲染分页
    if (response.totalCount && response.pageIndex && response.pageSize) {
        var paginationHtml = _renderPagination(response.totalCount, response.pageIndex, response.pageSize, 'List.getList');
        html.push(paginationHtml);
    }
    
    $('#divList').html(html.join(''));
}

/**
 * 分页渲染函数
 * @param {number} totalCount - 总记录数
 * @param {number} currentPage - 当前页码
 * @param {number} pageSize - 每页记录数
 * @param {string} jsFunc - 跳转页面函数名
 */
function _renderPagination(totalCount, currentPage, pageSize, jsFunc) {
    var totalPages = Math.ceil(totalCount / pageSize);
    var html = [];
    
    html.push('<div class="row"><div class="col-md-5"><div class="dataTables_info" id="dataTables_info">共' + totalCount + '条数据，共' + totalPages + '页</div></div>');
    html.push('<div class="col-md-7"><div class="dataTables_paginate paging_bootstrap"><ul class="pagination">');
    
    var isFirst = currentPage <= 1;
    var isLast = currentPage >= totalPages;
    
    // 首页和上一页
    html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="' + jsFunc + '(1)"') + ' title="转到首页">首页</a></li>');
    html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="' + jsFunc + '(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>');
    
    // 计算分页范围
    var iFirst = currentPage - 2;
    var iLast = currentPage + 2;
    if (iFirst < 1) { iFirst = 1; }
    if (currentPage < 3) { iLast = 5; }
    if (iLast > totalPages) { iLast = totalPages; }
    
    // 页码显示
    for (var i = iFirst; i <= iLast; i++) {
        if (i === currentPage) {
            html.push('<li class="active" title="第' + i + '页"><a href="####">' + i + '</a></li>');
        } else {
            html.push('<li><a title="转到第' + i + '页" href="javascript:void(0);" onclick="' + jsFunc + '(' + i + ')">' + i + '</a></li>');
        }
    }
    
    // 下一页和尾页
    html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="' + jsFunc + '(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>');
    html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="' + jsFunc + '(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>');
    
    html.push('</ul></div></div></div>');
    
    // return html.join('');
    $('#pageContainer').html(html.join(''));
}

/**
 * 券信息表格渲染函数
 * 处理券信息JSON数据
 */
function renderCouponTable(response) {
    if (!response || !response.coupons) {
        $("#div1List").html("暂无数据");
        return;
    }
    
    var html = [];
    html.push('<div class="tableinner" style="overflow-y:auto">');
    html.push('<input type="hidden" value="' + (response.currentOrderItemID || '') + '" id="orderItemId" />');
    html.push('<input type="hidden" value="' + (response.refundAble ? 'true' : 'false') + '" id="refundAble" />');
    html.push('<input type="hidden" id="orderAmount" value="' + (response.orderAmount || '') + '" />');
    html.push('<input type="hidden" id="refundStatus" value="' + (response.reundStatus || '') + '" />');
    html.push('<input type="hidden" value="' + (response.isCanReDelivery ? 'true' : 'false') + '" id="isCanReDelivery" />');
    
    // 订单项标签页
    if (response.orderItemList && response.orderItemList.length > 0) {
        html.push('<div>');
        html.push('<ul class="nav">');
        for (var i = 0; i < response.orderItemList.length; i++) {
            var oi = response.orderItemList[i];
            var isActive = (oi.ID == response.currentOrderItemID) ? 'active' : '';
            var orderItemId = oi.ID == response.currentOrderItemID ? oi.ID : oi.ID.replace(oi.OrderId, '');
            var hasFailed = (oi.OrderStatus == 4) ? '<span style="color:red;font-size:larger;font-weight:bold;">!</span>' : ''; // DeliveryFailed = 4
            
            html.push('<li class="' + isActive + '" style="min-height:45px;">');
            html.push('<a onclick="List.getCouponsView(\'' + oi.OrderId + '\', \'' + oi.ID + '\', \'\')" style="cursor: pointer;">');
            html.push('订单项：' + orderItemId + hasFailed);
            html.push('</a>');
            html.push('</li>');
        }
        html.push('</ul>');
        html.push('</div>');
    }
    
    html.push('<table class="table table-striped table-bordered table-hover">');
    html.push('<thead>');
    html.push('<tr>');
    html.push('<th style="text-align: center" width="45px">券类型</th>');
    html.push('<th style="text-align: center" width="200px">券名称</th>');
    html.push('<th style="text-align: center" width="200px">券模板编号</th>');
    html.push('<th style="text-align: center" width="50px">状态</th>');
    html.push('<th style="text-align: center" width="50px">发券状态</th>');
    html.push('<th style="text-align: center" width="50px">操作</th>');
    html.push('</tr>');
    html.push('</thead>');
    html.push('<tbody>');
    
    if (response.coupons && response.coupons.length > 0) {
        for (var i = 0; i < response.coupons.length; i++) {
            var t = response.coupons[i];
            var extended = t.extended || t.Extended || {};
            
            html.push('<tr>');
            html.push('<td style="text-align: center">' + (extended.couponType || extended.CouponType || '') + '</td>');
            html.push('<td style="text-align: center">' + (t.couponName || t.CouponName || '') + '</td>');
            
            // 券模板编号（带链接）
            var couponRuleNo = extended.couponRuleNo || extended.CouponRuleNo || '';
            var couponListMpUrl = extended.couponListMpUrl || extended.CouponListMpUrl || '';
            if (couponRuleNo && couponListMpUrl) {
                html.push('<td style="text-align: center"><a class="btn default btn-xs purple" target="_blank" href="' + couponListMpUrl + '">' + couponRuleNo + '</a></td>');
            } else {
                html.push('<td style="text-align: center">' + couponRuleNo + '</td>');
            }
            
            html.push('<td style="text-align: center">' + (extended.couponStatus || extended.CouponStatus || '') + '</td>');
            
            // 发券状态
            var deliveryCouponStatus = extended.deliveryCouponStatus || extended.DeliveryCouponStatus || '';
            var deliveryCouponState = extended.deliveryCouponState || extended.DeliveryCouponState || 0;
            if (deliveryCouponState == 4) { // DeliveryFailed = 4
                html.push('<td style="text-align: center"><span style="color:red;">' + deliveryCouponStatus + '</span></td>');
            } else {
                html.push('<td style="text-align: center">' + deliveryCouponStatus + '</td>');
            }
            
            // 操作按钮
            var couponDetailMpUrl = extended.couponDetailMpUrl || extended.CouponDetailMpUrl || '';
            if (couponDetailMpUrl) {
                html.push('<td style="text-align: center"><a class="btn default btn-xs purple" target="_blank" href="' + couponDetailMpUrl + '">券明细</a></td>');
            } else {
                html.push('<td style="text-align: center">无</td>');
            }
            
            html.push('</tr>');
        }
    } else {
        var groupStr = response.groupCouponTxt || '';
        if (!groupStr) {
            html.push('<tr><td colspan="6" style="text-align: center;" id="couponTxt">暂无数据</td></tr>');
        } else {
            html.push('<tr><td colspan="6" style="text-align: center;" id="couponTxt">' + groupStr + '</td></tr>');
        }
    }
    
    html.push('</tbody>');
    html.push('</table>');
    html.push('</div>');
    
    // 添加标签页宽度计算脚本
    html.push('<script type="text/javascript">');
    html.push('$(function () {');
    html.push('    var w = 0; $(\'.nav.nav-tabs li\').each(function () { w += $(this).width() + 2; });');
    html.push('    if (w < 510) {');
    html.push('        w = 510;');
    html.push('    }');
    html.push('    $(\'.nav.nav-tabs\').width(w);');
    html.push('})');
    html.push('</script>');
    
    $("#div1List").html(html.join(''));
}

// 将函数挂载到全局window对象
window.renderOrderTable = renderOrderTable;
window.renderCouponTable = renderCouponTable;