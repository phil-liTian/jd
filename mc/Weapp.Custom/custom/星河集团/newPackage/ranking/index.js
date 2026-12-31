const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tabList: [],
      list: [],
      tabIndex: 0,
      id: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        id: options.id ? options.id : 0,
      })
      this.getBillboardList()
    },
    tabTap: function (e) {
      let index = e.currentTarget.dataset.index
      let tabList = this.data.tabList
      tabList.forEach((ele, idx) => {
        ele.select = index == idx
      })
      this.setData({
        list: tabList[index].data,
        tabList,
        index,
      })
      this.getBillboardDetails(tabList[index].Id, index)
    },

    getBillboardList: function () {
      let self = this
      let id = this.data.id
      let tabIndex = this.data.tabIndex
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHeAPI/GetBillboardList`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (res.d && res.d.bizCode == 1 && res.d.data) {
              res.d.data.forEach((ele, index) => {
                ele.select = id > 0 ? (id == ele.Id ? true : false) : index == 0
                tabIndex = id > 0 ? (id == ele.Id ? index : 0) : 0
              })
              self.setData({
                tabList: res.d.data,
                tabIndex,
              })
              if (res.d.data.length > 0) {
                self.getBillboardDetails(id > 0 ? id : res.d.data[0].Id, tabIndex)
              }
              if (id > 0) {
                var query = wx.createSelectorQuery().in(self)
                query
                  .select('#tab_' + id)
                  .boundingClientRect(function (rect) {
                    if (rect) {
                      let left = rect.left - rect.width
                      wx.createSelectorQuery()
                        .select('#scrollview')
                        .node()
                        .exec(res => {
                          const scrollView = res[0].node
                          scrollView.scrollTo({ left: left, animated: true })
                        })
                    }
                  })
                  .exec()
              }
            }
            if (res.d.data.length == 0) {
              common.showToast('暂无榜单数据')
            }
          },
          errorCallback: function (res) {
            common.showToast(res.e)
          },
        },
      )
    },
    getBillboardDetails: function (id, index) {
      if (this.data.tabList[index].data) {
        return
      }
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHeAPI/GetBillboardDetails`,
        {
          MallID: getApp().globalData.mallId,
          id,
        },
        {
          successCallback: function (res) {
            if (res.d && res.d.bizCode == 1 && res.d.data) {
              res.d.data.forEach(ele => {
                ele.RefPhoto = common.formatImgUrl(ele.RefPhoto, 160, 160, 1, 80)
                ele.cost = ele.Price ? '￥' + ele.Price : ''
                ele.cost += ele.Price && ele.Bonus ? ' + ' : ''
                ele.cost += ele.Bonus ? ele.Bonus + getApp().globalData.jifen : ''
                switch (ele.Type) {
                  case 1:
                    ele.btStr = '去购买'
                    break
                  case 2:
                    ele.btStr = '去看看'
                    break
                  case 3:
                    ele.btStr = '去兑换'
                    break
                }
              })
              let tabList = self.data.tabList
              tabList[index].data = res.d.data
              self.setData({
                list: res.d.data,
                tabList,
              })
            }
            if (res.d.data.length == 0) {
              common.showToast('暂无该榜单数据')
            }
          },
          errorCallback: function (res) {
            common.showToast(res.e)
          },
        },
      )
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: '精选榜单',
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: '精选榜单',
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  }),
)
