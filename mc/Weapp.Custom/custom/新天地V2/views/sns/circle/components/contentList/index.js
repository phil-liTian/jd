import commonBehavior from '../../../../../extra/components/commonBehavior'
import common from '../../../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
      observer (val) {
        this.data.leftArr = []
        this.data.rightArr = []
        const {localList} = this.data
        this.setData({
          localList: val?.map(n => {
            const fundItem = localList.find(m => m.ID === n.ID)
            return {
              ...n,
              ...fundItem,
            }
          }),
        })
        this.checkSetImagArr()
      },
    },
  },
  data: {
    ...(function (){
      const {domain,mallId} = getApp().globalData
      return {
        detailUrl: `${domain}a/custom/${mallId}/topic/aha?ID=`,
        shopDetailUrl: `${domain}a/custom/${mallId}/circle/shopDetail?id=`,
      }
    }()),
    leftArr: [],
    rightArr: [],
    localList: [],
    count: 0,
  },
  methods: {
    headerImageTap (e) {
      const {item} = e.currentTarget.dataset
      const { shopDetailUrl} = this.data
      if(item.Type === 2) {
        common.goRoutePage(`${shopDetailUrl}${item.UID}`)
      }
    },
    imageLoad (e) {
      const {
        currentTarget: {
          dataset: { index },
        },
        detail: { width, height },
      } = e
      this.setData({
        [`localList[${index}].width`]: width,
        [`localList[${index}].height`]: this.getHeight(width, height),
      })
     this.checkSetImagArr()
    },
    imageError (e) {
      const {
        currentTarget: {
          dataset: { index },
        },
      } = e
      this.setData({
        [`localList[${index}].width`]: 0,
        [`localList[${index}].height`]: 0,
      })
      this.checkSetImagArr()
    },
    checkSetImagArr () {
      const {localList} = this.data
      if(localList.filter(n => n.height).length === localList.length) {
        this.setImgArr()
      }
    },
    setImgArr () {
      const { localList: sourceArr,leftArr, rightArr } = this.data
      let [leftHeight, rightHeight] = [0, 0]
      sourceArr.forEach(item => {
        const itemHeight = item.height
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
    getHeight (width, height) {
      return (height / width) * 340 || 0
    },
    gotoTopicDetail: function (e) {
      let id = e.currentTarget.dataset.id
      common.goRoutePage(`${this.data.giftWebDomain + getApp().globalData.mallId}/topic/aha?ID=${id}`)
    },
  },
})
