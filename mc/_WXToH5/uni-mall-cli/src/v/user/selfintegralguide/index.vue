<template>
  <view class="_page">
    <mc-head :title="pageTitle"></mc-head>
    <view class="wrap pb" :style="wrapStyle" v-if="ocrType == '1'">
      <view class="og_main">
        <mc-ocr-guide></mc-ocr-guide>
      </view>
    </view>
    <view class="wrap pb" :style="wrapStyle" v-else-if="ocrType == '2'">
      <view v-if="pageData != ''" class="integral-rule">
        <mc-richtext class="xheditorReset" :text="pageData"></mc-richtext>
      </view>
    </view>
    <view class="wrap" :style="wrapStyle" v-else>
      <view v-if="loading"></view>
      <view v-else-if="pageData" class="integral-rule">
        <mc-richtext class="xheditorReset" :text="pageData"></mc-richtext>
      </view>
      <view v-else class="integral-rule">
        <view class="integral-rule-item">
          <view class="title">扫码{{ jifen }}指南</view>
          <view class="content">请将收银小票保持平整，点击本商场微信公众号的【扫码{{ jifen }}】按钮，打开扫一扫扫描收银小票，扫描成功即可完成自助{{ jifen }}。</view>
        </view>
        <view class="integral-rule-item">
          <view class="title">拍照{{ jifen }}指南</view>
          <view class="content">
            请将收银小票保持平整，点击本商场微信公众号或商场手机APP的的【拍照{{ jifen }}】按钮，将小票拍摄完整清晰并上传，即可完成拍照{{ jifen }}。您在拍照的时候，至少要拍完整如下红框内的内容，否则将无法{{ jifen }}
          </view>
        </view>
        <view class="integral-rule-item">
          <image src="https://i1.mallcoo.cn/mc/64794fd5-e44f-4a51-8520-56ffb591c091_500x1_3_0_0.png" style="width: 100%" mode="widthFix"></image>
        </view>
        <view class="integral-rule-item">
          <view class="title">不能正常{{ jifen }}？</view>
          <view class="content">
            <view>1.使用扫码{{ jifen }}功能时，请将收银小票二维码部分保持平整，并将小票二维码放置在扫码框内。</view>
            <view>2.使用拍照{{ jifen }}功能时，请将收银小票保持平整，拍摄时保证小票拍摄完整，消费金额等消费信息清晰可见。</view>
            <view>3.点击本页的【拍照{{ jifen }}】按钮，页面无反应？</view>
            <view>Tips：用微信客户端首页的扫一扫扫描二维码进入自助{{ jifen }}，或者将微信更新至6.2版本以上。</view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import mcOcrGuide from '../components/mc-ocr-guide/mc-ocr-guide.vue'
  import mcRichtext from '@/components/mc-richtext/mc-richtext'
  export default {
    data() {
      return {
        pageData: '',
        jifen: '积分',
        loading: true,
        pageLoading: true,
        pageTitle: '',
        ocrType: '',
      }
    },
    components: {
      mcOcrGuide,
      mcRichtext,
    },
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      this.ocrType = options.ocr
      this.pageTitle = options.ocr == '2' ? '积分规则' : '自助' + this.jifen + '指南'
      this.$common.setNavigationBarTitle({
        title: this.pageTitle,
      })
      if (!options.ocr) {
        this.getdata()
      } else if (options.ocr == '2') {
        this.getBonusRules()
      }
    },
    methods: {
      async getBonusRules() {
        let self = this
        self.pageLoading = true
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/GetBonusRuleContent',
          data: {
            mallId: self.$store.getters.mid,
          },
        })
        if (res.d?.data) {
          self.pageData = res.d.data
        }
        self.pageLoading = false
      },
      async getdata() {
        this.loading = true
        const self = this
        const res = await self.$axios({
          url: 'api/user/User/GetSelfIntegralGuide',
          data: {
            MallID: self.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          var pageData = ''

          if (res.m == 1) {
            pageData = res.d.BonusGuide == null ? '' : res.d.BonusGuide
          } else {
            pageData = res.e
          }

          self.pageData = pageData
        }
        this.loading = false
        self.pageLoading = false
      },
    },
  }
</script>

<style>
  ._page {
    background: #f4f4f4;
    min-height: 100vh;
  }

  .integral-rule {
    padding: 32rpx;
  }

  .integral-rule-item {
    margin-bottom: 32rpx;
  }

  .integral-rule .title {
    font-size: 32rpx;
    color: #444;
    font-weight: bold;
  }

  .integral-rule .content {
    font-size: 28rpx;
    color: #666;
    margin-top: 20rpx;
    line-height: 1.44;
  }

  .og_main {
    width: 686rpx;
    border-radius: 28rpx;
    margin: 20rpx auto;
    overflow: hidden;
  }
  .pb {
    padding-bottom: calc(20rpx + var(--safe-bottom));
  }
</style>
