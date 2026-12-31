var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import common from '../common';
import { getServiceRegisterConfig } from '../../../extra/apis/lost/index';
import { getBroadcastRegistrationRecord, cancelBroadcast } from '../../../extra/apis/broadcast/index';
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        orderId: {
            type: String,
            value: '',
            observer: 'getBroadcastRegistrationRecord'
        },
    },
    lifetimes: {
        detached() { },
        created() {
            this.getServiceRegisterConfig();
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        orderDetail: [
            {
                key: '订单号',
                value: 'YJHJ202301920999A',
                labelClass: '',
                valueClass: '',
            },
            {
                key: '下单时间',
                value: '2022-02-21 22:09:08',
                labelClass: '',
                valueClass: '',
            },
        ],
        orderInfo: {},
        serviceInfo: {},
        showPopup: false,
        editOrderStatus: null,
        RecruitmentOrderNo: '',
    },
    /**
     * 组件的方法列表
     */
    methods: Object.assign(Object.assign({}, common.methods), { cardClick(e) {
            this.triggerEvent('cardClick');
            this.tapProxy(e);
        },
        getBroadcastRegistrationRecord(id) {
            return __awaiter(this, void 0, void 0, function* () {
                const data = {
                    ID: id
                };
                const res = yield getBroadcastRegistrationRecord(data);
                this.setData({
                    orderInfo: (res === null || res === void 0 ? void 0 : res.data) || {}
                });
            });
        },
        getServiceRegisterConfig() {
            return __awaiter(this, void 0, void 0, function* () {
                const res = yield getServiceRegisterConfig({ Type: 3 });
                this.setData({
                    serviceInfo: (res === null || res === void 0 ? void 0 : res.data) || {},
                });
            });
        },
        showPopup() {
            this.setData({
                showPopup: true,
            });
        },
        closePopup() {
            this.setData({
                showPopup: false,
            });
        },
        cancelBroadcast() {
            return __awaiter(this, void 0, void 0, function* () {
                this.closePopup();
                const data = {
                    ID: this.data.orderInfo.ID
                };
                yield cancelBroadcast(data);
                wx.showToast({
                    title: '取消成功',
                    icon: 'success',
                    duration: 1500,
                    success: () => {
                        setTimeout(() => {
                            this.getBroadcastRegistrationRecord(data.ID);
                        }, 1500);
                    }
                });
            });
        } }),
});
