import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getCouponList } from '../../../extra/apis/customv3'
import { getCouponLogo } from '../../../extra/extraUtils/coupon.js'
import { getMallExtentionConfig } from '../../../extra/apis/common.js'

Page(master.build({
  data: {
    ...(function () {
      return {
      }
    }()),
  },
  getConfig () {
    return Promise.all([
      getMallExtentionConfig({
        ConfigKey: 'HJ_Mall_AppId',
      }).then(res => {
        if (res) {
          this.data.mallAppId = res.d.ConfigValue
        }
      }), getMallExtentionConfig({
        ConfigKey: 'HJ_MallId',
      }).then(res => {
        if (res) {
          this.data.mallConfigId = res.d.ConfigValue
        }
      }),
    ])
  },
  searchHandler ({detail: {value}}) {
    const { officeCouponOrg, mallCouponOrg } = this.data
    this.setData({
      officeCoupon: officeCouponOrg?.filter(n => n.Name.includes(value)),
      mallCoupon: mallCouponOrg,
    })
  },
  async onShow () {
    await this.getConfig()
    getCouponList().then(res => {
      if(res.bizCode !== 1){
        return
      }
      const { officeCoupon, mallCoupon } = res.data
      const { domain, mallId } = getApp().globalData
      const { mallConfigId, mallAppId } = this.data
      const detailUrl = `${domain}a/coupon/${mallId}/MyCoupon/Details?couponID=`
      const detailUrlMall = `${domain}a/coupon/${mallConfigId}/MyCoupon/Details?couponID=`
      const officeCouponOrg = officeCoupon?.map(n => ({
        ...n,
        logoObj: getCouponLogo(n),
        url: `${detailUrl}${n.CouponID}`,
      }))
      const mallCouponOrg = mallCoupon?.map(n => ({
        ...n,
        logoObj: getCouponLogo(n),
        url: `http://m.mallcoo.cn/a/liteapp/${mallConfigId}/navigateToMiniProgram?appId=${mallAppId}&path=${encodeURIComponent(`pages/index/index?q=${encodeURIComponent(`${detailUrlMall}${n.CouponID}`)}`)}`,
      }))
      this.setData({
        officeCoupon: officeCouponOrg, 
        mallCoupon: mallCouponOrg,
        officeCouponOrg,
        mallCouponOrg,
      })
    })
  },
}))