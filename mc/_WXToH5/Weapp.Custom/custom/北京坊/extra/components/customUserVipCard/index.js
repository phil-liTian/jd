import {getMemberPlus} from '../../apis/vip'
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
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
      getMemberPlus().then(res => {
        const data = res.d || {}
        this.setData({
          isVip: data.CardLevelID,
          memberPlus: {
            ...data,
            CardLevelPhoto: common.formatImgUrl(data.CardLevelPhoto, null, null, 1, 100, '_raw'),
            Icon: common.formatImgUrl(data.Icon, null, null, 1, 100, '_raw'),
            ExpiryTime: data.ExpiryTime.replace(/-/g, '.'),
          },
        })
        if(data.CardLevelID) {
          this.triggerEvent('getIsVip' , true)
        }
      })
    },
  },
})
