const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      randomColor: 'color1',
      medalList: [],
      activeIndex: 0,
      classifiList: [],
      classifiId: '',
      NickName: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this._getUserInfo()
      this._getRandom()
      this._getClassifi()
      this._getMedals()
    },
    _getUserInfo() {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, params, {
        successCallback: res => {
          const NickName = res.d.NickName
          this.setData({
            NickName,
          })
        },
      })
    },
    _getClassifi() {
      const params = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/custom/medal/getMedalClassifyList`, params, {
        successCallback: res => {
          console.log('分類', res)
          const classifiList = res.d
          for (const item of classifiList) {
            item.logo = common.formatImgUrl(item.logo, 25, 25, 1, 100, 'png')
          }
          this.setData({
            classifiList,
          })
        },
      })
    },
    _getRandom() {
      const random = Math.floor(Math.random() * 12) //可均衡获取0到11的随机整数。
      // 0-2  3-5  6-8  9-11
      if (random >= 0 && random <= 2) {
        this.setData({
          randomColor: 'color1',
        })
      } else if (random >= 3 && random <= 5) {
        this.setData({
          randomColor: 'color2',
        })
      } else if (random >= 6 && random <= 8) {
        this.setData({
          randomColor: 'color3',
        })
      } else if (random >= 9 && random <= 11) {
        this.setData({
          randomColor: 'color4',
        })
      }
    },
    changeAll() {
      this.setData({
        classifiId: '',
      })
      this._getMedals()
    },
    changeTab(e) {
      const { item } = e.currentTarget.dataset
      const id = item.id
      this.setData({
        classifiId: id,
      })
      this._getMedals()
    },
    async _getMedals() {
      const params = {
        mallId: getApp().globalData.mallId,
        timeType: 'Y',
        timeSpan: 1,
        classifyId: this.data.classifiId,
      }
      const medals = await common.invokeAPI(`${getApp().globalData.domain}api/medal/custom/medal/getMedalList`, params)
      console.log('勋章列表', medals)
      const medalList = medals.d
      const param = {
        MallID: getApp().globalData.mallId,
      }
      const customMedal = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/Sanlitun/medaConfig`, param)
      const customMedalList = customMedal.d.data
      for (const item of medalList) {
        item.photo = common.formatImgUrl(item.photo)

        for (const ele of customMedalList) {
          if (item.id === ele.medalId) {
            if (!item.hasObtained) {
              item.photo = common.formatImgUrl(ele.greyMedalImg)
            }
          }
        }
      }
      this.setData({
        medalList,
      })
    },
    gotoHisMedal() {
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/TGL/historyMedals`
      common.goRoutePage(url)
    },
    gotoDetail(e) {
      const medalId = e.currentTarget.dataset.medalid
      const hasread = e.currentTarget.dataset.hasread
      this._markMedal(medalId)
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/TGL/medalDetail?medalId=${medalId}&hasread=${hasread}`
      common.goRoutePage(url)
    },

    //标记
    _markMedal(medalId) {
      const params = {
        mallId: getApp().globalData.mallId,
        medalId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/custom/medal/updateMedalReadStatus`, params, {
        success: res => {},
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
