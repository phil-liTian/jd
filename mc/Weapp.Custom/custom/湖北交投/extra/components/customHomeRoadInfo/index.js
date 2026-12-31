import commonBehavior from '../commonBehavior.js'
import {getHomePageRealTimeTrafficList} from '../../apis/hbjt.js'
import {getPageUrl} from '../../extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
    },
  },
  data: {
    ...getPageUrl([
      {pre: 'custom', next: 'roadInfo/index', name: 'roadInfo'},
    ]),
  },
  ready () {
    getHomePageRealTimeTrafficList().then(res => {
      if (res.d.data) {
        const groupedData = []
        const data = res.d.data
        for (let i = 0; i < data.length; i += 2) {
          if(i === data.length - 1) {
            groupedData.push([data[i]])
          }else{
            groupedData.push([data[i], res.d.data[i + 1]])
          }
        }
        this.setData({
          roadInfoList: groupedData,
        })
      }
    })
  },
  methods: {
  },
})
