import {throttle} from '../../extraUtils/extraUtils'

Component({
  options: {
    multipleSlots: true,
  },
  externalClasses: ['container-class' ,'close-icon'],
  /**
   * 组件的属性列表
   */
  properties: {
    position: {
      type: String,
      value: 'center',
    },
    show: {
      type: Boolean,
      value: false,
      observer: 'observerShow',
    },
    title: {
      type: String,
    },
    showCloseIcon: {
      type: Boolean,
    },
    noAnimate: {
      type: Boolean,
    },
  },
  data: {
    localShow: false,
    animateLoading: false,
  },
  ready () {
    this.data.isReady = true
    if(this.data.needShow) {
      this.observerShow(true)
    }
  },

  methods: {
    animatePromise (element, animates, dis) {
      return new Promise(resolve => {
        this.animate(element, animates, dis, (res) => {
          resolve(res)
        })
      })
    },
    observerShow (value) {
      if(this.data.noAnimate){
        return
      }
      if(!(this.data.isReady || this.data.animateLoading) && value) {
        this.data.needShow = true
        return
      }
      const {position} = this.properties
      let animate = [{ opacity: 0 },{ opacity: 1 }]
      let innerAnimate = [{ opacity: 0 },{ opacity: 1 }]
      if(position === 'bottom') {
        innerAnimate = [{translateY: '100vh', opacity: 0}, {translateY: '0',opacity: 1}]
      }
      if(position === 'top') {
        innerAnimate = [{translateY: '-100vh',opacity: 0}, {translateY: '0',opacity: 1}]
      }
      if(position === 'left') {
        innerAnimate = [{translateX: '-100vh',opacity: 0}, {translateX: '-30vh',opacity: 0.7}, {translateX: '0',opacity: 1}]
      }
      if(position === 'right') {
        innerAnimate = [{translateX: '100vh',opacity: 0}, {translateX: '0', opacity: 1}]
      }
      this.data.animateLoading = true


      this.animate('.mask', [animate[value ? 0 : 1]])
      this.animate('.inner', [innerAnimate[value ? 0 : 1]])
      this.setData({
        localShow: true,
      })
      if(!value) {
        innerAnimate.reverse()
        animate.reverse()
      }
      Promise.all([this.animate('.inner', innerAnimate, 400), this.animate('.mask', animate , 400)]).then(() => {
        setTimeout(() => {
          if(!value) {
            this.setData({
              localShow: false,
            })
          }
          // this.clearAnimation('mask')
          // this.clearAnimation('inner')
          this.data.animateLoading = false
        },800)

      })

    },
    closeHandler:throttle( function () {
      if(this.data.animateLoading) {
        return
      }
      this.triggerEvent('close')
    }, 50),
    // eslint-disable-next-line @typescript-eslint/no-empty-function
    loop () {
    },
  },
})
