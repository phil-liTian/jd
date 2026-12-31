import { transition } from '../common/mixins/transition'
Component({
  options: {
    multipleSlots: true,
  },
  behaviors: [transition(false)],
  /**
   * 组件的属性列表
   */
  properties: {
    overlayStyle: String,
    transition: {
      type: String,
      observer: 'observeClass',
    },
    closeOnClickOverlay: {
      type: Boolean,
      value: true,
    },
    zIndex: {
      type: Number,
      value: 100,
    },
    position: {
      type: String,
      value: 'center',
      observer: 'observeClass',
    },
    /**
     * @describe: 是否显示遮罩层
     * @user: holmes
     * @date: 2021/11/19
     * @params:
     * @return:
     */

    overlay: {
      type: Boolean,
      value: true,
    },
    lockScroll: {
      type: Boolean,
      value: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    componentName: 'mc-popup',
  },
  created() {
    this.observeClass()
  },
  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    //关闭弹框
    closepal() {},
    maskTap() {
      this.triggerEvent('close')
    },

    onClickCloseIcon() {
      this.triggerEvent('close')
    },

    onClickOverlay() {
      this.triggerEvent('click-overlay')

      if (this.data.closeOnClickOverlay) {
        this.triggerEvent('close')
      }
    },
    stopPageScroll() {},
    observeClass() {
      const { transition, position, duration } = this.properties

      const updateData = {
        name: transition || position,
      }

      if (transition === 'none') {
        updateData.duration = 0
        this.originDuration = duration
      } else if (this.originDuration != null) {
        updateData.duration = this.originDuration
      }

      this.setData(updateData)
    },
  },
})
