/*
 * @Author: Do not edit
 * @Date: 2022-01-19 14:55:28
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-18 10:58:13
 * @FilePath: \Weapp.Custom\custom\锦沧文华广场\extra\components\custom-user-card\index.ts
 * @Description:
 */
import { getUserAndMallCard } from '../../apis/common.js'
import { getMallCardUpCondition } from '../../apis/user/index'
import { getFocusPhotos } from '../../apis/config/index'
const common = require('../../../utils/common')
var commonBehavior = require('../commonBehavior')
Component({
  /**
   * 组件的属性列表
   */
  properties: {},
  behaviors: [commonBehavior],
  lifetimes: {
    created() {
      this.initData()
    },
    attached() {
      const globalData = getApp().globalData
      const couponUrl = `${globalData.domain}a/coupon/${globalData.mallId}`
      this.setData({
        isLogin: common.isLogin(),
        couponUrl,
      })
    },
  },
  pageLifetimes: {
    show: function() {
      this.initData()
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    userInfo: <object | null>null,
    upCondition: <object | null>null,
    isLogin: true,
    posters: <string | null>null,
    couponUrl: <string | null>null,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    async getUserAndMallCard() {
      const res = await getUserAndMallCard()
      if (res?.d) {
        res.d.Avatar = common.formatImgUrl(res.d.Avatar, 130, 130, 1, 100, '_raw')
      }
      this.setData({
        userInfo: res.d,
      })
    },
    async getMallCardUpCondition() {
      const res = await getMallCardUpCondition()
      if (res?.d) {
        this.setData({
          upCondition: res.d,
        })
      }
    },
    async getFocusPhotos() {
      const data = {
        Code: 'JCWH_NSIn_Posters',
      }
      const res = await getFocusPhotos(data)
      let posters
      if (res?.d && Array.isArray(res.d) && res.d.length) {
        posters = res.d[0].Photo
      }
      posters = common.formatImgUrl(posters)
      this.setData({
        posters,
      })
    },
    dispatchEvent(e) {
      const eventname = e.currentTarget.dataset.eventname
      this.triggerEvent(eventname)
    },
    gotoUserInfo: function() {
      const userinfoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Info'
      if (common.isLogin()) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },
    initData() {
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.getMallCardUpCondition()
      }
      this.getFocusPhotos()
    },
  },
})
