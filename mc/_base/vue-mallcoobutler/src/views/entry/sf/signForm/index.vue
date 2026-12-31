<template>
  <div>
    <form ref="submitForm" :action="agreement.actionUrl" method="post">
      <input name="interfaceName" type="hidden" v-model="agreement.interfaceName" />
      <input name="merchantNo" type="hidden" v-model="agreement.platMerchantNo" />
      <input name="email" type="hidden" v-model="agreement.email" />
      <input name="phone" type="hidden" v-model="agreement.phone" />
      <input name="orderNo" type="hidden" v-model="agreement.orderNo" />
      <input name="idCard" type="hidden" v-model="agreement.idCard" />
      <input name="callBackUrl" type="hidden" v-model="agreement.callBackUrl" />
      <input name="body" type="hidden" v-model="agreement.body" />
      <input name="sign" type="hidden" v-model="agreement.sign" />
    </form> 
  </div>
</template>

<script>
import wx from 'weixin-js-sdk'

export default {
  data() {
    return {
      channel: "",
      agreement: {
        actionUrl: "",
        interfaceName: "",
        platMerchantNo: "",
        email: "",
        phone: "",
        orderNo: "",
        idCard: "",
        callBackUrl: "",
        body: "",
        sign: ""
      }
    }
  },
  watch: {
    $route: {
      deep: true,
      immediate: true,
      handler(){
        this.getData()
      }
    }
  },
  methods: {
    getData() {
      this.channel = this.$route.query.channel
      this.getUserInfo()
    },
    goBackMiniProgram() {
      isMiniProgram(function(isWxMiniprogram){
        if(isWxMiniprogram){
          wx.miniProgram.reLaunch({
            url: `/entry/pages/entryList/index?type=jump&targeturl=${encodeURIComponent(config.local + "/entry/list")}`,
          })
        }
      })
    },
    async getUserInfo() {
      let res = await getUserInfo()
      if (res.m == 1) {
        if (!isNullOrEmpty(res.d)) {
          this.getSignData()
        }
      }
    },
    async getSignData() {
      let res = await getMallShopSignInfo({
        ApplyChannel: this.channel
      })
      if (res.m === 1) {
        if (!isNullOrEmpty(res.d) && !isNullOrEmpty(res.d.SignInfo)) {
          let { ActionUrl, InterfaceName, MerchantNo, Email, Phone, OrderNo, IDCard, CallBackUrl, Body, Sign, IsSigned } = JSON.parse(res.d.SignInfo)

          if (IsSigned) {
            this.goBackMiniProgram()
            return
          }

          if (ActionUrl.startsWith("http://")) {
            ActionUrl = "https://" + ActionUrl.substring(7)
          }

          this.agreement = {
            actionUrl: ActionUrl,
            interfaceName: InterfaceName,
            platMerchantNo: MerchantNo,
            email: Email,
            phone: Phone,
            orderNo: OrderNo,
            idCard: IDCard,
            callBackUrl: CallBackUrl,
            body: Body,
            sign: Sign
          }

          this.$nextTick(() => {
            this.$refs.submitForm.submit()
          })
        }
      } else {
        setTimeout(() => {
          this.goBackMiniProgram()
        }, 1500)
      }
    }
  }
}
</script>

<style></style>
