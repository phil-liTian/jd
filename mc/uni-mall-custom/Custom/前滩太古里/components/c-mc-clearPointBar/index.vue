<template>
  <view class="moving-container" v-if="text">
    <view class="moving-inner">
      <view class="moving-bar">{{ text }}</view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        jifen: this.$store.getters.ext.jifen,
        text: ''
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid']),
    },

    created() {
      Promise.all([this.getConfig(), this.getUserExpiredBonus()]).then(([configRes, pointRes]) => {
        if(!configRes.d) {
          return
        }
        const { ConfigValue } = configRes.d
        const { ExpiredBounsTips } = pointRes.d
        if (!ExpiredBounsTips) {
          return
        }
        const pointReg = `\\d+积分`
        const point = ExpiredBounsTips?.match(new RegExp(pointReg))?.[0]?.match(/\d+/)?.[0]
        const timeReg = /\d+年\d+月\d+日/
        const time = ExpiredBounsTips?.match(timeReg)?.[0]
        if (!point && !time) {
          return
        }
        const text = ConfigValue?.replace('$point$', point)?.replace('$date$', time)

        this.text = text
        if (!text) {
          return
        }
        this.$emit('setExpiredBounsTips', text)
      })
    },
    methods: {
      getConfig() {
        return this.$axios({
          url: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
          data: {
            mallID: this.mid,
            ConfigKey: 'clearPointText',
          },
        })
      },
      getUserExpiredBonus() {
        return this.$axios({
          url: 'api/user/Bonus/GetUserExpiredBonus',
          data: {
            mallID: this.mid,
          },
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .moving-container {
    height: 56rpx;
    display: flex;
    align-items: center;
    font-size: 24rpx;
    line-height: 24rpx;
    color: #fff;
    .moving-inner {
      width: 100%;
      overflow: hidden;
    }
    .moving-bar {
      white-space: nowrap;
      width: fit-content;
      -webkit-animation: 10s rowup linear infinite normal;
      animation: 10s rowup linear infinite normal;
    }
  }

  @keyframes rowup {
    0% {
      -webkit-transform: translate3d(100%, 0, 0);
      transform: translate3d(100%, 0, 0);
    }
    100% {
      -webkit-transform: translate3d(-100%, 0, 0);
      transform: translate3d(-100%, 0, 0);
    }
  }
</style>
