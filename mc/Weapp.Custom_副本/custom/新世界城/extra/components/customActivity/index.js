import commonBehavior from '../commonBehavior'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import common from '../../../utils/common'
import {getList} from '../../apis/hui'
Component({
  behaviors: [commonBehavior],
  properties: {
  },

  data: {
    ...getPageUrl([{
      pre: 'hui',
      next: 'promotion/index?t=1',
      name: 'activity',
    },{
      pre: 'hui',
      next: 'activity/detailV2?id=',
      name: 'activityDetail',
    }]),
    currentIndex: 0,
    list: [],
  },
  ready () {
    this.getList()
  },
  methods: {
    getList () {
      getList({
        Type: 1,
        CategoryID: -1,
        pageIndex: 1,
        pageSize: 3,
        orderField: 6,
      }).then(res => {
        const {activityDetailUrl} = this.data
        const list = res.d.PromotionModelList?.map(n => ({
          ...n,
          url: `${activityDetailUrl}${n.ID}`,
          time: `${common.dateFormat(
            n.StartTime || '',
            'yyyy.MM.dd'
          )}-${common.dateFormat(n.EndTime || '', 'yyyy.MM.dd')}`,
        }))
        this.setData({
          list,
        })
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.data.list)

      })
    },
    swiperChange (e){
      this.setData({
        currentIndex: e.detail.current,
      })
    },
  },
})
