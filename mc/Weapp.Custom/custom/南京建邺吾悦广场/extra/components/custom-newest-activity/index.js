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
                const beginMatched = n.beginTime.replace(/-/g, '.').match(/\d{4}\.\d{2}\.\d{2}/)
                const endMatched = n.endTime.replace(/-/g, '.').match(/\d{4}\.\d{2}\.\d{2}/)
                return {
                  ...n,
                  url: `${domain}a/hui/${mallId}/activity/detailV2?id=${n.id}&t=${n.title}`,
                  image: dealWidthImage(n.image),
                  endTime: endMatched && endMatched[0],
                  beginTime: beginMatched && beginMatched[0],
                }
              }) || [],
          })
        }
      },
    },
  },
  data: {
    showList: [],
    deg: 90,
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
    // willJumpingPage(e) {
    //   this.setData({
    //     deg: e.detail,
    //   })
    // },
    scrollHandler(e) {
      this.setData({
        sliderLeft: e.detail.sliderLeft,
      })
    },
    scrolltolowerHandler() {
      console.log('moreUrl====>', this.properties.moreUrl)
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
