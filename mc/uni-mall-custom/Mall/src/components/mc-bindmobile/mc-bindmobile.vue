<template>
  <view>
    <!-- 遮罩层 -->
    <view :class="'mask ' + (bottom == 0 ? '' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove"></view>
    <!-- 内容部分 -->
    <view class="poppay_panel" :style="'bottom: ' + bottom" @touchmove.stop.prevent="preventTouchMove">
      <view class="inner">
        <!-- 标题 -->
        <view class="tit font16">
          绑定手机号
          <text class="closebtn" @click="close">×</text>
        </view>
        <!-- 标题描述 -->
        <view class="text">{{ content }}</view>
        <!-- 按钮 -->
        <view>
          <!-- #ifdef MP-WEIXIN -->
          <button class="btn1" open-type="getPhoneNumber" @getphonenumber="getPhoneNumber">微信快捷绑定</button>
          <!-- #endif -->
          <!-- #ifdef MP-ALIPAY -->
          <button class="btn1" open-type="getAuthorize" @GetAuthorize="getAuthorize" scope="phoneNumber">支付宝快捷绑定</button>
          <!-- #endif -->
          <button class="btn2" @click="mc_bm_bindMobile">使用手机验证码绑定</button>
        </view>
      </view>
    </view>

    <!-- 手机号被占用遮罩层 -->
    <view :class="'mask ' + (!status ? 'none' : '')" @click="close2"></view>
    <!-- 手机号被占用内容部分 -->
    <view :class="'content ' + (!status ? 'c-none' : '')">
      <view class="c-title">
        <view class="font32">提示</view>
      </view>
      <!-- 文字提示 -->
      <view class="c-text"
        >此手机号已被 <text class="c-text2">{{ showData.nickName }}</text> 绑定</view
      >
      <!-- 按钮 -->
      <view class="c-btn">
        <view class="btn btn1" @click="mc_bm_bindMobile2">绑定其他手机号</view>
        <view class="btn btn2" v-if="showData.showType == 2" @click="mergecount"
          >将当前账号合并至 <text class="c-text2">{{ showData.nickName }}</text> 账号</view
        >
      </view>
      <view class="c-text3" v-if="showData.showType == 2">当前账号的商场{{ ext.jifen }}、优惠券都将合并</view>
      <view class="close" @click="close2">×</view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    props: {
      // 是否显示弹窗
      isShow: {
        type: Boolean,
        default: false,
      },
      // 手机号被占用内容数据对象
      showDataContent: {
        type: Object,
        default: () => {},
      },
    },
    data() {
      return {
        // 实际上真正控制是否显示弹窗的字段
        bottom: '-100%',
        // 标题描述文案
        content: '当前操作需要提供您的手机号',
        // 微信授权登录临时code
        code: null,
        disabled: '',
        mobile: '',

        // 手机号被占用相关
        showData: {
          nickName: '',
          showType: 0,
        },
        status: false,
      }
    },
    computed: {
      ...mapGetters(['ext', 'appId', 'mid', 'domain']),
    },
    watch: {
      isShow: {
        handler(val) {
          this.bottom = val ? 0 : '-100%'
        },
        immediate: true,
      },
      showDataContent: {
        handler(val) {
          if (!val || !Object.keys(val).length) return
          this.showData = val.showData
          this.status = val.status
        },
        immediate: true,
        deep: true,
      },
    },
    mounted() {
      // #ifdef MP-WEIXIN
      this.gm_getPhoneCode()
      // #endif
    },
    methods: {
      // 获取微信手机号的code
      gm_getPhoneCode() {
        uni.login({
          provider: 'weixin',
          success: (res) => {
            this.code = res.code
          },
          fail: (err) => {
            console.error(err)
          },
        })
      },

      // 微信快捷绑定
      getPhoneNumber(e) {
        var self = this
        self.disabled = 'disabled'

        if (e.detail.errMsg.indexOf('ok') > 0) {
          var paramD = {
            Code: self.code,
            AppID: self.appId,
            EncryptedData: e.detail.encryptedData,
            Iv: e.detail.iv,
          }

          if (paramD) {
            var strParamD = JSON.stringify(paramD)

            if (strParamD.length > 2) {
              self.bindMobile(paramD)
            } else {
              self.disabled = false
            }
          }
        }
      },

      // 微信快捷绑定执行逻辑
      async bindMobile(param = {}) {
        var self = this
        const [err, res] = await self
          .$axios({
            url: 'a/liteapp/api/identitys/CheckAndBindMobile',
            data: {
              Mobile: '',
              MallID: self.mid,
              //平台类型
              SMSType: 5,
              //短信验证码类型
              VCode: '',
              OauthID: self.$store.getters.miniOpenId,
              Keyword: '',
              //self.data.graphicVcodeKeyword,
              Scene: 1,
              GraphicType: 2,
              GraphicVCode: '',
              AppID: param.AppID || '',
              Code: param.Code,
              InternationalMobileCode: '',
              EncryptedData: param.EncryptedData || '',
              Iv: param.Iv || '',
            },
          })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (res) {
          self.gm_getPhoneCode()

          if (res.d.IsBindSucess) {
            self.disabled = false

            if (!self.mobile) {
              self.mobile = res.d.Mobile
            }

            self.$common.setCookie('_mobile', self.mobile || '')
            self.close()
            self.$emit('closepal') //绑定成功刷新页面

            return false
          }
        }
        if (err) {
          // self.getPhoneCode()
          self.gm_getPhoneCode()
          self.disabled = false

          if (!self.mobile) {
            self.mobile = err.d.Mobile
          }

          self.$common.setCookie('_mobile', self.mobile || '')
          self.close()

          if (err.m == 326) {
            //手机号已绑定用户，合并积分
            //ui_ctrl.mcDialog('该手机号已存在绑定的会员卡，合并现有积分到该卡？', '确定', function () { user.merge(); }, '取消')
            self.status = true
            self.showData = {
              showType: 2,
              nickName: err.d.NickName,
              mobile: self.mobile,
            }

            return
          } else if (err.m == 322) {
            //手机号已绑定微信，更换手机号
            self.status = true
            self.showData = {
              showType: 1,
              nickName: err.d.NickName,
              mobile: self.mobile,
            }
            return false
          }

          self.close()

          if (err.d.IsBindSucess) {
            self.$common.setCookie('_mobile', self.mobile || '')
            return false
          }
          self.$common.showToast(err.e)
        }
      },

      // 支付宝快捷绑定
      getAuthorize() {},

      // 使用手机验证码绑定
      mc_bm_bindMobile() {
        const self = this
        self.close()
        var pageUrl = encodeURIComponent(this.$Route.fullPath)
        var url = '/v/user/bindmobile?gmishidden=true&isCouponBindMobile=true&redirectUrl=' + pageUrl
        self.$common.goRoutePage({
          url,
        })
        return false
      },

      // 关闭弹窗
      close() {
        this.$emit('update:isShow', false)
      },

      // 绑定其他手机号
      mc_bm_bindMobile2() {
        this.close2()
        this.$emit('update:isShow', true)
      },

      // 合并账号
      async mergecount() {
        var self = this
        const res = await self.$axios({
          url: 'a/liteapp/api/identitys/MergeWX',
          data: {
            UserID: self.$store.getters.uid,
            Mobile: self.showData.mobile,
            MallID: self.mid,
            WeChatOpenID: self.$store.getters.wxOpenId,
            WeChatMiniProgramOpenID: self.$store.getters.miniOpenId,
            SNSType: this.$store.state.base.snsType,
          },
        })
        //将用户登录信息保存在token中
        self.$common.setCookie(self.$siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        self.$common.setCookie(self.$siteCommon.Cookie_UidName, res.d.UID)
        self.$common.setCookie('_mobile', res.d.Mobile || '')
        self.close2()
      },

      // 关闭手机号被占用弹窗
      close2() {
        this.status = false
        this.$emit('closepal')
      },
    },
  }
</script>

<style lang="scss" scoped>
  .mask {
    display: block;
    position: fixed;
    left: 0;
    top: 0;
    background: rgba(0, 0, 0, 0.5);
    width: 100%;
    height: 100%;
    z-index: 2002;
  }
  .dis_none {
    display: none;
  }
  .poppay_panel {
    width: 100%;
    position: fixed;
    left: 0;
    bottom: 0;
    background: #fff;
    z-index: 2003;
    border-radius: 24rpx 24rpx 0 0;
    padding: 31rpx 35rpx;
    padding-bottom: calc(31rpx + var(--safe-bottom));
    transition: bottom 0.5s;
  }
  .tit {
    text-align: center;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #444444;
    letter-spacing: 0;
    text-align: center;
    line-height: 32rpx;
  }
  .closebtn {
    color: #999;
    font-size: 32rpx;
    position: absolute;
    top: -10rpx;
    right: 0;
    line-height: 32rpx;
    padding: 32rpx;
  }
  .text {
    font-family: PingFangSC-Regular;
    font-size: 28rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 40rpx;
    padding: 31rpx 0;
  }
  .btn1 {
    background: #45bb44;
    border-radius: 48rpx;
    width: 686rpx;
    height: 96rpx;
    line-height: 96rpx;
    color: #fff;
    font-family: PingFangSC-Medium;
    font-size: 32rpx;
    text-align: center;
    margin-bottom: 32rpx;
  }
  .btn2 {
    background: #ffffff;
    border: 2rpx solid #e6e6e6;
    border-radius: 48rpx;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #999999;
    text-align: center;
    width: 686rpx;
    height: 96rpx;
    line-height: 96rpx;
  }

  /* components/mc-bind-phone/mc-bind-phone.wxss */
  .mask {
    display: block;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.5);
    position: fixed;
    left: 0;
    top: 0;
    z-index: 99;
  }
  .content {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    padding: 0 31rpx;
    border-radius: 20rpx 20rpx 0 0;
    background: #fff;
    z-index: 100;
    font-family: 'PingFangSC-Regular';
    transition: bottom 0.4s ease-in-out;
  }
  .c-title {
    padding: 31rpx 0;
    text-align: center;
  }
  .font32 {
    font-size: 32rpx;
    color: #444;
  }
  .c-text {
    color: #999;
    font-size: 28rpx;
    line-height: 40rpx;
    margin: 31rpx 0;
  }
  .c-btn .btn {
    display: block;
    text-align: center;
    border-radius: 48rpx;
    height: 96rpx;
    line-height: 96rpx;
    font-size: 32rpx;
    margin-bottom: 31rpx;
  }
  .c-btn .btn1 {
    background: $btn-bg;
    color: #fff;
  }
  .c-btn .btn2 {
    color: #999;
    border: 2rpx solid #e6e6e6;
    margin-bottom: 16rpx;
  }
  .close {
    font-size: 48rpx;
    color: #999;
    position: absolute;
    top: 15rpx;
    right: 31rpx;
  }
  .none {
    display: none;
  }
  .c-none {
    bottom: -999px;
  }
  .c-text2 {
    color: #fecd56;
  }
  .c-text3 {
    color: #999;
    font-size: 24rpx;
    text-align: center;
    margin-bottom: 42rpx;
  }
</style>
