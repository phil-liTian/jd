<template>
  <el-dialog v-model="props.modelValue" title="秘钥列表" width="1000px" @close="closeDialog">
    <el-table :data="list" :cell-style="{ background: 'revert' }">
      <el-table-column label="应用类型" width="150">
        <template v-slot="scope">
          {{ getTypeName(scope.row.type) }}
        </template>
      </el-table-column>
      <el-table-column label="secret" width="320">
        <template v-slot="scope">
          <template v-if="scope.row.isEdit">
            <el-input style="width: 280px" v-model.trim="scope.row.secret" clearable />
          </template>
          <span v-else>{{ scope.row.secret }}</span>
        </template>
      </el-table-column>
      <el-table-column label="备注" width="320">
        <template v-slot="scope">
          <template v-if="scope.row.isEdit">
            <el-input style="width: 280px" v-model.trim="scope.row.remark" clearable />
          </template>
          <span v-else>{{ scope.row.remark }}</span>
        </template>
      </el-table-column>
      <el-table-column label="操作" min-width="150">
        <template v-slot="scope">
          <template v-if="scope.row.isEdit">
            <el-button type="text" @click="handleSave(scope.row)">保存</el-button>
            <el-button type="text" @click="handleCancel(scope.row)">取消</el-button>
          </template>
          <template v-else>
            <el-button type="text" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button type="text" @click="handleDelete(scope.row)">删除</el-button>
          </template>
        </template>
      </el-table-column>
    </el-table>
    <el-button type="primary" :icon="Plus" @click="handleAdd" style="margin-top: 10px">新增</el-button>
  </el-dialog>

  <el-dialog v-model="isShow" width="750px" title="新增秘钥" @close="cancelForm">
    <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="120px" size="large">
      <el-form-item label="应用类型：" prop="type">
        <el-select v-model="formData.type" class="wd-515" style="max-width: 100%" clearable placeholder="请选择应用类型">
          <el-option v-for="(item, index) in typeList" :key="item.id" :value="item.id" :label="item.name"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="secret：" prop="secret">
        <el-input class="wd-515" v-model.trim="formData.secret" clearable placeholder="请输入secret" />
      </el-form-item>
      <el-form-item label="备注：" prop="remark">
        <el-input class="wd-515" v-model.trim="formData.remark" clearable placeholder="请输入备注" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="cancelForm">取消</el-button>
        <el-button :disabled="isSubmit1" type="primary" @click="submitForm(formDataRef)">保存</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, watch } from 'vue'
import type { FormInstance, FormRules, TabsPaneContext } from 'element-plus'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { saveAccountSecretApi, deleteAccountSecretApi, getAccountSecretListApi } from '@/api/wecom/account'

const emit = defineEmits<{
  (e: 'update:modelValue', data: boolean): void
}>()

interface Props {
  configId: number
  modelValue: boolean
}

const formDataRef = ref<FormInstance>()
const formDataRules = reactive<FormRules>({
  type: [{ required: true, message: '请选择应用类型', trigger: 'change' }],
  secret: [{ required: true, message: '请输入secret', trigger: 'blur' }],
})

const props = withDefaults(defineProps<Props>(), {
  configId: 0,
  modelValue: false,
})

const list = ref([])
const listStatic = ref([])
const typeList = reactive([
  {
    id: 1,
    name: '客户联系',
  },
  {
    id: 2,
    name: '企微客服',
  },
  {
    id: 3,
    name: '会话存档',
  },
  {
    id: 4,
    name: '通讯录同步',
  },
])
const isSubmit = ref(false)
const isSubmit1 = ref(false)
const isShow = ref(false)

const formData = ref({
  type: '',
  secret: '',
  remark: '',
})

// 提交表单
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  if (isSubmit1.value) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      isSubmit1.value = true
      saveData(
        { configId: props.configId, ...formData.value },
        () => {
          isSubmit1.value = false
        },
        () => {
          isShow.value = false
        }
      )
    } else {
      isSubmit1.value = false
      console.log('error submit!', fields)
    }
  })
}

const cancelForm = () => {
  isShow.value = false
  formDataRef.value.resetFields()
}

const getConfigData = async () => {
  const res: any = await getAccountSecretListApi({
    configId: props.configId,
  })
  if (res?.bizCode === 1 && res.data) {
    const result = res.data
    result.forEach((item) => {
      item.isEdit = false
    })
    list.value = JSON.parse(JSON.stringify(result))
    listStatic.value = JSON.parse(JSON.stringify(result))
  }
}

const handleEdit = (row: any) => {
  const isEdit = list.value.some((item) => item.isEdit)
  if (isEdit) {
    ElMessage.error('您有一条数据正在编辑')
    return
  }
  row.isEdit = true
}

const handleCancel = (row: any) => {
  const { secret, remark } = listStatic.value.find((item) => item.id === row.id)
  row.secret = secret
  row.remark = remark
  row.isEdit = false
}

const handleDelete = (row: any) => {
  ElMessageBox.alert('是否确认删除？', '提示', {
    confirmButtonText: '确定',
    beforeClose: async (action, instance, done) => {
      const id = row.id

      if (action === 'confirm') {
        instance.confirmButtonLoading = true
        const res: any = await deleteAccountSecretApi({
          id,
        })
        if (res?.bizCode === 1) {
          ElMessage.success('删除成功')
          row.isEdit = false
          getConfigData()
          done()
        }
        setTimeout(() => {
          instance.confirmButtonLoading = false
        }, 300)
      } else {
        done()
      }
    },
  }).then((action) => {})
}

const handleSave = (row: any) => {
  if (isSubmit.value) return

  if (row.secret === '') {
    ElMessage.error('secret必填')
    return
  }

  isSubmit.value = true
  saveData(
    { configId: props.configId, id: row.id, remark: row.remark, secret: row.secret, type: row.type },
    () => {
      isSubmit.value = false
    },
    () => {
      row.isEdit = false
    }
  )
}

const saveData = async (data: any, cb, cb2) => {
  const res: any = await saveAccountSecretApi(data)
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
    getConfigData()
    cb2 && cb2()
  }
  cb && cb()
}

const closeDialog = () => {
  emit('update:modelValue', false)
}

const getTypeName = (id: any) => {
  return typeList.find((item) => item.id === id)?.name
}

const handleAdd = () => {
  isShow.value = true
  formData.value = {
    type: '',
    secret: '',
    remark: '',
  }
}

watch(
  () => props.configId,
  (val) => {
    if (val) {
      getConfigData()
    }
  },
  {
    deep: true,
    immediate: true,
  }
)
</script>

<style lang="scss" scoped></style>
