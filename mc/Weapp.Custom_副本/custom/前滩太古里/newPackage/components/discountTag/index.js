import {getTagsInfoByTGL} from '../../../extra/apis/custom'
Component({
  properties: {
    type: {
      type: String, // activity promotion gift
    },
    businessId: {
      type: [String, Number],
      observer: 'getData',
    },
  },
  data: {},
  methods: {
    getData () {
      /* 活动优惠 101 4 */
      /* 活动 102 5 */
      /* 积分换礼 51 6 */
      const {type,businessId} = this.data
      let [busiType ,sceneID] = ['','']
      if(type === 'activity') {
        busiType = 5
        sceneID = 101
      }
      if(type === 'promotion') {
        busiType = 4
        sceneID = 101
      }
      if(type === 'gift') {
        busiType = 6
        sceneID = 51
      }
      getTagsInfoByTGL({
        busiType,
        sceneID,
        businessID: businessId,
      }).then(res => {
        if(res.d.bizCode === 1){
          this.setData({
            tagListStr: res.d.data?.join(',') || '',
          })
        }
      })
    },

  },
})
