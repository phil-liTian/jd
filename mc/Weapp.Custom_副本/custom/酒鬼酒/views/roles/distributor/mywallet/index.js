// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      fellListData: {
        tit: '推广报酬',
        sub: '查看明细',
        list: [],
      },
      tpData: {},
      withDrawURL: `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/index`,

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
                tpData: {
                  list: [
                    {
                      tit: '累计收入(元)',
                      mvalue: parseFloat(result.totalAmt).toFixed(2),
                      url: '',
                    },
                    {
                      tit: '今日收入(元)',
                      mvalue: parseFloat(result.todayAmt).toFixed(2),
                      url: '',
                    },
                    {
                      tit: '本月收入(元)',
                      mvalue: parseFloat(result.thisMonthAmt).toFixed(2),
                      url: '',
                    },
                  ],
                  tit: '待结算收入（元）',
                  subtit: common.numSeparateFormat(parseFloat(result.awaitingAmt).toFixed(2)),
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
      let url = `${getApp().globalData.domain}api/distribution/wallet/xact/list`
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId,
          pageSize: 10,
          pageIndex: 1,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              let result = res?.d?.data
              this.setData({
                ['fellListData.list']: result,
              })

            } else {
              this.setData({
                ['fellListData.list']: [],
              })
              common.showToast(res?.d?.msg || '请求失败')
            }
          },
          errorCallback: err => {
            this.setData({
              ['fellListData.list']: [],
            })
            common.showToast(err?.d?.msg || '请求失败')
          },
        }
      )
    },
  }))