import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    titleImg: {
      type: String | null,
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
