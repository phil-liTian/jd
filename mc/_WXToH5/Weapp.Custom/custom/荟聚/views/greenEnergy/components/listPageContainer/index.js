import styleBehavior from '../../behavirs/style'

Component({
  behaviors: [styleBehavior],
  externalClasses: ['content-list'],
  options: {
    multipleSlots: true,
  },
  properties: {
    energySkinType: {
      type: String,
    },
    showNoData: {
      type: Boolean,
      value: false,
    },
    list: {
      type: Array,
    },
    loading: {
      type: Boolean,
      value: true,
    },
  },
  ready () {
    this.getThemeConfig(this.data.energySkinType, true)
  },
  data: {
    
  },

})
