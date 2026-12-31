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
        <picker-view style="height: 150px" indicator-style="height: 50px;" :value="[indexVal]" @change="bindChange" @pickstart="start" @pickend="end">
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
        indexVal: 0,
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
      selectedIndex: {
        type: Number,
        default: 0,
      },
    },
    watch: {
      isShow: {
        handler(newVal) {
          if (newVal) {
            this.resetToSelected()
          }
          this.changeShow(newVal)
        },
        immediate: true,
      },
      list: {
        handler(newVal) {
          const idx = this.selectedIndex != null ? this.selectedIndex : this.indexVal || 0
          this.indexVal = idx
          this.pickTempItem = newVal.length > 0 ? newVal[idx] || newVal[0] : {}
        },
        immediate: true,
        deep: true,
      },
      selectedIndex: {
        handler(newVal) {
          const idx = newVal != null ? newVal : 0
          const list = this.list
          this.indexVal = idx
          this.pickTempItem = list.length > 0 ? list[idx] || list[0] : {}
        },
      },
    },
    created() {
      // 非响应式实例属性，同步自原小程序组件的 this._isClick / this._showTimer
      this._isClick = false
      this._showTimer = null
    },
    beforeDestroy() {
      clearTimeout(this._showTimer)
    },
    methods: {
      preventTouchMove() {},
      changeShow(sBool) {
        clearTimeout(this._showTimer)
        if (sBool) {
          this.isShowPicker = true
          this.isShowX = sBool
          this._showTimer = setTimeout(() => {
            this.isShowX = sBool
          }, 200)
        } else {
          this.isShowX = sBool
          this._showTimer = setTimeout(() => {
            this.isShowPicker = false
          }, 250)
        }
      },
      start() {
        this.isScroll = true
      },
      end() {
        if (this._isClick) {
          this.changeShow(false)
          this.emitConfirm()
        }
        this.isScroll = false
        this._isClick = false
      },
      bindChange(e) {
        const val = e.detail.value
        this.pickTempItem = this.list[val[0]]
        this.indexVal = val[0]
      },
      handleCancel() {
        this._isClick = false
        this.resetToSelected()
        this.changeShow(false)
        this.$emit('update:isShow', false)
        this.$emit('cancel')
      },
      handleConfirm() {
        if (this.isScroll) {
          this._isClick = true
          return
        }
        this._isClick = false
        this.changeShow(false)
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
      resetToSelected() {
        const idx = this.selectedIndex != null ? this.selectedIndex : 0
        const list = this.list
        this.indexVal = idx
        this.pickTempItem = list.length > 0 ? list[idx] || list[0] : {}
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