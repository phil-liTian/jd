import commonBehavior from '../commonBehavior'
import { getListMallCategory } from '../../apis/shop/index'
Component({
  behaviors: [commonBehavior],
  options: {
    multipleSlots: true,
  },
  externalClasses: ['list-class', 'container-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: Array,
      value: [],
      observer: 'setList',
    },
    autoPlay: {
      type: Number,
      value: 0,
    },
  },
  data: {
    localCurrent: 0,
    localList: [],
  },

  pageLifetimes: {},
  ready () {
    const { mallId, domain } = getApp().globalData
    this.setData({
      listUrl: `${domain}a/hui/${mallId}/promotion/index?t=2&orderF=5&IsNew=true`,
    })
    // this.getListMallCategory()
  },
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    // getListMallCategory () {
    //   getListMallCategory({}, { noShowLoading: true }).then(res => {
    //     if (!res.d) {
    //       return
    //     }
    //     const { mallId, domain } = getApp().globalData
    //     const fund = res.d?.List?.find(n => n.Name === '餐饮')
    //
    //     if (!fund) {
    //       this.setData({
    //         listUrl: `${domain}a/home/${mallId}/shop/list?key=餐饮`,
    //       })
    //     } else {
    //       this.setData({
    //         listUrl: `${domain}a/shopping/${mallId}?__r=310`,
    //       })
    //     }
    //   })
    // },
    setList (value) {
      const result = []
      value?.forEach(n => {
        const last = result[result.length - 1]
        if (last?.length !== 1) {
          result.push([n])
        } else {
          last.push(n)
        }
      })

      this.setData({
        localList: result,
      })
    },
    changeHandler (e) {
      this.setData({
        localCurrent: e.detail.current,
      })
    },
  },
})
