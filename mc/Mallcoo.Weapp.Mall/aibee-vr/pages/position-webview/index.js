// aibee-vr/pages/position-webview/index.js
import config from '../../utils/config'
import { Locator } from '../../utils/locator/locator-v2'
import jumpUtil from '../../utils/jump'

Page({

  /**
   * 页面的初始数据
   */
  data: {
    webUrl: "",
    openAuthor: false,
    jumpAuthor: false,
    showJump: false,
    platform: wx.getDeviceInfo().platform,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    if (options.project_id) {
      config.project_id = options.project_id
    }
    const {
      access_token = Date.now() + Math.floor(Math.random() * 100),
      webUrl
    } = options;
    let url = decodeURIComponent(webUrl)
    const urlHasQuery = url.indexOf("?") !== -1;
    const symbol = urlHasQuery ? "&" : "?"
    url += `${symbol}access_token=${access_token}`
    
    jumpUtil.getJumpInfo({ project_id: config.project_id })
      .then((ele) => {
        const wssDomain = ele.serve_env === "" ? config.nav_prod_domain : config.nav_test_domain;
        const wssUrl = `${wssDomain}/aether-walker/indoor/sensor?token=${access_token}&place_id=${ele.place_id}&record_sensor=1`;
        this.data.locator = new Locator(),
        this.data.locator.start({
          platform: this.data.platform,
          socketUrl: wssUrl,
          isChargeVersion: ele.charge,
          collectSensors: ['ibeacon'],
          uploadInterval: 1000,
          useHttps: false
        });
        this.setData({
          webUrl: `${url}&env=${ele.serve_env}&server_env=${ele.serve_env}&place_id=${ele.place_id}`
        })
      })
  },

  handleOpenAuthor() {
    this.setData({
      openAuthor: true
    })
  },
  handleJumpAuthor() {
    if (this.data.webviewSrc) {
      this.setData({
        webviewSrc: this.data.webviewSrc + "&is_simulation_model=1"
      })
    }
    this.setData({
      jumpAuthor: true
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow() {
    console.log('this.data.locator', this.data.locator)
    if (this.data.locator) {
      this.data.locator.continue()
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide() {
    if (this.data.locator) {
      this.data.locator.pause()
    }
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload() {
    if (this.data.locator) {
      this.data.locator.stop();
    }
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom() {

  }
})