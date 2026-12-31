<template>
  <div>
    <mc-head title="实名认证"></mc-head>
    <view class="wrap" :style="wrapStyle" v-if="!showSuccess">
      <view class="registerpg cy-real">
        <view class="r_step">
          <view class="tit font18 marb10 taC">
            <view>实名认证</view>
          </view>
          <view> 为了保障您的账户安全，请您尽快实名认证，若未认证，您将无法正常使用积分（积分可用于：抵扣停车费、积分抵现、积分换礼等） </view>
        </view>
        <!-- 实名认证 -->
        <view class="inforcon padlr10">
          <view class="font14 taC h3 mt-20">请填写以下信息进行实名认证</view>
          <view class="inforbox">
            <view class="input-container">
              <view class="icon-wrapper">
                <view class="icon slicon slicon-UserName"></view>
              </view>
              <input type="text" @input="inputHandler" data-name="name" class="input-field font16" placeholder="请输入真实姓名" v-model="form.name" />
            </view>
            <view class="input-container">
              <view class="icon-wrapper">
                <view class="icon slicon slicon-IDNum"></view>
              </view>
              <input type="text" @input="inputHandler" data-name="cardId" class="input-field font16" placeholder="请输入身份证号" v-model="form.cardId" />
            </view>
            <text class="realsuc" style="display: none"></text>
          </view>
          <button class="s_btn_lg font16" @click="submit">立刻认证</button>
        </view>
      </view>
    </view>

    <view class="wrap wrap2" :style="wrapStyle" v-else>
      <view class="registerpg cy-real">
        <view class="inforcon padlr10">
          <view class="h3 font14 taC mt-20">实名信息</view>
          <view class="inforbox">
            <view class="input-container">
              <view class="icon-wrapper">
                <view class="icon slicon slicon-UserName"></view>
              </view>
              <input type="text" :value="form.name" disabled data-name="name" class="input-field font16" placeholder="请输入真实姓名" />
            </view>
            <view class="input-container">
              <view class="icon-wrapper">
                <view class="icon slicon slicon-IDNum"></view>
              </view>
              <input type="text" :value="form.cardId" disabled data-name="cardId" class="input-field font16" placeholder="请输入身份证号" />
            </view>
            <view class="realsuc"></view>
          </view>
        </view>
      </view>
    </view>

    <mc-confirm modalType="normal" isShowTitle btnType="2" @confirmCallBack="closeAndBack" :isShow="showSuccessPopup" title="您已通过实名认证" confirmText="确定"></mc-confirm>
  </div>
</template>

<script>
  import RSA from './jsencrypt.min'
  import key from './key'
  const jsEncrypt = new RSA()
  jsEncrypt.setPublicKey(key)
  export default {
    data() {
      return {
        showSuccess: false,
        showSuccessPopup: false,
        wrapStyle: '',
        form: {
          name: '',
          cardId: '',
        },
        getMallCardPromise: null,
      }
    },
    async onLoad() {
      this.isPassIdCheck()
      this.getMallCardPromise = this.getUserAndMallCard2()
    },
    methods: {
      getUserAndMallCard2() {
        return this.$axios({
          url: 'api/user/user/GetUserAndMallCard',
          data: {
            MallID: this.mid,
          },
        })
      },
      isPassIdCheckApi(data) {
        return this.$axios({
          url: 'api/paas-custom/CYDYC/IsPassIdCheck',
          data: {
            ...data,
            MallID: this.mid,
          },
        })
      },
      getIdCheckApi(data) {
        return this.$axios({
          url: 'api/paas-custom/CYDYC/GetIdCheck',
          data: {
            ...data,
            MallID: this.mid,
          },
        })
      },
      inputHandler(e) {
        const { name } = e.currentTarget.dataset
        this.form[name] = e.detail.value
      },
      async isPassIdCheck() {
        try {
          const res = await this.isPassIdCheckApi()
          if (res.m !== 1) return

          const isPass = res.d?.IsPass || res.d?.d?.IsPass
          const userName = res.d?.Name || res.d?.d?.Name || ''
          if (isPass) {
            this.showSuccessPopup = true
            this.showSuccess = true
            this.form = {
              name: userName,
              cardId: '******************',
            }
          }
        } catch (error) {
          console.error('实名认证检查失败:', error)
        }
      },
      async submit() {
        const { name, cardId } = this.form

        if (!name) {
          this.common.showToast('请输入真实姓名')
          return
        }

        if (!cardId) {
          this.common.showToast('请输入身份证号码')
          return
        }

        try {
          const userRes = await this.getMallCardPromise
          const res = await this.getIdCheckApi({
            CardNo: userRes.d.CardNo,
            IdCard: jsEncrypt.encrypt(cardId),
            Name: jsEncrypt.encrypt(name),
            checkMember: true,
          })
          if (res.d) {
            this.isPassIdCheck()
          } else {
            this.$common.showToast(res.e || '实名认证失败，请重试')
          }
        } catch (error) {
          console.error('实名认证提交失败:', error)
          this.$common.showToast('实名认证失败，请重试')
        }
      },
      closeAndBack() {
        this.showSuccessPopup = false
        // 返回上一页逻辑
        this.$common.goBack()
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './loginfont.scss';
  /* 实名认证容器 */
  .cy-real .r_step {
    padding: 60rpx;
    color: #fbab00;
    background-color: #fafafa;
  }

  .cy-real .r_step .tit {
    letter-spacing: 6rpx;
  }

  .cy-real .inforcon {
    position: relative;
  }

  .cy-real .inforcon h3 {
    margin: 30rpx 0;
    color: #999;
  }

  .cy-real .s_btn_lg {
    margin-top: 100rpx;
    background-color: #fbab00;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .cy-real .realsuc {
    position: absolute;
    right: 0;
    bottom: -140rpx;
    width: 264rpx;
    height: 162rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/72wcpd6a-b879-49c8-8d7a-713efea1b832.png) no-repeat 0 0/100%;
  }

  /* 输入框样式 */
  .input-container {
    margin: 20rpx 0;
    border: 2rpx solid #ddd;
    border-radius: 10rpx;
    position: relative;
    display: flex;
    align-items: center;
  }

  .input-container .icon-wrapper {
    position: absolute;
    top: 0;
    left: 0;
    bottom: 0;
    border-right: 2rpx solid #ddd;
    width: 90rpx;
    line-height: 80rpx;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .input-container .icon-wrapper .icon {
    font-size: 28rpx;
    color: #999;
    vertical-align: top;
  }

  .input-container .input-field {
    padding-left: 110rpx;
    border: 0;
    line-height: 44rpx;
    width: 100%;
    height: 84rpx;
    background: #ffffff;
  }

  /* 成功状态样式 */
  .wrap2 .input-field {
    background: unset;
  }

  /* 响应式处理 */
  @media (max-width: 375px) {
    .cy-real .r_step {
      padding: 40rpx;
    }

    .cy-real .s_btn_lg {
      margin-top: 60rpx;
    }
  }
  .mt-20 {
    margin-top: 20rpx;
  }
  .inforbox .enterbar {
    border-bottom: 1px #ececec solid;
    height: 124rpx;
    display: flex;
    align-items: center;
  }
</style>
