<template>
  <!--views/lottery/components/lottery-countdown.wxml-->
  <text>{{ CountDownText }}</text>
</template>

<script>
  export default {
    data() {
      return {
        CountDownText: '',
        CountTime: 0,
        StartTime: 0,
        timer: null,
        interval: 1000,
        localStartTime: 0,
        count: 0,
      }
    },

    components: {},
    props: {
      startDate: {
        type: String,
        default: '',
      },
      endDate: {
        type: String,
        default: '',
      },
    },
    watch: {
      startDate: {
        handler: function (v) {
          // console.log('startDate:', v)
        },
        immediate: true,
      },
      endDate: {
        handler: function (v) {
          // console.log('endDate:', v)
        },
        immediate: true,
      },
    },
    onPageShow: function () {
      // console.log('page show')
      this.startCountDown()
    },
    onPageHide: function () {
      // console.log('page hide')
      this.destoryCountDown()
    },
    onPageResize: function () {},

    mounted() {
      // console.log('ready')
      this.startCountDown()
    },

    destroyed() {
      // console.log('detached')
      this.destoryCountDown()
    },

    methods: {
      destoryCountDown() {
        if (this.timer) {
          clearInterval(this.timer)
          this.timer = null
        }
      },

      startCountDown() {
        const t1 = new Date(this.startDate.replace(/-/g, '/')).getTime()
        const t2 = new Date(this.endDate.replace(/-/g, '/')).getTime()
        const t = t2 - t1
        this.CountTime = t
        this.localStartTime = new Date().getTime()
        this.$nextTick(() => {
          if (t > 0) {
            this.timer = setTimeout(() => {
              this.calcTime()
            }, this.interval)
          } else {
            this.$emit('end')
          }
        })
      },

      calcTime() {
        var offset, nextTime
        const count = this.count + 1
        offset = new Date().getTime() - (this.localStartTime + count * this.interval)
        nextTime = this.interval - offset

        if (nextTime < 0) {
          nextTime = 0
        }

        const t = this.CountTime - this.interval
        const d = Math.floor(t / (24 * 60 * 60 * 1000))
        const h = Math.floor((t - d * 24 * 60 * 60 * 1000) / (60 * 60 * 1000))
        const m = Math.floor((t - d * 24 * 60 * 60 * 1000 - h * 60 * 60 * 1000) / (60 * 1000))
        const s = Math.floor((t - d * 24 * 60 * 60 * 1000 - h * 60 * 60 * 1000 - m * 60 * 1000) / 1000)
        let str = (m ? (m < 10 ? '0' + m : m) + ':' : '00' + ':') + (s ? s < 10 ? '0' + s : s : '00');

        if (t < 0) {
          clearTimeout(this.timer)
          this.$emit('end')
        } else {
          this.count = count
          this.CountDownText = str
          this.CountTime = t
          this.$nextTick(() => {
            this.timer = setTimeout(() => {
              this.calcTime()
            }, nextTime)
          })
        }
      },
    },
  }
</script>
