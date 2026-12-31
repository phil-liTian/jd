import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import {getUserAndMallCard2} from '../../apis/common'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'
import {getPageUrl} from '../../extraUtils/extraUtils'
import {getMyCouponCount} from '../../apis/user'

Component({
  data: {
    jifen: getApp().globalData.jifen,
    ...getPageUrl([{
      pre: 'user',
      next: 'center',
      name: 'userCenter',
    },{
      pre: 'coupon',
      next: '',
      name: 'couponList',
    }, {
      pre: 'user',
      next: 'Point/List',
      name: 'pointList',
    }]),
  },
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer (value) {
        if(value) {
          this.getUserAndMallCard()
          this.getMyCouponCount()
        }
      },
    },
  },
  ready () {
    this.getConfig()
  },
  methods: {
    /* 获取券包数量 */
    getMyCouponCount () {
      getMyCouponCount({ SearchType: 1 }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          couponCount: res.d,
        })
      })
    },
    getConfig () {
      getDataByTemplate2('hFHomeConfig', 'userInfo', ['icon']).then(res => {
        if(res.show) {
          this.setData({
            menus: res.list || [],
          })
        }
      })
    },
    goAuthPage () {
      common.goAuthPage()
    },
    getUserAndMallCard () {
      Promise.all([getUserAndMallCard2() , getDataByTemplate2('hFHomeConfig', 'cardIcon', ['icon'])]).then( ([res, res2]) => {
        if(res.d) {
          const {CardTitle} = res.d
          const {list = []} = res2 || {}
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res2,CardTitle)

          this.setData({
            levelIcon: list.find(n => n.name === CardTitle),
            userInfo: res.d,
          })
        }
      })
    },
  },
})
