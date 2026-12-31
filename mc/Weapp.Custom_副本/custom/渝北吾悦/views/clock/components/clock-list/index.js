import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
      value: [],
      observer: 'listChange',
    },
  },
  data: {
    localList: [],
    count: 0,
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      moreUrl: `${domain}a/hui/${mallId}/promotion/index?t=1`,
    })
  },
  /**
   * 组件的初始数据
   data: {

    },

   /**
   * 组件的方法列表
   */
  methods: {
    listChange(value) {
      if (value?.length > 0) {
        this.setData({
          localList: value,
        })
      }
    },
    imageLoad(e) {
      const {
        currentTarget: {
          dataset: { index },
        },
        detail: { width, height },
      } = e
      this.setData({
        [`localList[${index}].width`]: width,
        [`localList[${index}].height`]: height,
      })
      this.data.count += 1
      if (this.data.count === this.data.localList.length) {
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
      if (this.data.count === this.data.localList.length) {
        this.setImgArr()
      }
    },

    setImgArr() {
      const { localList: sourceArr } = this.data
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
