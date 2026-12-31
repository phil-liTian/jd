// 组织-部门类型
export const DeptType = Object.freeze({
    DEPT: {
        label: '部门',
        value: '0'
    },
    STORE: {
        label: '经销店',
        value: '1'
    },
  });
export const deptTypeList = Object.entries(DeptType).map(item => item[1]);

// 弹框管理-弹窗类型
export const PopupType = Object.freeze({
    EQUITY: {
        label: '权益类型',
        value: 1
    },
    NOTIFICATION: {
        label: '通知类型',
        value: 2
    },
  });
export const popupTypeList = Object.entries(PopupType).map(item => item[1]);

// 营销活动-活动类型
export const SaleActType = Object.freeze({
    BUYSEND: { // 满1赠1： Buy 1 get 1 free
        label: '满赠活动',
        value: 1
    },
    // 20230615版本才支持秒杀活动
    SECKILL: { // second kill
        label: '秒杀活动',
        value: 2
    },
  });
export const saleActTypeList = Object.entries(SaleActType).map(item => item[1]);

