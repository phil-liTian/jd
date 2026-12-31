const master = require('../../../utils/app/master.js')
import {getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate'

Page(master.build({
  data: {},
  getProtocol () {
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', 1111)
    getDataByTemplate('隐私设置配置', 'protocolConfig', []).then(res => {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
      if(res.show) {
        this.setData({
          protocolList: res.list,
        })
      }
    })
  },
  onLoad () {
    this.getProtocol()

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
