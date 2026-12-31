var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
var util = require('../../utils/util/util.js');
const scrollHeight = getApp().globalData.windowHeight;
import { getCurrentReserveOrder, cancelOrder, getCancelResons, unLock } from '../../extra/apis/park/index';
Page(master.build({
    data: {
        scrollHeight: scrollHeight,
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/jywy/parkingRecord',
            _signid: 0,
            _tit: '预约记录',
        },
        status: true,
        showConfirmModal: false,
        showUnLockFail: false,
        unlockFailMsg: '',
        // 选中的撤销原因
        CancelReason: '',
        showPopupSelect: false,
        CancelReasonList: [],
        currentReserveOrder: null,
        time: 0,
        showReserveTimeType: true,
        showCancelBtn: true,
        timer: null,
    },
    // 选中的撤销原因
    changeSelect(e) {
        this.setData({
            CancelReason: e.detail,
        });
    },
    closePopup() {
        this.setData({
            showPopupSelect: false,
            showConfirmModal: false,
            showUnLockFail: false,
        });
    },
    onShow() {
    },
    onLoad: function () {
        // this.getCancelResons()
        // this.getCurrentReserveOrder()
    },
    getCurrentReserveOrder() {
        var _a, _b;
        return __awaiter(this, void 0, void 0, function* () {
            this.setData({
                currentReserveOrder: null,
            });
            const res = yield getCurrentReserveOrder();
            let time = 0;
            if ((_a = res === null || res === void 0 ? void 0 : res.d) === null || _a === void 0 ? void 0 : _a.reserveInTime) {
                let reserveInTime = res.d.reserveInTime.replace(/(.*)年(.*)月(.*)日(.*)/g, "$1/$2/$3$4:00");
                time = +new Date(reserveInTime) - +new Date();
            }
            this.setData({
                time,
                currentReserveOrder: (res === null || res === void 0 ? void 0 : res.d) || null
            });
            this.setCanCancelTime();
            if (time <= 0) {
                this.setExpiredTime();
            }
            if ((_b = res === null || res === void 0 ? void 0 : res.d) === null || _b === void 0 ? void 0 : _b.isUnLock) {
                this.startTimer();
            }
        });
    },
    setExpiredTime() {
        var _a;
        if ((_a = this.data.currentReserveOrder) === null || _a === void 0 ? void 0 : _a.expiredTime) {
            let expiredTime = this.data.currentReserveOrder.expiredTime.replace(/-/g, "/");
            let time = +new Date(expiredTime) - +new Date();
            this.setData({
                time,
                showReserveTimeType: false,
            });
        }
    },
    countDownStart() {
        this.init();
    },
    setCanCancelTime() {
        var _a;
        if ((_a = this.data.currentReserveOrder) === null || _a === void 0 ? void 0 : _a.canCancelTime) {
            let canCancelTime = this.data.currentReserveOrder.canCancelTime.replace(/-/g, "/");
            this.setData({
                showCancelBtn: +new Date(canCancelTime) - +new Date() > 0,
            });
        }
    },
    getCancelResons() {
        return __awaiter(this, void 0, void 0, function* () {
            this.setData({
                CancelReasonList: [],
            });
            const res = yield getCancelResons();
            if (Array.isArray(res === null || res === void 0 ? void 0 : res.d)) {
                this.setData({
                    CancelReasonList: res.d.map(item => {
                        return {
                            label: item.label,
                            value: item.key,
                        };
                    })
                });
            }
        });
    },
    init() {
        this.getCurrentReserveOrder();
        this.selectComponent('#reservationRecord').getReserveOrderList();
    },
    showUnLockConfirm() {
        this.setData({ showConfirmModal: true });
    },
    unLock() {
        var _a;
        const data = {
            ID: (_a = this.data.currentReserveOrder) === null || _a === void 0 ? void 0 : _a.id
        };
        unLock(data)
            .then(() => {
            common.showToast("已开锁", 'success');
            this.closePopup();
            this.init();
        })
            .catch(err => {
            wx.hideLoading();
            this.setData({
                showUnLockFail: true,
                unlockFailMsg: (err === null || err === void 0 ? void 0 : err.e) || '网络不稳定，请重新点击开锁',
            });
        });
    },
    startTimer() {
        this.data.timer && clearInterval(this.data.timer);
        this.data.timer = setInterval(() => {
            getCurrentReserveOrder(false)
                .catch(() => {
                this.init();
                clearInterval(this.data.timer);
            });
        }, 2000);
    },
    showPopup() {
        this.setData({ showPopupSelect: true });
    },
    cancelOrder() {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            if (!this.data.CancelReason)
                return;
            const data = {
                CancelReason: this.data.CancelReason,
                OrderID: (_a = this.data.currentReserveOrder) === null || _a === void 0 ? void 0 : _a.id
            };
            yield cancelOrder(data);
            common.showToast("取消成功", 'success');
            this.closePopup();
            this.init();
        });
    },
    onUnLoad() {
        // this.data.timer && clearInterval(this.data.timer)
    },
}));
