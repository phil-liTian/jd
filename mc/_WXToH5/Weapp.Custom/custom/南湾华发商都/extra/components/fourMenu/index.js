import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  data: {
    list: [],
  },
  methods: {
    getConfig (){
      getDataByTemplate2('hFHomeConfig', 'fourMenu', ['photo']).then(res => {
        if(res.show) {
          this.setData({
            list: res.list || [],
          })
        }
      })
    },
  },
  ready () {
    this.getConfig()
  },
})
