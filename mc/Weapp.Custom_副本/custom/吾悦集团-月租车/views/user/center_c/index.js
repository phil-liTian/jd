/*
 * @Author: your name
 * @Date: 2022-01-27 11:13:50
 * @LastEditTime: 2022-03-11 12:22:19
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\views\user\center_c\index.js
 */
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import { getUserAndMallCard } from '../../../extra/apis/common'
Page(
  master.build({
    data: {
      menuList: [
        {
          name: '首页',
          icon: 'home',
          url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
          type: 'redirectTo',
        },
        {
          name: '我的',
          icon: 'user-hl',
          active: true,
        },
      ],
      lists: [
        {
          img: 'https://i1.mallcoo.cn/sp_mall/7321d457-06ff-4f2a-90bc-cad68f987a64.png',
          name: '我的用户',
          url: 'gotoUserInfo',
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/782dd10d-8eae-4e6f-a6ed-f2b8d33fed34.png',
          name: '车主车辆管理',
          url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wyyzc/carManage`,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/782fd00f-7bd6-4c1f-abb4-d850634e4966.png',
          name: '订单管理',
          url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wyyzc/orderManage`,
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/7124df57-e91c-47b5-be14-8ae9f9b42226.png',
          name: '发票开具',
          url: 'showBillingPopup',
        },
      ],
      userInfo: null,
    },

    onReady: function() {},
    onShow: function() {
      const isLogin = common.isLogin()
      if (isLogin) {
        this.getUserInfo()
      }
    },
    onHide: function() {},
    onLoad: async function(options) {},
    async getUserInfo() {
      const res = await getUserAndMallCard()
      res.Avatar = common.getAvatar(res.Avatar, 164, 164, 1, 100, '_raw')
      this.setData({
        userInfo: res,
      })
    },
    goRoutePage(e) {
      if (e.currentTarget.dataset.url) {
        if (e.currentTarget.dataset.url === 'showBillingPopup') {
          this.showBillingPopup()
          return
        } else if (e.currentTarget.dataset.url === 'gotoUserInfo') {
          this.gotoUserInfo()
          return
        }
        common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    showBillingPopup() {
      this.selectComponent('#billingPopup').showFrame()
    },
    gotoUserInfo: function() {
      const userinfoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Info'
      if (common.isLogin()) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },
  }),
)
