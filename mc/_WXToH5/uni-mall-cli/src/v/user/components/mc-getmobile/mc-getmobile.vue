<template>
  <view>
    <!--components/mc-getmobile/mc-getmobile.wxml-->
    <view :hidden="isShowT">
      <view style="background: #fff">
        <!-- <image class="wxlogo {{!isHiddenT?'zoomin':'zoomout'}}" src="https://i1.mallcoo.cn/sp_mall/74u9rc64-3198-41d5-bdae-2b582fa12d29.png" style="width:100rpx;height:100rpx;"></image> -->
        <view style="padding-top: 55rpx">
          <image :class="'wxlogo ' + (!isHiddenT ? 'zoomin' : 'zoomout')" :src="logo"></image>
        </view>
        <view class="wxloginpg" :animation="animation" :hidden="isHiddenT">
          <view class="hd">
            <text>{{ title }}</text>
          </view>
          <view class="btns">
            <!-- #ifdef MP-WEIXIN -->
            <button type="default" class="highbtn" open-type="getPhoneNumber" @getphonenumber="gm_getPhoneNumber">{{ loginName }}</button>
            <!-- #endif -->
            <button class="borbtn" @click="gm_showMobile">手机号验证码授权</button>
          </view>
        </view>

        <view :class="'loginpg ' + (animateslide ? 'lslide' : 'rslide')" :hidden="!isHiddenT">
          <view class="inforbox">
            <view class="title">{{ title }}</view>
            <view class="enterbar mobilebar">
              <view class="arealabel" @click="gm_showPicker"
                >+<text id="txtInternationalCode">{{ selAreaCode }}</text>
                <view class="arrow-down"></view>
              </view>
              <input type="number" class="sm-input" @input="gm_getMobile" placeholder-class="place-holder" placeholder="手机号" />
            </view>
            <view class="enterbar dis_flex justcontent" v-if="isGraphicVcode && !isUserNewGraphic">
              <input type="text" class="sm-input" :value="graphicVcode" @input="gm_getGraphicVCode" placeholder-class="place-holder" placeholder="不区分大小写" maxlength="20" />
              <view class="codepic">
                <image :src="graphicVcodeImg" class="icodeimg"></image>
                <view class="uiconfont uicon-refresh" @click="gm_getGVCode"></view>
              </view>
            </view>
            <view class="enterbar dis_flex">
              <input type="number" class="sm-input" :value="mobileVcode" @input="gm_getMobileVCode" placeholder-class="place-holder" placeholder="短信验证码" />
              <button class="getcode" :disabled="btnVcodeDisabled" @click="gm_getVcode">{{ btnVcodeText }}</button>
            </view>
          </view>
          <view class="lbtn">
            <button :class="'s_btn_lg font16 marb10 ' + disabledLoginBtn + ' ' + disabledLogin" @click="gm_submit">提交</button>
          </view>
          <view class="canclebtn" @click="gm_cancelBind" :hidden="!isBindMobile">
            <text>暂不绑定</text>
          </view>
          <view class="fixedtxts taC">
            <rich-text :nodes="mallUserAgreementDiyDesc" type="text"></rich-text>
          </view>
        </view>
      </view>
    </view>
    <mc-picker ref="areaCodeComponent" :visible.sync="isShowPicker" mode="selector" :default-props="defaultProps" :options="areaCode" default-type="Name" @confirm="confirmCodePicker($event, item)"><text>选择国际区号</text></mc-picker>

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
        isShowT: true,
        isHiddenT: false,
        code: null,
        selAreaCode: '86',
        areaCode: [],
        mobile: null,
        title: null,
        logo: null,
        internationalMobile: null,
        internationalMobileCode: null,
        btnVcodeText: '获取验证码',
        mobileVcode: null,
        graphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
        verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
        isGraphicVcode: false, // 是否开启图形验证码
        graphicVcodeImg: '', // 图形验证码图片
        graphicVcode: '', // 图形验证码输入值
        graphicVcodeKeyword: '', // 图形验证码原始值
        isOpenVerify: false, // 是否打开了图形校验弹框
        disabledLoginBtn: 'disabled-login',
        smsType: 5,
        isBindMobile: false,
        getPhoneNumberParamD: {},
        disabledLogin: false,
        t_countdown: null,
        disabled: '',
        animation: '',
        btnVcodeDisabled: false,
        mallUserAgreementDiyDesc: '',
        animateslide: false,
        currentID: '',
        Code: '',
        defaultProps: { label: 'name', value: 'ID' },
        isShowPicker: false,
        loginName: '微信快捷授权',
      }
    },
    props: {
      gmIsHidden: {
        type: Boolean,
        default: false,
      },
      gmIsShow: {
        type: Boolean,
        default: true,
      },
      //输入的手机号
      gmMobile: {
        type: String,
        default: '',
      },
      //输入的图形验证码
      gmGraphicVcode: {
        type: String,
        default: '',
      },
      //输入的短信验证码
      gmMobileVcode: {
        type: String,
        default: '',
      },
      //页面logo下展示的的title
      gmTitle: {
        type: String,
        default: '',
      },
      gmLogo: {
        type: String,
        default: '',
      },
      gmSMSType: {
        type: String,
        default: '5',
      },
      gmIsBindMobile: {
        type: Boolean,
        default: false,
      },
      gmDisabledLogin: {
        type: Boolean,
        default: true,
      },
      gmInternationalMobile: {
        type: String,
        default: '',
      },
    },
    watch: {
      gmIsHidden: {
        handler: function (newVal, oldVal) {
          this.isHiddenT = newVal
        },
        immediate: true,
      },
      gmIsShow: {
        handler: function (val) {
          this.isShowT = val
        },
        immediate: true,
      },
      gmMobile: {
        handler: function (newVal, oldVal) {
          this.mobile = newVal
        },
        immediate: true,
      },
      gmGraphicVcode: {
        handler: function (val) {
          this.graphicVcode = val
        },
        immediate: true,
      },
      gmMobileVcode: {
        handler: function (val) {
          this.mobileVcode = val
        },
        immediate: true,
      },
      gmTitle: {
        handler: function (newVal, oldVal) {
          this.title = newVal
        },
        immediate: true,
      },
      gmLogo: {
        handler: function (newVal, oldVal) {
          this.logo = newVal
        },
        immediate: true,
      },
      gmSMSType: {
        handler: function (newVal, oldVal) {
          this.smsType = parseInt(newVal)
        },
        immediate: true,
      },
      gmIsBindMobile: {
        handler: function (newVal, oldVal) {
          this.isBindMobile = newVal
        },
        immediate: true,
      },
      gmDisabledLogin: {
        handler: function (newVal, oldVal) {
          this.disabledLogin = newVal
        },
        immediate: true,
      },
      gmInternationalMobile: {
        handler: function (newVal, oldVal) {
          this.internationalMobile = newVal
        },
        immediate: true,
      },
    },
    computed: {
      ...mapGetters(['platform']),
      isUserNewGraphic() {
        return false // ['h5'].includes(this.platform)
      },
    },
    mounted: function () {
      // #ifdef MP-ALIPAY
      this.loginName = '支付宝快捷授权'
      // #endif
      this.getAgreement()
      this.getMallConfig()
      this.gm_getPhoneCode()
    },
    methods: {
      async getAgreement() {
        const res = await this.$axios({
          url: `api/user/MallCardSetting/GetForOpenCard`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.isGraphicVcode = res.d.IsRegVerifiCode

          if (this.isGraphicVcode && !this.isUserNewGraphic) {
            this.gm_getGVCode()
          }
        }
      },
      // 触发验证码插件
      triggerVerifyGraphicVcode(callback) {
        if (this.isOpenVerify) return
        this.isOpenVerify = true
        this.$refs.mcJdcodeRef?.init({
          mobileScene: 1,
          versionScene: 'register',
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
            this.disabledLoginFun()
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
      gm_getPhoneNumber: function (e) {
        this.disabled = 'disabled'
        // #ifdef MP-WEIXIN
        uni.login({
          provider: 'weixin',
          success: (data) => {
            if (e.detail.errMsg.indexOf('ok') > 0) {
              const paramD = {
                Code: data.code,
                AppID: this.$store.getters.appId,
                EncryptedData: e.detail.encryptedData,
                Iv: e.detail.iv,
                type: 'auth',
              }
              this.getPhoneNumberParamD = paramD
            }
            this.$emit('mc_gm_getPhoneNumber')
          },
          fail: (err) => {
            this.$common.showToast('login 接口调用失败，将无法正常使用开放接口等服务', err)
          },
        })
        // #endif
      },
      /**
       * 获取微信手机号的code
       */
      gm_getPhoneCode: function () {
        // #ifdef MP-WEIXIN
        uni.login({
          provider: 'weixin',
          success: (data) => {
            this.code = data.code
          },
          fail: (err) => {
            // this.$common.showToast('wx.login 接口调用失败，将无法正常使用开放接口等服务', err)
          },
        })
        // #endif
      },
      gm_showMobile: function () {
        this.isHiddenT = true
      },

      /**
       * 国际手机号区号 触发按钮
       */
      gm_showPicker: function () {
        if (this.areaCode.length == 0) return
        this.isShowPicker = true
      },

      /**
       * 国际手机号区号 选中
       */
      confirmCodePicker: function (e) {
        this.currentID = e.obj.ID
        this.Code = e.obj.Code
        this.selAreaCode = e.obj.Code
      },

      /**
       * 获取国际手机号code
       */
      async getMallConfig() {
        const res = await this.$axios({
          url: `api/home/MallConfig/GetByMallID`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          if (res?.d?.IsInternationalMobileNumber) {
            const result = res.d.InternationalMobileCodeList
            result.map((item) => {
              item.name = `${item.Code}(${item.Name})`
            })
            this.areaCode = result
          }
        }
      },
      //获取填写的手机号码
      gm_getMobile(e) {
        this.mobile = e.detail.value
        this.disabledLoginFun()
      },
      //获取图形验证码
      async gm_getGVCode() {
        const postData = {
          MallID: this.$store.getters.mid,
          Scene: 1,
          Type: 2,
          Width: 60,
          Height: 30,
        }
        const res = await this.$axios({ url: `api/user/GraphicVcode/Get`, data: postData })
        if (res.m === 1) {
          this.graphicVcodeImg = res.d.Image || ''
          this.graphicVcodeKeyword = res.d.Keyword
        }
      },

      /**
       * 获取填写的手机短信验证码
       */
      gm_getMobileVCode: function (e) {
        this.mobileVcode = e.detail.value
        this.disabledLoginFun()
      },

      async sendMessage() {
        const extraParams = this.getVerifyGraphicParams()
        const postData = {
          MallID: this.$store.getters.mid,
          Mobile: this.internationalMobile,
          SMSType: this.smsType,
          Scene: 1,
          ...extraParams,
        }
        const res = await this.$axios({ url: this.$common.formatSlideRequestUrl('api/user/User/GetCode', this.isUserNewGraphic), data: postData })
        if (res.m === 1) {
          this.countdown()
          this.$common.showToast('验证码发送成功')
        } else {
          this.$common.showToast(res?.e ? res.e : '验证码发送失败')
        }
      },

      /**
       * 发送（获取）短信验证码
       */
      async gm_getVcode() {
        const internationalMobile = this.$common.getInternationalMobile(this.selAreaCode, this.mobile)
        if (!internationalMobile || !this.$common.isMobile(internationalMobile)) {
          this.$common.showToast('请输入正确的手机号')
          return false
        }
        this.internationalMobile = internationalMobile

        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            this.triggerVerifyGraphicVcode(() => {
              this.sendMessage()
            })
            return false
          } else {
            if (!this.graphicVcode) {
              this.$common.showToast('请输入正确的图形验证码')
              return false
            }
          }
        }
        this.sendMessage()
      },
      countdown: function () {
        this.btnVcodeDisabled = true
        let n = 60
        this.t_countdown = setInterval(() => {
          if (n == 0) {
            clearInterval(this.t_countdown)
            n = 60
            this.btnVcodeText = '获取验证码'
            this.btnVcodeDisabled = false
            return false
          }

          this.btnVcodeText = n-- + '秒后重试'
        }, 1000)
      },

      /**
       * 获取填写的图形验证码
       */
      gm_getGraphicVCode: function (e) {
        this.graphicVcode = e.detail.value
        this.disabledLoginFun()
      },
      disabledLoginFun: function () {
        let disabledLoginBtn = 'disabled-login'
        if (!!this.mobile && !!this.mobileVcode) {
          if (this.isGraphicVcode) {
            if ((this.graphicVCodeType === 1 && !!this.graphicVcode) || (this.graphicVCodeType === 2 && this.verifySlideTokenCRequest?.VerifyToken)) {
              disabledLoginBtn = ''
            }
          } else {
            disabledLoginBtn = ''
          }
        }
        this.disabledLoginBtn = disabledLoginBtn
      },

      /**
       * 提交
       */
      gm_submit: function () {
        if (this.disabledLoginBtn) {
          return false
        }

        this.disabledLogin = true
        const int_mobile = this.$common.getInternationalMobile(this.selAreaCode, this.mobile)

        if (!int_mobile || !this.$common.isMobile(int_mobile)) {
          this.$common.showToast('请输入正确的手机号')
          return false
        }

        this.internationalMobile = int_mobile

        if (this.isGraphicVcode && !this.isUserNewGraphic) {
          if (this.$common.isNullOrEmpty(this.graphicVcode)) {
            this.$common.showToast('请输入验证字符')
            return false
          }
        }

        if (!this.mobileVcode) {
          this.$common.showToast('请输入正确的短信验证码')
          return false
        }

        this.$emit('mc_gm_submit')
      },
      onTap: function () {
        this.$emit('customevent')
      },
      //显示
      showGetMobilePop: function () {
        this.isShowT = true
      },
      mc_bm_bindMobile: function () {
        const pageUrl = encodeURIComponent(this.$Route.fullPath)
        this.$common.goRoutePage({ url: `/v/user/bindmobile?redirectUrl=${pageUrl}` })
        return false
      },

      /**
       * 暂不绑定
       */
      gm_cancelBind: function () {
        uni.navigateBack({
          delta: 1,
        })
      },
    },
  }
</script>
<style lang="scss">
  .wxloginpg {
    padding: 0 100rpx;
    background: #fff;
  }

  .wxloginpg .hd {
    text-align: center;
    font-size: 16px;
  }

  .wxlogo {
    display: block;
    margin: 136rpx auto 40rpx;
    transition: transform ease 1s;
    z-index: 10;
    width: 100rpx;
    height: 100rpx;
  }

  .canclebtn-new {
  }

  .wxlogo.zoomin {
    transform: scale(1.2);
    left: 320rpx;
    width: 100rpx;
    height: 100rpx;
  }

  .wxlogo.zoomout {
    position: absolute;
    top: 115rpx;
    left: 587rpx;
    transform: scale(0.7);
    z-index: 999;
  }

  .wxloginpg .btns {
    margin: 190rpx 0;
  }

  .wxloginpg .btns button {
    line-height: 96rpx;
    border-radius: 60rpx;
  }

  .wxloginpg .btns .highbtn {
    background-color: #45bb44;
    color: #fff;
    display: flex;
    align-items: center;
    justify-content: center;
    margin-bottom: 56rpx;
  }

  .wxloginpg .btns .borbtn {
    border: 1px #ebebeb solid;
    display: flex;
    align-items: center;
    justify-content: center;
    color: #999;
  }

  /*手机号登录*/
  .loginpg {
    padding: 144rpx 64rpx 0;
    width: 100%;
    transition: left 0.5s ease;
  }

  .loginpg.lslide {
    position: fixed;
    top: 100%;
    left: 100%;
    margin-top: 100rpx;
  }

  .loginpg.lslide .fixedtxts {
    position: absolute;
    left: 100%;
  }

  .loginpg.rslide {
    position: absolute;
    left: 0;
    top: 0;
    transition: left ease 0.5s;
    z-index: 10;
    padding-top: 270rpx;
    background: #fff;
  }

  .loginpg .ltit {
    font-size: 22px;
    justify-content: space-between;
    margin-bottom: 40rpx;
  }

  .loginpg .ltit .logo {
    width: 108rpx;
    height: 108rpx;
    position: relative;
    left: 0;
  }

  .loginpg .lbtn {
    margin-top: 84rpx;
    margin-bottom: 80rpx;
    .s_btn_lg {
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .loginpg .lbtn .s_btn_lg.disabled {
    box-shadow: 0 10rpx 30rpx 0 rgba(0, 0, 0, 0.1);
  }

  .loginpg .canclebtn {
    margin-top: 38rpx;
    text-align: center;
    font-size: 24rpx;
    color: #999;
  }

  .loginpg .canclebtn text {
    display: inline-block;
    padding: 10rpx;
  }

  .inforbox .enterbar {
    border-bottom: 1px $border-gray-color solid;
    height: 124rpx;
    display: flex;
    align-items: center;
  }

  .inforbox .enterbar input {
    font-size: 36rpx;
    color: #000000;
  }
  page {
    background: #fff;
  }
  .justcontent {
    justify-content: space-between;
  }
  .inforbox .enterbar .getcode {
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 36rpx;
    color: #444;
    white-space: nowrap;
    width: 220rpx;
  }

  .inforbox .enterbar .codepic {
    display: flex;
    align-items: center;
  }

  .inforbox .enterbar .codepic .icodeimg {
    width: 140rpx;
    height: 60rpx;
  }

  .inforbox .enterbar .codepic .uiconfont {
    font-size: 32rpx;
    color: #ccc;
    margin-left: 10rpx;
    margin-top: 10rpx;
  }

  .inforbox .mobilebar .arealabel {
    display: flex;
    font-size: 32rpx;
    vertical-align: top;
    margin-right: 30rpx;
    align-items: center;
  }
  .inforbox .mobilebar .arealabel .arrow-down {
    margin-left: 16rpx;
    @include kxtriangle(bottom, 15rpx, #333, 2rpx);
  }
  .inforbox .mobilebar input {
    display: inline-block;
  }

  /*微信授权页*/
  .wx_author {
    padding-top: 180rpx;
    text-align: center;
  }

  .wx_author .hd {
    width: 200rpx;
    height: 200rpx;
    border-radius: 100%;
    margin: 80rpx 0 40rpx;
  }

  .wx_author .name {
    font-size: 40rpx;
  }

  .wx_author button {
    background-color: #3fba4e;
    border-radius: 48rpx;
    color: #fff;
    line-height: 96rpx;
    margin: 80rpx 95rpx;
  }

  .title {
    font-size: 44rpx;
    line-height: 62rpx;
    color: #000000;
    font-family: 'PingFangSC-Regular';
    margin-bottom: 40rpx;
  }
  .dis_flex {
    display: flex;
  }
  .s_btn_lg {
    width: 622rpx;
    color: #fff;
    background: $btn-bg;
    border-radius: 48rpx;
  }
  .disabled-login {
    background: $gray-100;
  }
  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwMTdENkN4JTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU87QUFDUCxtQ0FBbUM7QUFDbkM7RUFDRSxpQkFBaUI7RUFDakIsZ0JBQWdCO0FBQ2xCOztBQUVBO0VBQ0Usa0JBQWtCO0VBQ2xCLGVBQWUsRUFBRTs7QUFFbkI7RUFDRSxjQUFjO0VBQ2QseUJBQXlCO0VBQ3pCLDZCQUE2QjtFQUM3QixXQUFXO0VBQ1gsYUFBYTtFQUNiLGNBQWM7QUFDaEI7O0FBRUE7O0FBRUE7O0FBRUE7RUFDRSxxQkFBcUI7RUFDckIsWUFBWTtFQUNaLGFBQWE7RUFDYixjQUFjO0FBQ2hCOztBQUVBO0VBQ0Usa0JBQWtCO0VBQ2xCLFdBQVc7RUFDWCxZQUFZO0VBQ1osb0JBQW9CO0VBQ3BCLFlBQVk7QUFDZDs7QUFFQTtFQUNFLGdCQUFnQixFQUFFOztBQUVwQjtFQUNFLGtCQUFrQjtFQUNsQixvQkFBb0IsRUFBRTs7QUFFeEI7RUFDRSx5QkFBeUI7RUFDekIsV0FBVztFQUNYLG9CQUFvQixFQUFFOztBQUV4QjtFQUNFLHlCQUF5QjtFQUN6QixXQUFXLEVBQUU7O0FBRWYsUUFBUTtBQUNSO0VBQ0UsdUJBQXVCO0VBQ3ZCLFdBQVc7RUFDWCwwQkFBMEIsRUFBRTs7QUFFOUI7RUFDRSxlQUFlO0VBQ2YsU0FBUztFQUNULFVBQVU7RUFDVixrQkFBa0IsRUFBRTs7QUFFdEI7RUFDRSxrQkFBa0I7RUFDbEIsVUFBVSxFQUFFOztBQUVkO0VBQ0Usa0JBQWtCO0VBQ2xCLE9BQU87RUFDUCxNQUFNO0VBQ04sMEJBQTBCO0VBQzFCLFdBQVc7RUFDWCxtQkFBbUI7RUFDbkIsZ0JBQWdCO0FBQ2xCOztBQUVBO0VBQ0UsZUFBZTtFQUNmLDhCQUE4QjtFQUM5QixvQkFBb0IsRUFBRTs7QUFFeEI7RUFDRSxhQUFhO0VBQ2IsY0FBYztFQUNkLGtCQUFrQjtFQUNsQixPQUFPLEVBQUU7O0FBRVg7RUFDRSxpQkFBaUI7RUFDakIsb0JBQW9CO0FBQ3RCOztBQUVBO0VBQ0UsOENBQThDLEVBQUU7O0FBRWxEO0VBQ0UsaUJBQWlCO0VBQ2pCLGtCQUFrQjtFQUNsQixnQkFBZ0I7RUFDaEIsV0FBVyxFQUFFOztBQUVmO0VBQ0UscUJBQXFCO0VBQ3JCLGNBQWMsRUFBRTs7O0FBR2xCO0VBQ0UsZ0NBQWdDO0VBQ2hDLGNBQWM7RUFDZCxhQUFhO0VBQ2IsbUJBQW1CO0FBQ3JCOztBQUVBO0VBQ0UsZ0JBQWdCO0VBQ2hCLGNBQWM7QUFDaEI7QUFDQTtFQUNFLGdCQUFnQjtBQUNsQjtBQUNBO0VBQ0UsOEJBQThCO0FBQ2hDO0FBQ0E7RUFDRSxnQkFBZ0I7RUFDaEIsV0FBVztFQUNYLG1CQUFtQjtFQUNuQixhQUFhLEVBQUU7O0FBRWpCO0VBQ0UsYUFBYTtFQUNiLG1CQUFtQjtBQUNyQjs7QUFFQTtFQUNFLGFBQWE7RUFDYixhQUFhLEVBQUU7O0FBRWpCO0VBQ0UsZ0JBQWdCO0VBQ2hCLFdBQVc7RUFDWCxrQkFBa0I7RUFDbEIsaUJBQWlCLEVBQUU7O0FBRXJCO0VBQ0UsYUFBYTtFQUNiLGdCQUFnQjtFQUNoQixtQkFBbUI7RUFDbkIsbUJBQW1CO0VBQ25CLG1CQUFtQjtBQUNyQjtBQUNBO0VBQ0UsZ0JBQWdCO0VBQ2hCLGlCQUFpQjtBQUNuQjtBQUNBO0VBQ0UscUJBQXFCLEVBQUU7O0FBRXpCLFFBQVE7QUFDUjtFQUNFLG1CQUFtQjtFQUNuQixrQkFBa0IsRUFBRTs7QUFFdEI7RUFDRSxhQUFhO0VBQ2IsY0FBYztFQUNkLG1CQUFtQjtFQUNuQixxQkFBcUIsRUFBRTs7QUFFekI7RUFDRSxnQkFBZ0IsRUFBRTs7QUFFcEI7RUFDRSx5QkFBeUI7RUFDekIsb0JBQW9CO0VBQ3BCLFdBQVc7RUFDWCxrQkFBa0I7RUFDbEIsbUJBQW1CLEVBQUU7O0FBRXZCO0VBQ0UsZ0JBQWdCO0VBQ2hCLGtCQUFrQjtFQUNsQixjQUFjO0VBQ2QsaUNBQWlDO0VBQ2pDLG9CQUFvQjtBQUN0QjtBQUNBO0VBQ0UsYUFBYTtBQUNmO0FBQ0E7RUFDRSxhQUFhO0VBQ2IsV0FBVztFQUNYLHVEQUF1RDtFQUN2RCxvQkFBb0I7RUFDcEIsZ0JBQWdCO0FBQ2xCO0FBQ0E7RUFDRSxnQkFBZ0I7QUFDbEIiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiLyrnmbvlvZXlhaXlj6MqL1xuQGltcG9ydCBcIi4uLy4uL3N0YXRpYy9pY29uZm9udC5jc3NcIjtcbi53eGxvZ2lucGcge1xuICBwYWRkaW5nOiAwIDEwMHJweDtcbiAgYmFja2dyb3VuZDogI2ZmZjsgXG59XG5cbi53eGxvZ2lucGcgLmhkIHtcbiAgdGV4dC1hbGlnbjogY2VudGVyO1xuICBmb250LXNpemU6IDE2cHg7IH1cblxuLnd4bG9nbyB7XG4gIGRpc3BsYXk6IGJsb2NrO1xuICBtYXJnaW46IDEzNnJweCBhdXRvIDQwcnB4O1xuICB0cmFuc2l0aW9uOiB0cmFuc2Zvcm0gZWFzZSAxcztcbiAgei1pbmRleDogMTA7IFxuICB3aWR0aDogMTAwcnB4O1xuICBoZWlnaHQ6IDEwMHJweDsgXG59XG5cbi5jYW5jbGVidG4tbmV3e1xuXG59XG5cbi53eGxvZ28uem9vbWluIHtcbiAgdHJhbnNmb3JtOiBzY2FsZSgxLjIpO1xuICBsZWZ0OiAzMjBycHg7XG4gIHdpZHRoOiAxMDBycHg7XG4gIGhlaWdodDogMTAwcnB4O1xufVxuXG4ud3hsb2dvLnpvb21vdXQge1xuICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gIHRvcDogMTE1cnB4O1xuICBsZWZ0OiA1ODdycHg7XG4gIHRyYW5zZm9ybTogc2NhbGUoLjcpO1xuICB6LWluZGV4OiA5OTk7IFxufVxuXG4ud3hsb2dpbnBnIC5idG5zIHtcbiAgbWFyZ2luOiAxOTBycHggMDsgfVxuXG4ud3hsb2dpbnBnIC5idG5zIGJ1dHRvbiB7XG4gIGxpbmUtaGVpZ2h0OiA5NnJweDtcbiAgYm9yZGVyLXJhZGl1czogNjBycHg7IH1cblxuLnd4bG9naW5wZyAuYnRucyAuaGlnaGJ0biB7XG4gIGJhY2tncm91bmQtY29sb3I6ICM0NWJiNDQ7XG4gIGNvbG9yOiAjZmZmO1xuICBtYXJnaW4tYm90dG9tOiA1NnJweDsgfVxuXG4ud3hsb2dpbnBnIC5idG5zIC5ib3JidG4ge1xuICBib3JkZXI6IDFweCAjZWJlYmViIHNvbGlkO1xuICBjb2xvcjogIzk5OTsgfVxuXG4vKuaJi+acuuWPt+eZu+W9lSovXG4ubG9naW5wZyB7XG4gIHBhZGRpbmc6IDE0NHJweCA2NHJweCAwO1xuICB3aWR0aDogMTAwJTtcbiAgdHJhbnNpdGlvbjogbGVmdCAwLjVzIGVhc2U7IH1cblxuLmxvZ2lucGcubHNsaWRlIHtcbiAgcG9zaXRpb246IGZpeGVkO1xuICB0b3A6IDEwMCU7XG4gIGxlZnQ6IDEwMCU7XG4gIG1hcmdpbi10b3A6IDEwMHJweDsgfVxuXG4ubG9naW5wZy5sc2xpZGUgLmZpeGVkdHh0cyB7XG4gIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgbGVmdDogMTAwJTsgfVxuXG4ubG9naW5wZy5yc2xpZGUge1xuICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gIGxlZnQ6IDA7XG4gIHRvcDogMDtcbiAgdHJhbnNpdGlvbjogbGVmdCBlYXNlIDAuNXM7XG4gIHotaW5kZXg6IDEwO1xuICBwYWRkaW5nLXRvcDogMjcwcnB4O1xuICBiYWNrZ3JvdW5kOiAjZmZmOyBcbn1cblxuLmxvZ2lucGcgLmx0aXQge1xuICBmb250LXNpemU6IDIycHg7XG4gIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcbiAgbWFyZ2luLWJvdHRvbTogNDBycHg7IH1cblxuLmxvZ2lucGcgLmx0aXQgLmxvZ28ge1xuICB3aWR0aDogMTA4cnB4O1xuICBoZWlnaHQ6IDEwOHJweDtcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xuICBsZWZ0OiAwOyB9XG5cbi5sb2dpbnBnIC5sYnRuIHtcbiAgbWFyZ2luLXRvcDogODRycHg7IFxuICBtYXJnaW4tYm90dG9tOiA4MHJweDtcbn1cblxuLmxvZ2lucGcgLmxidG4gLnNfYnRuX2xnLmRpc2FibGVkIHtcbiAgYm94LXNoYWRvdzogMCAxMHJweCAzMHJweCAwIHJnYmEoMCwgMCwgMCwgMC4xKTsgfVxuXG4ubG9naW5wZyAuY2FuY2xlYnRuIHtcbiAgbWFyZ2luLXRvcDogMzhycHg7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgZm9udC1zaXplOiAyNHJweDtcbiAgY29sb3I6ICM5OTk7IH1cblxuLmxvZ2lucGcgLmNhbmNsZWJ0biB0ZXh0IHtcbiAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICBwYWRkaW5nOiAxMHJweDsgfVxuXG4gIFxuLmluZm9yYm94IC5lbnRlcmJhciB7XG4gIGJvcmRlci1ib3R0b206IDFweCAjZjRmNGY0IHNvbGlkO1xuICBoZWlnaHQ6IDEyNHJweDtcbiAgZGlzcGxheTogZmxleDtcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjsgXG59XG5cbi5pbmZvcmJveCAuZW50ZXJiYXIgaW5wdXQge1xuICBmb250LXNpemU6IDM2cnB4O1xuICBjb2xvcjogIzAwMDAwMDtcbn1cbnBhZ2V7XG4gIGJhY2tncm91bmQ6ICNmZmY7XG59XG4uanVzdGNvbnRlbnR7XG4gIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2Vlbjtcbn1cbi5pbmZvcmJveCAuZW50ZXJiYXIgLmdldGNvZGUge1xuICBmb250LXNpemU6IDM2cnB4O1xuICBjb2xvcjogIzQ0NDtcbiAgd2hpdGUtc3BhY2U6IG5vd3JhcDtcbiAgd2lkdGg6IDIyMHJweDsgfVxuXG4uaW5mb3Jib3ggLmVudGVyYmFyIC5jb2RlcGlje1xuICBkaXNwbGF5OiBmbGV4O1xuICBhbGlnbi1pdGVtczogY2VudGVyO1xufVxuXG4uaW5mb3Jib3ggLmVudGVyYmFyIC5jb2RlcGljIC5pY29kZWltZyB7XG4gIHdpZHRoOiAxNDBycHg7XG4gIGhlaWdodDogNjBycHg7IH1cblxuLmluZm9yYm94IC5lbnRlcmJhciAuY29kZXBpYyAuU2ljb24tcmVmcmVzaDIge1xuICBmb250LXNpemU6IDMycnB4O1xuICBjb2xvcjogI2NjYztcbiAgbWFyZ2luLWxlZnQ6IDEwcnB4O1xuICBtYXJnaW4tdG9wOiAxMHJweDsgfVxuXG4uaW5mb3Jib3ggLm1vYmlsZWJhciAuYXJlYWxhYmVsIHtcbiAgZGlzcGxheTogZmxleDtcbiAgZm9udC1zaXplOiAzMnJweDtcbiAgdmVydGljYWwtYWxpZ246IHRvcDtcbiAgbWFyZ2luLXJpZ2h0OiAzMHJweDsgXG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG59XG4uaW5mb3Jib3ggLm1vYmlsZWJhciAuYXJlYWxhYmVsIC5pY29uZm9udHtcbiAgZm9udC1zaXplOiAyNnJweDtcbiAgbWFyZ2luLWxlZnQ6IDRycHg7XG59XG4uaW5mb3Jib3ggLm1vYmlsZWJhciBpbnB1dCB7XG4gIGRpc3BsYXk6IGlubGluZS1ibG9jazsgfVxuXG4vKuW+ruS/oeaOiOadg+mhtSovXG4ud3hfYXV0aG9yIHtcbiAgcGFkZGluZy10b3A6IDE4MHJweDtcbiAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG5cbi53eF9hdXRob3IgLmhkIHtcbiAgd2lkdGg6IDIwMHJweDtcbiAgaGVpZ2h0OiAyMDBycHg7XG4gIGJvcmRlci1yYWRpdXM6IDEwMCU7XG4gIG1hcmdpbjogODBycHggMCA0MHJweDsgfVxuXG4ud3hfYXV0aG9yIC5uYW1lIHtcbiAgZm9udC1zaXplOiA0MHJweDsgfVxuXG4ud3hfYXV0aG9yIGJ1dHRvbiB7XG4gIGJhY2tncm91bmQtY29sb3I6ICMzZmJhNGU7XG4gIGJvcmRlci1yYWRpdXM6IDQ4cnB4O1xuICBjb2xvcjogI2ZmZjtcbiAgbGluZS1oZWlnaHQ6IDk2cnB4O1xuICBtYXJnaW46IDgwcnB4IDk1cnB4OyB9XG5cbi50aXRsZXtcbiAgZm9udC1zaXplOiA0NHJweDtcbiAgbGluZS1oZWlnaHQ6IDYycnB4O1xuICBjb2xvcjogIzAwMDAwMDtcbiAgZm9udC1mYW1pbHk6ICdQaW5nRmFuZ1NDLVJlZ3VsYXInO1xuICBtYXJnaW4tYm90dG9tOiA0MHJweDtcbn1cbi5kaXNfZmxleHtcbiAgZGlzcGxheTogZmxleDtcbn1cbi5zX2J0bl9sZ3tcbiAgd2lkdGg6IDYyMnJweDtcbiAgY29sb3I6ICNmZmY7XG4gIGJhY2tncm91bmQ6IGxpbmVhci1ncmFkaWVudCh0byByaWdodCwgI2Y1YTYyMywgI2ZmNzIyYik7XG4gIGJvcmRlci1yYWRpdXM6IDQ4cnB4O1xuICBwYWRkaW5nOiAzMHJweCAwO1xufVxuLmRpc2FibGVkLWxvZ2lue1xuICBiYWNrZ3JvdW5kOiAjZGRkO1xufSJdfQ== */
</style>
