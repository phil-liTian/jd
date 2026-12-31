import {getModulesByName} from '../../apis/common'
import commonBehavior from '../commonBehavior'
import parseTemplate from '../../extraUtils/parseTemplate'
Component({
  behaviors: [commonBehavior],

  data: {
    isShow: false,
  },
  ready () {
    this.getConfig()
  },
  methods: {
    close (){
      this.setData({
        isShow: false,
      })
    },
    show () {
      this.setData({
        isShow: true,
      })
    },
    getConfig (){
      getModulesByName({
        templateName: '首页配置',
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const data = res.d.data || []
        const list = data.find(n => n.name === '更多菜单').elementList?.map(n => parseTemplate(n, ['photo'])) || []
        this.setData({
          list,
        })
      })
    },
  },
})
