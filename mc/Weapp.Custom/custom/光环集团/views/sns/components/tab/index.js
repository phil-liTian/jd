import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    pageKey: {
      type: String,
      required: true,
    },
    tabList: {
      type: Array,
      required: true,
    },
    value: {
      type: Number,
      required: true,
      observer (val) {
        this.setData({
          localIndex: val,
        })
      },
    },
  },
  data: {
    localIndex: 0,
  },
  methods: {
    tabChange ({currentTarget: {dataset: {index}}}){
      if(index !== this.data.localIndex) {
        this.triggerEvent('change', index)
      }
    },
  },
})
