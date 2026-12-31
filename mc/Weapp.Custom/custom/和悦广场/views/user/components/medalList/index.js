import commonBehavior from '../../../../extra/components/commonBehavior'
import common from '../../../../utils/common'
import {receiveMedalPrize} from '../../center_c/apis'
const statusList = ['', '未开始','未完成','未完成','领取奖励','已领取' ,'已结束', '未满足参与条件', '已完成']
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: [Array, null],
      observer: 'setLocalList',
    },
  },
  data: {
    showConfirm: false,
    statusList,
    localList: [],
  },
  methods: {
    setLocalList (value) {
      this.setData({
        localList: value,
      })
    },
    getItem (e) {
      const {index} = e.currentTarget.dataset
      const item = this.data.localList[index]
      receiveMedalPrize({
        missionId: item.missionID,
      }).then(res => {
        if(res.m) {
          this.setData({
              [`localList[${index}].missionStatus`]: '5',
          })
          this.setData({
            showConfirm: true,
          })
        }
      })
    },
    confirmHandler () {
      const {domain,mallId} =getApp().globalData
      common.goRoutePage(`${domain}a/coupon/${mallId}`)
    },
  },
})
