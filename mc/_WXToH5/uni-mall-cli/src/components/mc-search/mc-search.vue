<template>
  <view class="serch-input">
    <input v-if="foucus || txtInput != ''" v-model="txtInput"  :focus="foucus" class="input" type="text" maxlength="50" @focus="handInput" @blur="handleblur" @confirm="handleConfirm" />
    <view v-if="!foucus && txtInput == ''" class="search-icon" @click="handleFocous"> <text class="uiconfont uicon-glass"></text>{{ placeholder }} </view>
    <view v-if="txtInput" class="clearSearch" @tap.stop="clearSearch">
      <text class="uiconfont uicon-close"></text>
    </view>
  </view>
</template>
<script>
  export default {
    props: {
      placeholder: {
        type: String,
        default: '请输入',
      },
    },
    data() {
      return {
        foucus: false,
        txtInput: '',
      }
    },
    methods: {
      handleblur(e) {
        this.txtInput = e.detail.value
        this.foucus = false
        this.$emit('searchResult', this.txtInput)
      },
      clearSearch() {
        this.txtInput = ''
        this.foucus = false
        this.$emit('searchResult', this.txtInput)
      },
      handInput() {
        this.foucus = true
      },
      handleConfirm() {
        this.foucus = false
        this.$emit('searchResult', this.txtInput)
      },
      handleFocous() {
        this.foucus = true
      },
    },
  }

</script>
<style lang="scss" scoped>
  .serch-input {
    width: 100%;
    height: 72rpx;
    display: inline-block;
    border-radius: 36rpx;
    background: #fff;
    transition: width 0.3s;
    position: relative;
    input {
      width: 100%;
      height: 100%;
      line-height: 72rpx;
      color: #2b2f32;
      font-size: 28rpx;
      border-radius: 64rpx;
      background: #fff;
      padding: 0 50rpx 0 50rpx;
    }
    .search-icon {
      width: 100%;
      height: 100%;
      line-height: 72rpx;
      color: #999;
      text-align: center;
      .uiconfont {
        font-size: 28rpx;
        margin-right: 10rpx;
        color: #727679;
      }
    }
    .clearSearch {
      position: absolute;
      top: 0;
      right: 0;
      z-index: 22;
      background: rgba(0, 0, 0, 0);
      width: 72rpx;
      height: 72rpx;
      display: flex;
      align-items: center;
      justify-content: center;
      .uiconfont {
        font-size: 36rpx;
        color: $gray-300;
      }
      text {
        display: inline-block;
        border-radius: 50%;
        text-align: center;
      }
    }
  }
</style>
