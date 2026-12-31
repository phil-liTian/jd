
const common = require('../../../../utils/common.js')

Component({
  properties: {
    ericconfig: {
      value: {
        electronicBillRule: '',
        imageUploadMode: '',
        multiPicRuleType: '',
        multiPicFixedCount: 0,
        multiPicMinCount: 0,
        multiPicMaxCount: 0,
        userInputFields: []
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
    riskCheckFailStr: '',
    count: 0,
    minCount: 0,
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
      if(this.data.ericconfig.imageUploadMode === 1) {
        common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralidentify?openEric=1`)
      }else if(this.data.ericconfig.imageUploadMode === 2) {
        this.handleDoubleUp()
      }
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
    },
    async handleDoubleUp() {
      const self = this
      
      const { imageUploadMode, multiPicRuleType, multiPicFixedCount, multiPicMaxCount, multiPicMinCount } = this.data.ericconfig
      let count = 1
      let minCount = 1
      if (imageUploadMode == 2) {
        if (multiPicRuleType == 1) {
          count = multiPicFixedCount || 1
          minCount = multiPicFixedCount || 1
        } else if (multiPicRuleType == 2) {
          count = multiPicMaxCount || 1
          minCount = multiPicMinCount || 1
        }
      }
      this.setData({
        count,
        minCount,
      })
      wx.chooseImage({
        count,
        sourceType: ['album'],
        success: async function (res) {
          if(res?.tempFiles?.length < minCount) {
            wx.showToast({
              title: `请至少选择${minCount}张消费凭证`,
              icon: 'none'
            })
            return
          }
          self.uploadAllImages(res.tempFilePaths)
        },
        fail: function (res) {
          common.showToast(`图片选取失败`)
        },
      })
    },
    async uploadAllImages(tempFilePaths) {
      const self = this
      const total = tempFilePaths.length
      const results = []
      try {
        for (let i = 0; i < total; i++) {
          wx.showLoading({ title: `上传中(${i + 1}/${total})...` })
          const result = await common.getUploadImageData(tempFilePaths[i])
          results.push(result)
        }
        wx.hideLoading()
        if (results.every(r => r && r.filePath)) {
          self.sendpostData(results.map(r => r.filePath))
        } else {
          common.showToast('图片上传失败，请重试')
        }
      } catch (e) {
        wx.hideLoading()
        common.showToast('图片上传失败，请重试')
      }
    },
    sendpostData(bonusImgList) {
      const self = this
      const postData = {
        receiptImgUrlList: bonusImgList.map(m => common.formatImgUrl(common.img_folder + '/' + m, 0, 0, 0, 100, '_raw')),
        simpleOtherInfo: {
          amount: '',
          shopId: '',
          shopName: '',
          tradeTime: '',
        } 
      }
      if(this.data.ericconfig.userInputFields?.length) {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralup?resFiles=${encodeURIComponent(JSON.stringify(bonusImgList))}&userInputFields=${encodeURIComponent(JSON.stringify(self.data.ericconfig.userInputFields))}&count=${self.data.count}&minCount=${self.data.minCount}`
        )
        return
      }
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralidentify?openEric=2&postData=${encodeURIComponent(JSON.stringify(postData))}`)
    },
  },

  pageLifetimes: {
    show() {
      this.setSerialNo()
    }
  },
})
