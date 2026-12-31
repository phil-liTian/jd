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
      ShowStatus: 0,// 1:成功 2:处理中 3:开卡异常
      SyncMsg: '',// 开卡异常状态值
      lockList: [],
      carNoList: [],
      isCarNolist: true,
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
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        pid: options.pid,
        mallId: getApp().globalData.mallId,
      })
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
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetFloorLockList`, postData, {
        successCallback: (res) => {
          wx.hideLoading()
          if (res.d) {
            let lockList = res.d
            for (var i in lockList) {
              let c = lockList[i]
              switch (c.name) {
              case '01':
                c.name = 'B2-C151'
                break
              case '02':
                c.name = 'B2-C150'
                break
              case '03':
                c.name = 'B2-C149'
                break
              case '04':
                c.name = 'B2-C148'
                break
              case '05':
                c.name = 'B2-C147'
                break
              case '06':
                c.name = 'B2-C146'
                break
              default:
                c.name = c.name
                break
              }
            }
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
    getMemberCarNoList: function (e) {
      let mac = e.currentTarget.dataset.mac
      let name = e.currentTarget.dataset.name
      let code = e.currentTarget.dataset.code
      this.setData({
        carNoIndex: -1,
        isGray:true,
      })
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberCarNoList`, postData, {
        successCallback: (res) => {
          wx.hideLoading()
          if (res.d) {
            let carNoList = res.d
            this.setData({
              carNoList,
              isCarNolist: false,
              lockMac: mac,
              lockName: name,
              barCode: code,
            })

          }
        },
        errorCallback: (res) => {
          wx.hideLoading()
          if (res.e == '该会员没有绑定车牌') {
            this.setData({
              isShowModalNotBind: true,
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
    closeCarNoList: function () {
      this.setData({
        isCarNolist: true,
      })
    },
    checkCarNo: function (e) {
      let index = e.currentTarget.dataset.index
      let carNo = e.currentTarget.dataset.carNo
      this.setData({
        carNoIndex: index,
        carNo,
      })
    },
    confirmFloorLockUpdownState: function () {
      this.setData({
        isShowModalConfirm: true,
      })
    },
    doConfirmFloorLockUpdownState: function () {
      this.setData({
        isShowModalConfirm: false,
      })
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        LockMac: this.data.lockMac,
        lockName: this.data.lockName,
        CarNo: this.data.carNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/ConfirmFloorLockUpdownState`, postData, {
        successCallback: (res) => {
          if (res.m == 1) {
            wx.hideLoading()
            wx.showToast({
              icon: 'none',
              duration: 4000,
              title: res.e ? res.e : '',
            })
            this.setData({
              isCarNolist: true,
            })
          }
        },
        errorCallback: (res) => {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : '',
          })
          this.setData({
            isCarNolist: true,
          })
        },
      })
    },
    gotoRecord: function () {
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/recordlist`
      common.goRoutePage(url)
    },
    getCarLocationNotCheck: function () {
      let self = this
      let p = new Promise((resolve, reject) => {
        var $domain = getApp().globalData.domain
        var $mid = getApp().globalData.mallId
        var parkid = self.data.pid
        var plateNo = self.data.carNo
        var postData = {
          MallID: $mid,
          ParkID: parkid,
          PlateNo: plateNo,
          PageIndex: 1,
          PageSize: 1,
        }
        common.invokeAPI(`${$domain}api/park/park/GetCarLocationNotCheck`, postData, {
          successCallback: (res) => {
            if (res.d != null) {
              let resData = res.d
              let t = false
              let lockList = self.data.lockList
              resData.forEach((e, i) => {
                if (e.PlateNo == plateNo) {
                  lockList.forEach((element, index) => {
                    if (element.name == e.SpaceNo) {
                      t = true
                      console.log(`${t}ttttttttttttttttttttt`)
                    }
                  })
                }
              })
              resolve(t)
            } else {
              resolve(false)
            }
          }, errorCallback: (res) => {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : '',
            })
            reject(res)
          },
        })
      })
      return p
    },
    GetParkFee: function (e) {
      let index = e.currentTarget.dataset.index
      let carNoChecked = this.data.carNoCheckList[index] ? false : true
      this.data.carNoList.forEach((element, i) => {
        if (i == index) {
          this.setData({
            [`carNoCheckList[${i}]`]: carNoChecked,
          })
        } else {
          this.setData({
            [`carNoCheckList[${i}]`]: false,
          })
        }
      })
      let carNo = e.currentTarget.dataset.carno
      this.setData({
        carNoIndex: index,
        carNo,
      })
      if (carNoChecked) {
        this.getCarLocationNotCheck().then((res) => {
          if (res) {
            console.log('车辆已降锁，无法再次降锁')
            this.setData({
              isShowModalNoTime: true,
            })
          } else {
            var $domain = getApp().globalData.domain
            var $mid = getApp().globalData.mallId
            var parkid = this.data.pid
            var PlateNo = this.data.carNo
            var postData = {
              MallID: $mid,
              ParkID: parkid,
              PlateNo: PlateNo,
            }
            common.invokeAPI(`${$domain}api/park/ParkFee/GetParkFeeV3`, postData, {
              successCallback: (res) => {
                if (res.m == 1) {
                  this.setData({
                    isGray: false,
                  })
                }
              }, errorCallback: (res) => {
                if (res.m && (res.m == 1110 || res.m == 300)) {
                  this.setData({
                    isShowModalNoRight: true,
                    isGray: true,
                  })
                } else {
                  console.log(res.e ? res.e : '')
                }
                // wx.showToast({
                //   icon: 'none',
                //   duration: 2000,
                //   title: res.e ? res.e : "",
                // })
              },
            })
          }
        })
      }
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
    // onShareAppMessage: function () {

    // },
  })
)
