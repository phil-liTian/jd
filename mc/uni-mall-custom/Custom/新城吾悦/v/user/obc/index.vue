<template>
  <view>
    <mc-head :title="title"></mc-head>
    <!--成为会员-->
    <view class="wrap padb60 pagebottom190" :style="wrapStyle" v-if="page === 'form'">
      <mcUserforms @plateKeyboardShow="onPlateKeyboardShow" :scrollTop="scrollTop" :openCardList="cardFieldsList" ref="userforms"></mcUserforms>
      <view class="fixb_btn">
        <button class="btn2" @tap="submitBtn">{{ btnName }}</button>
      </view>
    </view>

    <view class="wrap padb60" :style="wrapStyle" v-if="page === 'list'">
      <view class="carditems">
        <view v-for="(item, index) in thirdCardList" :key="index" class="item" :class="selCardNo === item.CardNO ? 'cur' : ''" :data-cardno="item.CardNO" :data-index="index" @click="bindChooseCard">
          <view class="cinner">
            <view class="cardtype">{{ item.CardTitle }}</view>
            <view class="inner">
              <image class="img" :src="item.CardPhoto"></image>
              <view class="uiconfont uicon-duihao"></view>
            </view>
            <view class="cardno">{{ item.CardNO }}</view>
          </view>
        </view>
      </view>
      <view class="fixb_btn">
        <button class="btn2" @tap="submitBtn">{{ btnName }}</button>
      </view>
    </view>
  </view>
</template>
<script>
  /**
   * 开绑卡流程：isCardFlow 先查CRM类型、线下卡，来判断绑卡1或开卡2
   * 判断crm类型
   *  a. 第三方crm类型，查下线卡
   *   a1.有线下卡，走绑卡，先判断后台是否开启绑卡 Flow 1
   *   a2.无线下卡，走开卡，先判断后台是否开启开卡 Flow 2
   *  b. 普通crm，走开卡流程 Flow 2
   *   b1.无开卡字段
   *    b11. 无密码，直接提交成功
   *    b12. 有密码，去设置密码
   *   b2.有开卡字段,填写完，重复b11,b12流程
   */
  import { mapState, mapGetters } from 'vuex'
  import mcUserforms from '../components/mc-userforms/mc-userforms'
  export default {
    data() {
      return {
        isBindCard: false,
        isOpenCard: false,
        thirdCardList: [],
        oVList: [],
        cardFieldsList: [],
        hasPwd: false,
        page: '',
        selCardNo: '',
        List: [],
        cardSelectedIndex: 0,
        // 默认不跳过成功页
        skipSuccessPage: false,
        scrollTop: 0,
        isCardFlow: 1, // 1 第三方CRM  2 开卡字段
        isNewUser: true, //true 默认新用户  false 线下用户
        skipPage: false,
      }
    },

    components: { mcUserforms },
    computed: {
      ...mapState({
        isOpenXunLianCard: (state) => state['c-userCard'].isOpenXunLianCard,
        outStringConfig: (state) => state['c-userCard'].outStringConfig,
      }),
      ...mapGetters(['mobile', 'mid']),
      btnName() {
        return this.hasPwd ? '下一步' : '提交'
      },
    },
    async onLoad() {
      uni.showLoading({
        title: '加载中',
      })
      // 如果没有开过讯联卡先去开讯联卡
      if (!this.isOpenXunLianCard) {
        const that = this
        // 从store里匹配当前商场配置
        let currMallConfig = this.outStringConfig.find((item) => {
          return parseInt(item.mid) === that.mid
        })
        // 匹配不到再请求接口
        if (!currMallConfig) {
          const outStringConfig = await this.$store.dispatch('c-userCard/setOutStringConfig')
          currMallConfig = outStringConfig.find((item) => {
            return parseInt(item.mid) === that.mid
          })
        }
        const out_string = currMallConfig?.out_string
        my.addCardAuth({
          url: `https://memberprod.alipay.com/account/openform/activecard.htm?app_id=2015121600989527&template_id=20190730000000001774605000300925&__webview_options__=canPullDown%3dNO%26transparentTitle%3dauto&out_string=${out_string}&isv_app_id=2017041906824519&callback=https%3A%2F%2Fcard.ipay.so%2Falipay%2Fauth`,
          success: (res) => {
            my.request({
              url: res.callbackUrl,
              data: {},
              timeout: 0,
              dataType: '',
              success: (result) => {
                // 无效
              },
              fail: (e) => {},
              complete: async (e) => {
                that.$store.dispatch('c-userCard/setIsOpenXunLianCard', true)
                // 开完讯联卡再去开猫酷卡
                that.openCardProcess()
              },
            })
          },
          fail: (res) => {},
        })
      } else {
        // 直接去开猫酷卡
        this.openCardProcess()
      }
    },
    onShow() {
      // 借助异步,第一次onshow取不到skipPage值, 回退时能拿到
      if (this.skipPage) {
        uni.navigateBack()
      }
    },
    onPageScroll(e) {
      this.scrollTop = e.scrollTop
    },
    methods: {
      // 猫酷开卡流程
      async openCardProcess() {
        // 重定向url优先级,参数/上一页/为空时去首页
        const $route = getCurrentPages()[getCurrentPages().length - 2]
        this.redirectUrl = this.$Route.query.redirectUrl || $route?.$page?.fullPath || this.$store.getters.homePageUrl
        this.skipSuccessPage = this.$Route.query.skipSuccessPage === '1'
        this.$store.commit('base/setRegBussinessSrc', this.redirectUrl)

        // 查用户数据
        const res = await this.$axios({
          url: 'a/liteapp/api/user/CheckUserByMobileForOBCV2',
          data: {
            MallID: this.mid,
            Mobile: this.mobile,
          },
        })
        //没有手机号的时候需要绑定手机号
        if (res?.m == 327) {
          this.$common.goRoutePage({ url: `/v/user/bindmobile?_type=obc?redirectUrl=${encodeURIComponent(this.redirectUrl)}`, routeType: 'replace' })
          return false
        }
        // 已是本商场会员，回来源页
        if (res.d.IsMallCard) {
          this.$common.showToast('会员开通成功')
          setTimeout(() => {
            this.$common.goRoutePage({ url: this.redirectUrl, routeType: 'replaceAll' })
          }, 2000)
          return false
        }
        // #ifdef MP-ALIPAY
        // 支付宝平台多一种开卡交互
        const { IsSelected } = await this.$store.dispatch('user/getAliConfig')
        if (IsSelected) {
          this.$common.goRoutePage({ url: '/v/index/identity', query: { redirectUrl: this.redirectUrl }, routeType: 'replace' })
        }
        // #endif

        // 第三方CRM 绑卡、选卡流程(获取配置、卡列表)
        await this.getMallCardSetting()
        if (this.isCardFlow === 1) {
          return
        }

        uni.hideLoading()
        // 普通开卡流程
        if (this.cardFieldsList.length) {
          this.page = 'form'
        } else {
          // 标记回退时主动跳过
          this.skipPage = true
          // 后台没配开卡字段，直接下一步流程
          this.submitBtn()
        }
      },
      // 获取配置
      getMallCardSetting() {
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/user/mallcardsetting/GetForOpenCard',
            data: {
              MallID: this.mid,
              BindSearchType: 1,
            },
          })
          let toNext = true
          if (res.m === 1) {
            const { IsThirdCRM, IsOpenCard, IsBindCard, HaveAppPassword, RequiredFieldsList } = res.d
            this.isOpenCard = IsOpenCard
            this.isBindCard = IsBindCard
            this.hasPwd = HaveAppPassword
            this.cardFieldsList = RequiredFieldsList
            // 第三方CRM
            if (IsThirdCRM) {
              // 获取线下卡列表
              const card_tonext = await this.getCardList()
              if (!card_tonext) {
                toNext = false
              }
              // 新用户，开卡按钮未开启
              if (this.isNewUser) {
                if (!IsOpenCard) {
                  this.$common.showToast('会员卡开卡按钮未打开')
                  toNext = false
                } else {
                  this.isCardFlow = 2
                }
              }
            } else {
              this.isCardFlow = 2
            }
          }
          // 配置、接口问题
          if (!toNext) {
            setTimeout(function () {
              uni.navigateBack()
            }, 2000)
          }
          uni.hideLoading()
          resolve()
        })
      },
      /*
       * 获取线下卡列表，空为新用户，走普通开卡流程
       * flag为开关判断，向上标记是否终止流程, false终止
       * isNewUser 有线下卡为老用户false
       */

      async getCardList() {
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/user/MallCard/GetThirdList',
            data: {
              MallID: this.mid,
              Mobile: this.mobile,
              BindSearchType: 1,
            },
          })
          // 默认没有线下卡，走新用户
          let toNext = true
          if (res.m === 1) {
            const T = res.d?.ThirdCardList
            // 存在线下卡
            if (T?.length) {
              this.isNewUser = false
              if (!this.isBindCard) {
                // 线下有卡（老用户走绑卡)，没开启绑卡开关
                this.$common.showToast('会员卡绑卡按钮未打开')
                toNext = false
              } else {
                this.thirdCardList = T
                this.oVList = res.d.OVList
                // 显示绑卡页
                this.actList()
              }
            }
          }
          resolve(toNext)
        })
      },
      onPlateKeyboardShow(e) {
        uni.pageScrollTo({
          duration: 0,
          scrollTop: e.scrollTop,
        })
      },
      actList() {
        this.page = 'list'
        const cardList = this.thirdCardList
        const List = (this.List = JSON.parse(this.oVList))
        var thirdList = []
        for (const card of cardList) {
          card.CardPhoto = this.$common.formatImgUrl(card.CardPhoto, 750, 0, 3)
          thirdList.push(card)
        }
        this.selCardNo = List[0].CardNo
        this.refID = List[0].RefID
        this.thirdCardList = thirdList
      },
      submitBtn: function () {
        let settings = ''
        let cardList = {}
        let refID = ''
        if (this.page === 'form') {
          // 普通开卡
          settings = this.$refs.userforms.submit()
          // 表单验证拦截
          if (!settings) return
        } else if (this.page === 'list') {
          // 选卡
          cardList = this.List[this.cardSelectedIndex]
          settings = JSON.stringify(cardList)
          refID = cardList.RefID
        }
        if (this.hasPwd) {
          this.$common.setCookie(`${this.$store.getters.mid}_mcSetting`, settings)
          this.$common.goRoutePage({ url: '/v/user/obc/password', query: { redirectUrl: this.redirectUrl, refID, skipSuccessPage: this.skipSuccessPage } })
        } else {
          this.$store.dispatch('user/openCard', { mobileV: this.mobile, redirectUrl: this.redirectUrl, settings, refID, skipSuccessPage: this.skipSuccessPage })
        }
      },
      //选择卡
      bindChooseCard: function (e) {
        this.cardSelectedIndex = e.currentTarget.dataset.index
        this.selCardNo = e.currentTarget.dataset.cardno
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .fixb_btn {
    background: #fff;
  }
  // 卡列表
  .carditems {
    padding: 32rpx $padlr_normal 0;
    .item {
      position: relative;
      margin-bottom: 32rpx;
      box-shadow: 0 4rpx 64rpx 0 rgba(0, 0, 0, 0.08);
      border-radius: 16rpx;

      .inner {
        position: relative;
        margin: 32rpx 0 16rpx;
      }
      .img {
        width: 432rpx;
        height: 256rpx;
        border-radius: 16rpx;
      }
      .uicon-duihao {
        display: none;
        position: absolute;
        right: 54rpx;
        top: 50%;
        transform: translate(0, -50%);
        &::before {
          font-size: 48rpx;
          color: $theme-color;
        }
      }
      .cardtype {
        font-size: 36rpx;
        color: #444;
      }
      .cardno {
        width: 432rpx;
        text-align: center;
        font-size: 24rpx;
        color: #666;
      }
      .cinner {
        position: relative;
        z-index: 1;
        background: $white;
        padding: 32rpx;
        border-radius: 16rpx;
      }
      &.cur {
        box-shadow: none;
        border-radius: 12rpx;
        &::after {
          content: '';
          position: absolute;
          top: -4rpx;
          left: -4rpx;
          right: -4rpx;
          bottom: -4rpx;
          background: $btn-bg;
          border-radius: 16rpx;
          z-index: 0;
        }
        .uicon-duihao {
          display: block;
        }
      }
    }
  }
</style>
