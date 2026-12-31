import {getModulesByName} from '../../apis/common'
import parseTemplate from '../../extraUtils/parseTemplate'
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {},
  data: {
    currentIndex: 0,
    list: [],
    width: 0,
    border: 0,
    height: 0,
    borderRadius: 0,
    paddingX: 0,
  },
  methods: {
    swiperChange (e) {
      this.setData({
        currentIndex: e.detail.current,
      })
    },
  },
  ready () {
    getModulesByName({templateName: '缤纷金茂首页'}).then(res => {
      if(res.d.bizCode !== 1){
        return
      }
      const item = res.d.data?.find(n => n.name === 'Banner')
      if(!item.show) {
        return
      }
      const now = new Date()

      const list = item.elementList?.map(n => {
        const m = parseTemplate(n, ['photo', 'border', 'borderRadius','endTime','startTime', 'width', 'height', 'paddingX'])
        const {startTime, endTime} = m
        const startDate = startTime ?  new Date(startTime?.replace(/-/g, '/')) : null
        const endDate = startTime ? new Date(endTime?.replace(/-/g, '/')) : null

        return {
          ...m,
          show: (startDate ?  startDate <=  now : true) && (endDate ?  endDate >= now : true ),
        }

      })
      const {width, height,border ,borderRadius, paddingX} = list?.find(n => n.width) || {}
      const radio =  (+width + paddingX * 2) / 750
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', list.filter(n => n.show))
      this.setData({
        width: width * radio,
        height: height * radio,
        border,
        borderRadius,
        paddingX,
        list: list.filter(n => n.show),
      })
    })
  },
})
