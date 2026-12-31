<template>
  <view>
    <mc-head title="修改会员资料"></mc-head>
    <!--成为会员-->
    <view class="wrap padb60 pagebottom190" :style="wrapStyle" v-if="bindCardFieldsList.length > 0">
      <!-- 开卡字段页step-2 -->
      <view v-if="!!memberCardData.CompleteMaterialDesc" class="topinfo">{{ memberCardData.CompleteMaterialDesc }}</view>
      <mcUserforms @plateKeyboardShow="onPlateKeyboardShow" :scrollTop="scrollTop" :openCardList="bindCardFieldsList" ref="userforms"></mcUserforms>
      <view class="fixb_btn">
        <button :class="'btn2 ' + disabled" :disabled="disabled" @click="submitBtn">{{ btnName }}</button>
        <!--灰掉加disabled-->
      </view>
    </view>
    <view class="datanone" :style="'height:' + windowHeight + 'px;'" v-if="bindCardFieldsList.length < 1">
      <view class="inner">
        <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
        <view class="state font16">哎呀当前没有资料需要完善哦...</view>
      </view>
    </view>
  </view>
</template>
<script>
  import mcUserforms from '../components/mc-userforms/mc-userforms'
  export default {
    data() {
      return {
        mobile: '',
        mallCardID: '',
        haveBindCardFieldsList: false,
        bindCardFieldsList: {},
        isShowPWD: false,
        btnName: '提交',
        btnDisabled: false,
        settings: '',
        isDisabled: true,
        disabled: false,
        scrollTop: 0, //车牌号抬高
        memberCardData: {},
      }
    },
    components: { mcUserforms },
    onLoad() {
      this.options = this.$Route.query
      uni.showLoading({
        title: '加载中',
      })
      this.checkUserByMobile()
    },
    onPageScroll(e) {
      this.scrollTop = e.scrollTop
    },
    methods: {
      onPlateKeyboardShow(e) {
        uni.pageScrollTo({
          duration: 0,
          scrollTop: e.scrollTop,
        })
      },
      //获取修改资料字段
      checkUserByMobile() {
        const mobile = !this.$common.isNullOrEmpty(this.$store.getters.mobile) ? this.$store.getters.mobile : ''
        this.mobile = mobile
        this.bindCardFieldsListFun()
        this.btnDisabled = true
      },
      //展示开卡字段
      async bindCardFieldsListFun() {
        const res = await this.$axios({
          url: 'api/user/mallcardsetting/GetForMemberCard',
          data: {
            MallID: this.$store.getters.mid,
            SNSType: this.$store.state.base.snsType, //应用平台类型（微信、支付宝、Web、Android、IOS）3 微信 6 支付宝 其他0
          },
        })
        if (res.m === 1) {
          const openCardList = res.d.RequiredFieldsList
          this.mallCardID = res.d.MallCardID
          const hasPwd = res.d.HaveAppPassword
          this.bindCardFieldsList = openCardList
          this.isShowPWD = hasPwd
          this.btnName = '提交'
          this.memberCardData = res.d
          uni.hideLoading()
        }
      },
      submitBtn() {
        const settings = this.$refs.userforms.submit()
        if (!settings) return
        this.disabled = 'disabled'
        if (!this.$common.isNullOrEmpty(settings) && !settings) {
          return false
        }
        const postData = {
          MallID: this.$store.getters.mid,
          MallCardID: this.mallCardID,
          mcSetting: settings,
          OauthID: '',
          DataSource: 3,
        }
        this.submits(postData)
      },
      async submits(postData) {
        uni.showLoading({
          title: '资料提交中',
        })
        const res = await this.$axios({
          url: `api/user/user/PostUser`,
          data: postData,
        })
        if (res.m === 1) {
          uni.hideLoading()
          this.$common.showToast('资料修改成功')
          setTimeout(() => {
            this.$common.goBack()
          }, 1000)
        } else {
          this.$common.showToast(res.e)
          this.disabled = false
        }
      },
    },
  }
</script>

<style lang="scss">
  page {
    background-color: $bg-gray-color;
  }
</style>
<style lang="scss" scoped>
  .topinfo {
    font-size: 28rpx;
    word-break: break-all;
    padding: 16rpx 32rpx;
    background-color: #fff;
  }
</style>
