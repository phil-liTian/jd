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
 * @Date: 2022-02-08 15:02:41
 * @LastEditTime: 2022-02-24 17:16:28
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\order-detail\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { payOfApply, payOrderDetail } from '../../extra/apis/pay/index';
import { getApplyById } from '../../extra/apis/apply/index';
import { getParkConfig, getArrayItem } from '../../extra/extraUtils/extraUtils';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/orderDetail',
            _signid: 0,
            _tit: '订单详情',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        isShowPay: false,
        applyId: null,
        applyInfo: null,
        parkInfos: null,
        type: '',
        carOwnerInfo: null,
        payOrderInfo: null,
    },
    onLoad: function (option) {
        this.setData({
            applyId: option.applyId,
            orderId: option.orderId,
        });
        this.setParkInfo(option);
    },
    onReady: function () { },
    setParkInfo(option) {
        return __awaiter(this, void 0, void 0, function* () {
            const parkConfig = yield getParkConfig();
            this.setData({
                parkInfos: parkConfig.parkInfos || [],
            });
            this.initData(option);
        });
    },
    initData(option) {
        return __awaiter(this, void 0, void 0, function* () {
            this.getApplyById(option.applyId);
            if (option.orderId)
                this.payOrderDetail(option.orderId);
        });
    },
    getApplyById(id) {
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getApplyById({ id: id });
            res.effectiveDate = res.effectiveDate ? res.effectiveDate.split('T')[0].split(' ')[0] : '';
            res.invalidDate = res.invalidDate ? res.invalidDate.split('T')[0].split(' ')[0] : '';
            this.setData({
                type: res.formType ? '新包月' : '续租',
                applyInfo: res,
                carOwnerInfo: res.carOwnerInfo,
                parkName: getArrayItem(this.data.parkInfos, 'parkId', res.parkId, 'parkName')
            });
            if (!this.data.orderId) {
                this.setData({
                    payOrderInfo: res.payOrderInfo,
                });
            }
        });
    },
    payOrderDetail(id) {
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield payOrderDetail({ id: id });
            this.setData({
                payOrderInfo: res,
            });
        });
    },
    closepayToast() {
        this.setData({
            isShowPay: false,
        });
    },
    payOfApply() {
        return __awaiter(this, void 0, void 0, function* () {
            const callbackUrl = `${this.domain}a/custom/${getApp().globalData.mallId}/wyyzc/paymentResult/?applyId={applyId}&orderId={orderId}`;
            const data = {
                userId: common.getUid(),
                callbackUrl,
                id: parseInt(this.data.applyId),
            };
            const res = yield payOfApply(data);
            this.selectComponent('#popPay').accquireOrderInfo(res.payOrderID);
            this.setData({
                isShowPay: true,
            });
        });
    },
    gotoBilling() {
        var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/billingList`;
        common.goRoutePage(url, 'redirectTo');
    },
}));
