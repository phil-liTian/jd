import common from '../common'
import { getRect, debounce, throttle } from '../../../extra/extraUtils/extraUtils'

Component({
  options: {
    multipleSlots: true,
  },
  externalClasses: ['list-class', 'container-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    noIndicator: {
      type: Boolean,
      value: true,
    },
    length: {
      type: Number,
    },
    title: {
      type: String,
    },
    background: {
      type: String,
    },
    moreLink: {
      type: String,
    },
    paddingBottom: {
      type: String,
    },
    right: {
      type: Number,
      value: 15,
    },
    /* 没屏幕个数 */
    rowCount: {
      type: Number,
      value: 1,
    },
    scrollX: {
      type: Boolean,
      value: true,
    },
    showMore: {
      type: Boolean,
      value: true,
    },
  },
  data: {
    scrollContainerWidth: 0,
    moreContainerWidth: 0,
    scrollLeft: '',
    scrollTimer: null,
    scrollEndPromiseResolve: null,
    scrollEndPromise: null,
    scrollWidth: '',
    isTouching: false,
    canJumpPage: true,
    offsetXStart: 0,
    offsetXEnd: 0,
    offsetYStart: 0,
    offsetYEnd: 0,
  },

  ready() {
    if (!this.properties.noIndicator) {
      return
    }
    getRect(this, '.scroll-container').then(res => {
      this.data.scrollContainerWidth = res.width
    })
    getRect(this, '#more').then(res => {
      if (!res) {
        return
      }
      this.data.moreContainerWidth = res.width + this.properties.right
    })
  },
  pageLifetimes: {
    show() {
      this.data.canJumpPage = true
    },
  },
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    ...common.methods,
    scrolltolowerHandler: throttle(function() {
      if (this.properties.noIndicator) {
        const { length } = this.properties
        this.triggerEvent('scrollHandler', {
          sliderLeft: ((length - 1) / length) * 100,
        })
      }
    }, 300),
    touchstartHandler(e) {
      this.data.touchstartHandler = true
      this.data.offsetXStart = e.changedTouches[0].clientX
      this.data.offsetYStart = e.changedTouches[0].pageY
    },
    touchendHandler(e) {
      if (e) {
        this.data.offsetXEnd = e.changedTouches[0].clientX
        this.data.offsetYEnd = e.changedTouches[0].pageY
      }
      this.data.touchstartHandler = false
      clearTimeout(this.data.scrollTimer)
      this.data.scrollTimer = setTimeout(() => {
        this.data.scrollEndPromiseResolve && this.data.scrollEndPromiseResolve()
      }, 100)
    },
    /**
     * @describe: 滑到最右边
     * @user: holmes
     * @date: 2021/11/5
     * @params:
     * @return:
     */

    timerRight(e) {
      const { scrollLeft, scrollWidth } = e.detail
      const { scrollContainerWidth, scrollTimer, moreContainerWidth, offsetXStart, offsetXEnd } = this.data
      clearTimeout(scrollTimer)
      this.data.scrollEndPromiseResolve = null
      const offsetRight = scrollWidth - scrollLeft - scrollContainerWidth

      // if (offsetRight <= 80) {
      //   this.triggerEvent('willJumpingPage', ((80 - offsetRight) / 80) * 180 + 90)
      // }

      if (offsetRight <= moreContainerWidth) {
        this.data.scrollEndPromise = new Promise(res => {
          this.data.scrollEndPromiseResolve = res
        }).then(() => {
          this.setData({
            scrollLeft: scrollWidth - moreContainerWidth - scrollContainerWidth,
          })
          /* 当距离底部1px 并且触摸开始距离减去结束是的距离大于80才会触发 */
          if (offsetRight <= 1 && this.data.canJumpPage && offsetXStart - offsetXEnd >= 80) {
            this.data.canJumpPage = false
            this.triggerEvent('scrolltolowerHandler')
          }
        })
      }
      if (!this.data.touchstartHandler) {
        this.touchendHandler()
      }
    },
    scrollHandler: debounce(function(e) {
      this.timerRight(e)
      if (!this.properties.noIndicator) {
        return
      }
      const { scrollLeft, scrollWidth } = e.detail
      const { scrollContainerWidth } = this.data
      this.data.scrollWidth = scrollWidth
      const { length, right } = this.properties
      const calcWidth = scrollWidth - scrollContainerWidth - right
      const calcLeft = Math.min(Math.max(0, scrollLeft), calcWidth)

      this.triggerEvent('scrollHandler', {
        sliderLeft: length === 0 ? 0 : (((calcLeft / calcWidth) * (length - 1)) / length) * 100,
        width: scrollContainerWidth,
      })
    }, 16),
  },
})
