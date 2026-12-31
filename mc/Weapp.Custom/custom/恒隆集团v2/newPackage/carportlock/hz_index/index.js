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
      currentArea: '',
      areaMap: {},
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
            // 区域分类映射
            const areaMap = {
              'A区': [],
              'B区': [],
              'C区': [],
            }
            // 区域匹配规则
            const areaRules = [
              { prefix: 'B4-A', area: 'A区' },
              { prefix: 'B4-B', area: 'B区' },
              { prefix: 'B4-C', area: 'C区' },
            ]
            for (var i in lockList) {
              let c = lockList[i]
              // 根据原有编号映射到新的车位编号
              switch (c.name) {
              case '01':
                c.name = 'B4-C561'
                break
              case '02':
                c.name = 'B4-C562'
                break
              case '03':
                c.name = 'B4-C563'
                break
              case '04':
                c.name = 'B4-C564'
                break
              case '05':
                c.name = 'B4-C565'
                break
              case '06':
                c.name = 'B4-C566'
                break
              case '07':
                c.name = 'B4-C567'
                break
              case '08':
                c.name = 'B4-C568'
                break
              case '09':
                c.name = 'B4-C569'
                break
              case '10':
                c.name = 'B4-C570'
                break
              case '11':
                c.name = 'B4-C571'
                break
              case '12':
                c.name = 'B4-B230'
                break
              case '13':
                c.name = 'B4-B231'
                break
              case '14':
                c.name = 'B4-B232'
                break
              case '15':
                c.name = 'B4-B233'
                break
              case '16':
                c.name = 'B4-B234'
                break
              case '17':
                c.name = 'B4-B235'
                break
              case '18':
                c.name = 'B4-B236'
                break
              case '19':
                c.name = 'B4-B237'
                break
              case '20':
                c.name = 'B4-B241'
                break
              case '21':
                c.name = 'B4-B242'
                break
              case '22':
                c.name = 'B4-B243'
                break
              case '23':
                c.name = 'B4-B244'
                break
              case '24':
                c.name = 'B4-B245'
                break
              case '25':
                c.name = 'B4-B246'
                break
              case '26':
                c.name = 'B4-B247'
                break
              case '27':
                c.name = 'B4-B248'
                break
              case '28':
                c.name = 'B4-B249'
                break
              case '29':
                c.name = 'B4-B250'
                break
              case '30':
                c.name = 'B4-B251'
                break
              case '31':
                c.name = 'B4-B252'
                break
              case '32':
                c.name = 'B4-A004'
                break
              case '33':
                c.name = 'B4-A005'
                break
              case '34':
                c.name = 'B4-A006'
                break
              case '35':
                c.name = 'B4-A007'
                break
              case '36':
                c.name = 'B4-A111'
                break
              case '37':
                c.name = 'B4-A112'
                break
              case '38':
                c.name = 'B4-A113'
                break
              case '39':
                c.name = 'B4-A114'
                break
              case '40':
                c.name = 'B4-A115'
                break
              case '41':
                c.name = 'B4-A116'
                break
              default:
                c.name = c.name
                break
              }
              // 根据名称匹配区域并分类
              for (const rule of areaRules) {
                if (c.name && c.name.startsWith(rule.prefix)) {
                  c.area = rule.area
                  areaMap[rule.area].push(c)
                  break
                }
              }
            }
            this.setData({
              areaMap,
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

    selectArea (e) {
      const area = e.currentTarget.dataset.area
      this.setData({
        currentArea: area,
        lockList: this.data.areaMap[area] || [],
      })
    },

    backToAreaSelect () {
      this.setData({
        currentArea: '',
        lockList: [],
      })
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
