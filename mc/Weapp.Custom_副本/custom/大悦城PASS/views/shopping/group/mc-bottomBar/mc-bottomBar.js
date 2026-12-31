// components/mc-bottomBar.js
const common = require('../../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    cur: {
      type: Number || String,
      value: 0,
      observer: function (val) {
        this.setData({ curIndex: val })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    curIndex: 0,
    barArr: [
      {
        name: '首页',
        icon: 'icon1',
        url: `${getApp().globalData.domain}a/shopping/${
          getApp().globalData.mallId
        }/custom/group/list`,
      },
      {
        name: '我的订单',
        icon: 'icon2',
        url: `${getApp().globalData.domain}a/shopping/${
          getApp().globalData.mallId
        }/custom/group/orderList`,
      },
      {
        name: '个人中心',
        icon: 'icon3',
        url: `${getApp().globalData.domain}v/home/user/index?mid=${
          getApp().globalData.mallId
        }`,
      },
    ],
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage (e) {
      let index = e.currentTarget.dataset.index
      if (index != this.data.curIndex) {
        common.goRoutePage(this.data.barArr[index].url)
      }
    },
  },
})
