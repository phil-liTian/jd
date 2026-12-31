// views/shopping/winegroup/mygroup/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      wListData: null, // 酒局列表数据
      TacID: '', // 活动ID
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let TacID = this.data.
        TacID = options.TacID ? options.TacID : ''
      this.setData({
        TacID,
      })
    },

    // 获取酒局列表数据
    getOrderlist () {
      var postData = {
        MallID: getApp().globalData.mallId,
        TacID: this.data.TacID,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/GetMyWineList`
      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d) && res.d.length > 0) {
            let olist = res.d
            olist.map((item) => {
              item.ParticipantList.map((citem) => {
                citem.HeadImg = common.formatImgUrl(citem.HeadImg, 48, 48, 1, 100, '_raw')
              })
              if (item.ParticipantCount < 5) {
                let oitem = {
                  NickName: '待入席',
                  HeadImg: 'https://i1.mallcoo.cn/sp_mall/7593fdc7-02bc-4765-b4e4-c69ae734f3a9.png',
                }
                // 不够5个的填充位置
                let onum = 5 - item.ParticipantCount
                let narr = new Array(onum)
                let b = narr.fill(oitem, 0, onum)
                item.ParticipantList.push(...b)
              }
            })
            this.setData({
              wListData: olist,
            })
          } else {
            this.setData({
              wListData: [],
            })
          }
        },
      })
    },

    // 跳转去下单
    gotoorder (e) {
      let isorder = e.currentTarget.dataset.isorder
      let wineid = e.currentTarget.dataset.wineid
      if(!isorder){
        let confirmUrl = `${this.domain}a/shopping/${getApp().globalData.mallId}/Order/Confirm?wineid=${wineid}&IsTastWine=true`
        common.goRoutePage(confirmUrl)
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getOrderlist()
    },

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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () { },
  })
)
