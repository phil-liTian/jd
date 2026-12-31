import commonBehavior from '../../../../extra/components/commonBehavior'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {

  },

  data: {
    list: [],
    ...(function () {
      return {
        current: 0,
      }
    })(),
  },
  ready () {
    this.getData()
  },
  methods: {

    getData () {
      getDataByTemplate('210', '我的banner', [ 'sectitle','title', 'pic'], true).then(res => {
        const {list} = res
        this.setData({
          list,
        })
      })
    },
    changeHandler (e) {
      this.setData({
        current: e.detail.current,
      })
    },
  },
})
