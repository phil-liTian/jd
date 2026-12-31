<template>
  <MsgComponent ref="MsgComponent" :emailoptions="{ createtpllink }" :showHead="showHead" :showBottom="showBottom"
    :mopts="null" :showHide="true" :ispage="false" @confirmhandler="confirmhandler" @cancelhandler="cancelhandler"
    @msgDialogOpen="msgDialogOpen" @msgDialogClose="msgDialogClose" />
</template>

<script>
import MsgComponent from "@mcmidend/mp-msg";
import config from "@/utils/config";
export default {
  name: 'msgindex',
  components: { MsgComponent },
  data () {
    return {
      createtpllink: `${config.local}a/email/tpllist`,
      callbackUrl: '',
      showHead: true,
      showBottom: true
    };
  },
  mounted () {
    this.callbackUrl = decodeURIComponent(this.$route.query.callbackUrl)
    console.log(this.callbackUrl)
    if (this.$route.query.isims) {
      this.showHead = false
      this.showBottom = false
      window.addEventListener('message', this.handleSubmit, false)
    }
  },
  methods: {
    confirmhandler (data) {
      if (!this.callbackUrl) return
      data.type = 'msgiframe'
      let hasTemplateConfigs = false
      data.eventSendConfigList.forEach((f, i) => {
        if (f.templateConfigs.filter(ff => ff.isDelete !== 1).length > 0) {
          hasTemplateConfigs = true
        }
      });
      data.hasTemplateConfigs = hasTemplateConfigs
      window.parent?.postMessage(data, this.callbackUrl)
    },
    cancelhandler () {
      if (!this.callbackUrl) return
      const data = {
        type: 'msgclose'
      }
      window.parent?.postMessage(data, this.callbackUrl)
    },
    msgDialogOpen () {
      if (!this.callbackUrl) return
      const data = {
        type: 'msgDialogOpen'
      }
      window.parent?.postMessage(data, this.callbackUrl)
    },
    msgDialogClose () {
      if (!this.callbackUrl) return
      const data = {
        type: 'msgDialogClose'
      }
      window.parent?.postMessage(data, this.callbackUrl)
    },
    handleSubmit (event) {
      if (event.data === 'msgSubmit') {
        this.$refs['MsgComponent'].onSubmit()
      }
      if (event.data === 'msgConfirm') {
        this.$refs['MsgComponent'].onConfirm()
      }
      if (event.data === 'msgSubmitNoCheck') {
        this.$refs['MsgComponent'].onSubmit(false)
      }
      if (event.data === 'msgConfirmNoCheck') {
        this.$refs['MsgComponent'].onConfirm(false)
      }
      if (event.data === 'msgClear') {
        this.$refs['MsgComponent'].onClear()
      }
    }
  },
}
</script>