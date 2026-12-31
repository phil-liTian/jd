// components/mc-search/mc-search.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    inputData: {
      type: Object,
      value: {},
      observer: function(newval) {
        this.setData({
          commentinputData: newval,
          txtInput: newval.txtInput,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    foucus: false,
    txtInput: '',
    cancleName: '取消',
    commentinputData: { placeholder: '请输入', showCancle: true },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    handleblur(e) {
      this.setData({
        txtInput: e.detail.value,
        foucus: false,
      })
      if (!e.detail.value) {
        this.setData({
          cancleName: '搜索',
        })
      }
      console.log('input' + this.data.txtInput)
      this.triggerEvent('inputResult', this.data.txtInput)
    },
    bindlinkto() {
      // var url = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search';
      // common.goRoutePage(url,'redirectTo');
      wx.navigateBack({
        delta: 1,
      })
    },
    clearSearch() {
      this.setData({
        txtInput: '',
        cancleName: '取消',
        foucus: false,
      })
      this.triggerEvent('inputResult', this.data.txtInput)
    },
    handInput(e) {
      this.setData({
        foucus: true,
        txtInput: e.detail.value,
        cancleName: '搜索',
      })
    },
    handleConfirm(e) {
      this.setData({
        txtInput: e.detail.value,
        foucus: true,
      })
      if (!e.detail.value) {
        this.setData({
          cancleName: '搜索',
        })
      }
      this.triggerEvent('inputResult', this.data.txtInput)
    },
    handleFocous(e) {
      this.setData({
        foucus: true,
      })
      if (!e.detail.value) {
        this.setData({
          cancleName: '搜索',
        })
      } else {
        this.setData({
          cancleName: '取消',
        })
      }
    },
    cancel() {
      if (this.data.cancleName == '取消') {
        this.setData({
          txtInput: '',
          foucus: false,
        })
      }
      this.triggerEvent('inputResult', this.data.txtInput)
    },
  },
})
