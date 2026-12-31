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
import { getReserveOrderDetail } from '../../extra/apis/park/index';
Page(master.build({
    data: {
        scrollHeight: scrollHeight,
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/jywy/reservationDetail',
            _signid: 0,
            _tit: '预约详情',
        },
        status: true,
        showConfirmModal: false,
        headBarHeight: getApp().globalData.statusBarHeight + 44 + 'px',
        orderInfo: {}
    },
    onShow() {
    },
    onLoad: function (option) {
        this.getReserveOrderDetail(option.id);
    },
    getReserveOrderDetail(id) {
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                UID: common.getUid(),
                OrderID: parseInt(id),
            };
            const res = yield getReserveOrderDetail(data);
            this.setData({
                orderInfo: (res === null || res === void 0 ? void 0 : res.d) || {}
            });
        });
    },
    /* 下拉刷新 */
    onRefresh: function () {
        return __awaiter(this, void 0, void 0, function* () {
        });
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
    /**
     * 用户点击右上角分享
     */
}));
