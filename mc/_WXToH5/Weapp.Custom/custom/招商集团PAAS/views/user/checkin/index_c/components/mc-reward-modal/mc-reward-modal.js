/**
 * 签到奖励弹窗组件
 * 支持手动调用 show / hide 方法
 *
 * 使用示例：
 *  wxml: <mc-reward-modal id="rewardModal" />
 *  js:   this.selectComponent('#rewardModal').show({
 *          tipText: '5张代金券',
 *          descText: '奖励将在 10分钟内 发放至您的账户'
 *        })
 */
Component({
  options: {
    multipleSlots: true
  },

  properties: {
    // 默认提示文案（图片中 "5张代金券" 位置）
    tipText: {
      type: String,
      value: ''
    },
    // 副文案
    descText: {
      type: String,
      value: ''
    },
    // 点击蒙层是否可关闭
    maskClosable: {
      type: Boolean,
      value: false
    }
  },

  data: {
    visible: false
  },

  methods: {
    /**
     * 手动展示弹窗
     * @param {Object} options 可选参数
     * @param {String} options.tipText 提示文案（如：5张代金券）
     * @param {String} options.descText 副文案
     */
    show(options = {}) {
      const updateData = { visible: true };
      if (typeof options.tipText !== 'undefined') {
        updateData.tipText = options.tipText;
      }
      if (typeof options.descText !== 'undefined') {
        updateData.descText = options.descText;
      }
      this.setData(updateData);
    },

    /**
     * 手动隐藏弹窗
     */
    hide() {
      this.setData({ visible: false });
    },

    /**
     * 点击 开心收下 按钮
     */
    onConfirm() {
      this.triggerEvent('confirm');
      this.hide();
    },

    /**
     * 点击关闭按钮
     */
    onClose() {
      this.triggerEvent('close');
      this.hide();
    },

    /**
     * 点击蒙层
     */
    onMaskTap() {
      if (this.data.maskClosable) {
        this.onClose();
      }
    },

    noop() {}
  }
});