import {getMainMall} from '../../extraUtils/getMall'
import common from '../../../utils/common'
Component({
  properties: {},
  data: {
    show: false,
  },
  ready () {
    const pages = getCurrentPages()
    this.pageUrl = pages[pages.length - 1].pageUrl
    getMainMall().then(res => {
      this.setData({
        mainMall: res,
      })
    })
  },
  methods: {
    closeHandler () {
      this.setData({
        show: false,
      })
      this.data?.reject?.()
    },
    showHandler () {
      this.setData({
        show: true,
      })
      return new Promise((resolve, reject) => {
        this.data.reslove = resolve
        this.data.reject = reject
      })
    },
    toMainMall () {
      const {mainMall} = this.data
      getApp().setMallId(mainMall.MallId)
      common.switchMall.call(this)
      common.setCookie('selectMallId', mainMall.MallId)
      this.data?.reslove?.()
    },
    showMainExplain () {
      this.selectComponent('#mallExplain').showHandler()
    },
  },
})
