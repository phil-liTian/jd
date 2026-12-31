import master from '../../utils/app/master'
import { getModulesByName } from '../../extra/apis/common'
import parseTemplate from '../../extra/extraUtils/parseTemplate'
import { getPageUrl } from '../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([
      { pre: 'custom', name: 'informationDetail', next: 'informationDetail'},
    ]),
  },
  onLoad () {
    this.getList()
  },
  jumpHandler (e){
    const { currentTarget: { dataset: { url, item }}} = e
    if(url){
      this.gotoPage(e)
    }else{
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${this.data.informationDetailUrl}?name=${item.name}&cate=${this.data.title}`,
          },
        },
      })
    }
  },  
  getList () {
    const {cate} = this.options
    const title = decodeURIComponent(cate)
    this.setData({
      title: title,
    })
    getModulesByName({
      templateName: title,
    }).then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      this.setData({
        list: res.d.data?.[0]?.elementList?.map(n => parseTemplate(n, ['address', 'subTitle', 'addressInfo', 'photo', 'isOpen', 'content']))?.filter(n => +n.isOpen === 1),
      })
    })
  },
}))
