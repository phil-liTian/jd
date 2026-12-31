import {getMemberPlus} from '../../apis/vip'
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      observer: 'getMemberPlus',
    },
  },
  data: {
  },
  methods: {
    getMemberPlus (value){
      if(!value) {
        return
      }
      const {domain, mallId} = getApp().globalData
      getMemberPlus().then(res => {
        this.setData({
          isVip: res.d.CardLevelID,
          memberPlus: res.d,
          url: `${domain}a/vip/${mallId}/Privilege/Detail?id=`,
        })
      })
    },
  },
})
