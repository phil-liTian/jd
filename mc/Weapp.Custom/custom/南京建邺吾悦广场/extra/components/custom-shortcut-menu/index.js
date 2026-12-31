// views/12/index.js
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
        this.setData({
          bgImg: dealWidthImage(value?.customComponentData?.bgImg),
          list:
            value?.customComponentData?.photoList?.map(n => ({
              ...n,
              icon: dealWidthImage(n.photo),
            })) || [],
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    list: [],
    bgImg: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    tapProxy2(e) {
      if (e.currentTarget.dataset.item.name === '品牌种草11') {
        /* 锚点 */
        this.triggerEvent('toAnchor', 'brandRecommend')
      } else {
        this.tapProxy(e)
      }
    },
  },
})
