var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
/*
 * @Author: your name
 * @Date: 2022-01-27 15:05:57
 * @LastEditTime: 2022-03-11 18:01:03
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\payment-records\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { payOrderbyApplyId, cancelPay } from '../../extra/apis/pay/index';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/paymentRecords',
            _signid: 0,
            _tit: '支付记录',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        showConfirm: false,
        paymentList: null,
        applyId: null,
    },
    onLoad: function (option) {
        if (option.applyId) {
            this.setData({
                applyId: option.applyId
            });
            this.payOrderbyApplyId();
        }
    },
    onReady: function () {
    },
    /**
     * @description 倒计时结束重置状态
     * @param {*} e
     */
    countDownStart(e) {
        this.payOrderbyApplyId();
    },
    payOrderbyApplyId() {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                userId: common.getUid(),
                id: this.data.applyId,
            };
            const list = yield payOrderbyApplyId(data);
            if (Array.isArray(list)) {
                list.forEach(d => {
                    if ((d.payStatus === 0) && d.createTime) {
                        const time = 900000 - (+new Date() - +new Date(d.createTime.replace(/-/g, '/').replace(/T/g, ' ')));
                        d.remaining = time > 0 ? time : null;
                    }
                });
                this.setData({
                    paymentList: list,
                });
            }
        });
    },
    showCancelConfirm(e) {
        const { applyid } = e.currentTarget.dataset;
        this.setData({
            showConfirm: true,
            cancelId: applyid,
        });
    },
    cancelPay() {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                id: this.data.cancelId,
            };
            this.closeCancelfirm();
            yield cancelPay(data).finally(() => {
                this.setData({
                    cancelId: null,
                });
            });
            wx.showToast({
                title: '取消成功',
                icon: 'success',
                duration: 1500,
            });
            this.payOrderbyApplyId();
        });
    },
    closeCancelfirm() {
        this.setData({
            showConfirm: false,
            cancelId: null,
        });
    },
}));
