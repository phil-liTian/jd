// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tabs: [],
      tpData: {
        tit: '',
        subtit: '',
        list: [],
      },
      rankData: {
        tit: '我的分享官销售前十（月）',
        titArr: [{ tit: '', class: 'tx1' },
        { tit: '分享官', class: 'tx2' },
        { tit: '订单数', class: 'tx4' },
        { tit: '交易总额 (元)', class: 'tx5' }],
        list: [],
      },

    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getorInfo()
      this.getorderlist()
    },
    // 查询分享官下级汇总信息
    getorInfo() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/sub/summary`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data

              this.setData({
                tpData: {
                  list: [
                    {
                      tit: '我的分享官\n订单数(月) ',
                      subval: `上月${common.numSeparateFormat(result.orderCountForLastMonth)}`,
                      mvalue: common.numSeparateFormat(result.orderCountForThisMonth),
                      url: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/fxlist/index?type=1`,
                    },
                    {
                      tit: '我的分享官\n订单总额(日) ',
                      mvalue: common.numSeparateFormat(parseFloat(result.saleAmountForThisDay).toFixed(2)),
                      subval: `昨日${common.numSeparateFormat(parseFloat(result.saleAmountForLastDay).toFixed(2))}`,
                      url: '',
                    },
                    {
                      tit: '\n新增分享官 (月)',
                      mvalue: common.numSeparateFormat(result.newSubCount),
                      subval: `上月${common.numSeparateFormat(result.newSubCountLastMonth)}`,
                      url: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/fxlist/index?type=2`,
                    },
                  ],
                  tit: '我的分享官订单总额 (元)',
                  subtit: common.numSeparateFormat(parseFloat(result.saleAmountForThisMonth).toFixed(2)),
                },
              })

            } else {
              common.showToast(res?.d?.msg || '请求失败')
            }
          },
        }
      )
    },
    getorderlist() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/sub/sale/top`
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              result.map((item) => {
                item.orderCount = common.numSeparateFormat(item.orderCount)
                item.saleQuantity = common.numSeparateFormat(item.saleQuantity)
                item.realName = item.userName
              })
              this.setData({
                ['rankData.list']: result,
              })

            } else {
              this.setData({
                ['rankData.list']: [],
              })

            }
          },
          errorCallback: err => {
            this.setData({
              ['rankData.list']: [],
            })
            common.showToast(err?.d?.msg || '请求失败')
          },
        }
      )
    },



  }))