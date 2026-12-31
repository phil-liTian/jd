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
  export default {
    data() {
      return {
        id: 0,
        title: '',
        content: '',
        type: '',
        config: {},
      }
    },
    onLoad() {
      const { type, id } = this.$Route.query
      this.type = type || 'agre'
      this.id = id || 0
      this.getAgreement()
    },
    methods: {
      async getAgreement() {
        const res = await this.$axios({
          url: `api/user/Agreement/GetNewUserAgreementConfig`,
          data: {
            MallID: this.mid,
          },
        })
        if (res?.m === 1 && res.d) {
          if (!res.d.IsOpenUserAgreement) return
          if (res.d.UserAgreement) {
            const Type = res.d.Type
            const { AgreementShowType } = res.d.UserAgreement
            if (AgreementShowType === 0 || AgreementShowType === 1) {
              const { ID, AgreementName, PrivacyAgreementName } = res.d.UserAgreement
              let title = ''
              if (this.type === 'agre') {
                title = AgreementName
              } else if (this.type === 'private') {
                title = PrivacyAgreementName
              }
              this.config = {
                Title: title,
                ID,
                Type,
                AgreementShowType,
              }
              this.getAgreementConent()
            } else if (AgreementShowType === 2) {
              if (res.d.CustomUserAgreementList?.length && this.id) {
                const targetItem = res.d.CustomUserAgreementList.find((item) => item.ID == this.id)
                if (targetItem) {
                  this.config = {
                    Title: targetItem.AgreementName,
                    ID: targetItem.ID,
                    Type,
                    AgreementShowType,
                  }
                  this.getAgreementConent()
                }
              }
            }
          }
        }
      },
      async getAgreementConent() {
        const res = await this.$axios({
          url: 'api/user/Agreement/GetUserAgreementContent',
          data: {
            MallID: this.mid,
            ID: this.config.ID,
            Type: this.config.Type,
            AgreementShowType: this.config.AgreementShowType,
          },
        })
        if (res?.m === 1 && res.d) {
          const { AgreementContent, PrivacyAgreementContent } = res.d
          this.title = this.config.Title
          if (this.type === 'agre') {
            this.content = AgreementContent
          } else if (this.type === 'private') {
            this.content = PrivacyAgreementContent
          }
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
