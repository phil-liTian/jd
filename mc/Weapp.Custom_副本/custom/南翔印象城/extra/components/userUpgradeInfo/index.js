import { getMemberUpLevel } from '../../apis/user/index'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    open: false,
    info: {},
  },
  ready() {
    this.getMemberUpLevel()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getMemberUpLevel() {
      getMemberUpLevel().then(res => {
        if (res.d) {
          this.setData({
            info: res.d,
          })
        }
      })
    },
    openHandler() {
      this.setData({
        open: !this.data.open,
      })
    },
  },
})
