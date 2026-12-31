/**
 * index
 */
const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    show: {
      type: Boolean,
      default: false,
      observer: function(newVal, oldVal) {
        this.changePopStatus()
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    defaultProvince: '沪',
    dfPlateNo: '',
    isIphoneX: false,
    parkkeyborder: '',
    historyNo: [],
    showPop: false,
  },
  ready() {
    this.parkkeyborder = this.selectComponent('#plateKB')
    this.parkkeyborder.defaultProvince = this.data.defaultProvince
    this.getParkNo()
  },
  methods: {
    getParkNo() {
      let data = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistantstd/common/getHistoryPlateNo`, data, {
        successCallback: res => {
          console.log(res)
          if (res.m == 1 && res.d && res.d.data) {
            this.setData({
              historyNo: res.d.data.plateNos,
              defaultProvince: res.d.data.defaultProvince,
            })
          }
        },
      })
    },
    selectWXNo() {
      if (wx.chooseLicensePlate) {
        wx.chooseLicensePlate({
          success: res => {
            if (res.plateNumber) {
              this.setData({ dfPlateNo: res.plateNumber }, () => {
                this.parkkeyborder._firstHandle()
              })
            }
          },
          fail: res => {},
        })
      } else {
        wx.showModal({
          title: '提示',
          content: '当前微信版本过低，无法使用该功能，请升级到最新微信版本后重试。',
          showCancel: false,
        })
      }
    },
    handleMessageObj(e) {
      console.log(e)
    },
    sendData() {
      let plate = this.parkkeyborder.getPlate()
      if (plate.length < 7) return
      this.triggerEvent('sendData', { value: plate, type: 5 })
      this.changePopStatus()
    },
    setDfPlateNo(e) {
      this.setData(
        {
          dfPlateNo: e.currentTarget.dataset.plate,
        },
        () => {
          this.parkkeyborder._firstHandle()
        }
      )
    },
    _tapEvent(e) {
      console.log(e)
    },
    _showEvent(e) {
      console.log(e)
    },
    _hideEvent(e) {
      console.log(e)
    },
    changePopStatus() {
      this.setData(
        {
          showPop: !this.data.showPop,
        },
        () => {
          // if(this.data.showPop) {
          //   this.parkkeyborder._firstHandle()
          // }else {
          this.parkkeyborder.clearFI()
          // }
        }
      )
    },
  },
})
