import common from '../common'

Component({
  externalClasses: ['my-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    itemInfo: {
      type: Object,
      value: {},
    },
    value: {
      type: [String, Number],
      value: '',
      observer: function (v) {
        if(!v) {
          return
        }
        const {range, type} = this.data.itemInfo || {}
        if (type === 'select' && Array.isArray(range)) {
          const selIndex = range.findIndex(c => {
            return c.value === v
          })
          if (selIndex === -1) {
            return
          }
          this.setData({
            selIndex,
            selName:range[selIndex]?.label,
          })
          this.triggerEvent('setItemValue', range[selIndex]?.value)
        }
      },
    },
    showSub: {
      type: Boolean,
    },
    broadCategoryId: {
      type: String,
      value: '',
    },
    maxDate: {
      type: String,
      value: common.dateFormat(new Date(), 'yyyy-MM-dd'),
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    cardTypeIndex: null,
    selName: '',
    selIndex: null,
    startDate: common.dateFormat(new Date(new Date().setMonth(new Date().getMonth() - 3)), 'yyyy-MM-dd'),
    subList: [],
    subSelected: [],
  },

  methods: {
    ...common.methods,
    cardClick (e) {
      this.triggerEvent('cardClick')
      this.tapProxy(e)
    },
    setItemValue (e) {
      const {currentTarget: {dataset: {key}}, detail: {value}} = e
      if(key) {
        this.setData({
          [key]: value,
        })
        this.triggerSetSubValue()
      }else {
        this.triggerEvent('setItemValue', value)
        this.triggerSetSubValue()
      }
    },
    triggerSetSubValue () {
      const { subSelected,itemInfo : {range}, selIndex} = this.data
      if(!range?.[selIndex]?.Parameters?.length){
        return
      }
        this.triggerEvent('setItemSubValue', range[selIndex]?.Parameters?.map((n, i) => ({
        ...n,
        FieldValue: subSelected[i]?.label,
        Remarks: subSelected[i]?.remark,
      })))
    },
    pickerChange: function (e) {
      const {currentTarget: {dataset: {key, index}}, detail: {value}} = e
      const {subList} = this.data
      if (key) {
        const label = subList[index]?.FieldOptions?.[value]
        this.setData({
          [key]: {
            isShowOtherInput: label === '其他' || label === '其它',
            index: value,
            label,
          },
        })
        this.triggerSetSubValue()

      } else {
        if(!e.detail.value){
          return
        }
        let {label, Parameters, value} = this.data.itemInfo?.range?.[e.detail.value] || {}
        Parameters = Parameters?.filter(n => n.FieldType !== 1)
        this.setData({
          selIndex: e.detail.value,
          selName: label,
          subList: Parameters || [],
          subSelected: Parameters?.map(() => ({
            index: '',
            label: '',
          })),
        })
        this.triggerEvent('setItemValue', value)
        this.triggerSetSubValue()
      }
    },
  },
})
