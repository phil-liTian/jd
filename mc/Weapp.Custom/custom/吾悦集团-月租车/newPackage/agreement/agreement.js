/*
 * @Author: your name
 * @Date: 2022-03-04 16:55:32
 * @LastEditTime: 2022-03-04 17:22:06
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\views\identity\agreement\agreement.js
 */
// views/identity/agreement/agreement.js
const master = require('../../utils/app/master.js')
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const app = getApp()
import { getParkConfig } from '../../extra/extraUtils/extraUtils'
Page(
  master.build({
    needAuth: false,
    /**
     * 页面的初始数据
     */
    data: {
      title: '',
      agreementContent: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.getAgreement()
    },

    getAgreement: async function() {
      const parkConfig = await getParkConfig()
      this.setData({
        title: parkConfig.agreementName,
        agreementContent: parkConfig.agreementContent,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
