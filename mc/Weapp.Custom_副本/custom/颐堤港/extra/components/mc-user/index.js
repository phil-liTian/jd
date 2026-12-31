const common = require('../../../utils/common.js')
import behaviors from '../commonBehavior'
Component({
  /**
   * 组件的属性列表
   */
  behaviors: [behaviors],
  properties: {
    iscenter: {
      type: Boolean,
      value: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    levelImg: '',
    userInfo: {},
  },

  attached() {
    if (common.isLogin()) {
      this.getUserInfo()
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoUserInfo() {
      const userinfoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Info'
      const cneterUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center'
      if (this.data.iscenter) {
        common.goRoutePage(cneterUrl)
      } else {
        common.goRoutePage(userinfoUrl)
      }
    },
    getUserInfo() {
      const self = this
      const levelImgs = [
        {
          level: 1,
          img: 'https://i1.mallcoo.cn/sp_mall/737bff88-6409-4247-822c-b309f176b134.png',
        },
        {
          level: 2,
          img: 'https://i1.mallcoo.cn/sp_mall/7c74fef5-470f-4f6e-9ce3-2f35531d934a.png',
        },
        {
          level: 3,
          img: 'https://i1.mallcoo.cn/sp_mall/7c74fef5-470f-4f6e-9ce3-2f35531d934a.png',
        },
        {
          level: 4,
          img: 'https://i1.mallcoo.cn/sp_mall/7a73fdbe-3fe1-4d08-9a52-9555176fa256.png',
        },
        {
          level: 5,
          img: 'https://i1.mallcoo.cn/sp_mall/7a73fdbe-3fe1-4d08-9a52-9555176fa256.png',
        },
      ]
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetUserAndMallCard', requestData, {
        successCallback(res) {
          if (res.m === 1) {
            var data = res.d
            const CardLevel = data.CardLevel
            const curLevelArr = levelImgs.find(ele => ele.level === CardLevel)
            if (curLevelArr) {
              self.setData({
                levelImg: curLevelArr.img,
              })
            }
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
            self.setData({
              userInfo: data,
            })
          }
        },
      })
    },
  },
})
