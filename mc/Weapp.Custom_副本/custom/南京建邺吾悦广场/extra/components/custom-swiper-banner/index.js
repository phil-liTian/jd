import common from '../common'
import { dealWidthImage } from '../../extraUtils/extraUtils'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      observer(newValue) {
        this.setData({
          swiperList:
            newValue?.customComponentData?.photoList?.map(n => ({
              ...n,
              ImageUrl: dealWidthImage(n.photo),
            })) || [],
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    current: 0,
    showCurrent: 0,
    swiperList: [],
  },

  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    swiperChange(e) {
      const { current } = e.detail
      this.data.current = current
      this.current = this.setData({
        showCurrent: current,
      })
    },
  },
})
