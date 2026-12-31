<template>
  <el-dialog v-model="dialogVisible" title="秒杀配置" width="800px" @close="handleClose">
    <el-form :model="formData" label-width="200px">
      <el-form-item label="C端首页展示">
        <el-switch v-model="formData.isDisplayIndex" />
      </el-form-item>
      <el-form-item label="秒杀活动列表链接地址">
        <el-input :model-value="seckillListLink" disabled style="width: 400px" />
        <el-button type="primary" plain style="margin-left: 8px" @click="handleCopyLink">复制</el-button>
      </el-form-item>
      <el-form-item v-if="hasShopSeckillPermission" label="商户秒杀">
        <el-switch v-model="formData.openShopSetting" @change="handleShopSettingChange" />
      </el-form-item>
      <el-form-item v-if="hasShopSeckillPermission" label="商户秒杀活动商场审核">
        <el-switch v-model="formData.openAudit" @change="handleAuditChange" />
      </el-form-item>
      <!-- <el-form-item label="商场秒杀活动商场审核">
        <el-switch v-model="formData.openMallAudit" />
      </el-form-item> -->
    </el-form>
    <template #footer>
      <el-button @click="dialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import clipboard3 from 'vue-clipboard3'
import type { SeckillSetting } from '../etypes'

interface Props {
  visible: boolean
  setting: SeckillSetting
  seckillListLink: string
  hasShopSeckillPermission: boolean
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', data: SeckillSetting): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const formData = ref<SeckillSetting>({
  id: 0,
  isDisplayIndex: false,
  openShopSetting: false,
  openAudit: false,
  openMallAudit: false
})

watch(() => props.visible, (val) => {
  dialogVisible.value = val
  if (val) {
    formData.value = { ...props.setting }
  }
})

watch(dialogVisible, (val) => {
  emit('update:visible', val)
})

// 商户秒杀开关变更：关闭时同步关闭审核；开启时同步开启审核
const handleShopSettingChange = (val: boolean) => {
  formData.value.openAudit = val
}

// 商户秒杀审核开关变更：开启时同步开启商户秒杀
const handleAuditChange = (val: boolean) => {
  if (val) {
    formData.value.openShopSetting = true
  }
}

const { toClipboard } = clipboard3()
const handleCopyLink = async () => {
  try {
    await toClipboard(props.seckillListLink)
    ElMessage.success('链接已复制')
  } catch {
    ElMessage.error('复制失败')
  }
}

const handleClose = () => {
  dialogVisible.value = false
}

const handleConfirm = () => {
  emit('confirm', { ...formData.value })
  dialogVisible.value = false
}
</script>