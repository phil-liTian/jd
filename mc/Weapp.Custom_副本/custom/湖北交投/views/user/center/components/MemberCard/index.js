import getDataByTemplate from '../../../../../extra/extraUtils/getDataByTemplate2'
import {setImages} from '../../../../../extra/extraUtils/setImageTemplate'
const initPageData = require('../../../../../utils/page/initPageData.js')
import common from '../../../../../utils/common'

const imgKeys = ['bg', 'memberRank', 'memberRights', 'memberQrCode', 'memberCard', 'memberRect']

Component({

  properties: {
   userInfo: {
    type: Object,
    value: {}
   },
   isLogin: {
    type: Boolean,
    value: false
   },
   jtQuanNum: {
    type: Number,
    value: 0
   },
  },
  
  methods: {
    getTemplateConfig() {
      getDataByTemplate('JtUserCenterConfig', 'memberCard', imgKeys).then(res => {
        if ( res?.list ) {
          const firstConfig = res.list[0]
          let newConfig = setImages(firstConfig, imgKeys)
          this.setData({
            memberConfig: newConfig
          })
        }
      })
    },

    toCardList() {
      var pointListUrl = getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId
      common.goRoutePage(pointListUrl)
    },

    toRightsList() {
      var rightsListUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Privilege'
      common.goRoutePage(rightsListUrl)
    },

    toInfoPage() {
      common.goRoutePage(this.data.userInfo?.userinfoUrl)
    },

    toMemberCard() {
      const { userInfo } = this.data
      if ( userInfo?.CardTitle )  {
        this.getMallCard({ currentTarget: { dataset: { type: 1 } } })
      } else {
        this.triggerEvent('openCard')
      }
    },

  },

  lifetimes: {
    attached() {
      initPageData.setPage(this);
      this.getTemplateConfig()
    }
  }
})