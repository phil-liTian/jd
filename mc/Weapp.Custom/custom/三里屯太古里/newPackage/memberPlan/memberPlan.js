const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      activeIndex: 0,
      dataList: [],
      cardIndex: 0,
      cardList: ['银卡', '金卡', '黑卡', '黑钻卡'],
      cardImgList: [],
      parkIndex: 0,
      parkList: ['线上停车缴费', '无感停车'],
      parkImgList: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getModule()
    },

    // 获取定制模块
    getModule () {
      wx.showLoading()
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '太古里-会员计划页',
      }
      let cardImgList = []
      let parkImgList = []
      let dataList = []
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback: res => {
          const data = res.d.data
          data?.forEach((item) => {
            let property = item.elementList[0].property
            if (item.show) {
              dataList.unshift({
                name: item.name?.length === 4 ? `${item.name.slice(0, 2)} ${item.name.slice(2)}` : item.name,
                imgUrl: property?.imgUrl?.value,
              })
              if (item.name === '会员权益') {
                cardImgList[0] = property.card1.value
                cardImgList[1] = property.card2.value
                cardImgList[2] = property.card3.value
                cardImgList[3] = property.card4.value
              }
              if (item.name === '会员停车') {
                parkImgList[0] = property.parkImg1.value
                parkImgList[1] = property.parkImg2.value
              }
            }
          })
          this.setData({
            cardImgList,
            parkImgList,
            dataList,
          })
        },
      })
      wx.hideLoading()
    },

    // 活动/咨询切换
    checkRaido (e) {
      let { index, mark } = e.currentTarget.dataset
      if (mark === 'label') {
        this.setData({
          activeIndex: +index,
        })
      } else if (mark === 'card') {
        this.setData({
          cardIndex: +index,
        })
      } else if (mark === 'park') {
        this.setData({
          parkIndex: +index,
        })
      }
      // console.log('e', e, index)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      console.log('页面上拉触底事件的处理函数')
    },

    /**
   * 用户点击右上角分享
   */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      return {
        title: this.data.title,
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.title,
      }
    }
  })
)
