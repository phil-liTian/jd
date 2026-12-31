<template>
  <el-dialog v-model="dialogVisible" :title="dialogTitle" width="500px" :close-on-click-modal="false">
    <el-form ref="formRef" :model="form" :rules="rules" label-width="150px">
      <el-form-item label="请选择物流公司" prop="deliveryID">
        <el-select v-model="form.deliveryID" placeholder="请选择快递公司" filterable style="width: 100%">
          <el-option label="请选择快递公司" value="" />
          <el-option v-for="item in expressComList" :key="item.DeliveryId" :label="item.DeliveryName" :value="item.DeliveryId" />
        </el-select>
      </el-form-item>
      <el-form-item label="物流公司客户编码" prop="bizID">
        <el-input v-model="form.bizID" placeholder="请输入客户编码" />
        <el-col>
          <el-text type="danger" style="margin-top: 5px; display: block;">友情提示：请线下与物流公司完成签约并获取客户编码</el-text>
        </el-col>
      </el-form-item>
      <el-form-item label="物流公司客户秘钥" prop="bizPwd">
        <el-input v-model="form.bizPwd" type="password" placeholder="请输入客户秘钥" show-password />
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="dialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSave">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ElMessage } from 'element-plus'
import { getExpressCompany, saveExpressConfig, saveExpressConfigForShop } from '../api'
import type { ExpressConfigForm, ExpressCompanyItem } from '../etypes'

const emit = defineEmits(['refresh'])

const dialogVisible = ref(false)
const formRef = ref()
const dialogTitle = ref('绑定物流渠道')
const dialogType = ref<'add' | 'edit'>('add')

const form = ref<ExpressConfigForm>({
  id: 0,
  mallId: 0,
  shopId: 0,
  deliveryID: '',
  deliveryName: '',
  bizID: '',
  bizPwd: '',
})

const expressComList = ref<ExpressCompanyItem[]>([])

const rules = {
  deliveryID: [{ required: true, message: '请选择物流公司', trigger: 'change' }],
  bizID: [{ required: true, message: '请输入客户编码', trigger: 'blur' }],
  // bizPwd: [{ required: true, message: '请输入客户秘钥', trigger: 'blur' }],
}

const openDialog = async (type: 'add' | 'edit', mallId: number, shopId: number, row?: any) => {
  dialogType.value = type
  dialogTitle.value = type === 'add' ? '绑定物流渠道' : '编辑物流渠道'
  
  form.value = {
    id: type === 'edit' ? row.ID : 0,
    mallId,
    shopId,
    deliveryID: type === 'edit' ? row.DeliveryID : '',
    deliveryName: type === 'edit' ? row.DeliveryName : '',
    bizID: type === 'edit' ? row.BizID : '',
    bizPwd: '',
  }

  try {
    const res = await getExpressCompany({ mallid: mallId, shopId })
    if (res?.Code === 1) {
      expressComList.value = res.Data || []
    } else {
      ElMessage.error(res?.Message || '获取物流公司列表失败')
    }
  } catch (error) {
    ElMessage.error('获取物流公司列表失败')
  }

  dialogVisible.value = true
}

const handleSave = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid: boolean) => {
    if (!valid) return

    // 根据选择的物流公司ID获取物流公司名称
    const selectedCompany = expressComList.value.find(item => item.DeliveryId === form.value.deliveryID)
    if (selectedCompany) {
      form.value.deliveryName = selectedCompany.DeliveryName
    }

    try {
      const res = form.value.shopId > 0
        ? await saveExpressConfigForShop(form.value)
        : await saveExpressConfig(form.value)

      if (res?.Code === 1) {
        ElMessage.success('操作成功')
        dialogVisible.value = false
        emit('refresh')
      } else {
        ElMessage.error(res?.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('操作失败')
    }
  })
}

defineExpose({
  openDialog,
})
</script>

<style scoped lang="scss"></style>