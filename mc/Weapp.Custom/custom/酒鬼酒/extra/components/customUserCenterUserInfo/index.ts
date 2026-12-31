import { getUserAndMallCard } from '../../apis/user/index'
import { getMallExtentionConfig } from '../../apis/common'
// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
      observer: 'getUserAndMallCard',
    },
    userName:{
      type: String,
      value: '',
      observer: function (newVal) {
        const userInfo = this.data.userInfo
        // eslint-disable-next-line @typescript-eslint/ban-ts-comment
        // @ts-ignore
        userInfo.NickName = newVal
        this.setData({
            userInfo, 
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    cardConfig: {},
    userInfo: {},
    jifenText: getApp().globalData.jifen,
  },
  ready () {
    getMallExtentionConfig({
      ConfigKey: 'JGJHowToGetJifen',
    }).then(res => {
      if (res.d) {
        this.setData({
          howToGetJifenUrl: res.d.ConfigValue,
        })
      }
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage: function (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
    gotoUserInfo () {
      const { domain, mallId } = getApp().globalData
      const pageUrl = `${domain}a/user/${mallId}/center`
      if (common.isLogin()) {
        common.goRoutePage(`${domain}a/user/${mallId}/Info?redirectUrl=${encodeURIComponent(pageUrl)}`)
      } else {
        common.goAuthPage(pageUrl)
      }
    },
    inviteHandler () {
      this.triggerEvent('inviteHandler')
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (res.d) {
          const { d } = res
          this.setData({
            userInfo: d,
            gender: d.Gender ? (+d.Gender === 1 ? '男' : '女') : '',
          })
          this.triggerEvent('getUserInfo', d)
        }
      })
    },
    gotoPointList () {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/user/${mallId}/point/list`)
    },
    /**
     * @describe: 复制
     * @user: holmes
     * @date: 2022/4/11
     * @params:
     * @return:
     */
    copy (e) {
      const { dataset } = e.currentTarget
      wx.setClipboardData({
        data: dataset.copy,
        showToast: false,
        success: function () {
          common.showToast('复制成功')
        },
      })
    },
    cardConfigChange (e) {
      this.setData({
        cardConfig: e.detail,
      })
    },
    gotoLogin () {
      const { domain, mallId } = getApp().globalData
      const url = `${domain}a/user/${mallId}/center`
      common.goAuthPage(url)
    },
  },
})
