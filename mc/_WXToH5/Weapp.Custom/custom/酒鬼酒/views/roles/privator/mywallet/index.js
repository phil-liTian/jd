// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      info: {
        mboxCon: [],
        tit: '待结算收入（元）',
        titSub: '',
      },
      list: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getorInfo()
      this.getorderlist()
    },
    getorInfo() {
      let url = `${getApp().globalData.domain}api/distribution/wallet/summary`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              this.setData({
                info: {
                  mboxCon: [
                    {
                      tit: '累计收入(元)',
                      mvalue: parseFloat(result.totalAmt).toFixed(2),
                    },
                    {
                      tit: '今日收入(元)',
                      mvalue: parseFloat(result.todayAmt).toFixed(2),
                    },
                    {
                      tit: '本月收入(元)',
                      mvalue: parseFloat(result.thisMonthAmt).toFixed(2),
                    },
                  ],
                  tit: '待结算收入（元）',
                  titSub: common.numSeparateFormat(parseFloat(result.awaitingAmt).toFixed(2)),
                },
              })

            } else {
              common.showToast(res?.d?.msg || '申请失败')
            }
          },
        }
      )
    },
    getorderlist() {
      let url = `${getApp().globalData.domain}api/distribution/wallet/xact/list`
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId,
          pageSize: 1,
          pageIndex: 10,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res?.d?.data
              result.forEach((item) => {
                item.typeText = item.title
                item.side = 1
                item.amount = item.payAmt
                item.sideText = item.subTitle
              })

            } else {
              this.setData({
                list: [],
              })
              common.showToast(res?.d?.msg || '请求失败')
            }
          },
          errorCallback: err => {
            this.setData({
              list: [],
            })
            common.showToast(err?.d?.msg || '请求失败')
          },
        }
      )
    },



  }))