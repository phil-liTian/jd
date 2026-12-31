import commonBehavior from '../commonBehavior'
import {getUserExpiredBonus} from '../../apis/user'
import {getUserAndMallCard} from '../../apis/common'
import { thousandSeparator} from '../../extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer (value){
        if(value) {

          this.init()
        }
      },
    },
  },
  data: {
    ...(function (){
      const {domain,mallId} =getApp().globalData
      return {
        pointListUrl:  `${domain}a/user/${mallId}/Point/List`,
      }
    }()),
  },
  methods: {
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (res.d) {
          this.setData({
            userInfo: {
             ...res.d,
             Bone: thousandSeparator(res.d.Bonus),
            },
          })
        }
      })
    },
    init (){
      this.getUserAndMallCard()
      getUserExpiredBonus().then(res => {
        if(res.d){
          const {jifen} = getApp().globalData
          const {ExpiredBounsTips} = res.d
          const pointReg = `\\d+${jifen}`
          let point = ExpiredBounsTips?.match(new RegExp(pointReg))?.[0]?.match(/\d+/)?.[0]
          this.setData({
            ExpiredBounsTips: ExpiredBounsTips,
            ExpiredBouns: thousandSeparator(point || 0),
          })
        }
      })
    },
  },
})
