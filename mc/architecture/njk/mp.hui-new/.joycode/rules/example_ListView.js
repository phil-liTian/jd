/**
 * Order List View Template Renderer
 * 订单列表模板渲染器 - 前后端分离实现
 */

var OrderListView = (function() {
    
    /**
     * 获取订单列表视图HTML
     * @param {Object} data - 订单数据对象
     * @param {Array} data.orderList - 订单列表数据
     * @param {Object} data.pager - 分页信息
     * @param {Object} data.desensitization - 脱敏配置
     * @returns {string} 生成的HTML字符串
     */
    function getOrderListView(data) {
        if (!data || !data.orderList || data.orderList.length === 0) {
            return getEmptyView();
        }
        
        var html = '';
        html += getTableHeader();
        html += getTableBody(data.orderList, data.desensitization);
        html += getTableFooter();
        
        return html;
    }
    
    /**
     * 获取空数据视图
     */
    function getEmptyView() {
        return '<div class="tableinner fixed_table"><table class="table table-striped table-bordered table-hover dataTable">' +
               '<tbody><tr><td colspan="30" style="text-align: center;">暂无数据</td></tr></tbody></table></div>';
    }
    
    /**
     * 获取表格头部
     */
    function getTableHeader() {
        return '<div class="tableinner fixed_table">' +
               '<table class="table table-striped table-bordered table-hover dataTable">' +
               '<thead><tr>' +
               '<th style="text-align: center" width="45px">订单单号</th>' +
               '<th style="text-align: center" width="45px">订单项</th>' +
               '<th style="text-align: center" width="45px">团购类型</th>' +
               '<th style="text-align: center" width="45px">团购ID</th>' +
               '<th style="text-align: center" width="200px">订单名称</th>' +
               '<th style="text-align: center" width="100px">用户名</th>' +
               '<th style="text-align: center" width="100px">用户Id</th>' +
               '<th style="text-align: center" width="100px">手机号</th>' +
               '<th style="text-align: center" width="150px">下单时间</th>' +
               '<th style="text-align: center" width="200px">买家留言</th>' +
               '<th style="text-align: center" width="150px">团购价(元)</th>' +
               '<th style="text-align: center" width="50px">购买数量</th>' +
               '<th style="text-align: center" width="150px">小计</th>' +
               '<th style="text-align: center" width="150px">会员等级优惠(元)</th>' +
               '<th style="text-align: center" width="150px">拼单优惠</th>' +
               '<th style="text-align: center" width="150px">支付积分</th>' +
               '<th style="text-align: center" width="150px">积分抵扣(元)</th>' +
               '<th style="text-align: center" width="150px">实付金额(元)</th>' +
               '<th style="text-align: center" width="150px">支付时间</th>' +
               '<th style="text-align: center" width="150px">支付渠道</th>' +
               '<th style="text-align: center" width="70px">支付状态</th>' +
               '<th style="text-align: center" width="70px">发券状态</th>' +
               '<th style="text-align: center" width="70px">发券数量</th>' +
               '<th style="text-align: center" width="70px">分账状态</th>' +
               '<th style="text-align: center" width="70px">扣积分状态</th>' +
               '<th style="text-align: center" width="70px">拼单状态</th>' +
               '<th style="text-align: center" width="70px">是否有退款</th>' +
               '<th style="text-align: center" width="70px">已退款金额(元)</th>' +
               '<th style="text-align: center" width="70px">已退还积分</th>' +
               '</tr></thead>';
    }
    
    /**
     * 获取表格主体
     */
    function getTableBody(orderList, desensitization) {
        var html = '<tbody>';
        
        for (var i = 0; i < orderList.length; i++) {
            var order = orderList[i];
            html += '<tr>';
            
            // 订单单号
            html += '<td style="text-align: center">' + (order.ID || '') + '</td>';
            
            // 订单项查看按钮
            html += '<td style="text-align: center">' +
                    '<a onclick="List.getCouponsView(\'' + (order.ID || '') + '\',\'\',\',' + (order.GroupStatus || 0) + ')" ' +
                    'class="btn default btn-xs purple"><i class="icon-search"></i>查看全部</a></td>';
            
            // 团购类型
            html += '<td style="text-align: center">' + (order.TuanTypeDesc || '') + '</td>';
            
            // 团购ID
            html += '<td style="text-align: center">' + (order.TuanId || '') + '</td>';
            
            // 订单名称
            html += '<td style="text-align: center">' + (order.TuanName || '') + '</td>';
            
            // 用户名（脱敏）
            html += '<td style="text-align: center">' + desensitizeText(order.NickName, desensitization, 'nickName') + '</td>';
            
            // 用户Id
            html += '<td style="text-align: center">' + (order.UserId || '') + '</td>';
            
            // 手机号（脱敏）
            html += '<td style="text-align: center">' + desensitizeMobile(order.UserMobile, desensitization) + '</td>';
            
            // 下单时间
            html += '<td style="text-align: center">' + formatDateTime(order.CreateTime) + '</td>';
            
            // 买家留言
            html += '<td style="text-align: center" title="' + (order.BuyerMessage || '') + '">' +
                    formatBuyerMessage(order.BuyerMessage) + '</td>';
            
            // 团购价
            html += '<td style="text-align: center">' + (order.TuanPrice || '0') + '</td>';
            
            // 购买数量
            html += '<td style="text-align: center">' + (order.BuyCount || '0') + '</td>';
            
            // 小计
            html += '<td style="text-align: center">' + (order.TotalAmount || '0') + '</td>';
            
            // 会员等级优惠
            html += '<td style="text-align: center">' + (order.MemberLevelDiscount || '0') + '</td>';
            
            // 拼单优惠
            html += '<td style="text-align: center">' + getGroupDiscount(order) + '</td>';
            
            // 支付积分
            html += '<td style="text-align: center">' + (order.UsedScore || '0') + '</td>';
            
            // 积分抵扣
            html += '<td style="text-align: center">' + (order.ScorePrice || '0') + '</td>';
            
            // 实付金额
            html += '<td style="text-align: center">' + (order.PayCash || '0') + '</td>';
            
            // 支付时间
            html += '<td style="text-align: center">' + formatDateTime(order.PayTime) + '</td>';
            
            // 支付渠道
            html += '<td style="text-align: center">' + (order.PayCash > 0 ? (order.ChannelDesc || '--') : '--') + '</td>';
            
            // 支付状态
            html += '<td style="text-align: center">' + (order.OrderStatusDesc || '') + '</td>';
            
            // 发券状态
            html += '<td style="text-align: center">' + (order.SendCouponStatusDesc || '') + '</td>';
            
            // 发券数量
            html += '<td style="text-align: center">' + (order.SendCouponDesc || '') + '</td>';
            
            // 分账状态
            html += '<td style="text-align: center">' + (order.ShareStatusDesc || '') + '</td>';
            
            // 扣积分状态
            html += '<td style="text-align: center">' + (order.ScoreStatusDesc || '') + '</td>';
            
            // 拼单状态
            html += '<td style="text-align: center">' + (order.GroupStatusDesc || '') + '</td>';
            
            // 是否有退款
            html += '<td style="text-align: center">' + getRefundLink(order) + '</td>';
            
            // 已退款金额
            html += '<td style="text-align: center">' + (order.RefundCash || '0') + '</td>';
            
            // 已退还积分
            html += '<td style="text-align: center">' + (order.ReturnScore || '0') + '</td>';
            
            html += '</tr>';
        }
        
        html += '</tbody>';
        return html;
    }
    
    /**
     * 获取表格底部
     */
    function getTableFooter() {
        return '</table></div>';
    }
    
    /**
     * 文本脱敏处理
     */
    function desensitizeText(text, desensitization, type) {
        if (!text) return '';
        
        var config = desensitization || {};
        var shouldDesensitize = false;
        
        if (type === 'nickName') {
            shouldDesensitize = config.IsNickName;
        } else if (type === 'mobile') {
            shouldDesensitize = config.IsSMobile;
        }
        
        if (shouldDesensitize) {
            // 简单的脱敏逻辑，可以根据需要调整
            if (text.length > 2) {
                return text.charAt(0) + '*' + text.charAt(text.length - 1);
            } else if (text.length === 2) {
                return text.charAt(0) + '*';
            } else {
                return '*';
            }
        }
        
        return text;
    }
    
    /**
     * 手机号脱敏处理
     */
    function desensitizeMobile(mobile, desensitization) {
        if (!mobile) return '';
        
        var config = desensitization || {};
        if (config.IsSMobile) {
            // 保留前3位和后4位，中间用*代替
            if (mobile.length >= 7) {
                return mobile.substring(0, 3) + '****' + mobile.substring(mobile.length - 4);
            }
        }
        
        return mobile;
    }
    
    /**
     * 格式化日期时间
     */
    function formatDateTime(dateTime) {
        if (!dateTime || dateTime === '0001-01-01T00:00:00') return '';
        
        // 假设传入的是ISO格式的日期字符串
        var date = new Date(dateTime);
        if (isNaN(date.getTime())) return '';
        
        return date.getFullYear() + '-' + 
               padZero(date.getMonth() + 1) + '-' + 
               padZero(date.getDate()) + ' ' + 
               padZero(date.getHours()) + ':' + 
               padZero(date.getMinutes()) + ':' + 
               padZero(date.getSeconds());
    }
    
    /**
     * 补零函数
     */
    function padZero(num) {
        return num < 10 ? '0' + num : num;
    }
    
    /**
     * 格式化买家留言
     */
    function formatBuyerMessage(message) {
        if (!message) return '-';
        return message.length > 10 ? (message.substring(0, 10) + '...') : message;
    }
    
    /**
     * 获取拼单优惠显示
     */
    function getGroupDiscount(order) {
        var discount = order.GroupDiscount || '0';
        if (order.IsGroupMaster) {
            return discount + '(拼主)';
        }
        return discount;
    }
    
    /**
     * 获取退款链接
     */
    function getRefundLink(order) {
        if (order.RefundDesc === '是') {
            return '<a target="_blank" data-href="/Order/RefundOrderList?orderId=' + 
                   (order.ID || '') + '&mallID=' + (order.MallId || '') + 
                   '" class="btn default btn-xs purple">是</a>';
        }
        return '<span>否</span>';
    }
    const arr = [
                {
                    ID: 'T202403060001',
                    TuanType: 1,
                    TuanTypeDesc: '普通团购',
                    TuanId: '10001',
                    TuanName: '春季特惠团购',
                    NickName: '张三',
                    UserId: 'U12345',
                    UserMobile: '13800138000',
                    CreateTime: '2024-03-06 10:30:00',
                    BuyerMessage: '请尽快发货，谢谢！',
                    TuanPrice: '99.00',
                    BuyCount: '2',
                    TotalAmount: '198.00',
                    MemberLevelDiscount: '10.00',
                    GroupDiscount: '5.00',
                    IsGroupMaster: true,
                    UsedScore: '100',
                    ScorePrice: '1.00',
                    PayCash: '187.00',
                    PayTime: '2024-03-06 10:35:00',
                    ChannelDesc: '微信支付',
                    OrderStatusDesc: '已支付',
                    SendCouponStatusDesc: '已发券',
                    SendCouponDesc: '2/2',
                    ShareStatusDesc: '已分账',
                    ScoreStatusDesc: '已扣减',
                    GroupStatusDesc: '拼单成功',
                    RefundDesc: '否',
                    RefundCash: '0.00',
                    ReturnScore: '0',
                    MallId: '10008'
                }
            ]
    /**
     * 模拟数据生成器（用于测试）
     */
    function generateMockData() {
        return {
            orderList: Array(10).fill().map(() => ({ ...arr[0] }))
        };
    }
    
    // 公共API
    return {
        getOrderListView: getOrderListView,
        generateMockData: generateMockData
    };
})();