import commonBehavior from '../../../../../extra/components/commonBehavior'
import {getGiftPackageConfig} from '../../../../../extra/apis/newMemberGift'
Component({
  behaviors: [commonBehavior],
  properties: {
    isGotLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
  },
  data: {
    giftHide: false,
    couponInfoList: [],
  },
  ready () {
    const {domain, mallId} = getApp().globalData
    this.setData({
      url: `${domain}a/custom/${mallId}/newMemberGift?`,
    })
  },
  methods: {
    init () {
      getGiftPackageConfig().then(res => {
        if(res?.d?.data) {
          const {couponInfoList, hasOpenPackage, hasGift} = res.d.data
          this.setData({
            couponInfoList, hasOpenPackage, hasGift,
          })
        }
      })
    },
    giftDel () {
      this.setData({
        giftHide: true,
      })
    },
  },
})
