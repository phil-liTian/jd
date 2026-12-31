import { MockMethod } from 'vite-plugin-mock';

// 数据类型定义
interface RefundOrderItem {
    id: number;
    orderNo: string;
    refundOrderNo: string;
    promotionID: number;
    promotionName: string;
    isMerchantCreation: boolean;
    shopName: string;
    mallName: string;
    userName: string;
    mobile: string;
    sessionID: number;
    refundTime: string;
    refundAuditPassTime: string | null;
    amount: number;
    bonus: number;
    payType: number;
    refundOrderStatus: number;
    desc: string;
    reason: string;
    orderID: number;
    mallID: number;
    isRepeat: boolean;
}

interface SessionItem {
    id: number;
    sessionStartTime: string;
    sessionEndTime: string;
}

interface LogItem {
    id: number;
    refundOrderNo: string;
    action: string;
    createTime: string;
    operator: string;
    remark: string;
}

// 退单状态字典
const PromotionRefundOrderStatusDict = {
    1: '退款申请中',
    2: '退款审核中', 
    5: '退款审核驳回',
    10: '退款中',
    15: '退款失败',
    20: '退款成功',
    25: '退款审核通过',
    30: '退单失败'
};

// 支付类型字典
const PromotionPayTypeDict = {
    1: '微信支付',
    2: '支付宝',
    3: '积分支付',
    4: '混合支付'
};

// 支付状态
const PromotionPayState = {
    1: '支付成功',
    2: '支付失败',
    3: '退款中',
    4: '退款成功',
    5: '退款失败'
};

// 积分状态
const PromotionBonusStatus = {
    1: '未返还',
    2: '返还成功',
    3: '返还失败'
};

// 生成模拟退单数据
const generateRefundOrderData = (pageIndex: number, pageSize: number) => {
    const data: RefundOrderItem[] = [];
    const totalCount = 156; // 模拟总记录数
    
    const startIndex = (pageIndex - 1) * pageSize;
    const endIndex = Math.min(startIndex + pageSize, totalCount);
    
    for (let i = startIndex; i < endIndex; i++) {
        const orderNo = `ORD${String(i + 1).padStart(8, '0')}`;
        const refundOrderNo = `REF${String(i + 1).padStart(8, '0')}`;
        const promotionID = 1000 + i;
        const isMerchantCreation = Math.random() > 0.5;
        
        data.push({
            id: i + 1,
            orderNo: orderNo,
            refundOrderNo: refundOrderNo,
            promotionID: promotionID,
            promotionName: `春季活动${promotionID}`,
            isMerchantCreation: isMerchantCreation,
            shopName: isMerchantCreation ? `商户${i + 1}` : '',
            mallName: isMerchantCreation ? '' : `项目${i + 1}`,
            userName: `用户${i + 1}`,
            mobile: `138${String(Math.floor(Math.random() * 100000000)).padStart(8, '0')}`,
            sessionID: 100 + i,
            refundTime: new Date(2024, 2, Math.floor(Math.random() * 28) + 1, Math.floor(Math.random() * 24), Math.floor(Math.random() * 60)).toISOString(),
            refundAuditPassTime: Math.random() > 0.3 ? new Date(2024, 2, Math.floor(Math.random() * 28) + 1, Math.floor(Math.random() * 24), Math.floor(Math.random() * 60)).toISOString() : null,
            amount: Math.floor(Math.random() * 1000) + 10,
            bonus: Math.floor(Math.random() * 500) + 10,
            payType: [1, 2, 3, 4][Math.floor(Math.random() * 4)],
            refundOrderStatus: [1, 2, 5, 10, 15, 20, 25, 30][Math.floor(Math.random() * 8)],
            desc: Math.random() > 0.7 ? '用户申请退款' : '',
            reason: Math.random() > 0.5 ? '个人原因' : '活动取消',
            orderID: 2000 + i,
            mallID: 1,
            isRepeat: Math.random() > 0.8
        });
    }
    
    return {
        data: data,
        totalCount: totalCount,
        page: pageIndex,
        pageSize: pageSize
    };
};

// 生成场次数据
const generateSessionData = () => {
    const sessions: SessionItem[] = [];
    for (let i = 0; i < 20; i++) {
        sessions.push({
            id: 100 + i,
            sessionStartTime: new Date(2024, 2, Math.floor(Math.random() * 28) + 1, Math.floor(Math.random() * 12) + 9, 0).toISOString(),
            sessionEndTime: new Date(2024, 2, Math.floor(Math.random() * 28) + 1, Math.floor(Math.random() * 6) + 15, 0).toISOString()
        });
    }
    return sessions;
};

// 生成日志数据
const generateLogData = (refundOrderNo: string) => {
    const logs: LogItem[] = [];
    for (let i = 0; i < 5; i++) {
        logs.push({
            id: i + 1,
            refundOrderNo: refundOrderNo,
            action: ['提交退款申请', '审核通过', '退款处理中', '退款成功'][Math.floor(Math.random() * 4)],
            createTime: new Date(2024, 2, Math.floor(Math.random() * 28) + 1, Math.floor(Math.random() * 24), Math.floor(Math.random() * 60)).toISOString(),
            operator: `操作员${i + 1}`,
            remark: `备注信息${i + 1}`
        });
    }
    return logs;
};

// 生成操作结果
const generateOperationResult = () => {
    const success = Math.random() > 0.2; // 80%成功率
    return {
        code: 0,
        message: success ? '操作成功' : '操作失败',
        success: success,
        d: {
            mess: success ? '操作成功' : '操作失败，请重试'
        }
    };
};

export default [
    {
        url: '/a/hui/Activity/RefundOrderListView',
        method: 'post',
        response: ({ body }) => {
            const { pageIndex = 1, pageSize = 20 } = body;
            
            const result = generateRefundOrderData(pageIndex, pageSize);
            const sessionList = generateSessionData();
            
            return {
                code: 0,
                message: 'success',
                success: true,
                d: {
                    data: result.data,
                    totalCount: result.totalCount,
                    page: result.page,
                    pageSize: result.pageSize,
                    sessionList: sessionList
                }
            };
        }
    },
    {
        url: '/a/hui/Activity/RefundOrderLogListView',
        method: 'post',
        response: ({ body }) => {
            const { refundOrderNo } = body;
            
            const logs = generateLogData(refundOrderNo);
            
            return {
                code: 0,
                message: 'success',
                success: true,
                d: {
                    data: logs,
                    totalCount: logs.length,
                    page: 1,
                    pageSize: logs.length
                }
            };
        }
    },
    {
        url: '/a/hui/Activity/RetreatGoods',
        method: 'post',
        response: ({ body }) => {
            return generateOperationResult();
        }
    }
] as MockMethod[];