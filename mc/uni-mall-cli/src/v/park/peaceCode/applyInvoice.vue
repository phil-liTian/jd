<template>
  <view class="park-page">
    <mc-head :title="headTitle"></mc-head>
    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        headTitle: '申请开票',
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'miniOpenId', 'wxOpenId']),
    },
    onLoad() {
      this.confirmApply()
    },
    onShareAppMessage() {
      return this.shareData
    },
    methods: {
      async confirmApply() {
        const { mid, uid, uuid, oid, pid, ispark } = this.$Route.query
        if (!oid) return
        const res = await this.$axios({
          url: 'api/park/Invoice/ApplyIC',
          data: {
            UID: uid || 0,
            MallID: mid,
            OrderIDs: [oid],
            ReturnUrl: '',
            IsPark: ispark,
            PkIds: [pid],
            UUID: uuid || '',
          },
        })
        if (res.m) {
          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d
              if (!this.$common.isNullOrEmpty(result.ReturnUrl)) {
                this.$common.goRoutePage({ url: result.ReturnUrl, routeType: 'replace' })
              } else if (!this.$common.isNullOrEmpty(result.InvoiceOrderNo)) {
                this.$common.goRoutePage({
                  url: `/v/invoicecenter/apply?orderno=${result.InvoiceOrderNo}`,
                  routeType: 'replace',
                })
              }
            }
          } else {
            this.$showModal({
              title: '开票申请失败',
              content: res.e || '',
              showCancel: false,
            })
          }
        } else {
          this.$common.showToast('开票失败')
        }
      },
    },
  }
</script>

<style lang="scss" scoped></style>
