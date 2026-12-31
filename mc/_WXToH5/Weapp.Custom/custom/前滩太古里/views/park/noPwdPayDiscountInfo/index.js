const master = require('../../../utils/app/master.js')
import { getUserAndMallCard } from '../../../extra/apis/user/index'
import { getMallExtentionConfig } from '../../../extra/apis/common'
import { getCouponByType } from '../../../extra/apis/coupon'
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/qttgl/nopwdpaydiscountinfo',
        _signid: 0,
        _tit: '无感支付减免明细',
      },
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      ruleList: [],
      couponList: [],
      pageIndex: 1,
      pageSize: 99,
    },
    autologinCallback() {
      this.getUserInfo()
      this.getCouponList()
    },
    onLoad() {},
    config() {
      getMallExtentionConfig({
        ConfigKey: 'QTTGLNoPwdPayDiscountRule',
      }).then(res => {
        if (!res.d) {
          return
        }
        const ruleList = JSON.parse(res.d?.ConfigValue || '[]')
        const cardLevel = this.data.userInfo?.CardLevel
        if (cardLevel) {
          const fund = ruleList.find(n => n.cardLevel === cardLevel)
          this.setData({
            ruleItem: fund || {},
          })
        }
        this.setData({
          ruleList,
        })
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.config()
    },
    getCouponList() {
      const { pageIndex, pageSize, couponList } = this.data
      // Type
      getCouponByType({
        SearchType: 1,
        CouponTypeList: [5],
        PageSize: pageSize,
        PageIndex: pageIndex,
      }).then(res => {
        if (!res.d) {
          return
        }
        const length = res?.d?.length
        this.setData({
          isAll: length !== pageSize || length === 0,
          couponList: couponList.concat(res.d || []),
        })
      })
    },
    getUserInfo() {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        const data = {
          userInfo: res.d,
        }
        const cardLevel = res?.d?.CardLevel
        const { ruleList } = this.data
        if (ruleList.length > 0) {
          data.ruleItem = ruleList.find(n => n.cardLevel === cardLevel) || {}
        }
        this.setData(data)
      })
    },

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
    onReachBottom: function() {
      const { isAll } = this.data
      if (!isAll) {
        this.data.pageIndex += 1
        this.getCouponList()
      }
    },

    /**
     * 用户点击右上角分享
     */
  }),
)
