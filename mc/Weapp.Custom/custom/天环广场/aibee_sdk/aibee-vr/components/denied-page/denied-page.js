// aibee-vr/components/denied-page.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    icon: {
      type: String,
    },
    title: {
      type: String,
    },
    desc: {
      type: String,
    },
    btnText: {
      type: String
    },
    showJump: {
      type: Boolean,
      value: true
    }
  },

  /**
   * 组件的初始数据
   */
  data: {

  },

  /**
   * 组件的方法列表
   */
  methods: {
    handleTap() {
      this.triggerEvent("click-btn")
    },
    handleJump() {
      this.triggerEvent("jump")
    }
  }
})
