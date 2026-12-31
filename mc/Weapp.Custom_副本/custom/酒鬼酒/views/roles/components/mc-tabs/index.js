
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    tabsarr: {
      type: Array,
      default: [],
      observer: function (newValue) {
        if (newValue?.length) {
          let topclass = ''
          newValue.forEach((item) => {
            switch (item.type) {
              case 'paneTabs':
                item.mclass = 'tbitem'
                item.curClass = 'cur2'
                topclass = 'sectabs'
                break
              case 'chooseTabs':
                item.mclass = 'choosecur'
                item.curClass = 'cur'
                topclass = 'sectabs'
                break
              case 'switchBtnsTabs':
                item.mclass = 'switchBtns'
                item.curClass = 'switchCur'
                topclass = 'sectabsSwitch'
                break
              default:
                break
            }
          })
          this.setData({
            topclass,
            tabsarrR: newValue,
          })
        }
      },
      immediate: true,
    },
    curtab: {
      type: [String, Number],
      default: 0,
      observer: function (newValue) {
        this.setData({
          curtabs: newValue,
        })
      },
      immediate: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    topclass: '',
    curtabs: 0,
    tabsarrR: [],
  },

  methods: {
    selectab(e) {
      let curindex = e.currentTarget.dataset.index
      this.setData({
        curtabs: curindex,
      })
      this.triggerEvent('changetabs', { curIndex: curindex, curType: this.data.tabsarr[curindex].type })
    },
  },

})
