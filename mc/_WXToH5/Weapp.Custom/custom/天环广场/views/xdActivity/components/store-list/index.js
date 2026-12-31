import commonBehavior from '../../../../extra/components/commonBehavior'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    // 店铺列表数据
    storeList: {
      type: Array,
      value: [],
    },
   
  },

  /**
   * 组件的初始数据
   */
  data: {
    ...getPageUrl([
      {
        pre: 'home',
        next: 'shop/detail?id=',
        name: 'detail',
      },
    ]),
  },

  /**
   * 组件的方法列表
   */
  methods: {
   
  },
})