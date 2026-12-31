import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'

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
      getDataByTemplate('homeComponents', '周边信息',  [ 'subName', 'photo'], true).then(res => {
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
