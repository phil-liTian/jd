<template>
  <div>
    <el-row :gutter="20" style="margin-bottom: 10px;">
      <el-button type="primary" plain size="middle" @click="addHandle">新增消息模板</el-button>
    </el-row>
    <el-row :gutter="20">
      <el-table style="width: 800px" :data="tableData" ref="multipleTable" stripe>
        <el-table-column prop="title" label="模板标题"></el-table-column>
        <el-table-column prop="createTime" label="添加时间"></el-table-column>
        <el-table-column label="操作" width="140">
          <template #default="{ row, $index }">
            <el-button link type="primary" size="small" @click="editTplHandle(row, $index)">编辑</el-button>
            <el-button link type="primary" size="small" @click="deleteTplHandle(row, $index)">
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-row>
    <el-row :gutter="20">
      <div class="mp-left datalist-bottip pd-t-5 mg-t-5" style="max-width: 800px;">
        <p class="bottips" v-for="(word, index) in bottip" :key="index">
          {{ word }}
        </p>
      </div>
    </el-row>
    <el-dialog
      title="企微群发消息 模板配置"
      v-model="showDialog"
      :append-to-body="true"
      width="1340px"
      top="70px"
      :before-close="beforeClose">
      <div class="tep_loading" v-show="tplLoading"><el-icon><RefreshRight /></el-icon></div>
      <iframe :src="iframeUrl" id="iframe_qw" class="iframe_style" @load="loadIframe"></iframe>
      <template #footer>
        <el-button @click="beforeClose">取消</el-button>
        <el-button type="primary" @click="confirmHandle">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, defineProps, onMounted, defineExpose, reactive, onUnmounted } from 'vue'
import { GetChannels, GetUsefulEvent, GetEventAllConfig, SaveSendConfig } from '@/api/wecom/message'
import { RefreshRight } from '@element-plus/icons'
import config from '@/utils/config'

const props = defineProps(['mallId', 'route'])

const tplLoading = ref(true)
const tableData = ref([] as Array<any>)
const bottip = ref([])
const showDialog = ref(false)
const iframeUrl = `${config.mpBase}/a/commpage/addcustommsg?mallID=${props.mallId}`
const configInfo: any = reactive({
  eventId: '',
  eventSendConfigList: null,
  extConfig: {},
  hasSetMiniTempCount: null,
  mallId: '',
  moduleId: '',
  route: '',
  surplusMiniTempCount: null,
  totalCanSetTempCount: null,
})
const sendConfig = reactive({
  eventId: '',
  eventLabel: 'Wework_TRN',
  eventName: '',
  moduleId: '',
  moduleLabel: '',
  moduleName: '',
  route: '',
})

const getChannels = async () => {
  const res: any = await GetChannels({channelSpecialTypes: [0, 1], mallId: props.mallId})
  if(res.m === 1 && res.d?.length) {
    const item = res.d.find((f: any) => f.channelId === 9)
    if(item) {
      bottip.value = item.channelRemark.split('||')
    }
  }
}
const initTpl = async () => {
  if(props.route) {
    sendConfig.route = props.route
  }else {
    sendConfig.route = (new Date().getTime() + Math.floor(Math.random()*1000000)).toString()
  }
  getEventAllConfig({route: sendConfig.route, eventLabel: sendConfig.eventLabel})
}
const getEventAllConfig = async (params: any) => {
  const res: any = await GetEventAllConfig({ ...params, mallId: props.mallId, MallID: props.mallId })
  if(res.m === 1 && res.d) {
    Object.assign(configInfo, res.d)
    if(!configInfo.eventSendConfigList || !configInfo.eventSendConfigList.length) {
      configInfo.eventSendConfigList = [{
        appId: '',
        channelId: 9,
        isDelete: 0,
        isModify: null,
        priorityType: 1,
        revision: null,
        sendConfigId: '',
        templateConfigs: []
      }]
    }
    tableData.value = JSON.parse(JSON.stringify(configInfo.eventSendConfigList[0].templateConfigs))
  }
}

const iframeDom = ref()
const tplData = reactive({
  msgType: 'showTpl',
  msgData: {
    isEdit: false,
    eventId: configInfo.eventId,
    channelId: 9,
    surplusMiniTempCount: configInfo.surplusMiniTempCount,
    appId: ''
  }
})
const loadIframe = () => {
  iframeDom.value = document.querySelector('#iframe_qw') as HTMLAnchorElement
  window.addEventListener('message', (e) => {
    listenerFunc(e)
  })
  showAddTpl()
  tplLoading.value = false
}
const listenerFunc = (e: any) => {
  if(e?.data?.length) {
    const _data = JSON.parse(e.data)
    if(_data.msgType === 'confirm') {
      getTempConfigs(_data.msgData)
      showDialog.value = false
    }
  }
}
const showAddTpl = () => {
  iframeDom.value.contentWindow.postMessage(JSON.stringify(tplData), '*')
}

const getTempConfigs = (data: any) => {
  if(data.templateConfigsindex !== '') {
    tableData.value[data.templateConfigsindex] = data
    let isModify = configInfo.eventSendConfigList[0].templateConfigs[data.templateConfigsindex].dataMap !== data.dataMap && data.id || null
    configInfo.eventSendConfigList[0].templateConfigs[data.templateConfigsindex] = {...data, isModify}
    configInfo.eventSendConfigList[0].isModify = isModify
  }else {
    tableData.value.push(data)
    configInfo.eventSendConfigList[0].templateConfigs.push(data)
  }
}
const addHandle = () => {
  showDialog.value = true
  const _data = {
    msgType: 'showTpl',
    msgData: {
      isEdit: false,
      eventId: configInfo.eventId,
      channelId: 9,
      surplusMiniTempCount: configInfo.surplusMiniTempCount,
      appId: ''
    }
  }
  Object.assign(tplData, _data)
  if(iframeDom.value) {
    showAddTpl()
  }
}
const editTplHandle = (row: any, index: number) => {
  showDialog.value = true
  const _data = {
    msgType: 'edit',
    msgData: {
      isEdit: true,
      dataitem: row,
      channelindex: 0,
      eventId: configInfo.eventId,
      channelId: 9,
      templateConfigsindex: index
    }
  }
  Object.assign(tplData, _data)
  if(iframeDom.value) {
    showAddTpl()
  }
}
const deleteTplHandle = (data: any, index: number) => {
  tableData.value.splice(index, 1)
  if(data.id) {
    configInfo.eventSendConfigList[0].templateConfigs[index].isDelete = 1
    configInfo.eventSendConfigList[0].isModify = true
  }else {
    configInfo.eventSendConfigList[0].templateConfigs.splice(index, 1)
  }
}
const beforeClose = () => {
  showDialog.value = false
  const _data = {
    msgType: 'close',
  }
  iframeDom.value.contentWindow.postMessage(JSON.stringify(_data), '*')
}
const confirmHandle = () => {
  const _data = {
    msgType: 'confirm',
  }
  iframeDom.value.contentWindow.postMessage(JSON.stringify(_data), '*')
}

const getTemplatesInfo = async () => {
  let res: any = {}
  const _sendConfig = JSON.parse(JSON.stringify(sendConfig))
  if(!configInfo.eventSendConfigList[0].templateConfigs.length) {
    res = {
      m: 0,
      d: _sendConfig,
      e: '未选择消息模板'
    }
  }else {
    configInfo.route = _sendConfig.route
    configInfo.eventLabel = _sendConfig.eventLabel
    res = await SaveSendConfig(configInfo)
  }
  return new Promise((resolve, reject) => {
    if(res.m === 1) {
      resolve({
        m: 1,
        d: _sendConfig,
        e: res.e
      })
    }else {
      resolve(res)
    }
  })
}
defineExpose({
  getTemplatesInfo
})

onMounted(() => {
  getChannels()
  initTpl()
  tplLoading.value = true
})
onUnmounted(() => {
  window.removeEventListener('message', (e) => {
    listenerFunc(e)
  })
})
</script>

<style lang="scss">
.bottips {
  line-height: 18px;
  margin: 0;
  color: rgb(102, 102, 102);
}
.iframe_style {
  width: 1300px;
  height: 670px;
  border: none;
}
@keyframes rotate {
  0% { -webkit-transform: rotate(0deg); }
  25% { -webkit-transform: rotate(90deg); }
  50% { -webkit-transform: rotate(180deg); }
  75% { -webkit-transform: rotate(270deg); }
  100% { -webkit-transform: rotate(360deg); }
}
.tep_loading {
  text-align: center;
  color: var(--el-color-primary);
  padding-top: 300px;
  position: absolute;
  z-index: 1;
  top: 0;
  left: 0;
  width: 100%;
  .el-icon {
    font-size: 30px;
    animation: rotate 1s linear infinite;
  }
}
</style>