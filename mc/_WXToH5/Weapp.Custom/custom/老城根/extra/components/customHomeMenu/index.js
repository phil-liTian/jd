import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import {setImages} from '../../extraUtils/setImageTemplate'
Component({
  behaviors: [commonBehavior],
  properties: {
    data: {
      type: Object,
    },
  },
  data: {
    list: 0,
    listHeight: 128,
  },
  ready () {
    this.getData()
  },
  methods: {
    getData () {
      getDataByTemplate('homeConfig', 'homeMenuConfig', ['icon']).then((res) => {
        if(res.show) {
          this.setData({
            list: res.list,
            listHeight: 128 + res.list.length * 106,
          })
        }
      })
      const keys = ['icon', 'bg']
      getDataByTemplate('homeConfig', 'homeMenuBaseConfig', [...keys, 'color']).then((res) => {
        if(res.show) {
          this.setData({
            config: setImages(res.list?.[0], keys),
          })
        }
      })
    },
  },

})
