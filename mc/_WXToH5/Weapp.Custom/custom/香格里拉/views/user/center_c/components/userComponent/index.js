import commonBehavior from '../../../../../extra/components/commonBehavior'
import {getUserAndMallCard} from '../../../../../extra/apis/common'
import { slcUserStatus, slcUserUnbind } from '../../api'
import common from '../../../../../utils/common'
import thirdAppConfig from '../../../../../extra/extraUtils/thirdAppConfig'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
    initUserComponent: {
      type: Boolean,
      observer: 'init',
    },
    slcUserInfo: {
      type: Object,
      value: {},
      observer (value) {
        const {name, gcNo, level, points} = value || {}
        const cardObj = {
          'GOLD': '黄金',
          'JADE': '翡翠',
          'DIAMOND': '钻石',
          'POLARIS': '帝星',
        }
        this.setData({
          localSlcUserInfo: {
            ...this.data.localSlcUserInfo,
            NickName: name,
            CardNo: gcNo,
            CardTitle: cardObj[level],
            level,
            Bonus: points,
          },
        })
      },
    },
  },
  data: {
    localSlcUserInfo: {
      CardPhoto: 'https://i1.mallcoo.cn/sp_mall/77g27123-d9ae-47e9-872a-8625e3488822.png',
    },
    showUnbindModal: false,
    showSlcInfo: false,
  },
  ready () {
    const {mallId, domain} = getApp().globalData
    this.setData({
      infoUrl: `${domain}a/user/${mallId}/info`,
      obcUrl: `${domain}a/user/${mallId}/cardinfo?_type=registerS&resisterType=`,
      obcUrlOrigin: `${domain}a/user/${mallId}/obc`,
      pointListUrl: `${domain}a/user/${mallId}/point/list`,
    })
  },
  methods: {
    btnclose (){
      this.setData({
        showSlcInfo: false,
      })
    },
    init (value) {
      if(!value) {
        return
      }
      getUserAndMallCard().then(res => {
        if(!res.d) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
      })
      this.getSlcUserStatus()

    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if(!res.d) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
      })
    },
    getSlcUserStatus () {
      slcUserStatus().then(res => {
        if(!res.d.bizCode) {
          return
        }
        if(res.d.data === 2) {
          this.triggerEvent('getSlcUserInfo')
        }
        this.setData({
          userStatus: res.d.data,
        })
      })
    },
    // 去登陆
    gotoLogin: function () {
      const {domain, mallId} = getApp().globalData
      const {isLogin, obcUrlOrigin} = this.data
      if(isLogin) {
        common.goRoutePage(obcUrlOrigin, 'redirectTo')
      }else {
        let url = `${domain}a/user/${mallId}/center`
        common.goAuthPage(url)
      }
    },
    changeUserInfo () {
      this.setData({
        showSlcInfo: true,
      })
    },
    unbind () {
      this.setData({
        showUnbindModal: true,
      })

    },
    cancelHandler () {
      this.setData({
        showUnbindModal: false,
      })
    },
    confirmHandler () {
      slcUserUnbind().then(res => {
        if(!res.d.bizCode) {
          return
        }
        common.showToast('解绑成功')
        this.setData({
          userStatus: 1,
          showSlcInfo: false,
        })
      })
    },
    confirmHandler2 () {
      wx.navigateToMiniProgram({
        ...thirdAppConfig(),
        path: 'pages/account/index',
      })
    },
  },
})
