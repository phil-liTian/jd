<template>
  <view v-if="isShowPhone" disable-scroll="true">
    <view :class="'phone_back animated ' + (isShowPhone ? 'fadeIn' : '') + ' ' + (isShowPanel ? '' : 'fadeOut')" @click="closePhoneBox" @touchmove.stop.prevent="preventTouchMove"> </view>
    <view :class="'phone_box animated ' + (isShowPanel ? 'slideInUp' : 'slideOutDown')">
      <view class="phone_list">
        <view v-for="(item, index) in phoneList" :key="index" class="phone_item" @click="makePhoneCall" :data-phone="item.phoneValue">{{ item.phoneLabel }}</view>
      </view>
      <view class="phone_cancle" @click="closePhoneBox">取消</view>
    </view>
  </view>
</template>

<script>
  import appNative from '@/libs/utils/util/appNative'
  import store from '@/store/index'
  export default {
    data() {
      return {
        isShowPhone: false,
        isShowPanel: false,
        phoneList: [],
      }
    },
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      phone: {
        type: String,
        default: '',
      },
    },
    watch: {
      isShow: {
        handler: function (newVal) {
          this._oprate(newVal)
        },
        immediate: true,
      },
      phone: {
        handler: function (newVal) {
          this.phoneList = newVal !== '' ? this.formatMobile(newVal) : []
        },
        immediate: true,
      },
    },
    methods: {
      _oprate(_isShow) {
        this.isShowPhone = _isShow
        this.isShowPanel = _isShow
      },

      closePhoneBox() {
        this.isShowPanel = false
        setTimeout(() => {
          this.$emit('update:isShow', false)
          this.$emit('close')
        }, 250)
      },

      makePhoneCall(e) {
        const { phone } = e.currentTarget.dataset
        if (phone === '') return
        if (store.getters.isInsideMcApp) {
          appNative.callPhone(phone)
          return
        }
        uni.makePhoneCall({
          phoneNumber: phone,
        })
      },

      formatMobile(newVal) {
        // 以,符号分割手机号
        const phoneList = newVal.replace(/，/g, ',').split(',')

        // 处理：和:分割电话号码在IOS上无法拨号的情况,删除号码中的非数字
        const mapPhoneList = phoneList
          .filter((item) => item !== '')
          .map((item) => {
            let phone = item
            if (phone.includes(':')) {
              const arr = phone.split(':')
              if (arr.length > 1) {
                phone = arr[arr.length - 1].replace(/\D+/g, '')
              }
            } else if (phone.includes('：')) {
              const arr = phone.split('：')
              if (arr.length > 1) {
                phone = arr[arr.length - 1].replace(/\D+/g, '')
              }
            }
            return {
              phoneLabel: item,
              phoneValue: phone,
            }
          })
        return mapPhoneList
      },
    },
  }
</script>
<style lang="scss" scoped>
  .phone_back {
    position: fixed;
    z-index: 1000;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba($black, 0.6);
    animation-duration: 0.25s;
  }
  .phone_box {
    position: fixed;
    z-index: 1001;
    bottom: calc(var(--safe-bottom) + 16rpx);
    left: 32rpx;
    width: 686rpx;
    animation-duration: 0.25s;
    .phone_cancle {
      width: 100%;
      height: 96rpx;
      border-radius: 48rpx;
      background-color: $white;
      font-size: $h2-font-size;
      color: $level1-font-color;
      line-height: 36rpx;
      @include flexform;
      margin-top: 16rpx;
    }
  }
  .phone_list {
    width: 686rpx;
    border-radius: 24rpx;
    background-color: $white;
    .phone_item {
      width: 100%;
      height: 112rpx;
      border-bottom: 2rpx solid $border-gray-color;
      @include flexform;
      font-size: 36rpx;
      color: $theme-color;
      letter-spacing: 1.6rpx;
      text-align: center;
      line-height: 36rpx;
      &:last-child {
        border: none;
      }
    }
  }
</style>
