import common from '../common'
import { dealWidthImage } from '../../extraUtils/extraUtils'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    userToken: {
      type: String,
    },
    componentData: {
      type: Object,
      observer(value) {
        const { domain, mallId } = getApp().globalData
        let photoList = value?.customComponentData?.itemList?.slice(0, 8) || []
        let list = []
        const { length } = photoList
        const getUrl = function(url) {
          return `${domain}a/custom/${mallId}/redirect/thirdparty?url=${encodeURIComponent(url)}`
        }

        if (length <= 3) {
          list = photoList.map(n => {
            n.url = getUrl(n.skipUrl)
            n.image = dealWidthImage(n.image)
            return [n]
          })
        } else {
          list = [[], [], [], []]
          photoList.forEach((n, i) => {
            n.url = getUrl(n.skipUrl)
            n.image = dealWidthImage(n.image)
            list[i % Math.ceil(length / 2)].push(n)
          })
        }
        this.setData({
          bgImg: dealWidthImage(value?.customComponentData?.bgImg),
          moreTitle: value?.customComponentData?.moreTitle || '',
          moreUrl: getUrl(value?.customComponentData?.moreUrl),
          title: value?.customComponentData?.title || '',
          list: list.filter(n => n.length > 0),
        })
      },
    },
  },
  data: {
    sliderLeft: '',
    list: [],
    moreTitle: '',
    moreUrl: '',
  },

  ready() {},
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    ...common.methods,
    scrollHandler(e) {
      this.setData({
        sliderLeft: e.detail.sliderLeft,
      })
    },
    scrolltolowerHandler() {
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: this.data.moreUrl,
          },
        },
      })
    },
  },
})
