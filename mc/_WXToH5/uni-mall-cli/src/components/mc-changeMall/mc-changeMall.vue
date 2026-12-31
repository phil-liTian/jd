<template>
  <!-- 切换商场弹窗 -->
  <mc-confirm modalType="customCon" :isShow="isShow" :isShowTitle="false" @cancelCallBack="cancelCallBack" @confirmCallBack="confirmCallBack">
    <view class="taC" style="text-align: center">
      <view style="display: inline-block; max-width: 380rpx">
        <image src="https://i1.mallcoo.cn/sp_mall/74ubr20e-9ffd-4df8-91a8-4ba97c4098fd.png" mode="widthFix" style="width: 146rpx; height: auto"></image>
        <view style="font-size: 40rpx; margin-bottom: 16rpx; margin-top: 40rpx">请确认</view>
        <view class="f_color999 font14" style="line-height: 1.5">
          <view>检测到当前商场与定位不一致</view>
          <view>是否切换至{{ changeMall && changeMall.nearBy ? changeMall.nearBy.MallName : '' }}</view>
        </view>
      </view>
    </view>
  </mc-confirm>
</template>

<script>
  import mcConfirm from '../mc-confirm/mc-confirm'

  export default {
    data() {
      return {
        changeMall: {},
        isShow: false,
      }
    },

    components: {
      mcConfirm,
    },
    props: {
      isShowModal: {
        type: Boolean,
        default: false,
      },
      changeMallData: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      changeMallData: {
        handler: function (val) {
          this.changeMall = val
        },
        immediate: true,
        deep: true,
      },
      isShowModal: {
        handler: function (newVal, oldVal) {
          this.isShow = newVal
        },
        immediate: true,
      },
    },
    methods: {
      //切换商场确认
      confirmCallBack: function () {
        const that = this
        that.isShow = false
        const mid = that.changeMall?.nearBy?.MallId || ''
        that.$emit('AcceptLoacationCallBack', mid)
      },
      //切换商场取消
      cancelCallBack: function () {
        this.isShow = false
      },
    },
  }
</script>
<style></style>
