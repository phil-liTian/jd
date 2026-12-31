<template>
  <msgSendDetail ref="msgSendDetails" />
</template>

<script>
import msgSendDetail from "@mcmidend/mp-msgsend";
export default {
  name: 'msgindex',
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
      filterData: [],
      isims: false
    };
  },
  mounted () {
    this.initHanlde()
  },
  methods: {
    initHanlde () {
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
      if (this.$route.query.isims) {
        this.filterData = ['recordId', 'flowId', 'moduleName', 'eventName', 'templateId', 'uuid']
        this.isims = true
      }
      if (formData.eventId) {
        this.formData.eventId = formData.eventId
      }
      if (formData.eventLabel) {
        this.formData.eventLabel = formData.eventLabel
      }
      this.$refs['msgSendDetails'].show({
        formData: this.formData,
        filterData: this.filterData,
        isims: this.isims
      })
    }
  },
}
</script>