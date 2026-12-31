const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
import { getMyOrder } from '../../../../extra/apis/order/order'
import { queryCMemberInfo } from '../../../../extra/extraUtils/extraUtils'
import { orderTypes } from './config'
const headBarHeight = getApp().globalData.statusBarHeight + 44
const scrollHeight = getApp().globalData.windowHeight
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      scrollHeight: scrollHeight,
      headBarHeight: headBarHeight,
      tabs: [
        {
          title: '全部',
          value: 0,
        },
        {
          title: '待支付',
          value: 1,
        },
        {
          title: '已支付',
          value: 2,
        },
        {
          title: '订单关闭',
          value: 3,
        },
      ],
      orders: [
        {
          PageSize: 8,
          PageNum: 1,
          loadMore: true,
          list: [],
        },
        {
          PageSize: 8,
          PageNum: 1,
          loadMore: true,
          list: [],
        },
        {
          PageSize: 8,
          PageNum: 1,
          loadMore: true,
          list: [],
        },
        {
          PageSize: 8,
          PageNum: 1,
          loadMore: true,
          list: [],
        },
      ],
      activeTab: 0,
      triggered: false,
      loadMore: true,
      userToken: null,
    },
    onLoad: function() {
      this.getMyOrder()
    },
    onTabCLick() {},
    // 切换tabs刷新数据
    onChange(e) {
      const index = e.detail.index
      this.setData({
        activeTab: index,
      })
      // 存在数据则不请求
      if (this.data.orders[index]?.list?.length) {
        return
      }
      this.refresh()
    },
    // 加载更多
    async getMyOrder(refresh = true) {
      wx.showLoading({
        title: '内容加载',
        mask: true,
      })
      let data = {
        MallId: getApp().globalData.mallId,
        Status: this.data.tabs[this.data.activeTab].value,
        PageNum: this.data.orders[this.data.activeTab].PageNum,
        PageSize: this.data.orders[this.data.activeTab].PageSize,
      }
      // 触底+1
      if (!refresh) {
        data.PageNum += 1
      }
      const res = await getMyOrder(data).finally(() => {
        this.setData({
          triggered: false,
        })
        wx.hideLoading()
      })
      if (Array.isArray(res?.d) && res.d.length) {
        res.d.forEach(order => {
          if (order.paymentCountdown && typeof order.paymentCountdown !== 'number') order.paymentCountdown = parseInt(order.paymentCountdown)
          order.orderStatus = parseInt(order.orderStatus)
          order.productImage = common.formatImgUrl(order.productImage)
          order.orderTypeStr = order?.orderType ? orderTypes[order.orderType] : ''
        })
        this.setData({
          [`orders[${this.data.activeTab}].list`]: refresh ? res.d : this.data.orders[this.data.activeTab].list.concat(res.d), // 刷新重置，加载合并
          [`orders[${this.data.activeTab}].PageNum`]: data.PageNum,
          [`orders[${this.data.activeTab}].loadMore`]: res.d.length === data.PageSize ? true : false, // 数据长度小于PageSize，不能loadMore
        })
        return
      }
      // 没有数据，不能loadMore
      this.setData({
        [`orders[${this.data.activeTab}].loadMore`]: false,
      })
    },
    onReady: function() {},
    /**
     * @description 下拉刷新
     */
    onRefresh() {
      if (this.data.triggered) return
      this.refresh()
    },
    /**
     * @description 触底加载
     */
    loadMore() {
      if (this.data.orders[this.data.activeTab].loadMore) {
        this.getMyOrder(false)
      }
    },
    /**
     * @description 刷新orderList
     */
    refresh() {
      this.setData({
        [`orders[${this.data.activeTab}].PageNum`]: 1,
        [`orders[${this.data.activeTab}].loadMore`]: true,
        [`orders[${this.data.activeTab}].list`]: [],
      })
      this.getMyOrder()
    },
    /**
     * @description 跳转订单详情页
     * @param {Object} e
     * @returns null
     */
    async goRoutePage(e) {
      let { oid, ordertype, skipurl } = e.currentTarget.dataset
      // 猫酷团购订单
      if (ordertype === '4' || ordertype === '5') {
        common.goRoutePage(this.domain + 'a/tuan/' + getApp().globalData.mallId + `/order/detail?oid=${oid}`)
        return
      }
      //跳转h5
      if (!this.data.userToken) {
        // 第一次跳转请求userToken
        wx.showLoading()
        const userToken = await queryCMemberInfo().finally(() => {
          wx.hideLoading()
        })
        this.setData({
          userToken,
        })
      }
      if (skipurl.indexOf('?') >= 0) {
        skipurl = skipurl + '&userMallToken=' + this.data.userToken
      } else {
        skipurl = skipurl + '?userMallToken=' + this.data.userToken
      }
      common.goRoutePage(skipurl, 'navigateTo', true)
    },
    /**
     * @description 倒计时结束重置状态
     * @param {*} e
     */
    countDownEnd(e) {
      const { index, oindex } = e.currentTarget.dataset
      this.setData({
        [`orders[${index}].list[${oindex}].paymentCountdown`]: 0,
        [`orders[${index}].list[${oindex}].orderStatus`]: 5,
        [`orders[${index}].list[${oindex}].orderStatusStr`]: '已取消',
      })
    },
  }),
)
