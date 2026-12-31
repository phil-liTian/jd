const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

const BillTypeEnum = [
  { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '非票据', value: 4 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
  { label: '外卖单', value: 11 },
]

Page(master.build({
  data: {
    jifen: '',
    applyRecordUrlOcr: '',
    selfintegralGuideUrlOcr: '',
    whiteBills: ['消费单', '结账单'],
    ericConfig: {
      enableElectronicBill: false,
      enableElectronicBillIntercept: false,
      electronicBillInterceptSubmitContent: '',
      electronicBillInterceptOnlyRemindContent: '',
      electronicBillRule: '',
      imageUploadMode: '',
      multiPicRuleType: '',
      multiPicFixedCount: 0,
      multiPicMinCount: 0,
      multiPicMaxCount: 0,
      userInputFields: [],
    },
  },

  loadPhotoConfig () {
    const applyRecordUrl = `${this.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`
    const selfintegralGuideUrl = `${this.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
    this.setData({
      applyRecordUrlOcr: `${applyRecordUrl}?ocr=1`,
      selfintegralGuideUrlOcr: `${selfintegralGuideUrl}?ocr=2`,
    })

    common.invokeAPI(
      `${getApp().globalData.domain}api/photobonus/config/mall`,
      {
        mallId: getApp().globalData.mallId,
      },
      {
        successCallback: (res) => {
          if (res?.d?.data) {
            const {
              whiteBillTypeList,
              enableElectronicBill,
              enableElectronicBillIntercept,
              electronicBillInterceptSubmitContent,
              electronicBillInterceptOnlyRemindContent,
              electronicBillRule,
              imageUploadMode,
              multiPicRuleType,
              multiPicFixedCount,
              multiPicMinCount,
              multiPicMaxCount,
              userInputFields,
            } = res.d.data
            const mappedWhiteBills = whiteBillTypeList?.length
              ? whiteBillTypeList.map(m => BillTypeEnum.find(n => n.value === m)?.label).filter(Boolean)
              : []
            const whiteBills = mappedWhiteBills.length ? mappedWhiteBills : ['消费单', '结账单']
            this.setData({
              whiteBills,
              ericConfig: {
                enableElectronicBill,
                enableElectronicBillIntercept,
                electronicBillInterceptSubmitContent,
                electronicBillInterceptOnlyRemindContent,
                electronicBillRule,
                imageUploadMode,
                multiPicRuleType,
                multiPicFixedCount,
                multiPicMinCount,
                multiPicMaxCount,
                userInputFields,
              },
            })
          }
        },
      }
    )
  },

  async openOcr () {
    wx.showToast({ title: '', icon: 'loading' })
    await this.requestSubscribeMessageByMsgkey(1402)
    wx.getSetting({
      success: (res) => {
        if (res.authSetting['scope.camera'] === false) {
          this.selectComponent('#ocrComponent').erroracmera()
        } else {
          this.selectComponent('#ocrComponent').openOcr()
        }
      },
      fail: () => {
        wx.hideToast()
      },
    })
  },

  async openEric () {
    wx.showToast({ title: '', icon: 'loading' })
    await this.requestSubscribeMessageByMsgkey(1403)
    this.selectComponent('#ocrComponent').openEric()
  },

  onLoad () {
    this.setData({ jifen: getApp().globalData.jifen })
    this.loadPhotoConfig()
    const ocrComponent = this.selectComponent('#ocrComponent')
    if (ocrComponent) {
      ocrComponent.init()
    }
  },

  onShareAppMessage () {
    return {
      title: '拍照积分',
      path: this.shareUrl,
    }
  },
}))
