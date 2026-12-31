import { getIceCreamMuseumConfig } from '../../../extra/apis/iceCreamMuseum/index';
import { getMallExtentionConfig } from '../../../extra/apis/common';
const master = require('../../../utils/app/master');
Page(master.build({
    data: {
        isTop: false,
        isShowLoading: true,
        listUrl: ``,
        status: 0,
        windowHeight: wx.getSystemInfoSync().windowHeight,
        config: {},
        iceCreamSwitch: 0,
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/qttgl/icecreammuseum/index',
            _signid: 0,
            _tit: '冰淇淋博物馆首页',
        },
    },
    onLoad() {
        this.getConfig();
        this.getSwitchConfit();
    },
    getSwitchConfit() {
        getMallExtentionConfig({
            ConfigKey: 'IceCreamSwitch',
        }).then(res => {
            if (!res.d) {
                return;
            }
            const { ConfigValue } = res.d;
            this.setData({
                iceCreamSwitch: +ConfigValue,
            });
        });
    },
    loop() { },
    getConfig() {
        const { domain, mallId } = getApp().globalData;
        getIceCreamMuseumConfig({}).then(res => {
            if (!res.d) {
                return;
            }
            const data = res.d;
            this.setData({
                config: Object.assign({}, data),
                listUrl: `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/ticket-purchase?cateID=${data.ActivityCategoryID}`,
            });
        });
    },
    loadedHandler() {
        this.setData({
            isShowLoading: false,
        });
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */ onReady: function () { },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },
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
    onShareAppMessage: function () {
        return {};
    },
    onShareTimeline: function () {
        return {};
    },
}));
