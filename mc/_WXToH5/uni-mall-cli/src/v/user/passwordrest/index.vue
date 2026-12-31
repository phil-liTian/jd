<template>
  <view>
    <mc-head title="修改密码"></mc-head>
    <view class="changepassword" :style="wrapStyle">
      <view class="step reset">
        <view class="item">
          <view class="title">手机号</view>
          <view class="enterbar mobilebar" v-if="ispasswordreset || mobileS == ''">
            <view class="areatap" @click="showPicker"
              ><text class="arealabel"
                >+<text id="txtInternationalCode">{{ selAreaCode }}</text></text
              ></view
            >
            <mc-picker :visible.sync="isShowPicker" :value="currentID" mode="selector" :default-props="defaultProps" :options="areaCode" default-type="Name" @confirm="confirmCodePicker($event, item)"><text>选择国际区号</text></mc-picker>
            <input placeholder="请输入手机号" v-if="ispasswordreset" :value="mobile" class="inputclass" :enableNative="false" type="number" @input="inputmobile" placeholder-class="r_place-holder" />
          </view>
          <!-- <input placeholder="请输入手机号" v-if="ispasswordreset" :value="mobile" class="inputclass" :enableNative="false" type="number" @input="inputmobile" placeholder-class="r_place-holder" /> -->
          <view class="oldtel" v-else>{{ mobileS }}</view>
        </view>
        <view class="item" v-if="isGraphicVcode && !isUserNewGraphic">
          <view class="title">图形验证码</view>
          <input placeholder="请输入右侧验证码" :enableNative="false" :value="resetImgCode" class="inputclass" @input="inputcaptchFun" placeholder-class="r_place-holder" />
          <view class="imgcode" @tap="getGraphicVcode">
            <image :src="graphicVcodeImg"></image>
            <view class="uiconfont uicon-refresh"></view>
          </view>
        </view>
        <view class="item">
          <view class="title">短信验证码</view>
          <input placeholder="请输入短信验证码" :enableNative="false" type="number" class="inputclass" :value="phonecode" @input="inputcode" placeholder-class="r_place-holder" />
          <view class="notecode">
            <button :class="cangetnote ? 'getnote' : ''" @tap="getCode" v-if="!isCountDown" hover-class="hover">获取验证码</button>
            <view class="countDown" v-if="isCountDown">{{ countNum }}S</view>
          </view>
        </view>
        <view class="item">
          <view class="title">新密码<text class="prmemo">6-20位，字母和数字的组合</text></view>
          <view class="dis_flex">
            <input placeholder="请输入您的新密码" :value="newPassword" :enableNative="false" class="inputclass" type="password" @input="inputNewfuntion" placeholder-class="r_place-holder" />
            <view class="uiconfont uicon-close" @tap="clearnewresetpwd" v-if="newPassword"></view>
          </view>
        </view>
      </view>
      <view class="flm-footer">
        <button :class="'acct-btn font16 ' + disabledreset" :disabled="disabledreset == 'disabled'" @tap="submitReset">确认修改</button>
      </view>
    </view>

    <!-- 图形验证码插件 -->
    <mc-jdcode v-if="isUserNewGraphic" ref="mcJdcodeRef"></mc-jdcode>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcJdcode from '@/components/mc-jdcode/mc-jdcode.vue'

  export default {
    components: {
      mcJdcode,
    },
    data() {
      return {
        mobile: '',
        mobileS: '',
        newPassword: '',
        graphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
        verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
        isGraphicVcode: false, // 是否开启图形验证码
        graphicVcode: '', // 图形验证码输入值
        graphicVcodeImg: '', // 图形验证码图片
        graphicVcodeKeyword: '', // 图形验证码原始值
        isOpenVerify: false, // 是否展示验证弹窗
        phonecode: '',
        getcodeBtndisabled: false,
        //获取验证码按钮
        getcodeBtntext: '获取验证码',
        //获取验证码按钮文案
        disabledreset: 'disabled',
        //重置密码
        cangetnote: false,
        //获取验证码是否可点
        isCountDown: false,
        //开始倒计时
        timer: '',
        //定时器名字
        countNum: 60,
        resetImgCode: '',
        resetNoteCode: '',
        newresetpwd: '',
        ispasswordreset: false, //登陆时候忘记密码找回密码登陆
        isShowPicker: false,
        defaultProps: { label: 'name', value: 'ID' },
        areaCode: [],
        currentID: '37',
        selAreaCode: '86',
        internationalMobile: null,
        redirectUrl: '',
      }
    },
    computed: {
      ...mapGetters(['platform', 'mid']),
      isUserNewGraphic() {
        return false // ['h5'].includes(this.platform)
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      var mobile = !this.$common.isNullOrEmpty(this.$store.getters.mobile) ? this.$store.getters.mobile : this.$common.isNullOrEmpty(options.mobile) ? '' : options.mobile
      if (!this.$common.isNullOrEmpty(mobile) && mobile.indexOf('-') > -1) {
        const strarr = mobile.split('-')
        this.selAreaCode = strarr[0]
        mobile = strarr[1]
      }
      this.fillPasswordRest() //调用接口是否显示图形验证码
      this.mobile = mobile
      if (!this.$common.isNullOrEmpty(mobile)) {
        this.mobileSecret()
      }
      //没有登陆态则为忘记密码有登陆态则为重制密码
      if (this.$common.isLogin()) {
        this.ispasswordreset = false
      } else {
        this.ispasswordreset = true
      }
      this.redirectUrl = options?.redirectUrl || ''
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
    methods: {
      /**
       * 国际手机号区号 触发按钮
       */
      showPicker() {
        if (this.areaCode.length === 0) return
        this.isShowPicker = true
      },
      /**
       * 国际手机号区号 选中
       */
      confirmCodePicker(e) {
        this.currentID = e.obj.ID
        this.Code = e.obj.Code
        this.selAreaCode = e.obj.Code
      },
      //手机号输入
      inputmobile(e) {
        this.mobile = e.detail.value
      },
      //输入新密码
      inputNewfuntion: function (e) {
        this.newPassword = e.detail.value
        this.checkDisable()
      },
      //获取输入的图形验证码内容
      inputcaptchFun: function (e) {
        const msg = e.detail.value
        let cangetnote = this.cangetnote
        cangetnote = !!msg
        this.graphicVcode = msg
        this.cangetnote = cangetnote
        this.checkDisable()
      },
      checkDisable() {
        let checkGraphicVcode = true
        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            if ((this.graphicVCodeType === 1 && !this.graphicVcode) || (this.graphicVCodeType === 2 && !this.verifySlideTokenCRequest?.VerifyToken)) {
              checkGraphicVcode = false
            }
          } else {
            if (!this.graphicVcode) {
              checkGraphicVcode = false
            }
          }
        }
        if (!this.newPassword || !checkGraphicVcode || !this.phonecode) {
          this.disabledreset = 'disabled'
        } else {
          this.disabledreset = false
        }
      },
      //获取输入的验证码内容
      inputcode: function (e) {
        this.phonecode = e.detail.value
        this.checkDisable()
      },
      //重置密码  清空新密码
      clearnewresetpwd: function () {
        this.newPassword = ''
        this.checkDisable()
      },
      //是否需要图形验证码
      async fillPasswordRest() {
        const res = await this.$axios({
          url: `api/home/MallConfig/GetByMallID`,
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          var isGraphicVcode = res.d.IsRegVerifiCode //显示图形验证码

          if (isGraphicVcode) {
            this.isGraphicVcode = isGraphicVcode
            this.getGraphicVcode()
          }
          if (res?.d?.IsInternationalMobileNumber) {
            const result = res.d.InternationalMobileCodeList
            result.map((item) => {
              item.name = `${item.Code}(${item.Name})`
            })
            this.areaCode = result
            if (!this.$common.isNullOrEmpty(this.selAreaCode)) {
              const cnowID = result.findIndex((item) => {
                return item.Code == this.selAreaCode
              })
              this.currentID = cnowID > -1 ? cnowID : '37'
            }
          }
        }
      },
      //获取图形验证码
      async getGraphicVcode() {
        const res = await this.$axios({
          url: `api/user/GraphicVcode/Get`,
          data: {
            MallID: this.mid,
            Width: 60,
            Height: 30,
            Scene: 2,
            Type: 2,
          },
        })
        if (res.m === 1) {
          if (res != null && res.d != null) {
            this.graphicVcodeKeyword = res.d.Keyword
            this.graphicVcodeImg = res.d.Image
          }
        }
      },
      // 触发验证码插件
      triggerVerifyGraphicVcode(callback) {
        if (this.isOpenVerify) return
        this.isOpenVerify = true
        this.$refs.mcJdcodeRef?.init({
          mobileScene: 2,
          versionScene: 'passwordreset',
          success: (e) => {
            const { type, data } = e
            if (type === 'success') {
              const { version, detail } = data
              if (version === 1) {
                this.graphicVCodeType = version
                this.graphicVcode = detail.graphicVcode
                this.graphicVcodeKeyword = detail.graphicVcodeKeyword
                this.verifySlideTokenCRequest = {}
              } else if (version === 2) {
                this.graphicVCodeType = version
                this.verifySlideTokenCRequest = detail
              }
              typeof callback === 'function' && callback()
            }
            this.checkDisable()
            this.isOpenVerify = false
          },
        })
      },

      // 获取图形验证码提交参数
      getVerifyGraphicParams() {
        // 如果开启了图形验证码
        let extraParams = {}
        if (this.isGraphicVcode) {
          if (this.graphicVCodeType === 1) {
            // 自研
            extraParams = {
              GraphicVCodeType: this.graphicVCodeType,
              GraphicType: 2,
              Keyword: this.graphicVcodeKeyword,
              GraphicVCode: this.graphicVcode,
            }
          } else if (this.graphicVCodeType === 2) {
            // 京东
            extraParams = {
              GraphicVCodeType: this.graphicVCodeType,
              VerifySlideTokenCRequest: this.verifySlideTokenCRequest,
            }
          }
        }
        return extraParams
      },
      async sendMessage() {
        const extraParams = this.getVerifyGraphicParams()
        const postData = {
          Mobile: this.internationalMobile,
          MallID: this.mid,
          SMSType: 4,
          Scene: 2,
          ...extraParams,
        }
        const res = await this.$axios({
          url: this.$common.formatSlideRequestUrl('api/user/User/GetCode', this.isUserNewGraphic),
          data: postData,
        })
        if (res?.m === 1) {
          this.isCountDown = true
          this.countdown()
          this.$common.showToast('验证码发送成功')
        } else {
          if (res?.code === 332) {
            //验证字符错误，请刷新后重新输入
            this.$common.showToast('图形验证码错误或已过期，请刷新后重新输入')
          } else {
            this.$common.showToast(res?.e || '验证码发送失败')
          }
        }
      },
      //获取手机验证码
      async getCode() {
        if (this.$common.isNullOrEmpty(this.mobile)) {
          this.$common.showToast('请输入手机号')
          return false
        }
        this.internationalMobile = this.$common.getInternationalMobile(this.selAreaCode, this.mobile)

        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            this.triggerVerifyGraphicVcode(() => {
              this.sendMessage()
            })
            return false
          } else {
            if (!this.graphicVcode) {
              this.$common.showToast('请输入验证字符')
              return false
            }
          }
        }

        this.sendMessage()
      },
      //倒计时
      countdown() {
        let countNum = this.countNum
        this.timer = setInterval(() => {
          countNum--
          this.countNum = countNum
          //倒计时过程
          if (countNum === 0) {
            clearInterval(this.timer) //关闭定时器之后
            this.isCountDown = false
            this.countNum = 60
          }
        }, 1000)
      },
      //确认修改
      async submitReset() {
        this.internationalMobile = this.$common.getInternationalMobile(this.selAreaCode, this.mobile)
        if (this.$common.isNullOrEmpty(this.internationalMobile) || !this.$common.isMobile(this.internationalMobile)) {
          this.$common.showToast('请输入手机号')
          return
        }
        if (this.isGraphicVcode && !this.isUserNewGraphic) {
          if (!this.graphicVcode) {
            this.$common.showToast('请输入验证字符')
            return false
          }
        }
        const code = this.phonecode
        if (this.$common.isNullOrEmpty(code)) {
          this.$common.showToast('请输入正确的验证码')
          return false
        }
        const pwd = this.newPassword
        if (this.$common.isNullOrEmpty(pwd)) {
          this.$common.showToast('请输入您的密码')
          return false
        }
        if (!this.$common.isPwd(pwd)) {
          this.$common.showToast('请输入 6-20 位数字与字母组合的密码。')
          return false
        }

        // 如果开启了图形验证码
        const extraParams = this.getVerifyGraphicParams() // 此处都传，后端不做处理
        const postData = {
          MallID: this.mid,
          Pwd: pwd,
          Mobile: this.internationalMobile,
          VCode: code,
          SMSType: 4,
          Scene: 2,
          ...extraParams,
        }
        let posturl = ''
        if (this.ispasswordreset) {
          posturl = 'api/user/user/UpdateUserPwdForForget'
        } else {
          posturl = 'api/user/user/UpdateUserPwd'
        }
        const res = await this.$axios({
          url: posturl,
          data: postData,
        })
        if (res.m === 1) {
          if (this.ispasswordreset) {
            this.$common.showToast('密码重置成功，请使用新密码重新登录')
            setTimeout(() => {
              this.$common.goRoutePage({
                url: `/v/index/identity?loginmobile=${this.mobile}&redirectUrl=${encodeURIComponent(this.redirectUrl)}`,
                routeType: 'replace',
              })
            }, 3000)
          } else {
            this.$common.showToast('密码重置成功')
            this.$common.goRoutePage({
              url: '/v/user/info/index',
              routeType: 'replace',
            })
          }
        } else {
          this.$common.showToast(res.e)
        }
      },
      mobileSecret: function () {
        if (!this.$common.isNullOrEmpty(this.mobile)) {
          const showMobile = this.$common.mobileDimmed(this.mobile)
          this.mobileS = showMobile
        }
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .uiconfont {
    color: #ccc;
    font-size: 40rpx;
  }
  .changepassword .step.reset .item {
    border-bottom: none;
  }
  .changepassword {
    .step {
      .item {
        padding: 40rpx 0 20rpx;
        margin: 0 50rpx;
        border-bottom: 1rpx solid $border-gray-color;
        position: relative;
        .title {
          display: block;
          font-size: 28rpx;
          color: #999;
          margin-bottom: 20rpx;
        }
        .oldtel {
          font-size: 36rpx;
          color: #666;
          line-height: 36rpx;
        }
        .inputclass {
          font-size: 36rpx;
          color: #666;
          line-height: 38rpx;
          padding-top: 0;
        }
        .imgcode {
          display: flex;
          align-items: center;
          justify-content: center;
          position: absolute;
          z-index: 2;
          width: 180rpx;
          height: 64rpx;
          right: 0;
          bottom: 15rpx;
          image {
            width: 146rpx;
            height: 64rpx;
            .refresh {
              width: 34rpx;
              height: 64rpx;
              line-height: 64rpx;
              float: right;
              color: #ccc;
            }
          }
        }
        .notecode {
          position: absolute;
          z-index: 2;
          right: 0;
          bottom: 30rpx;
          button {
            font-size: 36rpx;
            color: #444;
            line-height: 36rpx;
            height: 50rpx;
            .getnote {
              color: $theme-color;
            }
            .hover {
              color: $theme-color;
            }
          }
          text {
            .getnote {
              color: $theme-color;
            }
          }
          .countDown {
            width: 180rpx;
            text-align: center;
            font-size: 36rpx;
            color: #444;
            line-height: 36rpx;
          }
        }
      }
      .forget {
        text-align: right;
        margin: 20rpx 30rpx 0;
        text {
          display: inline-block;
          padding: 10rpx 20rpx;
          font-size: 28rpx;
          color: $theme-color;
        }
      }
    }
  }

  .prmemo {
    float: right;
    font-size: 20rpx;
    line-height: 36rpx;
  }

  .flm-footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    bottom: 0;
    left: 0;
    padding: 18rpx 32rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    background: #fff;
  }
  .flm-footer .acct-btn {
    height: 80rpx;
    line-height: 80rpx;
    border-radius: 44rpx;
    color: #fff;
    font-family: PingFangSC-Regular;
    background: linear-gradient(-132deg, #ff9f5a 0%, #fecd56 100%);
  }
  .flm-footer .acct-btn.disabled {
    background: $gray-100;
    color: #fff;
  }
  .dis_flex {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .enterbar {
    border-bottom: 1px $border-gray-color solid;
    padding: 32rpx 6rpx;
    justify-content: space-between;
    input {
      font-size: $h2-font-size;
      padding: 0;
    }
  }
  .mobilebar {
    display: flex;
    align-items: center;
    justify-content: flex-start;
    padding: 10rpx 0 5rpx;
    .areatap {
      display: inline-block;
      vertical-align: top;
      margin-top: 30rpx;
      height: 70rpx;
      margin-right: 50rpx;
    }
    .arealabel {
      font-size: $h3-font-size;
      color: $black;
      vertical-align: top;
      position: relative;
      &:after {
        content: '';
        display: block;
        width: 10rpx;
        height: 10rpx;
        border: $black solid;
        border-width: 2rpx 2rpx 0 0;
        position: absolute;
        right: -30rpx;
        top: 50%;
        transform: translate(0, -50%) rotate(135deg);
      }
    }
  }
  .r_place-holder {
    color: $gray-200;
    z-index: 1;
  }
</style>
