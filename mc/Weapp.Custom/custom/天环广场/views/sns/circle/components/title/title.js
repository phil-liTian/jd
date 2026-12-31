import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    title: {
      type: String,
    },
    moreUrl: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    imageOptions: {
      folder: 'png',
    },
  },
  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    toMorePage() {
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: this.properties.moreUrl,
          },
        },
      })
    },
  },
})
