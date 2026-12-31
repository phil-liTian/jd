import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
      value: [],
    },
  },
  data: {
    ...(function () {
      return {
        showMore: false,
      }
    })(),
  },
  ready () {
  },
  methods: {
    openMoreModal () {
      this.setData({
        showMore: true,
      })
    },
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      const handler = url?.replace(/.*#/, '')
      if(handler && this[handler]) {
        this[handler]?.()
        return
      }
      if (url) {
        common.goRoutePage(url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    menutap(e){
      let url = e.currentTarget.dataset.url
      let name = e.currentTarget.dataset.name
      if(url && name){
        common.goRoutePage(url, e.currentTarget.dataset.type || 'navigateTo')
      }else{
        this.setData({
          showMore: true,
        })
      }
    },
    close () {
      this.setData({
        showMore: false,
      })
    },
  },
})
