// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        result: 0,// 0,失败 1,成功
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/77p644c8-823f-45ed-97bb-c7fb214b5a33.png',
        msg: '',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        this.setData({
            result: options.result,
            imageUrl: options.result == 0 ? 'https://i1.mallcoo.cn/sp_mall/77p644c8-823f-45ed-97bb-c7fb214b5a33.png' : 'https://i1.mallcoo.cn/sp_mall/7fpc4ef0-39c8-4d25-838e-dc149f2551e7.png',
            msg: options.msg ? decodeURIComponent(options.msg) : ''
        })
    },

    exchange() {
        wx.navigateBack({
            delta: 1
        })
    },

    check() {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/order/list`)
    },


    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },

}))