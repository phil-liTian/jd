/*
 * @Author: Do not edit
 * @Date: 2022-02-17 11:04:52
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-22 20:49:52
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\component-apply-card\index.ts
 * @Description:
 */
import common from '../common';
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        applyInfo: {
            type: Object,
            value: {},
        },
    },
    lifetimes: {
        detached() { },
    },
    /**
     * 组件的初始数据
     */
    data: {},
    /**
     * 组件的方法列表
     */
    methods: {
        /**
         * @description 倒计时结束重置状态
         */
        countDownStart() {
            this.triggerEvent("countDownStart");
        },
        reshApply(e) {
            const applyId = e.currentTarget.dataset.id;
            var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationMonthly?applyId=${applyId}&type=reshapply`;
            common.goRoutePage(url);
        },
        showCancelConfirm() {
            this.triggerEvent("showCancelConfirm");
        },
        goToDetail(e) {
            const applyId = e.currentTarget.dataset.id;
            var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationDetail?applyId=${applyId}`;
            common.goRoutePage(url);
        },
        goToPay(e) {
            const applyId = e.currentTarget.dataset.id;
            var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/orderDetail?applyId=${applyId}`;
            common.goRoutePage(url);
        },
        goToPaymentRecord(e) {
            const applyId = e.currentTarget.dataset.id;
            var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/paymentRecords?applyId=${applyId}`;
            common.goRoutePage(url);
        },
    },
});
