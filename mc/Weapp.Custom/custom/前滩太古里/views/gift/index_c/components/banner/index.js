import commonBehavior from '../../../../../extra/components/commonBehavior'
import { getModulesByName} from '../../../../../extra/apis/common'
import parseTemplate from '../../../../../extra/extraUtils/parseTemplate'

Component({
  behaviors: [commonBehavior],
  properties: {
    categoryId: {
      type: String,
      observer (value, odV) {
        if (value === odV) { 
          return
        }
        this.getList(value)
      },
    },
  },
  data: {
    list: [],
    current: 0,
    listObj: {},
  },
  ready () { 
    this.data.getDataPromise = getModulesByName({ configNo: 'giftBanner' }).then((res) => {
      if (!res.d.bizCode) { 
        return
      }
      const listObj = {}
      res?.d?.data?.forEach(n => {
        listObj[n.moduleId] = n.show ? n.elementList?.map(n => parseTemplate(n,['image'])) || [] : []
      })
      this.data.listObj = listObj
        
    }).catch((err) => {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', err)
    })
    const pages = getCurrentPages()
    this.getList(pages[pages.length-1]?.options.cid)
  },
  methods: {
    async getList (id) {
      const value = !id || id === '0' ? 'all' : id
      await this.data.getDataPromise
      if (this.data?.list?.length && this.data.currentValue === value) {
        return
      }
      this.data.currentValue = value
      const list = this.data.listObj[value] || []
      this.setData({
        list: list.length? list : this.data.listObj.all,
        current: 0,
      })
    },
  },
})