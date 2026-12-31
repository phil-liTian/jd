import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    curtab: {
      type: [String, Number],
      default: 0,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    show: false,
    slectedData: [
      '全部',
      '本年',
      '本月',
      '今日',
    ],
    slectIndexs: [
      1, 3, 2, 4,
    ],
    curtabs: '本月',
    endtime: common.dateFormat(new Date(), 'MM月dd日 HH:mm'),
  },
  methods: {
    changedate(e) {
      let curValue = e.detail.value
      this.setData({
        curtabs: this.data.slectedData[curValue],
      })
      this.triggerEvent('selectedPicker', this.data.slectIndexs[curValue])
    },
    handlePicker() {
      this.setData({
        show: !this.data.show,
      })
    },
  },

})
