<template>
  <view>
    <mc-head title="修改手机号"></mc-head>
    <view class="changemobile" :style="wrapStyle">
      <view class="top">
        <view :class="'line ' + (step1 ? '' : 'secstep')"></view>
      </view>
      <block v-if="step1">
        <view class="step step1">
          <view class="item">
            <view class="title">原手机号</view>
            <view class="oldtel">{{ mobileS }}</view>
          </view>
          <view class="item" v-if="isGraphicVcode && !isUserNewGraphic">
            <view class="title">图形验证码</view>
            <input :enableNative="false" placeholder="请输入验证码" :value="oldGraphicVcode" @input="oldGraphicVcodeFun" placeholder-style="color:#ccc;" />
            <view class="imgcode" @click="getOldGraphicVcode">
              <image :src="oldGraphicVcodeImg"></image>
              <view class="icon-Shape refresh"></view>
            </view>
          </view>
          <view class="item">
            <view class="title">短信验证码</view>
            <input :enableNative="false" placeholder="短信验证码" type="number" :value="oldVCode" @input="bindoldNoteCode" placeholder-style="color:#ccc;" />
            <view class="notecode">
              <view class="codebtn" @click="handleGetCode" v-if="!isCountDown">获取验证码</view>
              <view class="countDown" v-if="isCountDown">{{ countNum }}S</view>
            </view>
          </view>
          <view class="tips">若原手机号已停用，请联系商场工作人员进行处理</view>
        </view>
        <view class="flm-footer">
          <button :class="'acct-btn font16 ' + disabledstep" :disabled="disabledstep == 'disabled' ? true : false" @click="nextStep">下一步</button>
        </view>
      </block>
      <block v-else>
        <view class="step step2">
          <view class="item item-newtel">
            <view class="title">新手机号</view>
            <view class="telCode font16 dis_flex" @click="showPicker">+{{ selAreaCode }}</view>
            <input :enableNative="false" placeholder="请输入新手机号" type="number" :value="newtel" @input="bindnewtel" placeholder-style="color:#ccc;" />
            <view class="delname" @click="clearnewtel" v-if="newtel"></view>
          </view>
          <view class="item" v-if="isGraphicVcode && !isUserNewGraphic">
            <view class="title">图形验证码</view>
            <input :enableNative="false" placeholder="图形验证码" :value="newGraphicVcode" @input="newGraphicVcodeFun" placeholder-style="color:#ccc;" />
            <view class="imgcode" @click="getGraphicVcode">
              <image :src="newGraphicVcodeImg"></image>
              <view class="icon-Shape refresh"></view>
            </view>
          </view>
          <view class="item">
            <view class="title">短信验证码</view>
            <input :enableNative="false" placeholder="短信验证码" type="number" :value="newVCode" @input="bindnewNoteCode" placeholder-style="color:#ccc;" />
            <view class="notecode">
              <view class="codebtn" @click="handleGetNoteCode" v-if="!isCountDown">获取验证码</view>
              <view class="countDown" v-if="isCountDown">{{ countNum }}S</view>
            </view>
          </view>
          <view class="tips">若原手机号已停用，请联系商场工作人员进行处理</view>
        </view>
        <view class="flm-footer">
          <button :class="'acct-btn font16 ' + disabledchange" :disabled="disabledchange == 'disabled' ? true : false" @click="submitTel">确认修改</button>
        </view>
      </block>
      <mc-picker :visible.sync="isShowPicker" mode="selector" :default-props="defaultProps" :options="areaCode" default-type="Name" @confirm="confirmCodePicker($event, item)"><text>选择国际区号</text></mc-picker>
    </view>

    <!-- 手机号验证码插件 -->
    <mc-jdcode v-if="this.isUserNewGraphic" ref="mcJdcodeRef"></mc-jdcode>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcJdcode from '@/components/mc-jdcode/mc-jdcode.vue'

  export default {
    components: {
      'mc-jdcode': mcJdcode,
    },
    data() {
      return {
        mobile: '',
        mobileS: '',
        isGraphicVcode: false,
        // 原手机号图形验证码
        oldGraphicVcodeKeyword: '',
        oldGraphicVcodeImg: '',
        oldGraphicVcode: '',
        oldVCode: '',
        // 新手机号图形验证码
        newGraphicVcodeKeyword: '',
        newGraphicVcodeImg: '',
        newGraphicVcode: '',
        newVCode: '',
        isCountDown: false,
        timer: '',
        countNum: 60,
        disabledstep: 'disabled',
        disabledchange: 'disabled',
        newtel: '',
        step1: true,
        callbackUrl: '',
        areaCode: [],
        selAreaCode: '86',
        internationalMobile: null,
        currentID: '',
        Code: '',
        isShowPicker: false,
        defaultProps: { label: 'name', value: 'ID' },
        // 原手机号验证码相关
        oldGraphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
        oldVerifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
        // 新手机号验证码相关
        newGraphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
        newVerifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
        isOpenVerify: false, // 是否打开了图形校验弹框
      }
    },
    computed: {
      ...mapGetters(['platform']),
      isUserNewGraphic() {
        return false // ['h5'].includes(this.platform)
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.getMallCardSetting() //
      this.callbackUrl = decodeURIComponent(this.options?.redirectUrl)
      this.getInternationalMobileCode()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
    methods: {
      //输入新短信验证码
      bindnewNoteCode: function (e) {
        this.newVCode = e.detail.value
        this.checkDisable('new')
      },
      //输入新手机号
      bindnewtel: function (e) {
        this.newtel = e.detail.value
        this.checkDisable('new')
      },
      //清除内容
      clearnewtel: function () {
        this.newtel = ''
        this.checkDisable('new')
      },
      //获取输入的原手机号图形验证码内容
      oldGraphicVcodeFun: function (e) {
        this.oldGraphicVcode = e.detail.value
        this.checkDisable()
      },
      //获取输入的新手机号图形验证码内容
      newGraphicVcodeFun: function (e) {
        this.newGraphicVcode = e.detail.value
        this.checkDisable('new')
      },
      //获取输入的短信验证码内容
      bindoldNoteCode: function (e) {
        this.oldVCode = e.detail.value
        this.checkDisable()
      },
      //国际手机号区号 触发按钮
      showPicker: function () {
        this.isShowPicker = true
      },
      //获取会员卡配置
      async getMallCardSetting() {
        const res = await this.$axios({
          url: `api/user/mallcardsetting/GetMallCardSettingAndMallConfig`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res?.m === 1) {
          const isGraphicVcode = res.d.IsRegVerifiCode
          if (!res.d.IsAllowChangeMobile) {
            this.$common.showToast('本商场暂不支持更换手机号，请联系商场服务人员~')
            uni.navigateBack({})
          }
          this.fillCheckMobile()
          if (isGraphicVcode) {
            this.isGraphicVcode = isGraphicVcode
            // 只有非新图形验证码时才获取图形验证码
            if (!this.isUserNewGraphic) {
              this.getGraphicVcode()
            }
          }
        } else {
          this.$common.showToast(res?.e ? res.e : '加载失败，请稍后重试')
        }
      },
      mobileSecret: function (mobilestr) {
        if (!this.$common.isNullOrEmpty(mobilestr)) {
          this.mobileS = this.$common.mobileDimmed(mobilestr)
        }
      },
      //展示验证手机页面，并且填充此页
      async fillCheckMobile() {
        const res = await this.$axios({
          url: `api/user/user/GetUser`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          let showMobile = res.d.Mobile
          this.mobileSecret(showMobile)
          showMobile = this.showInternationalMobile(showMobile)
          if (showMobile) {
            this.mobile = showMobile
          }
        }
      },

      //获取提醒验证码
      async getGraphicVcode() {
        const postData = {
          MallID: this.$store.getters.mid,
          Width: 60,
          Height: 30,
          Scene: 3,
          Type: 2,
        }
        const res = await this.$axios({ url: `api/user/GraphicVcode/Get`, data: postData })
        if (res.m === 1) {
          if (this.step1) {
            this.oldGraphicVcodeKeyword = res.d.Keyword
            this.oldGraphicVcodeImg = res.d.Image
          } else {
            this.newGraphicVcodeKeyword = res.d.Keyword
            this.newGraphicVcodeImg = res.d.Image
          }
        }
      },

      // 触发手机号验证码插件
      triggerVerifyGraphicVcode(callback) {
        if (this.isOpenVerify) return
        this.isOpenVerify = true
        this.$refs.mcJdcodeRef?.init({
          mobileScene: 3,
          versionScene: 'changemobile',
          success: (e) => {
            const { type, data } = e
            if (type === 'success') {
              const { version, detail } = data
              if (version === 1) {
                if (this.step1) {
                  this.oldGraphicVCodeType = version
                  this.oldGraphicVcode = detail.graphicVcode
                  this.oldGraphicVcodeKeyword = detail.graphicVcodeKeyword
                  this.oldVerifySlideTokenCRequest = {}
                } else {
                  this.newGraphicVCodeType = version
                  this.newGraphicVcode = detail.graphicVcode
                  this.newGraphicVcodeKeyword = detail.graphicVcodeKeyword
                  this.newVerifySlideTokenCRequest = {}
                }
              } else if (version === 2) {
                if (this.step1) {
                  this.oldGraphicVCodeType = version
                  this.oldVerifySlideTokenCRequest = detail
                } else {
                  this.newGraphicVCodeType = version
                  this.newVerifySlideTokenCRequest = detail
                }
              }
              typeof callback === 'function' && callback()
            }
            if (this.step1) {
              this.checkDisable('old')
            } else {
              this.checkDisable('new')
            }
            this.isOpenVerify = false
          },
        })
      },

      // 获取原手机号图形验证码提交参数
      getOldVerifyGraphicParams() {
        let extraParams = {}
        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            // 使用新的 mc-jdcode 组件
            if (this.oldGraphicVCodeType === 1) {
              extraParams = {
                GraphicVCodeType: this.oldGraphicVCodeType,
                GraphicType: 2,
                Keyword: this.oldGraphicVcodeKeyword,
                GraphicVCode: this.oldGraphicVcode,
              }
            } else if (this.oldGraphicVCodeType === 2) {
              extraParams = {
                GraphicVCodeType: this.oldGraphicVCodeType,
                VerifySlideTokenCRequest: this.oldVerifySlideTokenCRequest,
              }
            }
          } else {
            // 使用原有逻辑
            extraParams = {
              GraphicVCodeType: 1,
              GraphicType: 2,
              Keyword: this.oldGraphicVcodeKeyword,
              GraphicVCode: this.oldGraphicVcode,
            }
          }
        }
        return extraParams
      },

      // 获取新手机号图形验证码提交参数
      getNewVerifyGraphicParams() {
        let extraParams = {}
        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            // 使用新的 mc-jdcode 组件
            if (this.newGraphicVCodeType === 1) {
              extraParams = {
                GraphicVCodeType: this.newGraphicVCodeType,
                GraphicType: 2,
                Keyword: this.newGraphicVcodeKeyword,
                GraphicVCode: this.newGraphicVcode,
              }
            } else if (this.newGraphicVCodeType === 2) {
              extraParams = {
                GraphicVCodeType: this.newGraphicVCodeType,
                VerifySlideTokenCRequest: this.newVerifySlideTokenCRequest,
              }
            }
          } else {
            // 使用原有逻辑
            extraParams = {
              GraphicVCodeType: 1,
              GraphicType: 2,
              Keyword: this.newGraphicVcodeKeyword,
              GraphicVCode: this.newGraphicVcode,
            }
          }
        }
        return extraParams
      },
      // 处理获取新手机号验证码点击事件
      handleGetNoteCode() {
        const int_mobile = this.$common.getInternationalMobile(this.selAreaCode, this.newtel)

        if (this.$common.isNullOrEmpty(int_mobile) || !this.$common.isMobile(int_mobile)) {
          this.$common.showToast('请输入正确的手机号')
          return false
        }

        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            // 使用新的 mc-jdcode 组件
            this.triggerVerifyGraphicVcode(() => {
              this.getNoteCode()
            })
            return false
          } else {
            // 使用原有逻辑，先验证图形验证码
            if (this.$common.isNullOrEmpty(this.newGraphicVcode)) {
              this.$common.showToast('请输入验证字符')
              return false
            }
            this.getNoteCode()
          }
        } else {
          this.getNoteCode()
        }
      },

      // 验证新手机号验证码
      async getNoteCode() {
        const int_mobile = this.$common.getInternationalMobile(this.selAreaCode, this.newtel)

        const extraParams = this.getNewVerifyGraphicParams()
        const postData = {
          Mobile: int_mobile,
          MallID: this.$store.getters.mid,
          SMSType: 7,
          Scene: 3,
          ...extraParams,
        }

        const res = await this.$axios({ url: this.$common.formatSlideRequestUrl('api/user/user/CheckChangeMobileForSendCode', this.isUserNewGraphic), data: postData })
        if (res.m === 1) {
          if (res.d.IsMobileHas) {
            //如果手机号已存在，请更换其他手机号码
            this.$common.showToast('该手机号已存在，请更换其他手机号码。')
          } else {
            //如果手机号不存在，则验证码发送成功
            if (res.d.IsSendCode) {
              this.isCountDown = true
              this.countNum = 60
              this.countdown()
              this.$common.showToast('验证码发送成功')
            }
          }
        } else {
          this.$common.showToast(res?.e ? res.e : '验证码发送失败')
        }
      },

      // 处理获取原手机号验证码点击事件
      handleGetCode() {
        if (this.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            // 使用新的 mc-jdcode 组件
            this.triggerVerifyGraphicVcode(() => {
              this.getCode()
            })
            return false
          } else {
            // 使用原有逻辑，先验证图形验证码
            if (this.$common.isNullOrEmpty(this.oldGraphicVcode)) {
              this.$common.showToast('请输入验证字符')
              return false
            }
            this.getCode()
          }
        } else {
          this.getCode()
        }
      },

      // 验证原手机号 发送短信验证码
      async getCode() {
        const extraParams = this.getOldVerifyGraphicParams()
        var postData = {
          Mobile: this.getShowInternationalMobile(this.mobile),
          MallID: this.$store.getters.mid,
          SMSType: 7,
          Scene: 3,
          ...extraParams,
        }
        const res = await this.$axios({ url: this.$common.formatSlideRequestUrl('api/user/User/GetCodeForChangeMobile', this.isUserNewGraphic), data: postData })
        if (res.m === 1) {
          this.countdown()
          this.isCountDown = true
          this.$common.showToast('验证码发送成功')
        } else {
          this.$common.showToast(res?.e ? res.e : '验证码发送失败')
        }
      },
      //获取验证码后倒计时
      //倒计时
      countdown: function () {
        let countNum = this.countNum
        this.timer = setInterval(() => {
          countNum--
          this.countNum = countNum
          if (countNum === 0) {
            clearInterval(this.timer) //关闭定时器之后
            this.isCountDown = false
            this.countNum = 60
          }
        }, 1000)
      },
      //验证原手机号 验证短信验证码
      async checkCode() {
        // 使用原有逻辑时需要验证图形验证码
        if (this.isGraphicVcode && !this.isUserNewGraphic) {
          if (this.$common.isNullOrEmpty(this.oldGraphicVcode)) {
            this.$common.showToast('请输入验证字符')
            return false
          }
        }

        const extraParams = this.getOldVerifyGraphicParams()
        const postData = {
          Mobile: this.getShowInternationalMobile(this.mobile),
          MallID: this.$store.getters.mid,
          SMSType: 7,
          VCode: this.oldVCode,
          Scene: 3,
          ...extraParams,
        }
        const res = await this.$axios({ url: `api/user/user/CheckCodeForChangeMobile`, data: postData })
        if (res.m === 1) {
          clearInterval(this.timer)
          this.step1 = false
          this.isCountDown = false
          //是否获取短信验证码
          this.timer = ''
          //定时器名字
          this.countNum = 60
          // 切换到第二步时，如果是原有逻辑需要获取新手机号的图形验证码
          if (this.isGraphicVcode && !this.isUserNewGraphic) {
            this.getGraphicVcode()
          }
        } else {
          this.$common.showToast(res?.e)
          return false
        }
      },
      checkDisable(checktype) {
        if (checktype === 'new') {
          let isValid = true
          if (this.isGraphicVcode) {
            if (this.isUserNewGraphic) {
              // 使用新的 mc-jdcode 组件
              if (this.newGraphicVCodeType === 1) {
                isValid = !this.$common.isNullOrEmpty(this.newGraphicVcode)
              } else if (this.newGraphicVCodeType === 2) {
                isValid = !!this.newVerifySlideTokenCRequest?.VerifyToken
              } else {
                isValid = true
              }
            } else {
              // 使用原有逻辑
              isValid = !this.$common.isNullOrEmpty(this.newGraphicVcode)
            }
          }

          if (isValid && !this.$common.isNullOrEmpty(this.newVCode) && !this.$common.isNullOrEmpty(this.newtel)) {
            this.disabledchange = false
          } else {
            this.disabledchange = 'disabled'
          }
        } else {
          let isValid = true
          if (this.isGraphicVcode) {
            if (this.isUserNewGraphic) {
              // 使用新的 mc-jdcode 组件
              if (this.oldGraphicVCodeType === 1) {
                isValid = !this.$common.isNullOrEmpty(this.oldGraphicVcode)
              } else if (this.oldGraphicVCodeType === 2) {
                isValid = !!this.oldVerifySlideTokenCRequest?.VerifyToken
              } else {
                isValid = true
              }
            } else {
              // 使用原有逻辑
              isValid = !this.$common.isNullOrEmpty(this.oldGraphicVcode)
            }
          }

          if (isValid && !this.$common.isNullOrEmpty(this.oldVCode)) {
            this.disabledstep = false
          } else {
            this.disabledstep = 'disabled'
          }
        }
      },
      //点击下一步按钮
      nextStep: function () {
        let mobile = this.mobile.trim()
        if (this.$common.isNullOrEmpty(mobile)) {
          this.$common.showToast('请输入正确的手机号')
          return false
        }
        mobile = this.getShowInternationalMobile(mobile)
        const code = this.oldVCode
        if (this.$common.isNullOrEmpty(code)) {
          this.$common.showToast('请输入正确的手机验证码')
          return false
        }
        this.checkCode()
      },
      confirmCodePicker: function (e) {
        this.currentID = e.obj.ID
        this.Code = e.obj.Code
        this.selAreaCode = e.obj.Code
      },
      //确认修改
      async submitTel() {
        const int_mobile = this.$common.getInternationalMobile(this.selAreaCode, this.newtel)
        if (this.$common.isNullOrEmpty(int_mobile) || !this.$common.isMobile(int_mobile)) {
          this.$common.showToast('请输入正确的手机号')
          return false
        }

        // 使用原有逻辑时需要验证图形验证码
        if (this.isGraphicVcode && !this.isUserNewGraphic) {
          if (this.$common.isNullOrEmpty(this.newGraphicVcode)) {
            this.$common.showToast('请输入正确的图形验证码')
            return false
          }
        }

        const extraParams = this.getNewVerifyGraphicParams()
        const code = this.newVCode
        if (this.$common.isNullOrEmpty(code)) {
          this.$common.showToast('请输入正确的验证码')
          return false
        }

        const postData = {
          MallID: this.$store.getters.mid,
          Mobile: int_mobile,
          VCode: code,
          SMSType: 7,
          Scene: 3,
          ...extraParams,
        }
        const res = await this.$axios({ url: `api/user/user/CheckChangeMobileForCheckCode`, data: postData })
        if (res.m === 1) {
          if (res.d.IsMobileHas) {
            //如果手机号已存在，请更换其他手机号码
            this.$common.showToast('该手机号已存在，请更换其他手机号码。')
          } else {
            //如果手机号不存在，继续注册
            if (res.d.IsCodeSuccess) {
              this.$common.showToast('更换手机号成功')
              this.$common.setCookie('_mobile', int_mobile || '')
              this.$common.goRoutePage({ url: this.callbackUrl })
              this.$store.commit('user/setMobile', int_mobile || '')
            } else {
              this.$common.showToast('请输入正确的手机验证码')
              return false
            }
          }
        } else {
          this.$common.showToast(res?.e ? res.e : '修改失败请重试')
          return false
        }
      },
      //选择国际区号
      async getInternationalMobileCode() {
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
      //显示带国际区号的手机号:+244 18900000000
      showInternationalMobile: function (mobile) {
        const arrMobile = mobile.split('-')
        let strMobile = ''
        if (arrMobile.length > 1) {
          strMobile = '+'
          arrMobile.forEach(function (item) {
            strMobile += item + ' '
          })
        } else if (arrMobile.length === 1) {
          strMobile = '+86 ' + mobile
        }
        return strMobile.trim()
      },
      //获取显示带国际区号的手机号:+244 18900000000——》244-18900000000
      getShowInternationalMobile: function (mobile) {
        const arrMobile = mobile.replace('+', '').split(' ')
        let strMobile = ''
        if (arrMobile.length > 1) {
          for (var i = 0; i < arrMobile.length; i++) {
            if (arrMobile[i] == '86') {
              continue
            }
            strMobile += arrMobile[i] + '-'
          }
          strMobile = strMobile.substring(0, strMobile.lastIndexOf('-'))
        } else if (arrMobile.length == 1) {
          strMobile = mobile
        }
        return strMobile.trim()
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
<style lang="scss">
  .changemobile {
    .top {
      width: 100%;
      height: 8rpx;
      background: rgba(102, 102, 102, 0.1);
      position: relative;
      .line {
        position: absolute;
        top: 0;
        left: 0;
        width: 50%;
        height: 8rpx;
        background: $theme-color;
        &.secstep {
          width: 100%;
        }
      }
    }
    .step {
      margin-top: 20rpx;
      &.step1 {
        .item {
          &:first-child {
            border-bottom: none;
          }
        }
      }
      .item {
        padding: 40rpx 0 20rpx;
        margin: 0 50rpx;
        border-bottom: 1rpx solid $bg-gray-color;
        position: relative;
        .title {
          display: block;
          font-size: $h4-font-size;
          color: $gray-300;
          margin-bottom: 20rpx;
        }

        .oldtel {
          font-size: $h2-font-size;
          color: $gray-400;
          line-height: 36rpx;
        }
        input {
          font-size: $h2-font-size;
          color: $gray-400;
          line-height: 40rpx;
          padding-top: 0;
        }

        .imgcode {
          display: block;
          position: absolute;
          z-index: 2;
          width: 180rpx;
          height: 64rpx;
          right: 0;
          bottom: 15rpx;
          image {
            width: 146rpx;
            height: 64rpx;
          }
          .refresh {
            width: 34rpx;
            height: 64rpx;
            line-height: 64rpx;
            float: right;
            color: #ccc;
          }
        }

        .notecode {
          position: absolute;
          z-index: 2;
          right: 0;
          bottom: 30rpx;
          .codebtn {
            font-size: 36rpx;
            color: $gray-500;
            line-height: 36rpx;
            &.getnote {
              color: $theme-color;
            }
            &.hover {
              color: $theme-color;
            }
          }
          .countDown {
            width: 180rpx;
            text-align: center;
            font-size: $h2-font-size;
            color: $gray-500;
            line-height: 36rpx;
          }
        }
        .delname {
          display: block;
          position: absolute;
          z-index: 2;
          width: 40rpx;
          height: 40rpx;
          right: 0;
          bottom: 20rpx;

          &::before {
            content: '';
            display: block;
            position: absolute;
            left: 40%;
            top: 2%;
            width: 1rpx;
            height: 36rpx;
            background: #434243;
            transform: rotate(45deg);
          }
          &::after {
            content: '';
            display: block;
            position: absolute;
            top: 40%;
            width: 36rpx;
            height: 1rpx;
            background: #434243;
            transform: rotate(45deg);
          }
        }
        .telCode {
          height: 50rpx;
          position: absolute;
          bottom: 20rpx;
          left: 0;
          color: $gray-500;
          padding-right: 20rpx;
        }
        &.item-oldtel {
          .oldtel {
            padding-left: 80rpx;
          }
          .telCode {
            bottom: 14rpx;
          }
        }
        &.item-newtel {
          input {
            padding-left: 110rpx;
          }
        }
      }
      .tips {
        font-size: 24rpx;
        color: #999;
        margin: 20rpx 50rpx 0;
      }
    }
  }
  .flm-footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    bottom: 0;
    left: 0;
    padding: 18rpx 32rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    background: $white;
    .acct-btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 44rpx;
      color: $white;
      font-family: PingFangSC-Regular;
      background: $btn-bg;
      &.disabled {
        background: $gray-100;
        color: #fff;
      }
    }
  }
</style>
