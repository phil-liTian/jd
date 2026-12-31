// views/activity/record/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const { getIceCreamMuseumConfig, getMyCouponForIceCreamMuseum } = require('../../../extra/apis/iceCreamMuseum/index')
const { getDZSignOrderListByCouponIds } = require('../../../extra/apis/active')
import { getMallExtentionConfig } from '../../../extra/apis/common'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      activeId: '',
      couponList: [],
      isAll: false,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      // 全部、待支付、待使用、已使用、关闭交易
      navList: [
        {
          name: '全部',
          type: 0,
        },
        {
          name: '待支付',
          type: 4,
        },
        {
          name: '待使用',
          type: 'coupon1',
        },
        {
          name: '已使用',
          type: 'coupon2',
        },
        {
          name: '关闭交易',
          type: 3,
        },
      ],
      currentTab: '0',
      searchType: 0, //类型
      pageIndex: 1, //页数
      pageSize: 10, //数量
      over: false, //是否结束加载数据（正常）
      loading: false, //加载状态
      list: [],
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      currentTime: '',
      setTimeInterval: '',
      timer: 0,
      timeDiff: 0,
      changeTimes: 1, // 修改次数
    },
    changeTime(e) {
      const { domain, mallId } = getApp().globalData
      const { item } = e.currentTarget.dataset
      if (this.data.changeTimes <= item.ChangeQuantity) {
        return
      }

      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', item)
      common.goRoutePage(
        `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/changeTime?orderId=${item.OrderID}&id=${item.PromotionID}&SessionID=${item.SessionID}`,
      )
    },

    /**
     * 生命周期函数--监听页面加载
     */
    async onLoad() {
      const { domain, mallId } = getApp().globalData
      const homeUrl = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/index`
      this.setData({ homeUrl, jifen: getApp().globalData.jifen })
      this.getChangeTimes()
      this.data.getDiscountConfigPromise = getMallExtentionConfig({
        ConfigKey: 'QTTGL_IceCream_OrderResultGroupConfig',
      })
    },
    getChangeTimes() {
      getMallExtentionConfig({
        ConfigKey: 'Qttgl_IceCream_changeOrderTimes',
      }).then(res => {
        if (res.d) {
          this.setData({
            changeTimes: res.d.ConfigValue || 1,
          })
        }
      })
    },
    async getConfig() {
      await getIceCreamMuseumConfig({}).then(res => {
        if (!res.d) {
          return
        }
        this.data.activeId = res.d.ActivityCategoryID
      })
    },
    getSignList: function(clear) {
      let over = this.data.over
      let loadText = this.data.loadText
      let hasLoadingText = this.data.hasLoadingText
      let hasNoDataText = this.data.hasNoDataText
      let pageIndex = this.data.pageIndex
      let currentTime = this.data.currentTime
      let timer = this.data.timer
      let timeDiff = this.data.timeDiff
      let list = clear ? [] : this.data.list
      let that = this
      if (over) {
        return
      }
      this.setData({
        loading: true,
        // loadText: '正在加载中..',
        hasLoadingText: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var postData = {
        CategoryID: this.data.activeId,
        MallID: getApp().globalData.mallId,
        SearchType: this.data.searchType,
        PageIndex: pageIndex,
        PageSize: this.data.pageSize,
        Version: 2,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetSignListV2', postData, {
        successCallback(res) {
          if (!res.d) {
            return
          }
          that.setData({
            isSupportBilling: res.d.IsSupportBilling,
          })
        },
      })

      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetDZSignOrderList', postData, {
        successCallback: function(res) {
          if (res != null) {
            var result = res.d
            if (result.length < that.data.pageSize) {
              over = true
              loadText = '以上为全部'
              hasLoadingText = true
              that.setData({
                over: over,
                loadText: loadText,
                hasLoadingText: hasLoadingText,
                hasNoDataText: false,
              })
              if (result.length == 0) {
                if (pageIndex == 1) {
                  hasLoadingText = false
                  hasNoDataText = true
                  that.setData({
                    hasNoDataText: hasNoDataText,
                    hasLoadingText: hasLoadingText,
                  })
                }
                wx.hideLoading()
                return
              }
            }
            pageIndex += 1

            if (result.length > 0) {
              clearInterval(that.data.setTimeInterval)
              timer = 0
              that.setData({
                timer: timer,
              })
              for (var i = 0; i < result.length; i++) {
                if (i == 0) {
                  currentTime = result[i].CurrentTime
                  let now = Date.now()
                  timeDiff = now - +new Date(currentTime)
                }
                result[i].Photo = common.formatImgUrl(result[i].Photo, 160, 200, 1, 100, 'jpg')
                result[i].OperationTime = common.dateFormat(result[i].OperationTime, 'yyyy-MM-dd HH:mm:ss')
                const { domain, mallId } = getApp().globalData
                // eslint-disable-next-line max-len
                let href = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/sign-up-detail?id=${result[i].PromotionID}&oid=${result[i].OrderID}&sessionid=${result[i].SessionID}`

                result[i].href = href
                list.push(result[i])
              }
              that.timeInterval()
            }
            that.setData({
              list: list,
              pageIndex: pageIndex,
              currentTime: currentTime,
              timeDiff: timeDiff,
              loading: false,
            })
          }
          wx.hideLoading()
        },
        errorCallback: function(res) {
          wx.hideLoading()
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
          wx.hideLoading()
        },
      })
    },

    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    countDown: function() {
      let list = this.data.list
      if (list.length == 0) {
        return
      }
      let timer = this.data.timer
      let currentTime = this.data.currentTime
      for (var i in list) {
        let expire = list[i].ExpireTime
        if (!common.isNullOrEmpty(expire)) {
          let operation = list[i].OperationTime
          let nowTimw = new Date(currentTime) //当前时间
          let expireTime = new Date(expire) //过期时间
          let timeDifference = expireTime.getTime() - nowTimw.getTime() - timer //时间差的毫秒数
          let leave1 = timeDifference % (24 * 3600 * 1000)
          //计算相差分钟数
          let leave2 = leave1 % (3600 * 1000) //计算小时数后剩余的毫秒数
          let minutes = Math.floor(leave2 / (60 * 1000))
          //计算相差秒数
          let leave3 = leave2 % (60 * 1000) //计算分钟数后剩余的毫秒数
          let seconds = Math.round(leave3 / 1000)
          if (minutes <= 0) {
            minutes = 0
          }
          if (seconds == 60) {
            minutes += 1
            seconds = 0
          }
          if (minutes == 0 && seconds <= 0) {
            seconds = 0
          }
          list[i].times = minutes + '分' + seconds + '秒'
          if (minutes == 0 && seconds == 0) {
            list[i].OrderStatus = 6
          }
        }
      }
      timer += 1000
      this.setData({
        list: list,
        timer: timer,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    async onShow() {
      if (this.data.list != null && this.data.list.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        let currentTime =
          new Date(dateNow).toLocaleDateString() +
          ' ' +
          new Date(dateNow).getHours() +
          ':' +
          new Date(dateNow).getMinutes() +
          ':' +
          new Date(dateNow).getSeconds()
        this.setData({
          currentTime: currentTime,
        })
        this.timeInterval()
      }
      await this.getConfig()
      this.data.pageIndex = 1
      if ([0, 1, 4].includes(+this.data.currentTab)) {
        this.getSignList(true)
      } else {
        this.getListByCoupon(true)
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      const { list, pageIndex, isAll, loading } = this.data
      if (loading) {
        return
      }
      if (list.length % pageIndex === 0 && !isAll) {
        this.data.pageIndex += 1
        if ([0, 1, 4].includes(+this.data.currentTab)) {
          this.getSignList()
        } else {
          this.getListByCoupon()
        }
      }
    },

    //tab切换
    checkednav: function(e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        hasLoadingText: false,
      })
      /* 全部、代支付、交易关闭 走订单
         待使用、已使用 走券 */
      if (this.data.currentTab === index) {
        return
      }
      let searchType = this.data.navList[index].type
      this.setData({
        currentTab: index,
        searchType: searchType,
        pageIndex: 1,
        over: false,
        list: [],
      })
      if ([0, 1, 4].includes(index)) {
        this.getSignList()
      } else {
        this.getListByCoupon()
      }
    },
    async getListByCoupon(clear) {
      let { activeId, pageIndex, pageSize, currentTab, list } = this.data
      if (clear) {
        list = []
      }
      const { mallId, domain } = getApp().globalData
      const couponListRes = await getMyCouponForIceCreamMuseum({
        CategoryID: activeId,
        pageIndex,
        pageSize,
        SearchType: currentTab === 2 ? 1 : 3, // 1：可用券（与券包"可用券"列表一致）， 2：当前有效券（此时此刻该用户可以使用的券）， 3：历史券（不可用的券，已过期、已使用、已作废、已删除等），
        orderField: 1,
      })
      const couponList = couponListRes?.d || []

      this.setData({
        couponList: couponList,
        loadText: couponList.length < pageSize ? '以上为全部' : '正在加载中..',
        hasNoDataText: couponList.length === 0 && pageIndex === 1,
        isAll: couponList.length < pageSize,
      })
      if (couponList.length) {
        getDZSignOrderListByCouponIds({
          CategoryID: activeId,
          pageIndex: 1,
          pageSize: 20,
          CouponIDList: couponListRes?.d?.map(n => n.CouponID),
          SearchType: 0,
        }).then(res => {
          const nextList = res?.d?.map(n => ({
            ...n,
            Photo: common.formatImgUrl(n.Photo, 160, 200, 1, 100, 'jpg'),
            OperationTime: common.dateFormat(n.OperationTime, 'yyyy-MM-dd HH:mm:ss'),
            href: `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/sign-up-detail?id=${n.PromotionID}&oid=${n.OrderID}&sessionid=${n.SessionID}`,
          }))
          this.setData({
            loadText: nextList.length < pageSize ? '以上为全部' : '正在加载中..',
            list: list.concat(nextList),
            hasLoadingText: list.length < pageSize,
          })
        })
      }
    },
    invoice: function() {
      const { domain, mallId } = getApp().globalData
      let myActivity = `${domain}a/hui/${mallId}/activity/invoice`
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', `${this.domain}a/hui/${getApp().globalData.mallId}/activity/invoice`)
      common.goRoutePage(myActivity)
    },
    invoiceRecord: function() {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/list/index`)
      const { domain, mallId } = getApp().globalData
      let myActivity = `${domain}a/invoicecenter/${mallId}/invoice/list/index`
      common.goRoutePage(myActivity)
    },
    gotoDiscount(e) {
      const { activityId } = e.currentTarget.dataset
      this.data.getDiscountConfigPromise.then(res => {
        const { domain, mallId } = getApp().globalData
        const tuanListUrl = `${domain}a/tuan/${mallId}/tuan/index?cid=`
        const { discountActivityId, discountCategoryId, normalCategoryId } = JSON.parse(res?.d?.ConfigValue || {})
        /* 使用优惠团购分类 */
        if (discountActivityId.includes(activityId)) {
          common.goRoutePage(tuanListUrl + discountCategoryId)
        } else {
          common.goRoutePage(tuanListUrl + normalCategoryId)
        }
      })
    },
  }),
)
