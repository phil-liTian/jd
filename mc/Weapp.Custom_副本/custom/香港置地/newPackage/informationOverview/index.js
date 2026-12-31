import master from '../../utils/app/master'
import { getModulesByName } from '../../extra/apis/common'
import parseTemplate from '../../extra/extraUtils/parseTemplate'
import { getPageUrl } from '../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([
      { pre: 'custom', name: 'informationList', next: 'informationList' },
    ]),

  },
  onLoad () {
    this.getList()
  },
  jumpHandler (e) {
    const { currentTarget: { dataset: { url, item } } } = e
    if (url) {
      this.gotoPage(e)
    } else {
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${this.data.informationListUrl}?name=${item.name}`,
          },
        },
      })
    }
  },  
  getList () {
    getModulesByName({
      configNo: 'informationOverview',
    }).then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      this.setData({
        list: res.d.data[0]?.elementList?.map(n => parseTemplate(n, ['isOpen','photo']))?.filter(n => +n.isOpen === 1),
      })
    })
  },

}))
