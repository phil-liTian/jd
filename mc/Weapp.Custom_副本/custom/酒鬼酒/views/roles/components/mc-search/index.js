import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    placeholder: {
      type: String,
      default: '请输入',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    foucus: false,
    txtInput: '',
  },
  methods: {
    handleblur(e) {
      let value = e.detail.value
      this.setData({
        txtInput: value,
      })
      this.triggerEvent('searchResult', value)
    },
    clearSearch() {
      this.setData({
        txtInput: '',
        foucus: false,
      })
      this.triggerEvent('searchResult', '')
    },
    handInput(e) {
      this.setData({
        txtInput: e.detail.value,
        foucus: true,
      })
      this.triggerEvent('searchResult', e.detail.value)
    },
    handleConfirm() {
      this.setData({
        foucus: false,
      })
      this.triggerEvent('searchResult', this.data.txtInput)
    },
    handleFocous() {
      this.setData({
        foucus: true,
      })
    },
  },

})
