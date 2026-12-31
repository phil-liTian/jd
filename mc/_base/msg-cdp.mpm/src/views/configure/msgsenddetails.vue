<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <msgSendDetail ref="msgSendDetails" />
    </div>
  </div>
</template>

<script>
import msgSendDetail from "@/components/MsgSendDetail";
export default {
  components: { msgSendDetail },
  data () {
    return {
      formData: {
        msgId: "",
        beginCompleteTime: "",
        endCompleteTime: "",
        detailId: "",
        eventId: "",
        eventLabel: "",
        flowId: "",
        mobile: "",
        msgId: "",
        priorityType: "",
        sendChannelId: 0,
        sendResultType: 0,
        templateId: "",
        templateName: "",
        transactionId: "",
        userType: 0,
        userId: "",
        priorityType: 0,
        recordId: "",
        businessNo: '',
        businessOptionsStatus: []
      },
    };
  },
  mounted () {
    const route = this.$route.query.route || ''
    const formData = this.$route.query
    if (formData.businessOptionsStatus) {
      formData.businessOptionsStatus = JSON.parse(formData.businessOptionsStatus)
    }
    if (formData.sendChannelId) {
      formData.sendChannelId = Number(formData.sendChannelId)
    }
    if (formData.priorityType) {
      formData.priorityType = Number(formData.priorityType)
    }
    if (formData.userType) {
      formData.userType = Number(formData.userType)
    }
    if (formData.sendResultType) {
      formData.sendResultType = Number(formData.sendResultType)
    }
    Object.keys(this.formData).forEach(f => {
      if (formData[f]) {
        this.formData[f] = formData[f]
      }
    })
    if (formData.startTime) {
      this.formData.beginCompleteTime = formData.startTime
    }
    if (formData.endTime) {
      this.formData.endCompleteTime = formData.endTime
    }
    if (formData.eventId) {
      this.formData.eventId = formData.eventId
    }
    if (formData.eventLabel) {
      this.formData.eventLabel = formData.eventLabel
    }
    this.$refs['msgSendDetails'].show({
      route,
      formData: this.formData
    })
  },
};
</script>