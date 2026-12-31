/**
 * @describe: 自定义页写字楼用户信息卡
 * @user: Holmes
 * @date: 2026/11/23 15:24:00
 */
import common from '../../../utils/common'
import { getMallCard, getMyCouponCount, getUserInfo } from '../../apis/user'
import { getMallExtentionConfig } from '../../apis/common'

const defaultAvatar = getApp().globalData.defaultImgUrl
const defaultUserInfo = { name: '点击登录', avatar: defaultAvatar, levelName: '' }

Component({
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    userInfo: defaultUserInfo,
    // 是否已通过写字楼员工身份认证（通过勋章判断：用户是否拥有 GuoMao_OfficeIdentity_MedalId 配置的勋章）
    isOfficeTenant: false,
    checkinCount: 0,
    couponCount: 0,
  },

  observers: {
    isLogin () {
      this.loadUserInfo()
    },
  },

  lifetimes: {
    attached () {
      this.loadUserInfo()
    },
  },

  pageLifetimes: {
    show () {
      this.loadUserInfo()
    },
  },

  methods: {
    loadUserInfo () {
      if (!common.isLogin()) {
        this.setData({ userInfo: defaultUserInfo, checkinCount: 0, couponCount: 0, isOfficeTenant: false })
        return
      }

      // 会员卡 + 用户资料（共同构成 userInfo，合并后一起设置避免互相覆盖）
      Promise.all([
        getMallCard({ ISRealBonus: true }),
        getUserInfo(),
      ])
        .then(([cardRes, profileRes]) => {
          const { Avatar, NickName } = profileRes?.d || {}
          const { CardTitle } = cardRes?.d || {}
          this.setData({
            userInfo: {
              avatar: Avatar ? common.getAvatar(Avatar, 120, 120) : defaultAvatar,
              name: NickName || '国贸会员',
              levelName: CardTitle || '',
            },
          })
        })
        .catch(error => console.warn('[officeUserInfo] 加载用户信息失败', error))

      // 券数量
      getMyCouponCount()
        .then(couponCount => this.setData({ couponCount: couponCount ?? this.data.couponCount }))
        .catch(error => console.warn('[officeUserInfo] 加载券数量失败', error))

      // 签到天数
      this.loadCheckinCount()

      // 写字楼员工认证（通过勋章判断）
      this.checkOfficeTenant()
        .then(isOfficeTenant => this.setData({ isOfficeTenant: !!isOfficeTenant }))
    },

    /**
     * 查询连续签到天数
     * 调用 GetCheckinDetail 接口获取 ContinueDay（连续签到天数）
     */
    loadCheckinCount () {
      const { domain, mallId } = getApp().globalData
      common.invokeAPI(`${domain}api/user/User/GetCheckinDetail`, {
        MallID: mallId,
      }, {
        successCallback: res => {
          const continueDay = res?.d?.ContinueDay ?? 0
          this.setData({ checkinCount: continueDay })
        },
        errorCallback: () => {
          this.setData({ checkinCount: 0 })
        },
      })
    },

    /**
     * 通过勋章判断是否已通过写字楼员工身份认证
     * 1. 从 MallExtentionConfig 读取 GuoMao_OfficeIdentity_MedalId 配置的勋章 ID
     * 2. 查询用户已获得的勋章列表，判断是否包含该勋章
     */
    async checkOfficeTenant () {
      try {
        const { domain, mallId } = getApp().globalData
        // 两个请求无依赖关系，并发执行
        const [configRes, winList] = await Promise.all([
          getMallExtentionConfig({
            ConfigKey: 'GuoMao_OfficeIdentity_MedalId',
          }, { noShowLoading: true }),
          new Promise((resolve, reject) => {
            common.invokeAPI(`${domain}api/medal/medal/getWinListByUserID`, { mallId }, {
              successCallback: res => resolve(res?.d || []),
              errorCallback: err => reject(err),
            })
          }),
        ])
        const medalId = configRes?.d?.ConfigValue
        if (!medalId) return false
        return winList.some(item => String(item.medalID) === String(medalId))
      } catch (error) {
        console.warn('[officeUserInfo] 查询员工勋章认证状态失败', error)
        return false
      }
    },

    goTo (path) {
      if (!common.isLogin()) {
        const pages = getCurrentPages()
        common.goAuthPage(pages[pages.length - 1]?.pageUrl)
        return
      }
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/${path.replace('{mallId}', mallId)}`)
    },

    onUserTap () {
      this.goTo('user/{mallId}/center')
    },
    onAuthTap () {
      this.goTo('custom/{mallId}/office/auth')
    },
    onPointsTap () {
      this.goTo('user/{mallId}/Checkin/Detail')
    },
    onCouponTap () {
      this.goTo('coupon/{mallId}')
    },
  },
})
