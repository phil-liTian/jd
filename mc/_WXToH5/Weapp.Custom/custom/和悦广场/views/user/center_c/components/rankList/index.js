import commonBehavior from '../../../../../extra/components/commonBehavior'
import common from '../../../../../utils/common'
import {getIntegralMallRanking, getIntegralShopRanking} from '../../apis'
Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
    type: {
      type: String,
    },
  },
  options: {
    addGlobalClass: true,
  },
  data: {
    pageIndex: 1,
    pageSize: 20,
    list: [],
    hasCouponGetData: false,
    active: 1,
    ...( function () {
      const {mallId, domain} = getApp().globalData
      return {
        rankListUrl: `${domain}a/custom/${mallId}/pointRankList`,
      }
    }()),
  },
  methods: {
    getData () {
      getIntegralMallRanking().then(res => {
        if(res.d.bizCode !== 1) {
          this.triggerEvent('getData',  null)
          return
        }
        const {CouponShopId ,HasCoupon,WealthValueRanking,IntegralRanking} = res.d.data
        this.data.CouponShopId = CouponShopId
        this.data.HasCoupon = HasCoupon
        this.triggerEvent('getData', {
          HasCoupon,WealthValueRanking,IntegralRanking,
        })
        this.setData({
          HasCoupon,WealthValueRanking,IntegralRanking,
        })
        if(CouponShopId.length) {
          this.getList(true)
        }
        this.getList(false)
      }).catch(() => {
        this.triggerEvent('getData',  null)
      })
    },
    getList (HasCoupon) {
      let {pageSize, pageIndex,CouponShopId, active ,type} = this.data
      getIntegralShopRanking({
        SortType: active,
        HasCoupon,
        CouponShopId,
        pageSize: type === 'component'? 5: HasCoupon ? 999: pageSize,
        pageIndex,
      }).then(res => {
        if(res.d.bizCode === 1){
          const currentList = res.d.data
          this.data.list = HasCoupon ? [...currentList,...this.data.list]: this.data.list.concat(currentList)
          this.setData({
            list: type === 'component' ? this.data.list?.slice(0,5) : this.data.list,
            isAll: !HasCoupon  && currentList < pageSize,
          })
        }
      })
    },
    getMore () {
      if(!this.data.isAll) {
        this.data.pageIndex += 1
        this.getList()
      }
    },
    changeSort (e) {
      const {active} = e.currentTarget.dataset
      this.data.pageIndex = 1
      this.data.list = []
      this.data.active = active
      this.data.isAll = false
      const { CouponShopId} = this.data
      if( CouponShopId.length) {
        this.getList(true)
      }
      this.getList(false)

      this.setData({
        active,
      })
    },
    init () {
      if(!common.isLogin()) {
        return
      }
      this.setData({
        isLogin: common.isLogin(),
      })
      this.getData()
    },
  },
})
