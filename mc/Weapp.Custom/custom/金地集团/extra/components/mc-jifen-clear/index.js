import common from '../../../utils/common'
import { getUserAndMallCard, getMallExtentionConfig } from '../../apis/common'
import { queryClearBonus } from '../../apis/home/index'

function format(num) {
  const reg = /\d{1,3}(?=(\d{3})+$)/g
  return (num + '').replace(reg, '$&,')
}
function addZero(value) {
  return value <= 10 ? `0${value}` : value
}
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer(value) {
        this.init(value)
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    jifenName: wx.getExtConfigSync().jifen || '积分',
    isLogin: false,
    avatar: '',
    userName: '',
    userInfo: {},
    switch: '',
    clearTime: '',
    cardTitle: '',
    point: '', //清零积分
    background: '', //清零积分
  },

  /**
   * 组件的方法列表
   */
  methods: {
    init() {
      if (!common.isLogin()) {
        return
      }
      this.getUserInfo()
      this.queryClearBonus()
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    queryClearBonus() {
      queryClearBonus({
        UID: common.getUid(),
      }).then(res => {
        if (res.m && res.d) {
          /* 有就取，没就下年的1.1 */
          let expiredTime = res.d.expiredTime
          const expiredTimeYear = new Date(expiredTime).getFullYear()
          const nowYear = new Date().getFullYear()
          if (expiredTimeYear > nowYear) {
            this.setData({
              hidden: true,
            })
            return
          }
          this.getConfig(res.d.point, expiredTime)
          this.setData({
            point: format(res.d.point),
          })
        }
      })
    },
    getUserInfo() {
      getUserAndMallCard().then(res => {
        if (res.m && res.d) {
          const { Avatar, NickName, CardTitle } = res.d
          let avatarImg = ''
          if (!common.isNullOrEmpty(Avatar)) {
            avatarImg = common.formatImgUrl(Avatar, 130, 130, 1, 100, '_raw')
          } else {
            avatarImg = getApp().globalData.defaultImgUrl
          }
          this.setData({
            avatar: common.formatImgUrl(avatarImg, 130, 130, 1, 100, '_raw'),
            userName: NickName,
            cardTitle: CardTitle,
            userInfo: {
              ...res.d,
              Bonus: format(res.d.Bonus),
            },
          })
        }
      })
    },
    getConfig(Bonus, expiredTime) {
      getMallExtentionConfig({
        ConfigKey: 'jifenClearConfig',
      }).then(res => {
        if (res.d && res.m) {
          console.log(common.dateFormat('2023-12-31 23:59:59', 'yyyy-MM-dd HH:mm:ss'))
          const value = JSON.parse(res.d.ConfigValue || '{}')
          this.setData({
            isSwitch: value.switch,
            background: value.background,
            tip: value.tipComponent?.replace('bonus', Bonus)?.replace('time', common.dateFormat(expiredTime, value.timeFormat)),
          })
        }
      })
    },
  },
})
