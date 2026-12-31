import common from "../../../../utils/common";
import { comment } from "../../../../utils/route/routeConfig";

// views/shopping/components/mc-telalert/mc-telalert.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    popshow: {
      type: Object,
      value: false,
      observer: function (val) {
        this.setData({
          showPopData: val
        })
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showPopData: {}
  },

  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove() { },
    cancle(e) {
      let item = e.currentTarget.dataset.item
      if (item?.type === 'pho') {
        if (item.tit === '') return
        wx.makePhoneCall({
          phoneNumber: item.tit,
        });
      } else if (item?.type === 'url') {
        common.goRoutePage(item.url)
      }
      this.triggerEvent('handleCancle', item ? item : 'cacle')
    }

  }
})
