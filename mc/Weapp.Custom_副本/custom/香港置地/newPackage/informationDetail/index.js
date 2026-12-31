import master from '../../utils/app/master'
import { getModulesByName } from '../../extra/apis/common'
import parseTemplate from '../../extra/extraUtils/parseTemplate'
Page(master.build({
  data: {


  },
  onLoad () {
    this.getList()
  },
  getList () {
    const { cate, name } = this.options
    const title = decodeURIComponent(cate)
    const deName = decodeURIComponent(name)
    this.setData({
      deName: deName,
    })
    getModulesByName({
      templateName: title,
    }).then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      const item = res.d.data?.[0]?.elementList?.find(n => n.name === deName)
      this.setData({
        detail: parseTemplate(item, ['address', 'subTitle', 'addressInfo', 'photo', 'isOpen', 'content']),
      })
    })
  },

}))
