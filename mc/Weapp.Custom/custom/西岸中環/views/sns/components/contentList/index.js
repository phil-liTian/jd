import {getPageUrl,debounce} from '../../../../extra/extraUtils/extraUtils'
import commonBehavior from '../../../../extra/components/commonBehavior'
const heightMap = new Map()
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
      observer (val) {
        this.data.leftArr = []
        this.data.rightArr = []
        this.setData({
          localList: val?.map(n => {
            const sizeInfo =  heightMap.get(n.OriginalPhoto) || {}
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
    leftArr: [],
    rightArr: [],
    localList: [],
    count: 0,
    ...getPageUrl([{
      pre: 'custom',
      next: 'sns/detail?id=',
      name: 'detail',
    }]),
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
          [`localList[${index}].width`]: width,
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
    checkSetImagArr:debounce(function () {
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
        const itemHeight = item.height > 217 ? 217: item.height
        const itemTextHeight = item.Title ? item.Title?.length > 14 ? 103 : 89 : 0
        if (leftHeight > rightHeight) {
          rightHeight += (itemHeight + itemTextHeight)
          rightArr.push(item)
        } else {
          leftHeight += (itemHeight + itemTextHeight)
          leftArr.push(item)
        }
      })
      this.setData({
        leftArr,
        rightArr,
      })
    },
    getHeight (width, height) {
      return (height / width) * 324 || 0
    },
  },
})
