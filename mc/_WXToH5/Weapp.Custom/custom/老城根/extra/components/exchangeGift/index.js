import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {
    data: {
      type: Object,
    },
  },
  data: {
    currentIndex: 0,
  },
  ready () {
    this.getData()
  },
  methods: {
    getData () {
      getDataByTemplate('homeConfig', 'exchangeGiftConfig', ['textColor']).then((res) => {
        if (res.show) {
          this.setData({
            config: res.list?.[0],
          })
        }
      })
    },
    changeHandler (e) {
      this.setData({
        currentIndex: e.detail.current,
      })
    },
  },
})
