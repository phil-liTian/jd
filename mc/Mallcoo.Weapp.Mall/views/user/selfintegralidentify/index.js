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
Page({
  data: {
    whiteBills: [],
    enableDoubleConfirm: false,
    enableBonusRule: false,
    customerService: {},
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
      userInputFields: []
    }
  },
  
  getdata: function () {
    let self = this;
    common.invokeAPI(
      getApp().globalData.domain + 'api/photobonus/config/mall',
      {
        mallId: getApp().globalData.mallId,
      },
      {
        successCallback(res) {
          if(res?.d?.data) {
            const { 
              whiteBillTypeList, 
              enableDoubleConfirm, 
              enableBonusRule,
              customerServicePhoneCheck,
              customerServiceType,
              customerServicePhone,
              onlineCustomerService,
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
              userInputFields
            } = res.d.data
            const whiteBills = whiteBillTypeList?.length ? whiteBillTypeList.map(m => BillTypeEnum.find(n => n.value == m)?.label) : []
            self.setData({
              whiteBills,
              enableDoubleConfirm,
              enableBonusRule,
              enableElectronicBillIntercept,
              customerService: {
                customerServicePhoneCheck,
                customerServiceType,
                customerServicePhone,
                onlineCustomerService
              },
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
                userInputFields
              }
            })
          }
        },
        errorCallback(res) {
          //
        }
      }
    )
  },
  onLoad: function (options) {
    this.getdata()
    const { openOcr, openEric, postData } = options
    this.setData({openOcr, openEric, postData})
  },
  onReady() {
    const { openOcr, openEric, postData } = this.data
    if(openOcr === '1') {
      this.selectComponent('#ocrComponent').openOcr(1)
    }
    if(openEric === '1') {
      this.selectComponent('#ocrComponent').openEric(1)
    }
    if(openEric === '2') {
      const _postData = JSON.parse(decodeURIComponent(postData))
      this.selectComponent('#ocrComponent').openEricList(_postData)
    }
  }
})