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
        const { domain, mallId } = getApp().globalData
        this.setData({
          bgImg: dealWidthImage(value?.customComponentData?.bgImg) || '',
          moreTitle: value?.customComponentData?.moreTitle || '',
          moreUrl: value?.customComponentData?.moreUrl || '',
          title: value?.customComponentData?.title || '',
          list:
            value?.customComponentData?.itemList?.map(n => ({
              ...n,
              url: `${domain}a/gift/${mallId}/detail?gid=${n.id}`,
              image: dealWidthImage(n.image),
            })) || [],
        })
      },
    },
  },
  data: {
    list: [],
    moreLink: '',
    moreTitle: '',
    moreUrl: '',
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    ...common.methods,
    gotoMore() {
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: this.properties.moreUrl,
          },
        },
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
