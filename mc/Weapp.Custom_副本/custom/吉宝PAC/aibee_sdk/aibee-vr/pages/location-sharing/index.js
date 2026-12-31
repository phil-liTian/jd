// pages/location-sharing/index.js
import jumpUtil from "../../utils/jump";
import config from "../../utils/config"
import { track } from '../../utils/sensors/sensors'

const USER_INFO_KET = '__USER_INFO__';
const USER_TOKEN_KEY = '__USER_TOKEN__';

Page({

  /**
   * 页面的初始数据
   */
  data: {
    title: '位置共享',
    desc: ['与好友共享实时位置', '并设定相同目的地导航前往'],
    buttonText: '发起共享',
    canIUseGetUserProfile: false,
    leader: 1,
    roomId: null,
    dismiss: false, // 队伍解散
    full: false, // 队伍满员
    navBaseUrl: "zgcyh_bj_test1",
    access_token: Date.now() + Math.floor(Math.random() * 100),
    type: "shared"
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (options.project_id) {
      config.project_id = options.project_id
    }
    if (wx.getUserProfile) {
      this.setData({
        canIUseGetUserProfile: true
      })
    }
    this.setData({
      ...options,
      access_token: Date.now() + Math.floor(Math.random() * 100)
    })
    // 邀请
    if (options.type === "invite") {
      this.setData({
        buttonText: '邀请好友加入',
        type: "invite"
      })
    } else if (options.roomId) { // 有房间号先把按钮设置成加入共享
      wx.showShareMenu({
        menus: [],
      })
      this.setData({
        buttonText: '加入共享',
        type: "shared",
        leader: 0
      })
    }
    jumpUtil.getJumpInfo({})
      .then(data => {
        this.setData({
          navBaseUrl: data.nav_base_url,
        })
        if (options.roomId && options.type !== "invite") {
          wx.request({
            url: `${config.request_domain}/proxy`,
            method: "GET",
            header: {
              proxy: `${config.vrnav_domain}/${data.nav_base_url}/locate/room/userinfo?access_token=${this.data.access_token}&room_id=${options.roomId}`
            },
            success: (res) => {
              console.log("getUserInfo", res, this.data);
              if (!res.data.data.length) {
                this.handleDismiss()
              } else if (res.data.data.length >= 5) {
                this.handleFull()
              }
            }
          })
        }
    })
  },

  getUserProfile() {
    // 推荐使用wx.getUserProfile获取用户信息，开发者每次通过该接口获取用户个人信息均需用户确认
    // 开发者妥善保管用户快速填写的头像昵称，避免重复弹窗
    return new Promise(async resolve => {
      const userInfo = this.getStorageUserInfo()
      if (!userInfo) {
        wx.getUserProfile({
          desc: '导航展示头像', // 声明获取用户个人信息后的用途，后续会展示在弹窗中，请谨慎填写
          success: async (res) => {
            this.setStorageUserInfo(res.userInfo);
            await this.joinRoom(res.userInfo);
            resolve();
          },
          fail: async () => {
            await this.joinRoom();
            joinRoom()
          },
        })
      } else {
        await this.joinRoom(userInfo);
        resolve();
      }
    })
  },
  getUserInfo() {
    // 不推荐使用getUserInfo获取用户信息，预计自2021年4月13日起，getUserInfo将不再弹出弹窗，并直接返回匿名的用户个人信息
    return new Promise(async (resolve) => {
      const userInfo = this.getStorageUserInfo()
      if (!userInfo) {
        wx.getUserInfo({
          success: async ({userInfo}) => {
            this.setStorageUserInfo(userInfo); 
            await this.joinRoom(userInfo);
            resolve()
          },
          fail: async () => {
            await this.joinRoom();
            resolve()
          },
        })
      } else {
        await this.joinRoom(userInfo);
        resolve();
      }
    })
  },
  async delayMethod(e) {
    console.log(e);
    const { method } = e.currentTarget.dataset;
    const fn = this[method];
    if (!fn) {
      return
    }
    if (this.delayStatus) {
      return
    }
    this.delayStatus = true;
    // 如果执行出现异常，还可以触发点击
    const timer = setTimeout(() => {
      this.delayStatus = false;
    }, 1000)
    await fn();
    this.delayStatus = false;
    clearTimeout(timer)
  },
  getStorageUserInfo() {
    return wx.getStorageSync(USER_INFO_KET)
  },
  setStorageUserInfo(userInfo) {
    return wx.setStorageSync(USER_INFO_KET, userInfo);
  },
  async joinRoom(userInfo) {
    return new Promise(async (resolve) => {
      if (userInfo) {
        wx.request({
          url: `${config.request_domain}/proxy`,
          method: 'POST',
          header: {
            proxy: `${config.vrnav_domain}/${this.data.navBaseUrl}/locate/room/userinfo`
          },
          data: {
            access_token: this.data.access_token,
            wechat_info: JSON.stringify(userInfo)
          },
          success: async (res) => {
            console.log("userInfo", res);
            await this.addRoom()
            resolve()
          },
          fail: async () => {
            await this.addRoom()
            resolve()
          }
        })
      } else {
        await this.addRoom()
        resolve();
      }
    })
  },
  addRoom() {
    return new Promise((resolve) => {
      const codeFnMap = {
        102001: this.handleDismiss,
        102002: this.handleFull,
        0: this.goToMap,
        200: this.goToMap,
      };
      // 上报埋点
      track('Wechat_SHARING_BUTTON', {
        leader: this.data.leader,
        full: this.data.full,
        dismiss: this.data.dismiss,
        type: this.data.type,
        access_token: this.data.access_token,
      })
      const token = wx.getStorageSync(USER_TOKEN_KEY)
      console.log('addRoom+++', token, this.data.access_token);
      wx.request({
        url: `${config.request_domain}/proxy`,
        method: 'POST',
        header: {
          proxy: `${config.vrnav_domain}/${this.data.navBaseUrl}/locate/room?access_token=${this.data.access_token}&room_id=${this.data.leader === 1 ? '' : (this.data.roomId || "")}&last_access_token=${token}`
        },
        success: (res) => {
          const {data} = res
          console.log(data, 'data', this.data);
          typeof codeFnMap[data.error_no] === 'function' && codeFnMap[data.error_no](data.data)
          resolve()
        }
      })
    })
  },
  // 房间解散
  handleDismiss() {
    this.setData({
      dismiss: true,
      leader: 1,
      title: '位置共享已结束',
      desc: ['您可以继续发起新的位置共享'],
      buttonText: '发起新共享',
      type: "shared"
    });
  },

  // 房间满员
  handleFull() {
    this.setData({
      full: true,
      leader: 1,
      title: '队伍已满员',
      desc: ['您可以继续发起新的位置共享'],
      buttonText: '发起新共享',
      type: "shared"
    });
  },

  // 进入导航
  goToMap(data) {
    console.log(this.data.leader)
    const url = `/aibee-vr/pages/map/index?room_id=${data.room_id}&leader=${this.data.leader}&shared=1&access_token=${this.data.access_token}&project_id=${config.project_id}`
    console.log("gpToMap", url);
    wx.setStorage({
      key: USER_TOKEN_KEY,
      data: this.data.access_token
    })
    wx.navigateTo({
      url,
    })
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

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    const promise = new Promise((resolve) => {
      resolve({
        title: "位置共享",
        path: `/aibee-vr/pages/location-sharing/index?roomId=${this.data.roomId}&leader=0&project_id=${config.project_id}`,
        imageUrl: "https://robot-vr-public.cdn.bcebos.com/navigation_images/141463b08441a3d45c4ab53fb895257b.png",
      })
      setTimeout(() => {
        wx.navigateBack();
      }, 1000)
    })
    return {
      title: "位置共享",
      path: `/aibee-vr/pages/location-sharing/index?roomId=${this.data.roomId}&leader=0&project_id=${config.project_id}`,
      imageUrl: "https://robot-vr-public.cdn.bcebos.com/navigation_images/141463b08441a3d45c4ab53fb895257b.png",
      promise
    }
  }
})