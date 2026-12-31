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
      }
    })(),
  },
  ready () {
    this.getData()
  },
  methods: {
    getData () {
      getDataByTemplate( 'homeComponents', '券组件',  ['photo', 'tag'], true).then(res => {
        const {list} = res
        this.setData({
          list,
        })
      })
    },
  },
})
