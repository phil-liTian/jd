// @ts-nocheck
import { isObj, requestAnimationFrame } from '../utils'

const getClassNames = (name: string) => ({
  enter: `mc-${name}-enter mc-${name}-enter-active enter-class enter-active-class`,
  'enter-to': `mc-${name}-enter-to mc-${name}-enter-active enter-to-class enter-active-class`,
  leave: `mc-${name}-leave mc-${name}-leave-active leave-class leave-active-class`,
  'leave-to': `mc-${name}-leave-to mc-${name}-leave-active leave-to-class leave-active-class`,
})

export function transition(showDefaultValue: boolean) {
  return Behavior({
    properties: {
      customStyle: String,
      // @ts-ignore
      show: {
        type: Boolean,
        value: showDefaultValue,
        observer: 'observeShow',
      },
      // @ts-ignore
      duration: {
        type: null,
        value: 300,
        observer: 'observeDuration',
      },
      name: {
        type: String,
        value: 'fade',
      },
    },

    data: {
      type: '',
      inited: false,
      display: false,
    },

    ready() {
      if (this.data.show === true) {
        this.observeShow(true, false)
      }
    },

    methods: {
      observeShow(value: boolean, old: boolean) {
        if (value === old) {
          return
        }

        value ? this.enter() : this.leave()
      },

      enter() {
        const { duration, name } = this.properties
        const classNames = getClassNames(name)
        const currentDuration = isObj(duration) ? duration.enter : duration

        this.status = 'enter'
        this.triggerEvent('before-enter')

        requestAnimationFrame(() => {
          if (this.status !== 'enter') {
            return
          }

          this.triggerEvent('enter')

          this.setData({
            inited: true,
            display: true,
            classes: classNames.enter,
            currentDuration,
          })

          requestAnimationFrame(() => {
            if (this.status !== 'enter') {
              return
            }

            this.transitionEnded = false
            this.setData({ classes: classNames['enter-to'] })
          })
        })
      },

      leave() {
        if (!this.data.display) {
          return
        }

        const { duration, name } = this.properties
        const classNames = getClassNames(name)
        const currentDuration = isObj(duration) ? duration.leave : duration

        this.status = 'leave'
        this.triggerEvent('before-leave')

        requestAnimationFrame(() => {
          if (this.status !== 'leave') {
            return
          }

          this.triggerEvent('leave')

          this.setData({
            classes: classNames.leave,
            currentDuration,
          })

          requestAnimationFrame(() => {
            if (this.status !== 'leave') {
              return
            }

            this.transitionEnded = false
            setTimeout(() => this.onTransitionEnd(), currentDuration)

            this.setData({ classes: classNames['leave-to'] })
          })
        })
      },

      onTransitionEnd() {
        if (this.transitionEnded) {
          return
        }

        this.transitionEnded = true
        this.triggerEvent(`after-${this.status}`)

        const { show, display } = this.data
        if (!show && display) {
          this.setData({ display: false })
        }
      },
    },
  })
}
