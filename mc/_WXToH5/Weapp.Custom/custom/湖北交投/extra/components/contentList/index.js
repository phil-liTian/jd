import {debounce} from '../../extraUtils/extraUtils'
import commonBehavior from '../commonBehavior'
const heightMap = new Map()
Component({
  behaviors: [commonBehavior],
  properties: {
    detailUrl: {
      type: String,
    },
    list: {
      type: Array,
      observer (val, old) {
        this.data.leftArr = []
        this.data.rightArr = []
        // if(old?.length){
        //   wx.showLoading()

        // }
        this.setData({
          localList: val?.map(n => {
            n.OriginalPhoto = n.p
            const sizeInfo =  heightMap.get(n.OriginalPhoto) || {}
            if(n.width && n.height) {
              n.imageOptions = {
                width: 342,
                height: Math.ceil(342 / n.width * n.height),
              }
            }
            return {
              ...n,
              ...sizeInfo,
            }
          }),
        })
        this.checkSetImagArr()
      },
    },
  },
  data: {
    leftArr: [{}, {}, {}, {}],
    rightArr: [{}, {}, {}, {}],
    localList: [],
    count: 0,
  },
  methods: {
    imageLoad (e) {
      let {
        currentTarget: {
          dataset: { id, src },
        },
        detail: { width, height },
      } = e
      if(!width) {
        width = 1
      }
      if(!height){
        height = 1
      }
      const {localList} = this.data
      const index = localList.findIndex(n => n.ID === id)
      const rectHeight = this.getHeight(width, height)
      if(index !== -1){
        this.setData({
          [`localList[${index}].width`]: 324,
          [`localList[${index}].height`]: rectHeight,
        })
      }
      if(!heightMap.has(src)) {
        heightMap.set(src, {
          width,
          height: rectHeight,
        })
      }
      this.checkSetImagArr()
    },
    getStrLength (str) {
      let byteLength = 0
      for (let i = 0; i < str.length; i++) {
        const charCode = str.charCodeAt(i)
        if (charCode <= 0x7F) {
          byteLength += 1
        } else if (charCode <= 0x7FF) {
          byteLength += 2
        } else if (charCode <= 0xFFFF) {
          byteLength += 3
        } else {
          byteLength += 4
        }
      }
      return byteLength
    },
    checkSetImagArr: debounce(function () {
      const {localList} = this.data
      if(localList.every(n => n.height)) {
        this.setImgArr()
      }
    }, 50),
    setImgArr () {
      const [leftArr, rightArr] = [[],[]]
      const { localList: sourceArr } = this.data
      let [leftHeight, rightHeight] = [0, 0]
      sourceArr.forEach(item => {
        const itemHeight = item.height
        const itemTextHeight = 0
        if (leftHeight > rightHeight) {
          rightHeight += (itemHeight + itemTextHeight + 15)
          rightArr.push(item)
        } else {
          leftHeight += (itemHeight + itemTextHeight + 15)
          leftArr.push(item)
        }
      })
      this.setData({
        leftArr,
        rightArr,
      })
      wx.hideLoading()
      this.triggerEvent('loaded')
    },
    getHeight (width, height) {
      return (height / width) * 324 || 0
    },
  },
})
