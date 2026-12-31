import { getUserTagList } from '../../apis/user/index'
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    list: [],
  },
  ready () {
    this.getUserTagList()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getUserTagList () {
      getUserTagList().then(res => {
        if (res.d) {
          this.setData({
            list: res.d.slice(0, 5),
          })
        }
      }).catch(console.log)
    },
    imageLoaded (e) {
      const { index } = e.currentTarget.dataset
      const { width, height } = e.detail
      this.setData({
        [`list[${index}].width`]: (width / height) * 40,
      })
    },
  },
})
