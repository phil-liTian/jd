import commonBehavior from '../commonBehavior'

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    text: {
      type: String,
      value: '',
    },
  },
  options: {
    addGlobalClass: true,
  },
})
