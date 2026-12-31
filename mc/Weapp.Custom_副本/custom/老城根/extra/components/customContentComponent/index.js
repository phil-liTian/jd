import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
Component({
  behaviors: [commonBehavior],
  properties: {
    data: {
      type: Object,
    },
  }, ready () {
    this.getData()
  },
  methods: {
    getData () {
      getDataByTemplate('homeConfig', 'customContentComponent', ['photo', 'sub', 'subTitleColor']).then((res) => {
        if (res.show) {
          const color = res.list?.[0]?.subTitleColor || '#0007FF'
          this.setData({
            list: res.list?.map(n => ({
              ...n,
              subTitleColor: n.subTitleColor || color,
            })),
          })
        }
      })
    },
  },
})
