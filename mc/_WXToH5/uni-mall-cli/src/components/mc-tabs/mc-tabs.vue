<template>
  <view :class="topclass">
    <text v-for="(item, index) in tabsarrR" :key="index" :class="[item.mclass, curtabs === index ? item.curClass : '']" @click="selectab" :data-index="index">{{ item.name }}</text>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        topclass: '',
        curtabs: 0,
        tabsarrR: [],
      }
    },
    props: {
      tabsarr: {
        type: Array,
        default() {},
      },
      curtab: {
        type: [String, Number],
        default: 0,
      },
    },
    watch: {
      tabsarr: {
        handler: function (newVal, oldVal) {
          newVal.forEach((item) => {
            switch (item.type) {
              case 'paneTabs':
                item.mclass = 'tbitem'
                item.curClass = 'cur2'
                this.topclass = 'sectabs'
                break
              case 'chooseTabs':
                item.mclass = 'choosecur'
                item.curClass = 'cur'
                this.topclass = 'sectabs'
                break
              case 'switchBtnsTabs':
                item.mclass = 'switchBtns'
                item.curClass = 'switchCur'
                this.topclass = 'sectabsSwitch'
                break
              default:
                break
            }
          })
          this.tabsarrR = newVal
        },
        immediate: true,
      },
      curtab: {
        handler(value) {
          this.curtabs = Number(value)
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      selectab(e) {
        const index = e.currentTarget.dataset.index
        this.curtabs = index
        this.$emit('changetabs', { curIndex: index, curType: this.tabsarr[index].type })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .sectabs {
    display: flex;
    align-items: center;
    .choosecur {
      text-align: center;
      border-radius: 16rpx;
      color: #2b2f32;
      border: 2rpx rgba(43, 47, 50, 0.24) solid;
      padding: 16rpx;
      min-width: 120rpx;
      position: relative;
      overflow: hidden;
      &:not(:last-child) {
        margin-right: 24rpx;
      }
    }
    .cur {
      border-width: 3rpx;
      border-color: #2b2f32;
      &:after {
        font-family: 'iconfont';
        content: '\e677';
        position: absolute;
        right: 0;
        bottom: -1rpx;
        background-color: #2b2f32;
        color: #fff;
        font-weight: bold;
        text-align: center;
        padding: 1rpx 0 0 4rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        border-top-left-radius: 80%;
        font-size: 16rpx;
        font-weight: normal;
      }
    }
    .tbitem {
      padding: 24rpx 24rpx 0rpx 0;
      display: flex;
      flex-direction: column;
      align-items: center;
      font-size: 32rpx;
      color: #727679;
      text-align: center;
      line-height: 32rpx;
      font-weight: 400;
      position: relative;
    }
    .cur2 {
      color: #2b2f32;
      font-weight: 600;
      &:after {
        position: absolute;
        content: '';
        width: 48rpx;
        height: 8rpx;
        top: 68rpx;
        text-align: center;
        border-radius: 4rpx;
        background: $theme-color;
      }
    }
  }
  .sectabsSwitch {
    background: #12100a;
    border-radius: 16rpx;
    padding: 0 4rpx;
    height: 64rpx;
    margin: 0 auto 50rpx;
    display: flex;
    align-items: center;
    .switchBtns {
      color: rgba(#fff, 0.5);
      flex: 1;
      text-align: center;
      font-size: 26rpx;
      padding: 0 10rpx;
      line-height: 56rpx;
      white-space: nowrap;
      &.switchCur {
        background: #27231c;
        border-radius: 14rpx;
        font-weight: 500;
        color: $theme-color;
      }
    }
  }
</style>
