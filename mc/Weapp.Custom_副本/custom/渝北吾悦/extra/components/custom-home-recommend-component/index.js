import commonBehavior from '../commonBehavior'
import { getCommunityContentList } from '../../apis/sns/content'
let canvas = null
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
          list: res.d
        })
      })
    },
    imageLoad(e) {
      const {
        currentTarget: {
          dataset: { index },
        },
        detail: { width, height },
      } = e
      this.setData({
        [`list[${index}].width`]: width,
        [`list[${index}].height`]: height,
      })
      this.data.count += 1
      if (this.data.count === this.data.list.length) {
        this.setImgArr()
      }
    },
    imageError(e) {
      const {
        currentTarget: {
          dataset: { index },
        },
      } = e
      this.setData({
        [`localList[${index}].width`]: 0,
        [`localList[${index}].height`]: 0,
      })
      this.data.count += 1
      if (this.data.count === this.data.list.length) {
        this.setImgArr()
      }
    },

    setImgArr() {
      const { list: sourceArr } = this.data
      const [leftArr, rightArr] = [[], []]
      let [leftHeight, rightHeight] = [0, 0]
      sourceArr.forEach(item => {
        const itemHeight = this.getHeight(item)
        if (leftHeight > rightHeight) {
          rightArr.push(item)
          rightHeight += itemHeight
        } else {
          leftArr.push(item)
          leftHeight += itemHeight
        }
      })
      this.setData({
        leftArr,
        rightArr,
      })
    },
    getHeight(item) {
      return (item.height / item.width) * 334
    },
  },
})
