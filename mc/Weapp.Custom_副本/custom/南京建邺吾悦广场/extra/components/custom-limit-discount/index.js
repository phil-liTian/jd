import common from '../common'
import { dealWidthImage } from '../../extraUtils/extraUtils'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      observer(value) {
        const { customComponentData } = value
        if (customComponentData) {
          const { domain, mallId } = getApp().globalData
          this.setData({
            bgImg: dealWidthImage(customComponentData?.bgImg),
            moreTitle: customComponentData?.moreTitle,
            moreUrl: customComponentData?.moreUrl,
            title: customComponentData?.title,
            showList:
              customComponentData?.itemList?.slice(0, 4).map(n => {
                const timeMatch = n.endTime.replace(/-/g, '.').match(/\d{4}.\d{2}.\d{2}/)
                return {
                  ...n,
                  url: `${domain}a/hui/${mallId}/promotion/detail?id=${n.id}`,
                  time: timeMatch && timeMatch[0],
                  image: dealWidthImage(n.image),
                }
              }) || [],
          })
        }
      },
    },
  },
  data: {
    showList: [],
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
            url: this.properties.moreUrl,
          },
        },
      })
    },
  },
})
