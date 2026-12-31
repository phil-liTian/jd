const master = require('../../../utils/app/master.js')
import {getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'
Page(master.build({
  data: {},
  onLoad () {
    getModulesByName({
      templateName: '隐私设置配置',
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      const list = res.data?.find(n => n.name === '隐私列表')?.elementList?.map(n => ({
        ...parseTemplate(n, ['message']),
      }))
      this.setData({
        list,
      })
    })
  },
}))
