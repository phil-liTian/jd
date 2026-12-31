const duration = 500
Component({
    properties: {
        show: {
            type: Boolean,
            value: false
        },
        name:{
          type: String,
          value: ''
        },
        position: {
            type: String,
            value: 'top'
        },
        duration: {
            type: String,
            value: 500
        },
        round: {
            type: Boolean,
            value: false
        },
        closeOnClickOverlay: {
            type: Boolean,
            value: true
        },
        backgroundColor: {
            type: String,
            value: '#F2F2F2'
        },
        title: {
            type: String,
            value: ''
        },
        overlayBackground:{
          type:String,
          value:'rgba(0, 0, 0, 0.75)'
        }
        // close: {
        //     type: Boolean,
        //     value: true
        // }
    },
    data: {
        mountState: true,
        fadeAnim:{},
        slideAnim:{}
    },
    observers: {
        show(val) {
        if (val) {
            this.fadeIn();
            this.slideIn();
        } else {
            this.fadeOut();
            this.slideOut();
        }
        }
    },
    methods: {
      noop() {
      },
        closeOnClickOverlay() {
          if (this.data.closeOnClickOverlay) {
            this.triggerEvent('close');
          }
        },
        onCloseIcon() {
            this.triggerEvent('close');
        },
    fadeIn() {
      const anim = wx.createAnimation({ duration:this.data.duration, timingFunction: 'ease' });
      anim.opacity(1).step();
      this.setData({ fadeAnim: anim.export() });
    },
    fadeOut() {
      const anim = wx.createAnimation({ duration:this.data.duration, timingFunction: 'ease' });
      anim.opacity(0).step();
      this.setData({ fadeAnim: anim.export() });
    },
    slideIn() {
      const anim = wx.createAnimation({ duration:this.data.duration, timingFunction: 'ease' });
      switch (this.data.position) {
        case 'bottom':
          anim.translateY(0).step();
          break;
        case 'top':
          anim.translateY(0).step();
          break;
        case 'left':
          anim.translateX(0).step();
          break;
        case 'right':
          anim.translateX(0).step();
          break;
        default:
          anim.translateY(0).step();
      }
      this.setData({ slideAnim: anim.export() });
    },
    slideOut() {
      const anim = wx.createAnimation({ duration:this.data.duration, timingFunction: 'ease' });
      switch (this.data.position) {
        case 'bottom':
          anim.translateY('100%').step();
          break;
        case 'top':
          anim.translateY('-100%').step();
          break;
        case 'left':
          anim.translateX('-100%').step();
          break;
        case 'right':
          anim.translateX('100%').step();
          break;
        default:
          anim.translateY('100%').step();
      }
      this.setData({ slideAnim: anim.export() });
    }
    },
    lifetimes: {
        detached() {
        // 组件卸载时
            this.setData({ mountState: false });
        }
    }
})
