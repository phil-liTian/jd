<template>
  <el-dialog
    v-model="dialogVisible"
    :title="title"
    width="900px"
    center
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    :show-close="false"
  >
    <div class="agreement-content" v-html="content"></div>
    <template #footer>
      <el-button type="primary" :loading="loading" @click="handleAgree">同意协议</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import * as api from '../../api'

interface Props {
  mallId: number
  shopId: number
}

const props = defineProps<Props>()

const dialogVisible = ref(false)
const title = ref('')
const content = ref('')
const loading = ref(false)

const handleAgree = async () => {
  loading.value = true
  try {
    const res: any = await api.MallAgreementSetRecordAPI({
      ID: 0,
      MallID: props.mallId,
      Title: null,
      Content: null,
      Records: [
        {
          ShopId: props.shopId,
          CreateTime: '0001-01-01T00:00:00',
          CreatorID: 0,
          Creator: null,
        },
      ],
      CreateTime: '0001-01-01T00:00:00',
      CreatorID: 0,
      Creator: null,
      UpdatorID: 0,
      Updator: null,
      UpdateTime: '0001-01-01T00:00:00',
    })
    if (res.Code === 1) {
      dialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '操作失败')
  } finally {
    loading.value = false
  }
}

const checkAgreement = async (shopId: number) => {
  try {
    const res: any = await api.MallAgreementGetInfoAPI({ mallID: props.mallId })
    if (res.Code === 1 && res.Data) {
      const records = res.Data.Records || []
      const hasRecord = records.some((r: any) => r.ShopId === shopId)
      if (!hasRecord) {
        title.value = res.Data.Title || '协议'
        content.value = res.Data.Content || ''
        dialogVisible.value = true
      }
    }
  } catch {
    // 静默处理
  }
}

defineExpose({ checkAgreement })
</script>

<style scoped lang="scss">
.agreement-content {
  max-height: 500px;
  overflow-y: auto;
  padding: 10px;
  line-height: 1.6;
  border:1px solid #333;
}
</style>