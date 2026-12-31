import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {},
  data: {},
  ready () {
    this.getData()
  },
  methods: {
    getData () {
      getDataByTemplate('bottomMenuConfig', 'baseConfig', ['count', 'bg']).then(res => { 
        const {count, bg } = res?.list?.[0] || {}
        this.setData({
          count,
          bg: common.formatImgUrl(bg,  null,null, 1, 100, '_raw'),
          midIndex: Math.floor(count/2),
        })
      })
      getDataByTemplate('bottomMenuConfig', 'iconConfig', ['icon']).then(res => { 
        const { list } = res
        function getUrl (url){
          return url?.replace(/\?.*/, '' ).replace(/(https:)?\/\//, '')
        }
        const that = getCurrentPages().pop()
        let pageUrl = getUrl(decodeURIComponent(that.pageUrl))
        console.log(list)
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
