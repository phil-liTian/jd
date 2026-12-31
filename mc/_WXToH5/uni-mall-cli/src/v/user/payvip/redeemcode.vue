<template>
  <view>
    <mc-head title="兑换码" backgroundValue="transparent"></mc-head>
    <view class="gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view class="listitem">
          <view class="cdkey-title cor_f_1">输入兑换码</view>
          <view class="cdkey-control border-lighten-222">
            <input class="cdkey-input cor_f_1" placeholder-class="placeholder" type="text" placeholder="请输入您的兑换码" @input="inputValue" :value="inputtext" />
            <view class="uiconfont uicon-fail" v-if="isShow" @click="resetcontent"></view>
          </view>
        </view>
      </view>
      <view class="fixb_btn">
        <view class="sbtn" @click="submit">立即兑换</view>
      </view>
      <!-- 删除提示框 -->
      <mc-modal ref="mcModal"></mc-modal>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isShow: false,
        //当前是否正在处理数据
        processing: false,
        pageTitle: '',
        inputtext: '',
        isshow: false,
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getdata()
    },
    methods: {
      //获取数据
      async getdata() {
        const postData = {
          MallID: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/Get`,
          data: postData,
        })
        if (res.m === 1) {
          if (res?.d?.Title) {
            this.pageTitle = res.d.Title
          }
        }
      },
      //提交
      async submit() {
        if (this.processing) {
          return false
        }
        if (this.$common.isNullOrEmpty(this.inputtext)) {
          this.$common.showToast('请输入兑换码')
          return false
        }
        this.processing = true
        const postData = {
          MallID: this.$store.getters.mid,
          RedeemCode: this.inputtext,
        }
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/order/CheckRedeemCode`,
          data: postData,
        })
        if (res.m === 1) {
          this.processing = false
          const confirmUrl = `/v/user/payvip/order?redeemCode=${this.inputtext}`
          this.$common.goRoutePage({
            url: confirmUrl,
          })
        } else {
          const err = res
          this.processing = false
          if (!err) {
            this.$showModal({
              title: '兑换失败',
              content: '此兑换码不存在或已被兑换',
              success: (res) => {
                this.isshow = false
              },
            })
          } else if (err.e != undefined && !this.$common.isNullOrEmpty(err.e)) {
            this.$showModal({
              title: '兑换失败',
              content: err?.e,
              success: (res) => {
                this.isshow = false
              },
            })
          }
          return false
        }
      },
      inputValue: function (e) {
        const val = e.detail.value
        if (!this.$common.isNullOrEmpty(val)) {
          this.isShow = true
        } else {
          this.isShow = false
        }
        this.inputtext = val
      },
      /*清空输入内容*/
      resetcontent: function () {
        this.inputtext = ''
        this.isShow = false
      },
    },
  }
</script>
<style>
  page {
    background: #ddd;
    height: 100vh;
  }
</style>
<style lang="scss">
  @import './assets/common';

  .gl_hd::before {
    height: 356rpx;
  }

  .storedinner {
    padding-top: 30rpx;
  }

  .listitem {
    padding: 50rpx;

    .cdkey-title {
      padding: 0 16rpx;
      font-size: 44rpx;
      margin-bottom: 64rpx;
    }

    .cdkey-control {
      margin: 32rpx 0 840rpx;
      border-bottom: 1rpx solid #eee;
      position: relative;
      display: flex;
      align-items: center;

      .cdkey-input {
        padding: 0 16rpx;
        margin: 20rpx 0;
        width: 100%;
        border: 0;
        font-size: 32rpx;
      }

      .placeholder {
        color: $gray-200;
        font-size: 36rpx;
      }

      .uiconfont {
        font-size: 36rpx;
        color: #080808;
      }
    }
  }

  .fixb_btn {
    .sbtn {
      width: 100%;
      height: 90rpx;
      background-image: linear-gradient(-44deg, #1d1a1b 0%, #2b2a2e 100%);
      border-radius: 45rpx;
      font-size: 32rpx;
      color: #e3c092;
      line-height: 90rpx;
      font-weight: 500;
      text-align: center;
    }
  }
</style>
