var util = require('../utils/util.js')
export default Behavior({
  data: {
    Interval: 0,
    curCount: 1,
    lx_parkIndex: -1,
    isShow_LX: false,
    lx_title: '',
    mallID: getApp().globalData.mallId,
    parklist: [],
  },
  methods: {
    _getData () {
      const curHandle = this
      util.invokeAPI_Util(util.apiPrefix('/Park/IndexList'), {
        mallID: getApp()?.globalData?.mallId,
      }).then((res) => {
        if (res != null && res.d != null && res.m == 1) {
          let pl = res.d
          console.log(pl)
          pl.forEach((item, index, array) => {
            if (curHandle.data.pid == curHandle.data.pidD) {
              curHandle.data.pid = array[0].ID
              curHandle.setData({
                pid: array[0].ID,
                parkIndex: 0,
                lx_parkIndex: 0,
                IsHideVacancy: array[0].IsHideVacancy || false,
                RemainCount: array[0].RemainCount || 0,
                headTitle: util.toNullTrim(array[0].MallName),
              })
              wx.setNavigationBarTitle({
                title: util.toNullTrim(array[0].MallName),
              })
            } else {
              if (item.ID == curHandle.data.pid) {
                curHandle.setData({
                  parkIndex: index,
                  lx_parkIndex: index,
                  IsHideVacancy: item.IsHideVacancy,
                  RemainCount: item.RemainCount,
                  headTitle: util.toNullTrim(item.MallName),
                })
                wx.setNavigationBarTitle({
                  title: util.toNullTrim(item.MallName),
                })
              }
            }
            item.name = item.ParkName
          })
          if (curHandle.data.pid == curHandle.data.pidD) {
            curHandle.data.pid = pl[0].ID
            curHandle.setData({
              pid: pl[0].ID,
              parkIndex: 0,
              lx_parkIndex: 0,
              IsHideVacancy: pl[0].IsHideVacancy,
              RemainCount: pl[0].RemainCount,
              headTitle: util.toNullTrim(pl[0].MallName),
            })
            wx.setNavigationBarTitle({
              title: util.toNullTrim(pl[0].MallName),
            })
          }
          if(this.data.lx_parkIndex === -1) {
            curHandle.setData({
              pid: pl[0].ID,
              parkIndex: 0,
              lx_parkIndex: 0,
              IsHideVacancy: pl[0].IsHideVacancy,
              RemainCount: pl[0].RemainCount,
              headTitle: util.toNullTrim(pl[0].MallName),
            })
          }
          curHandle.setData({
            parklist: pl,
          })
          curHandle.interfaceStatus()
          curHandle._switchPark()
        }
      }
      ).catch((res) => {
        console.log('res2', res)
      })
    },
    GoToFee (plate, carInputType = '') {
      const curHandle = this
      if (curHandle.data?.parklist?.length == 1) {
        curHandle.setData({
          isBtnDisWrapShow: true,
        })
        let url = util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeDetails?pid=${curHandle.data.parklist[0].ID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : curHandle.data.carInputType}`)
        util.newGoToPage(url)
        return
      } else {
        curHandle._LXHandle(plate)
        curHandle._LX_GetParkFee(plate, carInputType)// 开启轮询
        curHandle._cancelTask()// 轮询结果检测
      }
    },
    _LX_GetParkFee (plate, carInputType = '') {
      const curHandle = this
      curHandle.data.Interval = setInterval(function () {
        let option = {
          hasFee: false,
          isSeach: false,
          Interval: 0,
          lx_parkIndex: curHandle.data.parkIndex,
          isShow_LX: false,
          nowNum: 0,
          totalNum: 0,
          curCount: 1,
          delayParkIndex: -1,
        }
        // console.log(curHandle.data);
        if (!curHandle.data.hasFee && !curHandle.data.isSeach) {

          if (curHandle.data.curCount > curHandle.data.parklist.length) {
            clearInterval(curHandle.data.Interval)
            // 有超时的去超时车场，没有超时的去错误页
            console.log('有超时的去超时车场，没有超时的去错误页')

            if (curHandle.data.delayParkIndex > -1) {// 有超时的park时候
              let url = util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeDetails?pid=${curHandle.data.parklist[curHandle.data.delayParkIndex].ID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== ''? carInputType : curHandle.data.carInputType}`)
              curHandle.setData(option)
              util.newGoToPage(url)
              return true
            }

            let curParkName = curHandle.data.parklist[curHandle.data.lx_parkIndex]?.ParkName || ''
            curHandle.setData(option)

            clearInterval(curHandle.data.cancel_Interval)
            var msg = curHandle.data.firstMessage || '查询结果：未查询到该车牌的停车信息'
            if (msg.indexOf('查询结果：') === -1) {
              msg = `查询结果：${msg}`
            }
            let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?pid=${curHandle.data.parklist[curHandle.data.parkIndex].ID}&msg=${encodeURIComponent(curParkName + msg)}`)
            util.newGoToPage(url)
            return
          }
          curHandle._LXHandle(plate)
        }
        if (curHandle.data.hasFee) {
          clearInterval(curHandle.data.Interval)
          let parkID = curHandle.data.parklist[curHandle.data.lx_parkIndex].ID

          curHandle.setData(option)

          clearInterval(curHandle.data.cancel_Interval)
          let url = util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeDetails?pid=${parkID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : curHandle.data.carInputType}`)
          util.newGoToPage(url)
          // wx.navigateTo({
          //   url: '../ParkFee/FeeDetails/FeeDetails',
          // })
          return
        }
      }, 100)
    },
    GetParkFee (plate) {
      const curHandle = this
      curHandle.data.isSeach = true
      let parkid = curHandle.data.parklist[curHandle.data.lx_parkIndex].ID
      // 车辆车费信息
      curHandle.data.intervalTask = util.invokeAPI_Task(util.apiPrefix('/ParkFee/GetParkFeeV3'), {
        MallID: curHandle.data.mallID,
        ParkID: parkid,
        PlateNo: plate,
      }, {
        successCallback: function (res) {
          if (res != null && res.data != null && res.data.d != null) {
            if (res.data.m == 1) {
              curHandle.data.hasFee = true
            } else {
              curHandle.data.hasFee = false
              curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
            }
            curHandle.data.curCount++
            curHandle.data.isSeach = false
          } else {
            curHandle.data.hasFee = false
            curHandle.data.curCount++
            curHandle.data.isSeach = false
            curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
          }
        },
        errorCallback: function (res) {
          console.log('err', res)
          if (res.errMsg.indexOf('abort') > -1) {
            curHandle.data.delayParkIndex = curHandle.data.lx_parkIndex
          }
          curHandle.data.hasFee = false
          curHandle.data.curCount++
          curHandle.data.isSeach = false
          curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
        },
      })
    },
    _LXHandle (plate) {
      const curHandle = this
      let item = curHandle.data.parklist[curHandle.data.lx_parkIndex]
      // console.log(item);
      curHandle.setData({
        isShow_LX: true,
        lx_title: item?.ParkName,
        nowNum: this.data.curCount,
        totalNum: curHandle.data.parklist.length,
      })
      curHandle.GetParkFee(plate)
    },
    _cancelTask () {
      const curHandle = this
      curHandle.data.cancel_Interval = setInterval(function () {
        if (curHandle.data.isSeach) {
          curHandle._taskAbort()
          clearInterval(curHandle.data.cancel_Interval)
          curHandle._cancelTask()
        }
      }, 5000)
    },
    lx_Cancel (e) {
      const curHandle = this
      clearInterval(curHandle.data.Interval)
      clearInterval(curHandle.data.cancel_Interval)
      curHandle.setData({
        hasFee: false,
        isSeach: false,
        Interval: 0,
        lx_parkIndex: curHandle.data.parkIndex,
        isShow_LX: false,
        nowNum: 0,
        totalNum: 0,
        curCount: 1,
        delayParkIndex: -1,
      })
    },
    _setLXModal (isActive) {
      this.setData({
        isShow_LX: isActive,
      })
    },
    _setWXModal (isActive) {

      this.setData({
        isShow_WXModal: isActive,
      })
    },
    _taskAbort () {
      let task = this.data.intervalTask
      if (task != null) {
        task.abort()
      }
    },
    gotoUnauthTap (e) {
      const curHandle = this
      let auth = e.currentTarget.dataset.auth
      curHandle.gotoUnauth(auth)
    },
    gotoUnauth (auth) {// 取消授权 1.支付宝 2.微信 4.银联
      const curHandle = this
      switch (auth) {
      case 1:

        break
      case 2:
        curHandle.gotoWeixin(false)
        // curHandle.gotoUnWeixin();
        break
      case 7:
        curHandle.gotoWeixinPoint(false)
        break
      case 3:
        curHandle.showDis()
        break
      case 4:
        curHandle.unbindCMB()
        break
      case 6:
        curHandle.unbindJD()
        break
      }
    },
    unbindJD () {
      // 弹框提示，将解除您在本商场下绑定的所有车辆在无感停车中，使用京东免密支付的权限
      this.setData({
        isShow_RDModal: true,
      })
    },
    cancel_JD (e) {
      this.setData({
        isShow_RDModal: false,
      })
    },
    confirm_JD (e) {
      let self = this
      if (self.data.loading) {
        return
      }
      self.data.loading = true
      let postData = {
        MallID: self.data.mallID,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetJDPayCancelPayment'), postData).then(res => {
        self.data.loading = false
        if (res.m == 1 && res.d.Msg == 'Y') {
          util.newGoToPage(self.data.addUrl, 'redirectTo')
        }
      }).catch(res => {
        self.data.loading = false
        wx.showToast({
          icon: 'none',
          title: '操作失败，请重新再试',
        })
      })
    },
    unbindCMB () {
      let self = this
      if (self.data.loading) {
        return
      }
      self.data.loading = true
      var postData = {
        MallID: self.data.mallID,
        PlateNo: self.data.bindCarList[self.data.curBCIndex].PlateNo,
      }
      util.invokeAPI_Util(util.apiPrefix('/BindCar/UnBindCarCMB'), postData).then(res => {
        self.data.loading = false
        if (res.m == 1) {
          util.newGoToPage(self.data.addUrl, 'redirectTo')
        }
      })
    },
    modal_confirm (e) {
      this.unBindCar()
      this.setData({
        isShow_modal: false,
      })
    },
    modal_cancel (e) {
      this.setData({
        isShow_modal: false,
        isShow_modal2: false,
      })
    },
    handleCloseModal () {
      this.setData({
        showBindErrorModal: false,
      })
    },
    handleCallPhone () {
      wx.makePhoneCall({
        phoneNumber: this.data.serviceTel,
      })
    },
    modal_confirm2 (e) {
      let url = e.currentTarget.dataset.url, ywtype = e.currentTarget.dataset.ywtype
      const curHandle = this
      curHandle.setData({
        isShow_modal2: false,
      })
      if (ywtype == 0 && url != '') {
        util.newGoToPage(url)
      }
    },
    GetParkFee (plate) {
      const curHandle = this
      curHandle.data.isSeach = true
      let parkid = curHandle.data.parklist[curHandle.data.lx_parkIndex].ID
      // 车辆车费信息
      curHandle.data.intervalTask = util.invokeAPI_Task(util.apiPrefix('/ParkFee/GetParkFeeV3'), {
        MallID: curHandle.data.mallID,
        ParkID: parkid,
        PlateNo: plate,
      }, {
        successCallback: function (res) {
          if (res != null && res.data != null && res.data.d != null) {
            if (res.data.m == 1) {
              curHandle.data.hasFee = true
            } else {
              curHandle.data.hasFee = false
              curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
            }
            curHandle.data.curCount++
            curHandle.data.isSeach = false
          } else {
            curHandle.data.hasFee = false
            curHandle.data.curCount++
            curHandle.data.isSeach = false
            curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
          }
        },
        errorCallback: function (res) {
          // console.log("err", res);
          if (res.errMsg.indexOf('abort') > -1) {
            curHandle.data.delayParkIndex = curHandle.data.lx_parkIndex
          }
          curHandle.data.hasFee = false
          curHandle.data.curCount++
          curHandle.data.isSeach = false
          curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
        },
      })
    },
  },
})
