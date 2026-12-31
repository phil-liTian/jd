// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      oStatus: [
        { name: '下级经营', realValue: 0, type: 'chooseTabs' },
        { name: '用户经营', realValue: 0, type: 'chooseTabs' },
        { name: '私定下单', realValue: 0, type: 'chooseTabs' },
      ],
      vtabs: ['累计', '本月', '本年'],
      tabidx: 0,
      sindex: 0,
      namelist: [],
      datalist: [],
      totaldata: {},
      utype: 2,

    },
    tabchange(e) {
      if (e.detail.curType === 'chooseTabs') {
        if (this.data.tabidx.value === e.detail.curIndex) return
        let vtabs = this.data.vtabs
        this.setData({
          vtabs,
          tabidx: e.detail.curIndex,
        })
        this.getlist(e.detail.curIndex, this.data.sindex + 1)
      }
    },
    changevtabs(e) {
      let index = e.currentTarget.dataset.index
      if (this.data.sindex === index) return
      this.setData({
        sindex: index,
      })
      this.getlist(this.data.tabidx, this.data.sindex + 1)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getlist(0, 1)
    },
    getlist(tab, num) {
      wx.showLoading({ title: '加载中', mask: true })
      let url = ''
      if (tab === 0) {
        url = `${getApp().globalData.domain}api/distribution/report/distributor/forSub`
      } else if (tab === 1) {
        url = `${getApp().globalData.domain}api/distribution/report/distributor/forMember`
      } else if (tab === 2) {
        url = `${getApp().globalData.domain}api/distribution/report/distributor/forPickup`
      }
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId, type: num,
        },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              const nameArr = result.itemList.map((item, index) => {
                return { productName: item.productName, refSkuName: item.refSkuName, clanames: `barcolumn-${index}` }
              })
              this.setData({
                namelist: nameArr,
              })
              wx.nextTick(async () => {
                for (let i = 0; i < nameArr.length; i++) {
                  const resE = await this.queryElementInfoSync(`.barcolumn-${i}`)
                  nameArr[i].cbarhgt = parseInt(resE?.height)
                  result.itemList[i].cbarhgt = parseInt(resE?.height)
                }
                this.setData({
                  datalist: [...result.itemList],
                  totaldata: result,
                })
              })

            } else {
              this.setData({
                namelist: [],
                datalist: [],
              })
            }
          },
          errorCallback: err => {
            wx.hideLoading()
          },
        }
      )
    },
    queryElementInfoSync(ele) {
      return new Promise((resolve) => {
        // const dom = wx.createSelectorQuery()
        wx.createSelectorQuery()
          .select(ele)
          .boundingClientRect((res) => {
            if (res !== null) {
              resolve(res)
            } else {
              resolve(null)
            }
          })
          .exec()
      })
    },
  }))