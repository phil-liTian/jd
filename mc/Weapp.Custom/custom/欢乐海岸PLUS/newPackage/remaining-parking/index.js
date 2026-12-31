"use strict";
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/hlhaPlus/remainingParking',
            _signid: 0,
            _tit: '剩余停车位',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        parkingLotList: [],
    },
    onLoad() {
        this.getParkingLotList();
    },
    getParkingLotList() {
        let that = this;
        wx.showLoading({
            title: '加载中',
            mask: true,
        });
        common.invokeAPI(getApp().globalData.domain + 'api/custom/hlha/ParkingLotList', {
            MallID: getApp().globalData.mallId,
        }, {
            successCallback: function (res) {
                wx.hideLoading();
                if (Array.isArray(res === null || res === void 0 ? void 0 : res.d)) {
                    res.d.forEach(item => {
                        if (item.Remain && item.Remain < 0)
                            item.Remain = 0;
                    });
                    that.setData({
                        parkingLotList: res.d,
                    });
                }
            },
            errorCallback: function (res) {
                wx.hideLoading();
                common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e);
            },
        });
    },
}));
