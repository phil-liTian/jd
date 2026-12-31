import commonBehavior from '../commonBehavior.js'
import { getUserAndMallCard} from '../../../extra/apis/common'
import { getMyCouponCount } from '../../../extra/apis/coupon'
import { getPageUrl} from '../../../extra/extraUtils/extraUtils'
import common from '../../../utils/common'

Component({
  behaviors: [commonBehavior],
  
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
      observer (value)  { 
        if (value) { 
          this.getUserAndMallCard()
          this.getMyCouponCount()
        }
      },
    },
  },

  data: {
    userInfo: {},
    ...getPageUrl([
      {
        pre: 'user',
        next: 'center',
        name: 'center',
      }, {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },{
        pre: 'coupon',
        next: '',
        name: 'couponList',
      },{
        pre: 'user',
        next: 'Notice/List',
        name: 'noticeList',
      },{
        pre: 'user',
        next: 'Right/Privilege',
        name: 'right',
      },
    ]),
  },

  lifetimes: {
   
  },

  methods: {
    getUserAndMallCard () { 
      getUserAndMallCard().then(res => { 
        this.setData({
          userInfo: res.d,
        })
      })
    },
    getMyCouponCount () { 
      getMyCouponCount({
        SearchType: 1,
      }).then(res => { 
        this.setData({
          couponCount: res.d,
        })
      })
    },
    gotoauthPage () { 
  		common.goAuthPage(this.pageUrl)
    },
  },
})
