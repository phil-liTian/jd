<template>
  <div>
    <el-button type="primary" size="default" @click="addhandle">添加模板</el-button>
    
    <iframe v-show="isShowDialog" :src="url" id="iframe" class="iframe_style"></iframe>
  </div>
</template>

<script>
import { getUsefulEvent, getEventAllConfig } from '@/api/message'
export default {
  data() {
    return {
      wn: null,
      url: '',
      isShowDialog: false,
      extConfig: {},
      eventSendConfigList: [],
      mopts: {}
    }
  },
  created() {
    const { mallId, moduleId, eventId, mallID } = this.$route.query
    this.mallId = mallId || mallID
    if(!this.mallId) return
    if(moduleId || eventId) {
      this.mopts = { moduleId, eventId }
      this.getEventAllConfig({ moduleId, eventId })
    }else {
      this.getConfigHandle()
    }
  },
  mounted() {
    this.$nextTick(() => {
      this.wn = document.getElementById('iframe').contentWindow
      window.addEventListener('message', (e) => {
        
        if(e?.data?.length) {
          const _data = JSON.parse(e.data)
          if(_data.msgType === 'confirm') {
            console.log(_data.msgData)
          }
        }
      })
    })
  },
  methods: {
    async getConfigHandle() {
      let { mallId } = this;
      let res = await getUsefulEvent({ mallId });
      if (res.m === 1 && res.d) {
        let { moduleId, eventId } = res.d || {};
        this.mopts = { moduleId, eventId };
        this.getEventAllConfig({ moduleId, eventId })
      }
    },
    async getEventAllConfig({ moduleId, eventId }) {
      const { mallId } = this
      const res = await getEventAllConfig({ mallId, MallID: mallId, eventId })
      if(res.m === 1 && res.d) {
        const { eventId, moduleId, eventSendConfigList, extConfig } = res.d
        this.extConfig = extConfig
        this.eventSendConfigList = eventSendConfigList || []
        this.mopts = { eventId, moduleId }
      }
    },
    handleclickRest() {
      this.wn.postMessage('msgClear', '*')
    },
    handleclickConfirm() {
      this.wn.postMessage('msgConfirm', '*')
    },
    handleclickSubmit() {
      this.wn.postMessage('msgSubmitNoCheck', '*')
    },
    addhandle() {
      const _data = {
        msgType: 'showTpl',
        msgData: {
          isEdit: false,
          eventId: this.mopts.eventId,
          channelId: 9,
          surplusMiniTempCount: '',
          appId: ''
        }
      }
      this.wn.postMessage(JSON.stringify(_data), '*')
      this.isShowDialog = true
    }
  }
}
</script>

<style lang="scss">
  .iframe_style {
    width: 1400px;
    height: 600px;
  }
</style>