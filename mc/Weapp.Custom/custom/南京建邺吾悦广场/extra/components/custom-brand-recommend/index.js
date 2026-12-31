import common from '../common'
import { getArticleList } from '../../apis/home/index'
import { dealWidthImage } from '../../extraUtils/extraUtils'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: Array,
      observer(value) {
        this.setData({
          showList: value?.map(item => {
            const ptMatched = item.pt.replace(/-/g, '.').match(/\d{4}\.\d{2}\.\d{2}/)
            item.pt = ptMatched && ptMatched[0]
            return item
          }),
        })
      },
    },
  },
  data: {
    loadSuccessCount: 0,
    showList: [],
    right: [],
    left: [],
    isAll: false,
    loading: false,
    pageIndex: 0,
    imgArr: [],
  },
  ready() {
    // this.calcWaterFall(this.properties.list)
    // this.getList()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    ...common.methods,
    getList() {
      if (this.data.isAll || this.data.loading) {
        return
      }
      const { pageIndex } = this.data
      getArticleList({
        pi: pageIndex + 1,
        ps: 10,
        cid: 35,
        scid: 36,
      }).then(res => {
        if (res.d && res.m) {
          this.data.loading = false
          const { l } = res.d
          const { domain, mallId } = getApp().globalData
          this.data.list = l?.map(item => {
            item.p = dealWidthImage(item.p)
            if (item.iol) {
              item.url = item.olu
            } else {
              item.url = `${domain}a/content/${mallId}/article/detail?id=${item.Id}&t=${item.t}`
            }
            const ptMatched = item.pt.replace(/-/g, '/').match(/\d{4}\/\d{2}\/\d{2}/)
            item.pt = ptMatched && ptMatched[0]
            return item
          })
          this.setData({
            list: this.data.list,
          })
        }
      })
    },
    ...common.methods,
    calcWaterFall(newValue) {
      let leftArr = []
      let rightArr = []
      newValue.map(item => {
        let leftHeight = this.getHeight(leftArr) //获取左边的高度
        let rightHeight = this.getHeight(rightArr) //获取右边的高度
        if (rightHeight >= leftHeight) {
          leftArr.push(item)
        } else {
          rightArr.push(item)
        }
      })
      this.setData({
        left: leftArr,
        right: rightArr,
      })
    },
    getHeight(arr) {
      if (arr.length === 0) return 0
      //计算各个位置的高度
      return arr.reduce((total, item) => {
        let imgHeight = (item.height / item.width) * 331
        let titleHeight = item.t ? 40 : 0
        total += Number(imgHeight || 0) + titleHeight
        return total
      }, 0)
    },
    //图片加载
    imgLoad(e) {
      const { list, loadSuccessCount } = this.data
      const { index } = e.currentTarget.dataset
      list[index].width = e.detail.width
      list[index].height = e.detail.height
      //判断是否全部加载完毕
      this.data.loadSuccessCount = loadSuccessCount + 1
      //校验是否加载完毕
      if (loadSuccessCount + 1 === list.length) {
        this.calcWaterFall(this.data.list)
      }
    },
  },
})
