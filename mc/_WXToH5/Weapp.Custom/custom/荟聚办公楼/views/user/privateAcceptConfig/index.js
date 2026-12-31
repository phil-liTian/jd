import {getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'
const master = require('../../../utils/app/master.js')
import {isTagMatch, userTagDelete, userTagImport} from '../../../extra/apis/tag'

Page(master.build({
  data: {},
  onLoad ({type}) {
    this.setData({
      type,
    })
    this.getTagStatus()
    this.getModulesByName()
  },
  getModulesByName () {
    getModulesByName({
      templateName: '隐私设置配置',
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      const item = res.data?.find(n => n.name === '隐私列表')?.elementList?.find(n=> n?.linkConfig?.url === this.pageUrl)
      this.setData(parseTemplate(item, ['message']))
    })
  },
  getTagStatus () {
    const {tagGroup, tagName} = this.options
    isTagMatch({
      tagGroup,
      tagName,
    }).then(res => {
      if(res.bizCode === 1) {
        this.setData({
          isChecked: !res.data,
        })
      }
    })
  },
  changeHandler ({detail}) {
    const {tagGroup, tagName} = this.options
    const api = !detail ? userTagImport:userTagDelete
    api({
      tagGroup,
      tagName,
    })
  },
}))
