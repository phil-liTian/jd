import getDataByTemplate2 from '../../../extra/extraUtils/getDataByTemplate2'
import commonBehavior from '../../../extra/components/commonBehavior'
import {getPageObj} from '../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  properties: {

  },
  observers: {

  },
  data: {},
  ready () {
    this.getTabList()
  },
  methods: {
    gotoPageNew (e) {
      const {currentTarget:{dataset: {url, item}}} = e
      if (url && !item.isCurrent) {
        this.gotoPage(e)
      }
    },
    getTabList () {
      getDataByTemplate2('shopList','tabConfig', []).then(res => {
        const pageUrl = getPageObj(-1).pageUrl?.replace(/(https:)?\/\//, '')?.split('?')?.[0]
        this.setData({
          pagedata: res.list?.map(n => ({
            ...n,
            isCurrent: n?.url?.replace(/(https:)?\/\//, '')?.split('?')?.[0]=== pageUrl,
          })),
        })
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.data.pagedata)
      })
    },
  },
})
