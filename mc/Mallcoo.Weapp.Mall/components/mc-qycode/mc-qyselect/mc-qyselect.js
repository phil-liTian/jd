import common from '../../../utils/common.js'

Component({
  properties: {},
  data: {
    list: [],
    isDisabled: true,
    title: '',
    isShow: false,
    codeType: 0,
    titleOptions: [{
      type: 1,
      title: '联系人'
    }, {
      type: 2,
      title: '社群'
    }]
  },
  methods: {
    init(options) {
      options.codeList.forEach(item => item.selected = false)
      const typeItem = this.data.titleOptions.find(item => item.type == options.qrCodeType)
      this.setData({
        codeType: options.codeType,
        title: typeItem ? typeItem.title : '',
        list: options.codeList,
        isShow: true,
      })
    },
    handleSelectItem(e) {
      const { index: selectIndex } = e.currentTarget.dataset
      const list = [...this.data.list]
      if (list[selectIndex].selected) return
      list.forEach((item, index) => {
        item.selected = index === selectIndex
      })
      this.setData({
        list,
        isDisabled: false,
      })
    },
    handleConfirm() {
      if (this.data.isDisabled) return
      const item = this.data.list.find(item => item.selected)
      if (item) {
        this.setData({
          isShow: false,
        })
        this.triggerEvent('confirm', item)
      }
    },
    handleCloseSelectModel() {
      this.setData({
        isShow: false,
      })
    },
    stopPageScroll() { },
  },
})
