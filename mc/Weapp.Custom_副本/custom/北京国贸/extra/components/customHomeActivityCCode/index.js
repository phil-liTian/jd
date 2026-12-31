import {getModulesByName} from '../../apis/common'
import commonBehavior from '../commonBehavior'
import parseTemplate from '../../extraUtils/parseTemplate'
Component({
  behaviors: [commonBehavior],
  properties: {

  },

  data: {
    currentIndex: 0,
  },
  ready () {
    this.getConfig()
  },
  methods: {
    getConfig (){
      getModulesByName({
        templateName: '首页配置',
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const data = res.d.data || []
        const list = data.find(n => n.name === '活动').elementList?.map(n => parseTemplate(n, ['photo', 'time', 'tag', 'title'])) || []
        const activityMore = data.find(n => n.name === '更多跳转')?.elementList?.find(n => n.name === '活动')
        this.setData({
          activityMoreUrl: parseTemplate(activityMore, [])?.url,
          list: list.map(n => ({
            ...n,
            tag: n.tag?.split(','),
          })),
        })
      })
    },
    swiperChange (e){
      this.setData({
        currentIndex: e.detail.current,
      })
    },
  },
})
