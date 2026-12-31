Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    showClose: {
      type: Boolean,
      value: true,
    },
    isShow: {
      type: Boolean,
      value: false,
      observer(newValue, oldValue) {
        if (!newValue && oldValue) {
          this.setData({
            checked: '',
            localOptions: this.properties.options.map(n => {
              n.checked = false
              return n
            }),
          })
          this.triggerEvent('changeSelect', '')
        }
      },
    },
    title: {
      type: String,
      value: '提示标题',
    },
    options: {
      type: Array,
      value: [],
      observer(newValue) {
        this.setData({
          localOptions: newValue.map(n => {
            n.checked = Boolean(n.checked)
            return n
          }),
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    checked: '',
    localOptions: [],
  },
  /**
   * 组件的方法列表
   */
  methods: {
    closePopup() {
      this.triggerEvent('closePopup', false)
    },
    getCheckedIndex() {
      let items = this.data.localOptions
      return items.findIndex(n => n.checked)
    },
    changeHandler(e) {
      const { value } = e.detail
      this.setData({
        localOptions: this.data.localOptions.map(n => ({
          ...n,
          checked: n.value === +value,
        })),
      })
      this.triggerEvent('changeSelect', value)
    },
    itemClick(e) {
      const item = e?.target?.dataset?.item
      if (item) {
        let items = this.data.localOptions
        const clickItemIndex = items.findIndex(n => n.value === item.value)
        const checkedIndex = this.getCheckedIndex()
        if (checkedIndex !== -1) {
          this.setData({
            [`localOptions[${checkedIndex}].checked`]: false,
          })
        }
        this.setData({
          [`localOptions[${clickItemIndex}].checked`]: clickItemIndex === checkedIndex || !item.checked,
          checked: item.value,
        })
        this.triggerEvent('changeSelect', item.value)
      }
    },
  },
})
