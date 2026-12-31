<template>
  <view v-if="isShowPicker" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
    <view :class="'pickerView animated ' + (isShowX ? 'fadeIn' : 'fadeOut')" @click.stop="handleCancel"> </view>
    <view :class="'pickerView-box  animated ' + (isShow ? 'slideInUp' : 'slideOutDown')">
      <view class="picker-view-header">
        <view class="cancel" @click.stop="handleCancel">取消</view>
        <view class="top-header-type">{{ title }}</view>
        <view class="submit" @click.stop="handleConfirm">确定</view>
      </view>
      <view class="picker-view">
        <picker-view style="height: 150px" indicator-style="height: 50px;" :value="value" @change="bindChange" @pickstart="start" @pickend="end">
          <picker-view-column class="picker-view-column" v-if="list.length">
            <view v-for="(item, index) in list" :key="index">{{ item.name }}</view>
          </picker-view-column>
        </picker-view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isShowPicker: false,
        isShowX: false,
        pickTempItem: {},
        isScroll: false,
        isClick: false,
        value: [],
        indexVal: '',
      }
    },

    components: {},
    props: {
      title: {
        type: String,
        default: '停车场选择',
      },
      isShow: {
        type: Boolean,
        default: false,
      },
      list: {
        type: Array,
        default: () => [],
      },
    },
    watch: {
      isShow: {
        handler(newVal) {
          this.changeShow(newVal)
        },
        immediate: true,
      },
      list: {
        handler(newVal) {
          this.pickTempItem = newVal.length ? newVal[0] : {}
          this.indexVal = 0
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      changeShow(sBool) {
        if (sBool) {
          this.isShowPicker = true
          this.isShowX = sBool
        } else {
          this.isShowX = sBool
          setTimeout(() => {
            this.isShowPicker = false
          }, 250)
        }
      },
      start() {
        this.isScroll = true
      },
      end() {
        this.isScroll = false
        this.isClick = false
        if (this.isClick) {
          this.emitConfirm()
        }
      },
      bindChange(e) {
        const { value } = e.detail
        this.value = value
        this.indexVal = value[0]
        this.pickTempItem = this.list[value[0]]
      },
      handleCancel() {
        this.isClick = false
        this.$emit('update:isShow', false)
        this.$emit('cancel')
      },
      handleConfirm() {
        this.isClick = true
        if (this.isScroll) {
          return
        }
        this.isClick = false
        this.emitConfirm()
      },
      emitConfirm() {
        this.$emit('update:isShow', false)
        this.$emit('confirm', {
          detail: {
            pickItem: this.pickTempItem,
            indexVal: this.indexVal,
          },
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .pickerView {
    width: 100%;
    height: 100%;
    position: fixed;
    bottom: 0;
    background: rgba(#000, 0.4);
    z-index: 900;
    animation-duration: 0.25s;
  }

  .pickerView-box {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    background: #fff;
    border-top-left-radius: 24rpx;
    border-top-right-radius: 24rpx;
    animation-duration: 0.25s;
    z-index: 901;
    .picker-view-header {
      width: 100%;
      overflow: hidden;
      height: 88rpx;
      line-height: 88rpx;
      font-size: 30rpx;
      text-align: center;
      position: relative;
      border-bottom: 1rpx solid $border-gray-color;
      display: flex;
      align-items: center;
      border-top-left-radius: 24rpx;
      border-top-right-radius: 24rpx;
      .cancel {
        padding: 0 30rpx;
        font-size: 32rpx;
        color: $level2-font-color;
      }
      .top-header-type {
        flex: 1;
        padding: 0 30rpx;
        font-size: 32rpx;
        color: $level1-font-color;
      }
      .submit {
        padding: 0 30rpx;
        font-size: 32rpx;
        color: $theme-color;
      }
    }
    .picker-view {
      width: 100%;
      padding-top: 30rpx;
      padding-bottom: 80rpx;
    }
    .picker-view-column {
      text-align: center;
      line-height: 50px;
      font-size: 32rpx;
    }
  }
</style>
