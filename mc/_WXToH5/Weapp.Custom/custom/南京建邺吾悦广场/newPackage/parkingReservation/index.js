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
const scrollHeight = getApp().globalData.windowHeight;
import { getParkingReserveConfig, confirmReserve } from '../../extra/apis/park/index';
var util = require('../../utils/util/util.js');
Page(master.build({
    data: {
        scrollHeight: scrollHeight,
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/jywy/parkingReservation',
            _signid: 0,
            _tit: '车位预约',
        },
        parkingConfig: {},
        plateList: [],
        reservationInfo: {
            PlateNo: '苏',
            ReserveTime: '',
        },
        reservationStatus: false,
        showConfirmModal: false,
        reservationRecordUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/njjywy/parkingRecord',
        isIphoneX: getApp().globalData.isIphoneX,
        reserveTime: '',
        bannerList: [],
        showError: false,
        errorMsg: '',
        hasCurrentOrder: false,
    },
    onShow() {
        this.selectComponent('#currentOrder').init();
        this.getParkingReserveConfig();
        const historyCardList = JSON.parse(wx.getStorageSync('historyCardList') || '[]');
        if (historyCardList) {
            this.setData({
                plateList: historyCardList.reverse().slice(0, 3)
            });
        }
    },
    onLoad: function () {
    },
    verifyStatus() {
        this.setData({
            reservationStatus: this.data.parkingConfig.remainCount && this.data.reservationInfo.ReserveTime && this.data.reservationInfo.PlateNo.length >= 7
        });
    },
    getParkingReserveConfig() {
        getParkingReserveConfig()
            .then((res) => {
            var _a;
            if (res === null || res === void 0 ? void 0 : res.d) {
                res.d.parkingMap = common.formatImgUrl(res.d.parkingMap);
            }
            this.setData({
                parkingConfig: (res === null || res === void 0 ? void 0 : res.d) || {},
                bannerList: ((_a = res === null || res === void 0 ? void 0 : res.d) === null || _a === void 0 ? void 0 : _a.bannerList) || [],
            });
        })
            .catch(err => {
            console.log(err);
            this.setData({
                showError: true,
                errorMsg: (err === null || err === void 0 ? void 0 : err.e) || '网络异常,请重试',
            });
        });
    },
    back() {
        this.setData({
            showError: false,
            errorMsg: '',
        });
        common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
    },
    showParkingArea() {
        this.setData({
            showConfirmModal: true,
        });
    },
    cancelParkingArea() {
        this.setData({
            showConfirmModal: false,
        });
    },
    /**
   * 设置选取的时间
   */
    setDataTime: function (e) {
        console.log(e);
        this.setData({
            time: e.detail.date
        });
    },
    confirmReserve() {
        if (!this.data.reservationStatus)
            return;
        const data = {
            PlateNo: this.data.reservationInfo.PlateNo,
            ReserveTime: this.data.reserveTime.split(' ')[1] || ''
        };
        wx.showLoading({
            title: '预约中',
            mask: true,
        });
        confirmReserve(data)
            .then((res) => {
            this.setHisPlateNo();
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/njjywy/reservationStatus?reservationInfo=${JSON.stringify((res === null || res === void 0 ? void 0 : res.d) || {})}`;
            common.goRoutePage(url);
        }).finally(() => {
            wx.hideLoading();
        });
    },
    /**
     * @description 设置历史车牌
     */
    setHisPlateNo() {
        const hisList = JSON.parse(wx.getStorageSync('historyCardList') || '[]');
        this.setPlateNo(hisList, this.data.reservationInfo.PlateNo);
    },
    delPlate() {
        this.setData({
            plateList: [],
        });
        wx.removeStorage({
            key: 'historyCardList',
        });
    },
    setPlateNo(origin, plateNo) {
        const value = [...new Set([...origin, plateNo])];
        wx.setStorageSync('historyCardList', JSON.stringify(value));
        this.setData({
            plateList: value.reverse().slice(0, 3)
        });
    },
    _tapEvent(e) {
        this.setData({
            'reservationInfo.PlateNo': e.detail.plateNo
        });
        this.verifyStatus();
    },
    history_tap(e) {
        this.setData({
            'reservationInfo.PlateNo': e.currentTarget.dataset.plateno,
        });
        this.verifyStatus();
    },
    showMultiDropDown() {
        this.selectComponent('#timePicker').showMultiDropDown(this.data.reservationInfo.ReserveTime);
    },
    multiDropdownPicker(e) {
        common.dateFormat(new Date(Date.parse(e.detail)), 'yyyy年MM月dd HH:mm');
        this.setData({
            'reservationInfo.ReserveTime': e.detail,
            'reserveTime': common.dateFormat(new Date(Date.parse(e.detail)), 'yyyy年MM月dd HH:mm') || '',
        });
        this.verifyStatus();
    },
    setCurrentOrder(e) {
        this.setData({
            hasCurrentOrder: e.detail || false
        });
        this.getParkingReserveConfig();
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
