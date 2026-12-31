import request from '@/utils/request'

// 分页查询主订单列表
export function getPagerList(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/getPagerList',
        data,
    })
}
// 分页查询主订单列表(Mall)
export function getPagerListMall(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/mall/getPagerList',
        data,
    })
}
// 订单交易确认 - 取消交易和确认收款都是这个接口，传参不同
export function orderPayConfirm(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/payConfirm',
        data,
    })
}
// 删除订单
export function orderDelete(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/delete',
        data,
    })
}
// 查询主订单详情信息
export function orderGet(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/get',
        data,
    })
}

// 保存订单
export function orderSave(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/save',
        data,
    })
}

// 补录合同
export function orderReplenish(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/replenish',
        data,
    })
}


// 主订单审核
export function approve(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/approve',
        data,
    })
}

// 合同补录审核
export function apContract(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/apContract',
        data,
    })
}

// 分页查询子订单列表
export function getItemPagerList(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/item/getPagerList',
        data,
    })
}
// 分页查询子订单列表MAll
export function getItemPagerListMall(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/item/mall/getPagerList',
        data,
    })
}

// 子订单款项拨出
export function orderItemOut(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/item/out',
        data,
    })
}

// 子订单款项拨出记录查询
export function orderItemOutlog(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargeorder/item/outlog',
        data,
    })
}

// 校验产品使用欠费情况
export function chargeCheck(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/check',
        data,
    })
}

// 分页查询充值维保列表
export function getMaintPagerList(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/getPagerList',
        data,
    })
}
// 分页查询充值维保列表Mall
export function getMaintPagerListMall(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/mall/getPagerList',
        data,
    })
}
// 调整预警额度
export function maintUpdateAlert(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/updateAlert',
        data,
    })
}
// 调整信用额度
export function maintUpdateCredit(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/updateCredit',
        data,
    })
}
// 维保禁用
export function maintDisable(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/disable',
        data,
    })
}
// 维保启用
export function maintEnable(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/chargemaint/enable',
        data,
    })
}
//资金变更流水分页查询
export function feeGetPagerList(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/charge/fee/getPagerList',
        data,
    })
}
//资金变更流水分页查询Mall
export function feeGetPagerListMall(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/charge/fee/mall/getPagerList',
        data,
    })
}
//调用计费流水单分页查询
export function invokePagerList(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/charge/invoke/getPagerList',
        data,
    })
}
//调用计费流水单分页查询Mall
export function invokePagerListMall(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/charge/invoke/mall/getPagerList',
        data,
    })
}
//调用计费流水单查看抵扣明细
export function invokeDetail(data: any): Promise<unknown> {
    return request({
        url: '/api/pms/charge/invoke/detail',
        data,
    })
}