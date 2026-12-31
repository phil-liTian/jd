// const computedBehavior = require('../../../routerPlan/utils/computed/computed');
Component({
  // behavior: [computedBehavior],
  externalClasses: ['jt-class'],
  properties: {
    backgroundColor: {
      type: String,
      value: '#1C58A2'
    },
    color: {
      type: String,
      value: '#FFFFFF'
    },
    type: {
      type: String,
      value: 'primary' // bordered 只有边框, primary
    },
    isround: {
      type: Boolean,
      value: false
    },
    size: {
      type: String,
      value: 'normal' // normal 正常, small 小
    },
    borderRadius: {
      type: String,
      value: '32rpx'
    }
  },
  methods: {
    onClick(e) {
      this.triggerEvent('click', e)
    }
  },
  computed:{
    diyStyle(){
      const { type, backgroundColor, color, isround, borderRadius, style } = this.properties
      return  `background-color: ${type === 'primary' ? backgroundColor : 'transparent'}; color: ${color}; border-radius: ${isround ? borderRadius : ''}; ${style}`
    },

    getClass(){
      const { type, size } = this.properties
      return `jt-btn, ${type === 'bordered' ? 'is-bordered' : ''}, jt-btn-size-${size}`
    }
  }
});