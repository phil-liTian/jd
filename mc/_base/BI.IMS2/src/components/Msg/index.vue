<template>
  <el-drawer
    class="node-el-drawer"
    :class="{ 'node-el-drawer--hidden': msgDialogOpen }"
    v-model="isShow"
    title="消息模板"
    direction="rtl"
    size="100%"
    @close="handleCloseDrawer"
  >
    <div style="height: 100%" v-loading="loading || waiting">
      <iframe v-if="isShow" :id="iframeId" :src="msgUrl" frameborder="0" style="width: 100%; height: 100%" @load="iframeLoad" />
    </div>
    <template v-if="!props.readonly" #footer>
      <el-button round @click="handleCancel">取消</el-button>
      <template v-if="!loading">
        <el-button round type="primary" @click="handleResetMsg" :loading="waiting && currAction === 2" :disabled="waiting && currAction === 1">{{
          waiting && currAction === 2 ? '重置中' : '重置'
        }}</el-button>
        <el-button round type="primary" @click="handleConfirmMsg" :loading="waiting && currAction === 1" :disabled="waiting && currAction === 2">{{
          waiting && currAction === 1 ? '保存中' : '保存'
        }}</el-button>
      </template>
    </template>
  </el-drawer>
</template>

<script setup lang="ts">
import config from '@/utils/config'
import $common from '@/scripts/common'

const emit = defineEmits<{
  (e: 'confirm', data: any): void
}>()

interface Props {
  readonly?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  readonly: false,
})

const currAction = ref(0) // 1 修改 2 重置
const isShow = ref(false)
const msgUrl = ref('')
const loading = ref(false)
const mallID = ref(0)
const iframeId = ref('')
const postMessageHost = config.local
const msgDialogOpen = ref(false) // 嵌套页面中是否打开了弹窗
const msgData = ref([]) // 已存储的消息数据
const isSubmit = ref(false)
const waiting = ref(false)
const hideMsgTplField1 = inject('hideMsgTplField1') // 是否隐藏msg短信弹窗后面两列配置

const getData = async (options) => {
  msgDialogOpen.value = false
  isSubmit.value = false
  isShow.value = true
  loading.value = true

  mallID.value = options.mallID
  msgData.value = options.msgData || []
  const callbackUrl = options.callbackUrl || encodeURIComponent(postMessageHost)
  const uuid = await $common.getUuid([], 32)
  iframeId.value = `iframeId-${uuid}`
  msgUrl.value = `${config.local}/a/commpage/messagepage?mallID=${options.mallID}&eventLabel=${options.eventLabel}&callbackUrl=${callbackUrl}&isims=true${
    hideMsgTplField1 ? '&hide_msgtpl_field=' + hideMsgTplField1 : ''
  }&route=${options.route}`

  window.addEventListener('message', handleEvent)
}

const handleResetMsg = () => {
  ElMessageBox.confirm('重置后消息模板将会清空并立即生效，是否继续?', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
    type: 'warning',
  }).then(() => {
    currAction.value = 2
    const wn = document.getElementById(iframeId.value).contentWindow
    waiting.value = true
    console.log('向消息中心发起重置数据操作')
    wn.postMessage('msgClear', postMessageHost)
    if (msgData.value?.length) {
      console.log('消息组件重置数据完成，向消息组件发起保存重置数据操作')
      setTimeout(() => {
        wn.postMessage('msgSubmitNoCheck', postMessageHost)
      }, 500)
    } else {
      // 否则直接保存
      console.log('消息组件重置数据完成，重置本地数据')
      emit('confirm', { msg2ResourceList: [], mallID: mallID.value, op: currAction.value })
      // isShow.value = false
      ElMessage.success('数据重置完成')
      waiting.value = false
    }
  })
}
const handleConfirmMsg = () => {
  currAction.value = 1
  const wn = document.getElementById(iframeId.value).contentWindow
  console.log('先向消息组件传递一次事件，验证数据完整性')
  wn.postMessage('msgConfirm', postMessageHost)
}

const handleCancel = () => {
  window.removeEventListener('message', handleEvent)
  currAction.value = 0
  waiting.value = false
  isShow.value = false
}

const handleCloseDrawer = () => {
  window.removeEventListener('message', handleEvent)
  currAction.value = 0
  waiting.value = false
}

const handleEvent = (event) => {
  console.log('消息组件回调事件数据：', event)
  if (event.data.type == 'msgiframe') {
    if (event.data.mallId != mallID.value) {
      ElMessage.error('数据项目id不一致')
      return
    }

    let eventSendConfigList = event.data.eventSendConfigList.filter((item) => item.isDelete !== 1) || []
    let hasConfig = eventSendConfigList.some((item) => item.templateConfigs?.length && item.templateConfigs.filter((item) => item.isDelete !== 1)?.length > 0)

    // 修改状态下需要校验数据
    if (currAction.value === 1) {
      if (!hasConfig) {
        ElMessage.error('保存失败！请完善消息模板配置')
        waiting.value = false
      } else {
        if (isSubmit.value) {
          console.log('消息组件数据保存成功，数据回传给ims')
          let result: any = []
          eventSendConfigList.forEach((item) => {
            item.channeloptions?.forEach((item2) => {
              const matchItem = item2.options.find((item3) => item3.channelId == item.channelId)
              if (matchItem) {
                result.push({
                  channelId: matchItem.channelId,
                  name: matchItem.channelName,
                })
              }
            })
          })
          emit('confirm', { msg2ResourceList: result, mallID: mallID.value, op: currAction.value })
          isShow.value = false
          isSubmit.value = false
          waiting.value = false
        } else {
          console.log('数据验证通过, 向消息组件发起保存数据操作')
          waiting.value = true
          const wm = document.getElementById(iframeId.value).contentWindow
          wm.postMessage('msgSubmit', postMessageHost)
          isSubmit.value = true
        }
      }
    } else if (currAction.value === 2) {
      console.log('消息组件保存重置数据完成，重置本地数据')
      emit('confirm', { msg2ResourceList: [], mallID: mallID.value, op: currAction.value })
      // isShow.value = false
      ElMessage.success('数据重置完成')
      waiting.value = false
    }
  } else if (event.data.type === 'msgDialogOpen') {
    console.log('msgDialogOpen')
    msgDialogOpen.value = true
  } else if (event.data.type === 'msgDialogClose') {
    console.log('msgDialogClose')
    msgDialogOpen.value = false
  }
}

const iframeLoad = () => {
  loading.value = false
}

onBeforeUnmount(() => {
  window.removeEventListener('message', handleEvent)
})

defineExpose({
  getData,
})
</script>

<style lang="scss">
.node-el-drawer {
  .el-drawer__body {
    padding: 0;
  }
  .el-drawer__footer {
    border-top: 1px solid var(--el-border-color);
    text-align: left !important;
  }
  &.node-el-drawer--hidden {
    .el-drawer__header,
    .el-drawer__footer {
      display: none;
    }
  }
}
</style>
