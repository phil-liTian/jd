import commonBehavior from '../commonBehavior'
import {getNotAboutToExpireCoupon} from '../../apis/coupon'
import common from '../../../utils/common'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer: 'init',
    },
  },
  data: {
    list: [],
    hasMore: false,
    ...(function (){
      const {mallId,domain} = getApp().globalData
      return {
        myCouponUrl: `${domain}a/coupon/${mallId}/MyCoupon/Details?couponID=`,
        couponListUrl: `${domain}a/coupon/${mallId}`,
      }
    }()),
  },
  methods: {
    async init () {
      if(!common.isLogin()) {
        return
      }
      const CUtil = await require.async('../../../views/coupon/utils/CUtil.js')
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', CUtil)
      const {domain_res: domainRes} = getApp().globalData
      getNotAboutToExpireCoupon({
        MinID: 0,
        PageSize: 4,
      }).then(res => {
        if (res.d) {
          this.setData({
            hasMore: res.d?.length > 3,
            list: res.d?.splice(0,3)?.map(n => ({
              ...n,
              LogoList: CUtil.GetLogo(n, `${domainRes}/mobile/css/1.0.0/images/wx-mini/quan/${n.Type === 5 ? 'logo2' : 'logo'}.png`),
            })),
          })
        }

      })
    },
  },
})
