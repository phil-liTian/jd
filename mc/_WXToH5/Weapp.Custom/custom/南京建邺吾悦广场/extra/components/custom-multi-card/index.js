// views/12/index.js
import common from '../common'
import { dealWidthImage } from '../../extraUtils/extraUtils'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    type: {
      type: String,
    },
    componentData: {
      type: JSON,
      observer(newValue) {
        const list = newValue?.customComponentData?.photoList?.map(n => ({
          ...n,
          ImageUrl: dealWidthImage(n.photo),
        }))
        const multiCardType = list?.length === 4 ? 4 : 3
        this.setData({
          firstItem: (list && list[0]) || {},
          rightItem: multiCardType === 3 ? list?.slice(1, 3) : list?.slice(1, 4) || [],
          multiCardType,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    list: [],
  },

  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
  },
})
