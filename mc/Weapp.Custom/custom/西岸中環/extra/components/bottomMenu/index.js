import {getModulesByName} from '../../apis/common'
import parseTemplate from '../../extraUtils/parseTemplate'
import commonBehavior from '../commonBehavior'
import {goBack} from '../../extraUtils/extraUtils'
function getUrl (url) {
  const { domain,mallId} = getApp().globalData
  if (url.includes('food') || url.includes('artculture')) {
    url = `${domain}a/home/${mallId}/shop/list`
  } else if (url.includes('tuan')) { 
    url = `${domain}a/hui/${mallId}/promotion/list`
  }
  return url?.replace(/\?.*/, '' ).replace(/(https:)?\/\//, '')
}
Component({
  behaviors: [commonBehavior],
  properties: {
    options: {
      type: Array,
      value: [],
    },
    width: {
      type: String,
    },
  },
  data: {},
  ready () {
    if (!this.data.options?.length) { 
      this.getData()
    } else { 
      this.setOptions()
    }
  },
  pageLifetimes: {
    show () { 
      if (!this.data.options?.length) {
        this.getData()
      } else { 
        this.setOptions()
      }
    },
  },
  methods: {
    gotoPage2 (e) {
      const { url } = e.currentTarget.dataset
      if(url?.includes('#goBack')) {
        goBack()
      }else {
        this.gotoPage(e)
      }
    },
    setOptions () { 
      const { options } = this.data
      const that = getCurrentPages().pop()
      let pageUrl = getUrl(decodeURIComponent(that.pageUrl))
      this.setData({
        list: options.map(n => ({
          ...n,
          isCurrent:  pageUrl && pageUrl === getUrl(n.url),
        })),
      })
    },
    getData () {
      getModulesByName({
        templateName: '固底菜单',
      }, {
        noShowLoading: true,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
      
        const that = getCurrentPages().pop()
        let pageUrl = getUrl(decodeURIComponent(that.pageUrl))
        const list = res.d.data?.find(n => n.name === '固底')?.elementList?.map(n => parseTemplate(n, ['photo', 'photoHighlight'])) || []
    
        this.setData({
          list: list.map(n => ({
            ...n,
            isCurrent:  pageUrl && pageUrl === getUrl(n.url),
          })),
        })
      })
    },
  },
})
