import { getUserAndMallCard2 } from '../../apis/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior' 
import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'
import common from '../../../utils/common.js'
Component({
  behaviors: [baseBehavior, commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    isLogin: {
      type: Boolean,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {

    userInfo:{},
   
    
  },
  ready () {
    getDataByTemplate2('userCenterConfig', 'customCenterUserCard',['photo']).then(res => {
      this.setData({
        bg: res?.list[0]?.photo,
      })
    })
  },
  pageLifetimes: {
    show () {
      this.init()
    },
  },
  observers: {
    isLogin () {
      this.init()
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    init () {
      if (common.isLogin()) {
        this.getUserMallAndCard()
      }
    },
    getUserMallAndCard () {
      getUserAndMallCard2().then(res => {
        if(res.d){
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
    showQrCode () {
      this.triggerEvent('showQrCode')
    },
  },
})
