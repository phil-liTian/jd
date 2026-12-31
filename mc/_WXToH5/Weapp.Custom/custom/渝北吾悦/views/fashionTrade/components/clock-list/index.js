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
        this.data.localList = value
        Promise.all([this.getCanvas()]).then(() => {
          this.loadImage()
        })
      }
    },
    imageLoadHandler(src, index) {
      const { canvas } = this.data
      return new Promise(resolve => {
        const image = canvas.createImage()
        image.src = src
        image.onload = e => {
          const { width, height } = e.path[0] || {}
          this.setData({
            [`localList[${index}].width`]: width,
            [`localList[${index}].height`]: height,
          })
          resolve()
        }
      })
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
    loadImage() {
      const promiseList = this.data.localList?.map((n, i) => this.imageLoadHandler(this.dealWidthImage(n.Photo), i))
      Promise.all(promiseList)
        .then(() => {
          this.setImgArr()
        })
        .catch(n => console.log('%c ===>', 'font-size:20px;color:#5c5c;', n))
    },

    getCanvas() {
      return new Promise(resolve => {
        this.createSelectorQuery()
          .select('#canvas')
          .fields({
            node: true,
            size: true,
          })
          .exec(info => {
            const { node: canvas } = info[0]
            this.data.canvas = canvas
            resolve()
          })
      })
    },
  },
})
