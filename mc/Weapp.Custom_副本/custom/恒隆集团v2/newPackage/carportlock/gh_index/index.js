const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      locationConfig:{},
      ShowStatus: 0,// 1:成功 2:处理中 3:开卡异常
      SyncMsg: '',// 开卡异常状态值
      lockList: [],
      carNoList: [],
      // isCarNolist: true,
      carNoIndex: -1,
      carNo: '',
      barCode: 0,
      carNoCheckList: [],
      isShowModalNotBind: false,
      isShowModalNoRight: false,
      isShowModalNotMember: false,
      isShowModalNoTime: false,
      isShowModalConfirm: false,
      isGray: true,
      pid: '',
      recordNo: '',
      setTimeInterval: '', // 定时器
      lockMac:'',
      lockName:'',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        pid: options.pid,
      })
      this.getMallExtentionConfig()
      this.getFloorLockList()
    },
    getFloorLockList: function () {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetFloorLockListByGH`, postData, {
        successCallback: (res) => {
          wx.hideLoading()
          if (res.d && res.d.length > 0) {
            let lockList = res.d
            this.setData({
              lockList,
            })
          }
        },
        errorCallback: (res) => {
          wx.hideLoading()
          if (res.m == 100000004 || res.m == '100000004') {
            this.setData({
              isShowModalNotMember: true,
            })
          } else {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : '',
            })
          }
        },
      })
    },
    getMallExtentionConfig: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'GHHL_FloorLockConfig',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          if(res.d && res.d.ConfigValue != null){
            var ConfigValue = res.d.ConfigValue
            var cValue = JSON.parse(ConfigValue)
            _this.setData({
              locationConfig: cValue,
            })
          }else{
            common.showToast('地锁配置为空')
          }

        }, errorCallback: function (res) {
          common.showToast('地锁配置为空')
        },
      })
    },
    getMemberLocation: function (e) {
      var self = this

      let mac = e.currentTarget.dataset.mac
      let name = e.currentTarget.dataset.name

      this.setData({
        lockMac: mac,
        lockName: name,
      })

      common.getLocation({
        type: 'wgs84',
        compFunc: function (res) {
          console.log('getLocation  1', res)
          if (res.errMsg == 'getLocation:ok') {
            let newDistance = common.getDistance(res.latitude, res.longitude, self.data.locationConfig.latitude, self.data.locationConfig.longitude)
            if(newDistance > self.data.locationConfig.distance){
              self.setData({
                isShowModalNotBind: true,
              })
            }else{
              self.confirmFloorLockUpdownState()
            }
          } else if (res.errMsg.includes('getLocation:fail 频繁调用会增加电量损耗')) {
            const res = wx.getStorageSync('userLocation')
            if (res) {
              let newDistance = common.getDistance(res.latitude, res.longitude, self.data.locationConfig.latitude, self.data.locationConfig.longitude)
              if(newDistance > self.data.locationConfig.distance){
                self.setData({
                  isShowModalNotBind: true,
                })
              }else{
                self.confirmFloorLockUpdownState()
              }
            } else {
              self.setData({
                showTypeLimit: 1, // 显示用户未授权获取地理位置
              })
              wx.showToast({
                title: '请开启定位，并于一分钟后重试',
                icon: 'none',
                duration: 2000,
              })
            }
          } else {
            self.setData({
              showTypeLimit: 1, // 显示用户未授权获取地理位置
            })
            wx.showToast({
              title: '请开启定位，并于一分钟后重试',
              icon: 'none',
              duration: 2000,
            })
          }
        },
      })
    },
    // 发起降锁
    confirmFloorLockUpdownState: function () {
      this.setData({
        isShowModalConfirm: true,
      })
    },
    doConfirmFloorLockUpdownState: function () {
      this.setData({
        isShowModalConfirm: false,
      })
      if(common.isNullOrEmpty(this.data.lockMac) || common.isNullOrEmpty(this.data.lockName)){

        common.showToast('降锁参数异常')
        return
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        LockMac: this.data.lockMac,
        lockName: this.data.lockName,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/ConfirmFloorLockUpdownStateByGH`, postData, {
        successCallback: (res) => {
          if (res.m == 1) {
            wx.hideLoading()
            wx.showToast({
              icon: 'none',
              duration: 4000,
              title: res.e ? res.e : '',
            })
            if(res.d != null && res.d.length > 0){
              this.setData({
                recordNo: res.d,
              })
              this.timeInterval()
            }
            // this.setData({
            //   isCarNolist: true
            // })
          }
        },
        errorCallback: (res) => {
          wx.hideLoading()
          if(res.m == -1 && res.d != null && res.d.length > 0){
            console.log('车辆已降锁，无法再次降锁')
            this.setData({
              isShowModalNoTime: true,
            })
          }else if(res.m == 2){
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '发起降锁失败',
            })
          }
          else{
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : '',
            })
          }
          // this.setData({
          //   isCarNolist: true
          // })
        },
      })
    },
    getFloorLockStatus: function (recordNo){
      if(recordNo == null){
        return
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        RecordNo: recordNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetFloorLockUpdownStateByGH`, postData, {
        successCallback: (res) => {
          if (res.m == 1) {
            clearInterval(this.data.setTimeInterval)
            this.setData({
              recordNo: '',
            })
            if(res.e != null && res.e.length > 0){
              common.showToast(res.e)
            }
            this.getFloorLockList()

          }
        },
        errorCallback: (res) => { },
      })

    },
    gotoRecord: function () {
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/recordlist`
      common.goRoutePage(url)
    },
    
    modalConfirm: function () {
      let url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {

    },
    /**
     * 开启定时器
     */
    timeInterval: function () {
      var _this = this
      if (_this.data.recordNo != null && _this.data.recordNo.length > 0) {
        var setTimeInterval = setInterval(function () {
          _this.getFloorLockStatus(_this.data.recordNo)
        }, 5000)
        _this.setData({
          setTimeInterval: setTimeInterval,
        })
      }

    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if(this.data.recordNo != null &&this.data.recordNo.length > 0 && this.data.setTimeInterval == null){
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      if(this.data.recordNo.length > 0 && this.data.setTimeInterval){
        clearInterval(this.data.setTimeInterval)
      }
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      if(this.data.recordNo.length > 0 && this.data.setTimeInterval){
        clearInterval(this.data.setTimeInterval)
      }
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
    // onShareAppMessage: function () {

    // },
  })
)
