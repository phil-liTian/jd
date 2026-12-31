<template>
  <el-container>
    <el-main>
      <el-row justify="space-between">
        <el-button type="primary" plain @click="edit('')" style="margin-bottom: 10px">新增</el-button>
      </el-row>

      <div class="page-table">
        <el-table :data="tableData.data" v-loading="tableData.isLoading" border stripe style="width: 100%">
          <el-table-column prop="id" label="id">
            <template #default="scope">
              <el-button type="primary" link @click="edit(scope.row.id)">{{ scope.row.id }}</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="supportType" label="适用项目类型">
            <template #default="scope">
              <span v-if="scope.row.supportType === 0">全部项目</span>
              <span v-if="scope.row.supportType === 1">指定项目</span>
            </template>
          </el-table-column>
          <el-table-column label="适用项目">
            <template #default="scope">
              <span v-if="scope.row.supportType === 1 && scope.row.supportProjectIds.length">
                {{ scope.row.supportProjectIds?.join('、') }}
              </span>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right" width="260">
            <template #default="scope">
              <el-button type="primary" link @click="edit2(scope.row)">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </el-main>
  </el-container>

  <!-- 基本信息 -->
  <el-dialog v-model="showModel" title="基本信息" width="700" :before-close="hanldeCloseModel" style="max-width: 90%">
    <div style="max-height: 500px; overflow: auto">
      <el-form ref="ruleformDataRef" :model="formData" :rules="rulesformData" label-width="auto">
        <el-form-item label="适用项目：" prop="supportType">
          <SelectProject v-model:supportType="formData.supportType" v-model:supportProjectIds="formData.supportProjectIds" @change="handleProjectChange" />
        </el-form-item>
      </el-form>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="showModel = false">取消</el-button>
        <el-button round type="primary" @click="handleConfirmConfig"> 保存 </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import SelectProject from '@/components/SelectProject/index.vue'
import _ from 'lodash'
import { useRoute } from 'vue-router'
const route = useRoute()
const router = useRouter()
const projectID = ref(Number(route.query.projectID) || 0)

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 50,
  isLoading: false,
})

const formData = ref({})
const showModel = ref(false)
const ruleformDataRef = ref(null)
const eventList = ref([])

const rulesformData = reactive<FormRules<RuleForm>>({
  supportProjectIds: [
    {
      type: 'array',
      required: true,
      message: '请选择项目',
      trigger: ['blur', 'change'],
      validator: (rule, value, callback) => {
        if (formData.value.supportType === 1 && !value?.length) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
})

const resetForm = (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  formEl.resetFields()
  callback && callback()
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      callback && callback()
    } else {
      console.log('error submit!', fields)
    }
  })
}

//列表
const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await getUserPropList({})
    if (res?.bizCode === 1) {
      tableData.data = res.data || []
    }
  } catch (e) {}
  tableData.isLoading = false
}

const edit = (id: string) => {
  router.push({
    name: 'userPropConfigEdit',
    query: {
      projectID: projectID.value,
      id,
    },
  })
}

const edit2 = async (row) => {
  console.log('row:', row)
  if (!row.id) return

  const res: any = await getUserPropConfig({
    id: row.id,
  })

  if (res.bizCode === 1 && res.data) {
    showModel.value = true
    formData.value = res.data
    getTypeList()
  }
}

const getTypeList = async () => {
  const res: any = await getEventTypeList()
  if (res.bizCode === 1 && res.data) {
    eventList.value = res.data.map((item) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
  }
}

const handleConfirmConfig = () => {
  submitForm(ruleformDataRef.value, async () => {
    const res: any = await saveUserPropDict({ ...formData.value })
    if (res.bizCode === 1) {
      showModel.value = false
      ElMessage.success('保存成功！')
      getList()
    } else {
      ElMessage.error(res?.msg || '保存失败！')
    }
  })
}

const hanldeCloseModel = (done: () => void) => {
  resetForm(ruleformDataRef.value)
  done()
}

// 项目选择变化处理
const handleProjectChange = (e: any) => {
  setTimeout(() => {
    ruleformDataRef.value?.clearValidate(['supportProjectIds', 'supportType'])
  }, 50)
}

onMounted(() => {
  getList()
})
</script>

<style lang="scss" scoped>
</style>
