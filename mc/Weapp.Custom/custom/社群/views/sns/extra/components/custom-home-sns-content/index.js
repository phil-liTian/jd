import commonBehavior from '../commonBehavior'
import { getCommunityContentList } from '../../apis/sns/content'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      value: {},
    },
    isLogin: {
      type: Boolean,
      value: false,
    },
  },
  data: {
    itemUrl: '',
    list: [],
    count: 0,
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      itemUrl: `${domain}a/custom/${mallId}/topic/aha?ID=`,
      moreUrl: `${domain}a/custom/${mallId}/circle/index`,
    })
    this.getList()
  },
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getList() {
      getCommunityContentList({
        PageIndex: 1,
        PageSize: 10,
        IsRecommend: true,
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          list: res.d,
        })
      })
    },
  },
})
