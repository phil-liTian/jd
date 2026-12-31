const common = require('../../../utils/common.js')
import Behavior from '../commonBehavior'
Component({
  /**
   * 组件的属性列表
   */
  // behaviors: [Behavior],
  properties: {
    serviceList2: {
      type: Array,
      value: [],
      observer: function(val) {
        console.log('val', val)
        if (val && val.length > 0) {
          this.setData({
            newServiceList: val,
          })
          this.handleData(this.data.newServiceList)
          console.log('this service list', this.data.newServiceList)
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    newServiceList: [],
    returnUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList?tabStatus=8`,
  },

  ready() {},

  /**
   * 组件的方法列表
   */
  methods: {
    handleData(newServiceList) {
      for (const item of newServiceList) {
        const swipLen = Math.ceil(item.categoryList.length / 5)
        item.swipLen = swipLen
        console.log('itme',item)
        if (swipLen > 1 && !item.tile) {
          item.categoryLists = this.splits(item.categoryList)
        } else {
          item.categoryLists = item.categoryList
        }
      }
      this.setData({
        newServiceList,
      })
    },
    gotoPage(e) {
      if (e.currentTarget.dataset) {
        let { eventarg, eventargs, msgkey, tap } = e.currentTarget.dataset
        //动作埋点
        if (!!eventarg || !!eventargs) {
          try {
            common.saAddEventArg(e.currentTarget.dataset);
          } catch (ex) { }
        }
      }
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
    splits(arr) {
      var container = []
      arr.forEach(function(item, index) {
        //进行循环
        var num = Math.floor(index / 5) // 向下取整,加入一个页面想展示3条数据，就将数字为几
        if (!container[num]) {
          container[num] = [] // 如果不存在，则为null
        }

        container[num].push(item) //将数据添加到数组里
      })
      return container
    },
    changeSwip(e) {
      console.log(e)
    },
  },
})
