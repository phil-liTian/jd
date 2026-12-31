<template>
  <view class="main" :data-url="data.content2.Url" @click="gotoPage" :style="'background: ' + (data.attr['background-color'] ? data.attr['background-color'] : '')">
    <view :class="'left ' + (data.AlignType == 1 ? 'alignCenter' : 'alignFlexEnd')">
      <view class="left-img" v-if="data.content1.Width"><image class="_img" :style="'width: ' + data.content1.Width + 'rpx;height: ' + data.content1.Height + 'rpx'" mode="widthFix" :src="data.content1.photoSrc"></image></view>
      <view class="left-text" v-if="title" :style="leftTextStyle">{{ title }}</view>
    </view>
    <view :class="'right ' + (data.AlignType == 1 ? 'alignCenter' : 'alignFlexEnd')">
      <view class="right-time">
        <view class="time">{{ h }}</view>
        <view class="dot">:</view>
        <view class="time">{{ m }}</view>
        <view class="dot">:</view>
        <view class="time">{{ s }}</view>
      </view>
      <view class="right-text" :style="rightTextStyle" v-if="data.content2.Title">{{ data.content2.Title }}</view>
      <view v-if="data.content2.photoSrc" class="right-img" :style="'width: ' + data.content2.Width + 'rpx; height: ' + data.content2.Height + 'rpx'"><image class="_img" mode="widthFix" :src="data.content2.photoSrc"></image></view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        d: '0',
        h: '00',
        m: '00',
        s: '00',
        title: '',
        leftTextStyle: '',
        rightTextStyle: '',
        color: 0,
      }
    },

    components: {},
    props: {
      data: {
        default: null,
      },
    },
    title: '',
    leftTextStyle: {},
    rightTextStyle: {},

    mounted() {
      this.handleFont() //倒计时

      this.countDown(this.data.content1.CountDownTime)
    },

    methods: {
      countDown(end) {
        if (typeof end === 'string') {
          end = end.replace(/-/g, '/')
        }

        var endD = new Date(end)
        var now = +new Date()
        var leftTime = parseInt((endD - now) / 1000)
        leftTime = leftTime <= 0 ? 0 : leftTime
        if (leftTime < 0) return
        var d = parseInt(leftTime / 86400)
        var s = leftTime % 60
        var m = parseInt((leftTime / 60) % 60)
        var h = parseInt((leftTime / 3600) % 24)

        if (leftTime >= 86400) {
          h = h + 24 * d
        }

        var title = this.handleText(d, h, m, s)
        this.d = d
        this.h = this.$common.formatNumber(h + '')
        this.m = this.$common.formatNumber(m + '')
        this.s = this.$common.formatNumber(s + '')
        this.title = title
        setTimeout(() => {
          this.countDown(end)
        }, 1000)
      },

      handleText(d, h, m, s) {
        var str = ''
        var title = this.data.content1.Title

        if (title && title.indexOf('{day}') >= 0) {
          var arr = this.data.content1.Title.split('{day}')

          if (d > 0) {
            str = arr.join(d + '天')
          } else if (h > 0) {
            str = arr.join(h + '小时')
          } else if (m > 0) {
            str = arr.join(m + '分')
          } else {
            str = arr.join(s + '秒')
          }
        } else if (title) {
          str = title
        }

        return str
      },

      handleFont() {
        var obj = this.data
        var leftTextStyle = this.handleFontText(obj.block1.Styles.Title)
        var rightTextStyle = this.handleFontText(obj.block2.Styles.Title)
        this.leftTextStyle = leftTextStyle
        this.rightTextStyle = rightTextStyle
      },

      handleFontText(str) {
        if (str.indexOf('px') > 0) {
          var arr = str.split(';')
          arr[0] = 'font-size:' + arr[0].split(':')[1].replace(/px/g, '') * 2 + 'rpx'
          str = arr.join(';')
        }

        return str
      },
    },
  }
</script>

<style lang="scss">
  @import './mc-newcountdown.scss';
</style>
