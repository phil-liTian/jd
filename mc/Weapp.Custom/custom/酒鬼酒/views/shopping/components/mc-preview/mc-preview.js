/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2022-11-02 10:38:05
 * @LastEditors: yangbinbin
 * @LastEditTime: 2022-11-04 11:17:31
 */
// components/mc-popad/mc-popad.js
import common from '../../../../utils/common.js'
const app = getApp()

Component({
  properties: {
    isShow: {
      type: Boolean,
      value: true,
      observer: function(newVal) {
        this.setData({
          isShowpop: newVal,
        })
      },
    },
    reviewtype: {
      type: String,
      value: '',
      observer: function(newVal) {
        this.setData({
          rtype: newVal,
        })
      },
    },
    reviewData: {
      type: String,
      value: '',
      observer: function(newVal, oldVal) {
        // let pt = common.formatImgUrl(newVal, 410, 410, 0, 100, 'jpg')
        // this.setData({
        //   imgList: pt,
        // })
      },
    },
  },

  data: {
    imgList: '',
    currentIndex: 0,
    isShowpop: false,
    rtype: '',
  },
  methods: {
    stopPageScroll() {
      return
    },

    //关闭弹框
    closemask() {
      this.setData({
        isShowpop: false,
        isShow: false,
      })
    },
  },
})
