/*
 * @Author: Do not edit
 * @Date: 2022-02-17 11:04:52
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-17 20:33:30
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\component-line-picker\index.ts
 * @Description:
 */
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    disabled: {
      type: Boolean,
      value: false,
    },
    require: {
      type: Boolean,
      value: true,
    },
    title: {
      type: String,
      value: '',
    },
    placeholder: {
      type: String,
      value: '',
    },
    list: {
      type: Array,
      value: [],
      observer: 'init',
    },
    labelKey: {
      type: String,
      value: 'label',
    },
    valueKey: {
      type: String,
      value: 'value',
    },
    value: {
      /* @ts-ignore*/
      type: [Number, String],
      observer: 'init',
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    selName: '',
    selIndex: <number | null>null,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    init() {
      const { list, value, valueKey, labelKey } = this.properties
      const selIndex = list.findIndex(c => {
        return c[valueKey] === value
      })
      this.setData({
        selIndex,
        selName: list?.[selIndex]?.[labelKey],
      })
      this.triggerEvent('pickerChange', list?.[selIndex]?.[valueKey])
    },
    pickerChange: function(e) {
      this.setData({
        selIndex: e.detail.value,
        selName: this.properties.list[e.detail.value][this.properties.labelKey],
      })
      this.triggerEvent('pickerChange', this.properties.list?.[e.detail.value]?.[this.properties.valueKey])
    },
  },
})
