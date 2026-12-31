import behavior from '../commonBehavior.js'
import { getUserAndMallCard2 } from '../../apis/common'
import { getUnreadMessageCount } from '../../apis/msg.js'
import { getMyCouponCount } from '../../apis/coupon.js'
import common from '../../../utils/common.js'
import { getPageUrl } from '../../extraUtils/extraUtils'

Component({
  behaviors: [behavior],
  
  properties: {},

  data: {
    // 用户昵称
    nickName: '',
    // 卡级
    cardLevel: '',
    // 消息提醒数量
    messageCount: 0,
    // 当前积分
    points: 0,
    // 卡券数量
    couponCount: 0,
    // 是否显示会员信息
    showMemberInfo: false,
    // 是否登录
    isLogin: false,
    // 页面跳转链接
    ...getPageUrl([
      {pre: 'user', name: 'info', next: 'info'},
      {pre: 'user', name: 'center', next: 'center'},
      {pre: 'coupon', name: 'coupon'},
      {pre: 'user', next: 'Point/List', name: 'pointDetail'},
      {pre: 'user', next: 'Notice/List', name: 'messageList'},
    ]),
  },

  lifetimes: {
    attached () {
      this.loadMemberInfo()
    },
  },

  pageLifetimes: {
    show () {
      this.loadMemberInfo()
    },
  },

  methods: {
    // 加载会员信息
    loadMemberInfo () {
      // 从接口获取数据
      this.fetchMemberInfo()
    },

    // 从接口获取会员信息
    fetchMemberInfo () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
        showMemberInfo: true,
      })

      if (isLogin) {
        // 并行获取所有数据
        this.getUserInfo()
        this.getUnreadMsg()
        this.getMyCouponCount()
      }
    },

    // 获取用户信息
    getUserInfo () {
      getUserAndMallCard2({}).then(res => {
        const data = res.d
        if (!data) {
          console.warn('用户数据为空')
          return
        }

        // 处理积分
        const points = data.Bonus || 0

        // 处理会员等级
        const cardLevel = data.CardTitle

        // 处理昵称
        const nickName = data.NickName || data.UserName || ''

        this.setData({
          nickName,
          points,
          cardLevel,
          userInfo: data,
        })
      }).catch(err => {
        console.error('获取用户信息失败:', err)
      })
    },

    // 获取未读消息数量
    getUnreadMsg () {
      getUnreadMessageCount({}).then(res => {
        if (res && res.d) {
          this.setData({
            messageCount: res.d.count || 0,
          })
        }
      }).catch(err => {
        console.error('获取未读消息失败:', err)
      })
    },

    // 获取优惠券数量
    getMyCouponCount () {
      const postData = {
        SearchType: 1,
      }
      getMyCouponCount(postData).then(res => {
        if (res && res.d !== undefined) {
          this.setData({
            couponCount: res.d || 0,
          })
        }
      }).catch(err => {
        console.error('获取优惠券数量失败:', err)
      })
    },

    // 跳转到用户信息页面
    gotoUserInfo () {
      common.goRoutePage(this.data.centerUrl)
    },

    // 通用跳转方法
    gotoPage (e) {
      const url = e.currentTarget.dataset.url
      if (url) {
        common.goRoutePage(url)
      }
    },
  },
})