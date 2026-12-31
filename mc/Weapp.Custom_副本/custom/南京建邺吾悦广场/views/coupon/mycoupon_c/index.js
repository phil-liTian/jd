const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { getMyCouponList } from '../../../extra/apis/coupons/coupons'
import { getMallExtentionConfig } from '../../../extra/apis/vip'
import { queryCMemberInfo } from '../../../extra/extraUtils/extraUtils'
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
          title: '未使用',
          value: 1,
        },
        {
          title: '已使用',
          value: 2,
        },
        {
          title: '已失效',
          value: 3,
        },
      ],
      coupons: [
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
      userToken: null,
      triggered: false,
      bottomNavigationConfig: null,
      //埋点信息
      _st_data: {
        _cp: 'wsk_coupon/',
        _signid: 0,
        _tit: '',
      },
    },
    onLoad: function() {
      this.getMyCouponList()
      this.getBottomNavigationConfig()
    },
    onTabCLick() {},
    onChange(e) {
      const index = e.detail.index
      this.setData({
        activeTab: index,
      })
      // 存在数据则不请求
      if (this.data.coupons[index]?.list?.length) {
        return
      }
      this.getMyCouponList()
    },
    // 获取优惠券相关数据
    async getMyCouponList(refresh = true) {
      wx.showLoading({
        title: '内容加载',
        mask: true,
      })
      const data = {
        MallId: getApp().globalData.mallId,
        Status: this.data.tabs[this.data.activeTab].value,
        PageSize: this.data.coupons[this.data.activeTab].PageSize,
        PageNum: refresh ? 1 : this.data.coupons[this.data.activeTab].PageNum + 1, // 加载更多 PageNum + 1
      }
      const res = await getMyCouponList(data).finally(() => {
        this.setData({
          triggered: false,
        })
        wx.hideLoading()
      })
      if (Array.isArray(res?.d)) {
        res.d.forEach(coupon => {
          coupon.time = common.dateFormat(coupon.startDate, 'yyyy.MM.dd') + '－' + common.dateFormat(coupon.endDate, 'yyyy.MM.dd')
        })
        this.setData({
          [`coupons[${this.data.activeTab}].list`]: refresh ? res.d : this.data.coupons[this.data.activeTab].list.concat(res.d),
          [`coupons[${this.data.activeTab}].PageNum`]: res.d.length ? data.PageNum : data.PageNum - 1,
          [`coupons[${this.data.activeTab}].loadMore`]: res.d.length === data.PageSize ? true : false,
        })
        return
      }
      this.setData({
        [`coupons[${this.data.activeTab}].loadMore`]: false,
      })
    },
    async goRoutePage(e) {
      let { couponid, businesscode, skipurl } = e.currentTarget.dataset
      // 猫酷券
      if (businesscode === 'WYGC_FLAG') {
        common.goRoutePage(this.domain + 'a/coupon/' + getApp().globalData.mallId + '/MyCoupon/Details?couponID=' + couponid)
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
    // 底部导航图片跳转相遇页
    goInterest() {
      if (this.data.bottomNavigationConfig.routePath) {
        common.goRoutePage(this.data.bottomNavigationConfig.routePath)
      }
    },
    onReady: function() {},
    // 下拉刷新
    onRefresh() {
      if (this.data.triggered) return
      this.setData({
        [`coupons[${this.data.activeTab}].list`]: [],
      })
      this.getMyCouponList()
    },
    // 触底加载
    loadMore() {
      if (this.data.coupons[this.data.activeTab].loadMore) {
        this.getMyCouponList(false)
      }
    },
    // 获取底部导航图相关信息
    async getBottomNavigationConfig() {
      const data = {
        MallId: getApp().globalData.mallId,
        ConfigKey: 'NJJYWY_Coupons_Bottom_Navigation',
      }
      const res = await getMallExtentionConfig(data)
      if (res?.d?.ConfigValue) {
        const bottomNavigationConfig = JSON.parse(res.d.ConfigValue) || {}
        this.setData({
          bottomNavigationConfig,
        })
      }
    },
  }),
)
