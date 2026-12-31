import common from '../../../utils/common'
import { getUserAndMallCard, getMallExtentionConfig } from '../../apis/common'
import { queryClearBonus } from '../../apis/home/index'

function format(num) {
  const reg = /\d{1,3}(?=(\d{3})+$)/g
  return (num + '').replace(reg, '$&,')
}
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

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

  ready() {
    if (!common.isLogin()) {
      return
    }
    this.getUserInfo()
    this.getConfig()
    this.queryClearBonus()
    this.setData({
      isLogin: common.isLogin(),
    })
  },

  /**
   * 组件的方法列表
   */
  methods: {
    queryClearBonus() {
      queryClearBonus({
        UID: common.getUid(),
      }).then(res => {
        if (res.m && res.d) {
          /* 有就取，没就下年的1.1 */
          let expiredTime = res.d.expiredTime
            ? new Date(new Date(res.d.expiredTime.replace(/-/g, '/')).getTime() + 24 * 60 * 60 * 1000)
            : new Date(String(new Date().getFullYear() + 1))

          this.getConfig(res.d.point, expiredTime.getFullYear(), expiredTime.getMonth() + 1, expiredTime.getDate())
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
    getConfig(Bonus, year, month, date) {
      getMallExtentionConfig({
        ConfigKey: 'XYTGH_jifenClearConfig',
      }).then(res => {
        if (res.d && res.m) {
          const value = JSON.parse(res.d.ConfigValue || '{}')
          this.setData({
            switch: value.switch,
            background: value.background,
            clearTime: value.tipComponent.replace('bonus', Bonus).replace(
              'time',
              value.timeFormat
                .replace('YYYY', year)
                .replace('MM', month)
                .replace('DD', date),
            ),
          })
        }
      })
    },
  },
})
