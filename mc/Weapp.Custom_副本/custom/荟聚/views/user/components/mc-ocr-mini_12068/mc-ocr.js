
const common = require('../../../../utils/common.js')

Component({
  properties: {
    ericconfig: {
      value: {
        electronicBillRule: ''
      }
    },
    jifen: {
      value: ''
    }
  },
  data: {
    pageStatus: 0,
    showHalf: false,
    checkLoading: false,
    hasErrCamera: false,
    isEric: false,
    previewImage: '',
    halfscreen: false,
    showGuideNum: 0,
    hasNoAct: false,
    hasRiskCheckFail: false,
    riskCheckFailStr: ''
  },
  methods: {
    checkAct() {
      const self = this
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          getApp().globalData.domain + 'api/photobonus/Ticket/GetCashPoolMoney',
          {
            mallId: getApp().globalData.mallId,
          },
          {
            successCallback(res) {
              if(res?.d) {
                if(res.d.bizCode === 6000) {
                  common.showToast('系统异常，紧急修复中', null, 3000)
                  resolve(false)
                }else if(res.d.data) {
                  resolve(true)
                }else {
                  self.setData({ hasNoAct: true })
                  setTimeout(() => {
                    self.setData({ hasNoAct: false })
                  }, 2000)
                  resolve(false)
                }
              }else {
                common.showToast('系统异常，紧急修复中', null, 3000)
                resolve(false)
              }
            },
            errorCallback(res) {
              resolve(false)
            }
          }
        )
      })
    },
    checkRisk() {
      const self = this
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          getApp().globalData.domain + 'api/photobonus/ticket/risk/check',
          {
            mallId: getApp().globalData.mallId,
          },
          {
            successCallback(res) {
              if(res?.d) {
                if(res.d.bizCode === 6000) {
                  common.showToast('系统异常，紧急修复中', null, 3000)
                  resolve(false)
                }else if(res.d.data) {
                  resolve(true)
                }else {
                  self.setData({ hasRiskCheckFail: true, riskCheckFailStr: res.d.msg })
                  setTimeout(() => {
                    self.setData({ hasRiskCheckFail: false, riskCheckFailStr: '' })
                  }, 3000)
                  resolve(false)
                }
              }else {
                resolve(false)
              }
            },
            errorCallback(res) {
              common.showToast('风控检查失败，请稍后重试', null, 3000)
              resolve(false)
            }
          }
        )
      })
    },
    backcancel() {
      this.setData({
        unidentifyNum: 0,
        notSuportTicketNum: 0,
        knowReopenNum: 0,
        notMallTicketNum: 0,
        batchNo: '',
        serialNo: 0,
        identifyErrorStatus: 0,
      })
      this.resetHandle()
    },
    erroracmera() {
      wx.hideToast()
      this.setData({ hasErrCamera: true })
      setTimeout(() => {
        this.setData({ hasErrCamera: false })
      }, 3000)
    },
    async openEric() {
      const self = this
      if(self.data.checkLoading) {
        return
      }
      self.setData({checkLoading: true})
      const [actCheck, riskCheck] = await Promise.all([this.checkAct(), this.checkRisk()])
      wx.hideToast()
      self.setData({checkLoading: false})
      if (!actCheck || !riskCheck) return
      
      self.setData({ pageStatus: 0.1, isEric: true, showGuideNum: 5, })
    },
    closeGuide5() {
      const self = this
      this.setData({
        showGuideNum: 0,
      })
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralidentify?openEric=1`)
      setTimeout(() => self.resetHandle(), 500)
    },
    async openOcr() {
      const self = this
      if(self.data.checkLoading) {
        return
      }
      self.setData({checkLoading: true})
      const [actCheck, riskCheck] = await Promise.all([this.checkAct(), this.checkRisk()])
      wx.hideToast()
      self.setData({checkLoading: false})
      if (!actCheck || !riskCheck) return
      
      if (self.data.halfscreen && !self.data.showHalf) {
        self.setData({ showHalf: true })
        return
      }

      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralidentify?openOcr=1`)
      setTimeout(() => self.resetHandle(), 500)

    },
    resetHandle() {
      this.setData({
        pageStatus: 0,
        showHalf: false,
        checkLoading: false,
        hasErrCamera: false,
        isEric: false,
        previewImage: '',
        halfscreen: false,
        showGuideNum: 0,
        hasNoAct: false,
        hasRiskCheckFail: false,
      })
    },
    init() {
      getApp().globalData.canRetake = false
      getApp().globalData.serialNo = 0
      getApp().globalData.batchNo = ''
    },
    setSerialNo() {
      getApp().globalData.serialNo = getApp().globalData.canRetake ? getApp().globalData.serialNo : 0
      getApp().globalData.batchNo = getApp().globalData.canRetake ? getApp().globalData.batchNo : ''
    }
  },

  pageLifetimes: {
    show() {
      this.setSerialNo()
    }
  },
})
