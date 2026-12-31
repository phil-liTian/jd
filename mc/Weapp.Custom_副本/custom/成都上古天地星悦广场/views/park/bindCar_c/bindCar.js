const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    //埋点信息
    _st_data: {
      _cp: "BindCar/BindCarManage",
      _tit: "车辆管理"
    },
    plateList: [],
    isShowPage: false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0,
      domain: getApp().globalData.domain
    })

    this.getPlateList()
    this.getCustomConfig()
  },

  // onShow: function () {
  //   this.getPlateList()
  // },

  getPlateList () {
    const postData = {
      MallID: this.data.mallID
    }

    const api = `${this.domain}api/custom/ChengDuFunMall/QueryBindCarNums`

    common.invokeAPI(api, postData, {
      successCallback: (res) => {
        if (res.d) {
          this.setData({
            isShowPage: true,
            plateList: res.d.carList || [],
            plateCount: res.d.number
          })
        }
      },
      errorCallback: (err) => {
        common.showToast(err && err.e || '网络异常,请重试')
      }
    })
  },

  getCustomConfig: function () {
    const postData = {
      MallID: this.data.mallID,
      ConfigKey: 'CDXYGC_BindCar_Notice_Route',
    }

    common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback: (res) => {
        if (res.d) {
          this.setData({
            bindCarNoticeRoute: res.d.ConfigValue
          })
        }
      },
      errorCallback: (err) => {
      },
    })
  },

  unBindCar (e) {
    const postData = {
      MallID: this.data.mallID,
      PlateNumber: e.currentTarget.dataset.plate
    }

    const api = `${this.domain}api/custom/ChengDuFunMall/UnBindPlateNumber`

    common.invokeAPI(api, postData, {
      successCallback: (res) => {
        if (res.m == 1) {
          common.showToast('解绑成功')
          this.getPlateList()
        }
      },
      errorCallback: (err) => {
        common.showToast(err.e || '网络异常,请重试')
      }
    })
  },

  goAddBindCar () {
    if (this.data.plateCount >= 3) {
      common.showToast('抱歉,最多绑定3张车牌')
      return
    }
    const url = `${this.domain}a/parking/${this.data.mallID}/BindCar/AddBindCar?pid=${this.data.pid}`
    common.goRoutePage(url, 'redirectTo')
  }
}))