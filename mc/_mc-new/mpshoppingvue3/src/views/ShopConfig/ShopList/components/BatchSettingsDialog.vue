<template>
  <el-dialog v-model="showProxy" title="批量设置" width="500px" :close-on-click-modal="false">
    <el-form :model="form" label-width="120px">
      <el-form-item label="状态" class="batch-item">
        <el-radio-group v-model="form.Status">
          <el-radio :value="1">批量开启</el-radio>
          <el-radio :value="2">批量关闭</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item label="用户消费积分" class="batch-item">
        <el-radio-group v-model="form.ConsumeBonus">
          <el-radio :value="1">批量启用</el-radio>
          <el-radio :value="2">批量禁用</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item label="商场审核退款" class="batch-item">
        <el-radio-group v-model="form.AuditRefund">
          <el-radio :value="1">批量开启</el-radio>
          <el-radio :value="2">批量关闭</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item label="商场自营商户" class="batch-item">
        <el-radio-group v-model="form.Self">
          <el-radio :value="1">批量是</el-radio>
          <el-radio :value="2">批量否</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item v-if="mallConfig?.IsProductChangeOnSale" label="商品上架审核" class="batch-item">
        <el-radio-group v-model="form.PutawayAudit">
          <el-radio :value="1">批量是</el-radio>
          <el-radio :value="2">批量否</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button type="primary" @click="handleConfirm"> 确定 </el-button>
      <el-button @click="handleCancel"> 取消 </el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import * as API from '../../api'
import store from '@/store'

interface Props {
  visible: boolean
  selectedIds: number[]
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'visible', emit)

const mallConfig = computed(() => store.getters.mallConfig)

const form = reactive({
  MallID: store.getters.mallId,
  ShopIDList: [] as number[],
  Status: undefined as number | undefined,
  ConsumeBonus: undefined as number | undefined,
  AuditRefund: undefined as number | undefined,
  Self: undefined as number | undefined,
  PutawayAudit: undefined as number | undefined,
})

const resetForm = () => {
  form.Status = undefined
  form.ConsumeBonus = undefined
  form.AuditRefund = undefined
  form.Self = undefined
  form.PutawayAudit = undefined
}

const handleConfirm = async () => {
  if (!form.Status && !form.ConsumeBonus && !form.AuditRefund && !form.Self && !form.PutawayAudit) {
    ElMessage.warning('未选择任何设置')
    return
  }

  try {
    await ElMessageBox.confirm('确认执行批量设置？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const res: any = await API.ShopConfigBatchUpdateSettingsAPI({
      ...form,
      ShopIDList: props.selectedIds,
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      showProxy.value = false
      emit('refresh')
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '操作失败')
    }
  }
}

const handleCancel = () => {
  showProxy.value = false
}

watch(
  () => props.visible,
  (val) => {
    if (val) {
      form.ShopIDList = [...props.selectedIds]
    } else {
      resetForm()
    }
  }
)
</script>

<style scoped lang="scss">
.batch-item {
  border-bottom: 1px solid #ebe2e2;
  padding-bottom: 10px;
}

.el-form-item:last-of-type {
  border-bottom: none;
}
</style>
