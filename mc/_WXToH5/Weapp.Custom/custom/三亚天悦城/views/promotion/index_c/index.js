// views/promotion/index_c/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      tabdata: [
        '热门活动', '积分兑换', '领券中心',
      ],
      curtab: 0,
      actidata: [], // 活动数据
      giftdata: [],// 积分换礼数据
      promdata: [],// 优惠数据
      bgpic: {}, // 头图
      dataNone: false, // 暂无数据
      isshowmore: false, // 是否显示查看更多
      jifen: getApp().globalData.jifen,
      actilistUrl: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1&cateID=0&orderF=5&subCateID=-1&isNew=true`,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      this.getBg()
      this.getLastData(1, () => {
        this.getactilist(1)
      })
    },

    // 切换tab
    changelist (e) {
      let idx = e.currentTarget.dataset.index
      let dataNone = this.data.dataNone
      let isshowmore = this.data.isshowmore
      if (idx === 0) {
        this.getactilist(1)
      } else if (idx === 1) {
        this.getgiftlist()
      } else if (idx === 2) {
        this.getLastData(2, () => {
          this.getactilist(2)
        })
      } else {
        dataNone = false
      }
      this.setData({
        curtab: idx,
        dataNone,
        isshowmore,
      })
    },

    // 获取活动|优惠列表
    getactilist (num) {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: num,
        pageIndex: 1,
        pageSize: 10,
        dataType: 0,
        orderField: 1,
      }
      let dataNone = this.data.dataNone
      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, postData, {
        successCallback: (res) => {
          wx.hideLoading()
          let result = res.d
          let actidata = this.data.actidata
          let actiData = this.data.actiData
          let promdata = this.data.promdata
          let promData = this.data.promData
          let PromotionModelList = result.PromotionModelList
          let isshowmore = this.data.isshowmore
          let moreUrl = this.data.moreUrl
          let lastData = this.data.lastData
          if (!common.isNullOrEmpty(PromotionModelList)) {
            PromotionModelList.forEach((item => {
              item.imgUrl = num == 1 ? common.formatImgUrl(item.Photo, 200, 200, 1, 100, '_raw') : common.formatImgUrl(item.Photo, 123, 123, 1, 80)
              item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
            }))

            // 活动列表
            if (num == 1) {
              actiData = lastData && lastData.length > 0 ? PromotionModelList.concat(lastData) : PromotionModelList
              actidata = actiData.slice(0, 4)
              PromotionModelList.forEach((item => {
                if (item.Version == 2) {
                  item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${item.ID}`
                } else {
                  item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${item.ID}`
                }
                if (item.Status == 1) {
                  item.tagName = '进行中'
                } else if (item.Status == 2) {
                  item.tagName = '即将开始'
                } else if (item.Status == 3) {
                  item.tagName = '已结束'
                }
              }))
              if (actiData.length === 0) {
                dataNone = true
                isshowmore = false
              } else if (actiData.length > 4) {
                dataNone = false
                isshowmore = true
                moreUrl = this.data.actilistUrl
              } else {
                dataNone = false
                isshowmore = false
              }
              this.setData({
                actiData,
                actidata,
                isshowmore,
                moreUrl,
                dataNone,
              })
              return
            }

            // 优惠列表
            if (num == 2) {
              promData = lastData && lastData.length > 0 ? PromotionModelList.concat(lastData) : PromotionModelList
              promdata = promData.slice(0, 4)
              PromotionModelList.forEach((item => {
                item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${item.ID}`
                if (item.Status == 1) {
                  item.tagName = '进行中'
                } else if (item.Status == 2) {
                  item.tagName = '即将开始'
                } else if (item.Status == 3) {
                  item.tagName = '已结束'
                }
              }))
              if (promData.length === 0) {
                dataNone = true
                isshowmore = false
              } else if (promData.length > 4) {
                isshowmore = true
                dataNone = false
                moreUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2&cateID=0&orderF=5&subCateID=-1&isNew=true`
              } else {
                dataNone = false
                isshowmore = false
              }

              this.setData({
                promData,
                promdata,
                isshowmore,
                moreUrl,
                dataNone,
              })
            }
          } else {
            // 活动列表只有往期数据
            if (num == 1) {
              if (lastData.length > 4) {
                dataNone = false
                isshowmore = true
                moreUrl = this.data.actilistUrl
                actidata = lastData.slice(0, 4)
              } else if (lastData.length <= 4 && lastData.length > 0) {
                dataNone = false
                isshowmore = false
                actidata = lastData
              } else {
                dataNone = true
                isshowmore = false
              }
            } else if (num == 2) {
              if (lastData.length > 4) {
                dataNone = false
                isshowmore = true
                moreUrl = this.data.actilistUrl
                promdata = lastData.slice(0, 4)
              } else if (lastData.length <= 4 && lastData.length > 0) {
                dataNone = false
                isshowmore = false
                promdata = lastData
              } else {
                dataNone = true
                isshowmore = false
              }
            } else {
              dataNone = true
              isshowmore = false
            }
            this.setData({
              actidata,
              promdata,
              dataNone,
              isshowmore,
              moreUrl,
            })
          }
        },
        errorCallback: (res) => {
          wx.hideLoading()
          wx.showToast({
            title: typeof (res.e) === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },

    /**
   * 获取往期活动优惠数据
   */
    getLastData (num, callback) {
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: num,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
        dataType: 1,
        orderField: 5,
      }
      this.setData({
        loading: false,
      })

      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, postData, {
        successCallback: (res) => {
          let PromotionModelList = res.d?.PromotionModelList
          if (!common.isNullOrEmpty(PromotionModelList)) {
            PromotionModelList.forEach((item => {
              item.imgUrl = common.formatImgUrl(item.Photo, 200, 200, 1, 80)
              item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
              if (item.Version == 2) {
                item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${item.ID}`
              } else {
                item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${item.ID}`
              }
              if (item.Status == 1) {
                item.tagName = '进行中'
              } else if (item.Status == 2) {
                item.tagName = '即将开始'
              } else if (item.Status == 3) {
                item.tagName = '已结束'
              }
            }))
            this.setData({
              lastData: PromotionModelList,
            })
          }
          callback && callback()
        },
        errorCallback: (res) => {
          this.setData({
            lastData: [],
          })
          callback && callback()
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    // 获取积分换礼列表
    getgiftlist () {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: 10,
        cid: 0,
        bs: 0,
        ce: 0,
      }
      common.invokeAPI(`${api.ApiRootUrl_Gift}giftmanager/GetGiftInfoList`, postData, {
        successCallback: (res) => {
          wx.hideLoading()
          let result = res.d
          let dataNone = this.data.dataNone
          let giftdata = this.data.giftdata
          let isshowmore = this.data.isshowmore
          let arr = []
          let moreUrl = this.data.moreUrl
          if (!common.isNullOrEmpty(result)) {
            result.map((item) => {
              let imgUrl = common.formatImgUrl(item.p, 340, 280, 1)
              if (item.iht) {
                imgUrl = common.formatImgUrl(item.tn, 340, 280, 1)
              }
              var integral = item.IsVipPrice ? item.DiscountBonus : item.b
              var payMoney = item.IsVipPrice ? item.DiscountPayMoney : item.PayMoney
              var marketPrice = item.MarketPrice
              arr.push({
                id: item.id,
                img: imgUrl,
                title: item.n,
                integralOrg: integral,
                integral: common.numSeparateFormat(integral),
                href: `${getApp().globalData.domain}/a/gift/detail?gid=${item.id}`,
                stock: item.sc,
                payType: item.PayType,
                payMoneyOrg: payMoney,
                payMoney: common.numSeparateFormat(payMoney),
                IsVipPrice: item.IsVipPrice,
                marketPrice: marketPrice,
                IsAboutBegin: item.IsAboutBegin,
                LimitStockType: item.LimitStockType,
                LimitStockCount: item.LimitStockCount,
              })
            })
            moreUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`
          }
          giftdata = arr.slice(0, 4)
          if (arr.length === 0) {
            dataNone = true
            isshowmore = false
          } else if (arr.length > 4) {
            isshowmore = true
            dataNone = false
          } else {
            dataNone = false
            isshowmore = false
          }
          this.setData({
            giftdata,
            dataNone,
            isshowmore,
            moreUrl,
          })
        },
        errorCallback: (res) => {
          wx.hideLoading()
          wx.showToast({
            title: typeof (res.e) === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },

    // 头图配置
    getBg () {
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, {
        MallID: getApp().globalData.mallId,
        templateName: '三亚天悦-活动',
      }, {
        successCallback: (res) => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d?.data)) {
            let result = res.d.data
            let bgpic = this.data.bgpic
            bgpic.pic = common.formatImgUrl(result[0].elementList[0].property.module1ele0.value, 750, 716, 1, 100)
            bgpic.url = result[0].elementList[0].linkConfig.url
            this.setData({
              bgpic,
            })
          }
        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom () {

    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {

    },
  }))