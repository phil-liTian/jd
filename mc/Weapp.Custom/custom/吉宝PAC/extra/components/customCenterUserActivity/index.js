import baseBehavior from '../../../utils/behavior/baseBehavior' 
import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'
import {getActivityInfoV2, getChoiseSessionList} from '../../apis/activity'
import { getPageUrl } from '../../extraUtils/extraUtils'
Component({
  behaviors: [baseBehavior, commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    isLogin: {
      type: Boolean,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    ...getPageUrl([
      {
        pre: 'hui',
        next: 'activity/detailV2?id=',
        name: 'detail',
      },
    ]),
  },
  observers: {
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getDetail (activityId) {
      getActivityInfoV2({
        PromotionID: activityId,
        Version: 2,
      },{
        notShowError: true,
      }).then(res => {
        if(res.d) {
          this.setData({
            detail: res.d,
          })
          if(res.d.IsMultiSession) {
            this.getSessionList(activityId)
          }
        }
      })
    },
    getSessionList (id) {
      getChoiseSessionList({
        PromotionID: id,
        Version: 2,
      }).then(res => {
        if(res.m !== 1){
          return
        }
        const totalCount = res.d.ChoiceSessionModelList?.reduce((res, item) => res + item.StoreCount, 0)
        this.setData({
          totalCount,
        })
      })

    },
  },
  ready () {
    getDataByTemplate2('userCenterConfig', 'customCenterUserActivity', ['activityId','photo']).then(res => {
      const activityId = res?.list[0]?.activityId
      if(!res) {
        return
      }
      if (activityId) {
        this.getDetail(activityId)
        this.setData({
          photo: res?.list[0]?.photo,
        })
      }
    })
  },
})
