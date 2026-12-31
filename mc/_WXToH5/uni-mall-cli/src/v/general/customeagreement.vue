
<template>
  <view>
    <mc-head :title="title" :showHome="false"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="richtext-con">
        <mc-richtext v-if="content" class="xheditorReset" :text="content"></mc-richtext>
      </view>
    </view>
  </view>
</template>
<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        id: '',
        type: '',
        title: '',
        content: '',
        config: {
          // Title: 协议标题
          // ID: 协议ID
          // Type:  1:商场协议；2:集团协议
          // AgreementShowType: 协议显示模式（0:标准，1:自定义，2:自定义2.0）
        },
      }
    },

    computed: {
      ...mapGetters(['mid']),
    },

    onLoad() {
      const { agreementType, config, id } = this.$Route.query
      this.type = agreementType || 'agre'
      this.id = id || ''
      this.config = config ? JSON.parse(this.$common.deepDecodeURIComponent2(config) || {}) : {}
      this.getAgreement()
    },

    methods: {
      getFormatAgreement(d, type) {
        let agreementName = '用户协议'
        let agreementContent = ''

        const { IsOpenUserAgreement, UserAgreement, CustomUserAgreementList } = d

        if (IsOpenUserAgreement) {
          if (UserAgreement) {
            const { AgreementName, AgreementContent, PrivacyAgreementName, PrivacyAgreementContent, AgreementShowType } = UserAgreement
            if (AgreementShowType === 0) {
              if (!this.$common.isNullOrEmpty(AgreementName) && type === 'agre') {
                agreementName = AgreementName
                agreementContent = AgreementContent
              }
              if (!this.$common.isNullOrEmpty(PrivacyAgreementName) && type === 'private') {
                agreementName = PrivacyAgreementName
                agreementContent = PrivacyAgreementContent
              }
            } else if (AgreementShowType === 2) {
              if (CustomUserAgreementList?.length) {
                const agreementItem = CustomUserAgreementList.find((item) => item.ID == this.id)
                if (agreementItem) {
                  agreementName = agreementItem.AgreementName
                  agreementContent = agreementItem.AgreementContent
                }
              }
            }
          }

          return {
            agreementName,
            agreementContent,
          }
        }
      },
      async getAgreement() {
        let url = ''
        let postData = {
          MallID: this.mid,
        }
        switch (this.type) {
          case 'payviporder': // 团购协议
            url = `${process.env.VUE_APP_API_VIP}/order/GetAgreement?_type=3`
            break
          case 'agre': // 用户协议
          case 'private': // 隐私协议
            if (this.id) {
              url = 'api/user/Agreement/GetUserAgreementConfig' // 兼容老版协议接口
            } else {
              url = 'api/user/Agreement/GetUserAgreementContent' // 新版协议接口
              postData = {
                MallID: this.mid,
                ID: this.config.ID,
                Type: this.config.Type,
                AgreementShowType: this.config.AgreementShowType,
              }
            }
            break
          case 'storecard': // 储值卡协议
            url = 'api/prevaluecard/baseConfig/get'
            break
          case 'storecardinfo': // 储值卡协议
            url = 'api/prevaluecard/baseConfig/get'
            break
          case 'alipayfund': // 支付宝专用金协议
            url = 'api/alipaypvc/mallConfig/getByMallId'
            postData = {
              mallId: this.mid,
            }
            break
          case 'xiguaquan': // 西瓜券协议
            url = `api/shopping/Config/GetXGAgreement?mallid=${this.mid}`
            postData = {
              mallId: this.mid,
            }
            break

          default:
            break
        }
        const res = await this.$axios({
          url: url,
          data: postData,
        })
        if (this.type === 'alipayfund') {
          res.m = res.d.bizCode
        }
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          let title = '用户协议'
          let content = ''
          switch (this.type) {
            case 'payviporder':
              const { Item1, Item2, m_Item1, m_Item2 } = res.d
              title = m_Item1 || Item1
              content = m_Item2 || Item2
              break
            case 'agre':
            case 'private':
              if (this.id) {
                const { agreementName, agreementContent } = this.getFormatAgreement(res.d, this.type)
                title = agreementName
                content = agreementContent
              } else {
                const { AgreementContent, PrivacyAgreementContent } = res.d
                title = '' // this.config.Title
                if (this.type === 'agre') {
                  content = AgreementContent
                } else if (this.type === 'private') {
                  content = PrivacyAgreementContent
                }
              }
              break
            case 'storecard':
              title = '隐私协议'
              content = res.d?.data?.agreement
              break
            case 'storecardinfo':
              title = '使用须知'
              content = res.d?.data?.notice
              break
            case 'alipayfund':
              title = '隐私协议'
              content = res.d?.data?.agreement
              break
            case 'xiguaquan':
              title = '隐私协议'
              content = res.d?.Content
              break
            default:
              break
          }
          this.$common.setNavigationBarTitle({
            title,
          })

          this.content = content
        }
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  .richtext-con {
    padding: 0 32rpx;
  }
</style>
