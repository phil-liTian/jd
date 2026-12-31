<template>
  <el-dialog v-model="proxyShow" title="商品链接" width="760px" @close="handleClose">
    <el-form label-width="120px">
      <el-form-item label="商品链接">
        <el-input v-model="productLink" readonly>
          <template #append>
            <el-button icon="CopyDocument" @click="handleCopy(productLink, '商品链接')">复制</el-button>
          </template>
        </el-input>
      </el-form-item>
      <el-form-item label="小程序路径">
        <el-input v-model="miniProgramPath" readonly>
          <template #append>
            <el-button icon="CopyDocument" @click="handleCopy(miniProgramPath, '小程序路径')">复制</el-button>
          </template>
        </el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { computed } from 'vue'
import { ElMessage } from 'element-plus'
import clipboard3 from 'vue-clipboard3'

const { toClipboard } = clipboard3()

interface Props {
  show: boolean
  productLink: string
  miniProgramPath: string
}

interface Emits {
  (e: 'update:show', value: boolean): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  productLink: '',
  miniProgramPath: ''
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const productLink = computed(() => props.productLink)
const miniProgramPath = computed(() => props.miniProgramPath)

const handleCopy = async (text: string, label: string) => {
  try {
    await toClipboard(text)
    ElMessage.success(`${label}复制成功`)
  } catch {
    ElMessage.error('复制失败')
  }
}

const handleClose = () => {
  emit('update:show', false)
}
</script>

<style scoped lang="scss"></style>
