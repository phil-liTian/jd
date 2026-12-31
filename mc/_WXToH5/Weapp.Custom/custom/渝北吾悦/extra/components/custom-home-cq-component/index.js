import commonBehavior from '../commonBehavior'
import { getCircleList } from '../../apis/sns/circle'
import { getConfig } from '../../apis/community/index'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      value: {},
      observer: 'getList',
    },
  },
  data: {
    list: [],
    config: {},
    moreUrl: '',
    itemUrl: '',
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      moreUrl: `${domain}a/custom/${mallId}/circle/list`,
      itemUrl: `${domain}a/custom/${mallId}/circle/detail?ID=`,
    })
    this.getCircleList()
    this.getConfig()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getConfig() {
      getConfig().then(res => {
        if (res.d) {
          this.setData({
            config: res.d,
          })
        }
      })
    },
    getCircleList() {
      getCircleList({
        PageIndex: 1,
        PageSize: 10,
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          list: res.d || {},
        })
      })
    },
  },
})
