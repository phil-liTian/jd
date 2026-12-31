<template>
  <span>
    <el-button plain type="primary" size="default" @click="open">
      <el-icon><Shop /></el-icon>&nbsp;&nbsp;{{ modelValue.length ? '已选 ' + modelValue.length + ' 个商户' : '选择商户' }}
    </el-button>
    <el-button v-if="modelValue.length" link type="danger" size="default" @click="handleClear">清空</el-button>

    <el-dialog v-model="visible" title="选择商户" width="1200px" destroy-on-close>
      <iframe
        id="shopPickerIframe"
        style="width: 100%; min-height: 500px; border: none"
        :src="iframeUrl"
        @load="handleIframeLoad"
      />
    </el-dialog>
  </span>
</template>

<script setup lang="ts">
import { ref, onUnmounted } from 'vue'

export interface ShopItem {
  [key: string]: any
}

const props = withDefaults(defineProps<{
  modelValue: ShopItem[]
  mallId: number | string
  status?: '' | '0' | '1'
}>(), {
  status: '',
})

const emit = defineEmits<{
  'update:modelValue': [value: ShopItem[]]
}>()

const visible = ref(false)

const iframeUrl = computed(() => {
  // dev: 走同域 Vite 代理，避免跨域 iframe cookie 问题（SameSite=Lax 不带第三方 cookie）
  const base = import.meta.env.DEV
    ? '/a/commpage/shop'
    : `${import.meta.env.VITE_MP_BASE_URL || 'https://mp-t.mallcoo.cn'}/a/commpage/shop`
  const params = new URLSearchParams({ mallId: String(props.mallId) })
  if (props.status !== '') params.set('status', props.status)
  params.set('showDeleteBtn', 'true')
  return `${base}?${params.toString()}`
})

function open() {
  visible.value = true
}

function handleClear() {
  emit('update:modelValue', [])
}

function handleIframeLoad() {
  const iframe = document.getElementById('shopPickerIframe') as HTMLIFrameElement
  if (!iframe?.contentWindow) return

  // 传入当前已选数据作为初始值
  iframe.contentWindow.postMessage(
    { type: 'mp-pagemessage', fromSource: { searchData: props.modelValue } },
    '*'
  )
}

function handleMessage(e: MessageEvent) {
  const { type, fromSource, operationType } = e.data ?? {}
  if (type !== 'mp-shopmessage') return
  if (operationType === 'confirm') {
    emit('update:modelValue', fromSource)
  }
  visible.value = false
}

window.addEventListener('message', handleMessage)
onUnmounted(() => window.removeEventListener('message', handleMessage))
</script>
