import commonBehavior from '../commonBehavior'
import {getModulesByName} from '../../apis/common'
import parseTemplate from '../../extraUtils/parseTemplate'
Component({
  behaviors: [commonBehavior],

  data: {

  },
  ready () {
    this.getConfig()
  },
  methods: {
    getConfig (){
      getModulesByName({
        configNo: 'userCenter',
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const list = res.d.data?.find(n => n.name ==='服务')?.elementList || []
        this.setData({
          list: list.map(n => parseTemplate(n, [])),
        })
      })
    },

  },
})
