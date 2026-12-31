<template>
  <el-container>
    <el-main>
      <el-form :model="searchForm" label-width="auto" size="large">
        <el-row :gutter="24">
          <el-col :span="6">
            <el-form-item label="权益code">
              <el-input v-model="searchForm.benefitCode" clearable style="width: 100%"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="权益名称">
              <el-input v-model="searchForm.benefitName" clearable style="width: 100%"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="适用项目">
              <el-select v-model="searchForm.supportProjectIds" placeholder="请选择适用项目" clearable collapse-tags style="width: 100%" filterable multiple>
                <el-option v-for="(item, index) in optionsSupportProjectIds" :key="index" :label="item.label" :value="item.value"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="状态">
              <el-select v-model="searchForm.status" placeholder="请选择" :empty-values="[null, undefined]" style="width: 100%">
                <el-option v-for="(item, index) in optionsData" :key="index" :label="item.label" :value="item.value"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label=" ">
          <el-button round plain size="default" type="primary" @click="handleSearch">查询</el-button>
        </el-form-item>
      </el-form>

      <el-row justify="space-between" style="margin-bottom: 10px">
        <el-button type="primary" plain @click="handleAdd">新增</el-button>
        <el-button type="primary" link @click="handleUploadEventConfig">导入JSON</el-button>
      </el-row>

      <div class="page-table">
        <el-table :data="tableData.data" v-loading="tableData.isLoading" border stripe style="width: 100%">
          <el-table-column prop="id" label="ID" width="120" />
          <el-table-column prop="benefitCode" label="权益Code" min-width="150" />
          <el-table-column prop="benefitName" label="权益名称" min-width="150" />
          <el-table-column prop="group" label="权益分组" min-width="150" />
          <el-table-column prop="" label="适用项目" min-width="150" show-overflow-tooltip>
            <template #default="scope">
              {{ getSupportTypeName(scope.row.supportType) }}
            </template>
          </el-table-column>
          <el-table-column prop="" label="发放类型" min-width="230" show-overflow-tooltip>
            <template #default="scope">
              {{ getSendTypeName(scope.row.marketingTypes) }}
            </template>
          </el-table-column>
          <el-table-column prop="updator" label="更新人" width="180" />
          <el-table-column prop="" label="状态" width="120">
            <template #default="scope">
              <el-text v-if="scope.row.bizStatus === 1" type="success">已启用</el-text>
              <el-text v-if="scope.row.bizStatus === 2" type="danger">已禁用</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="" label="操作" fixed="right" width="250">
            <template #default="scope">
              <el-button type="primary" link @click="handleEdit(scope.row)">编辑</el-button>
              <el-button type="primary" v-if="scope.row.bizStatus === 2" link @click="handleChangeStatus(scope.row)">启用</el-button>
              <el-button type="primary" v-if="scope.row.bizStatus === 1" link @click="handleChangeStatus(scope.row)">禁用</el-button>
              <el-button type="primary" v-if="scope.row.bizStatus === 2" link @click="handleDelete(scope.row)">删除</el-button>
              <el-button type="primary" link @click="handleCopy(scope.row)">复制</el-button>
            </template>
          </el-table-column>
        </el-table>
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </el-main>
  </el-container>

  <!-- 此处为组件代码，编辑和预览 -->
  <data-array-input-dialog
    ref="dataArrayInputDialogRef"
    title="第三方权益编辑"
    @confirm="handleDataArrayInputConfirm"
    @cancel="handleDataArrayInputCancel"
  ></data-array-input-dialog>

  <!--导入JSON-->
  <el-dialog title="导入JSON" v-model="showUploadAlert" :close-on-click-modal="false" width="700" top="0" style="max-width: 90%">
    <el-form-item label="">
      <el-input type="textarea" v-model="copyEventConfigData" maxlength="-1" rows="25" style="width: 100%"></el-input>
    </el-form-item>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="showUploadAlert = false">取 消</el-button>
        <el-button round type="primary" @click="uploadEventConfigData" :disabled="isSubmit">确 定</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import useClipboard from 'vue-clipboard3'
import { ref, reactive, onMounted, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import DataArrayInputDialog from './components/DataArrayInputDialog.vue'

const optionsSupportProjectIds = ref([])
const dataArrayInputDialogRef = ref(null)
const { toClipboard } = useClipboard()

const searchForm = reactive<any>({
  benefitName: '',
  benefitCode: '',
  supportProjectIds: [],
  status: '',
})

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 10,
  isLoading: false,
})

const optionsData = reactive([
  {
    label: '全部',
    value: '',
  },
  {
    label: '已启用',
    value: 1,
  },
  {
    label: '已禁用',
    value: 2,
  },
])

const optionsSupportType = ref([
  {
    label: '全部项目',
    value: 0,
  },
  {
    label: '部分项目',
    value: 1,
  },
  {
    label: '排除部分项目',
    value: 2,
  },
])

const optionsMarketingTypes = reactive([
  { label: '主动营销', value: 1 },
  { label: '周期营销', value: 3 },
  { label: '事件营销', value: 2 },
])

const showUploadAlert = ref(false)
const copyEventConfigData = ref('')
const isSubmit = ref(false)

watch(
  () => copyEventConfigData.value,
  (newValue) => {
    if (newValue && newValue.trim()) {
      try {
        const parsed = JSON.parse(newValue)
        const formatted = JSON.stringify(parsed, null, 2)
        if (formatted !== newValue) {
          copyEventConfigData.value = formatted
        }
      } catch (e) {}
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await getBenefitList({
      ...searchForm,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
    })
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  tableData.isLoading = false
}

const toggleStatus = async (id, bizStatus) => {
  const res: any = await updateStatus({
    id,
    status: bizStatus === 1 ? 2 : 1,
  })
  if (res.bizCode === 1) {
    if (bizStatus === 2) {
      ElMessage.success('启用成功')
    } else {
      ElMessage.success('禁用成功')
    }
    getList()
  }
}

const deleteData = async (id: any) => {
  const res: any = await deleteBenefit({
    id,
  })
  if (res.bizCode === 1) {
    ElMessage.success('删除成功')
    getList()
  } else {
    const errMsg = res?.e || res?.msg
    errMsg && ElMessage.error(errMsg)
  }
}

// 处理数据数组输入框确认
const handleDataArrayInputConfirm = async (data: any) => {
  const res: any = await saveBenefit({ ...data })
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
    dataArrayInputDialogRef.value?.submitEnd(true)
    getList()
  } else {
    const errMsg = res?.e || res?.msg
    errMsg && ElMessage.error(errMsg)
    dataArrayInputDialogRef.value?.submitEnd(false)
  }
}

// 处理数据数组输入框取消
const handleDataArrayInputCancel = () => {}

const handleEdit = (row?: any) => {
  getEditData(row.id, (data: any) => {
    // 编辑数据
    const editData = {
      id: data.id,
      benefitCode: data.benefitCode,
      benefitName: data.benefitName,
      customParams: data.customParams,
      requestHeader: data.requestHeader,
      requestMap: data.requestMap,
      requestType: data.requestType,
      supportProjectIds: data.supportProjectIds,
      supportType: data.supportType,
      marketingTypes: data.marketingTypes || [],
      url: data.url,
      group: data.group,
    }
    dataArrayInputDialogRef.value?.init({
      formData: editData,
    })
  })
}

const handleCopy = (row) => {
  getEditData(row.id, async (data: any) => {
    // 编辑数据
    const copyData = {
      id: 0,
      benefitCode: data.benefitCode,
      benefitName: data.benefitName,
      customParams: data.customParams,
      requestHeader: data.requestHeader,
      requestMap: data.requestMap,
      requestType: data.requestType,
      supportProjectIds: data.supportProjectIds,
      supportType: data.supportType,
      marketingTypes: data.marketingTypes || [],
      url: data.url,
      group: data.group,
    }
    try {
      await toClipboard(JSON.stringify(copyData))
      ElMessage.success('已复制到剪贴板')
    } catch (e: any) {
      ElMessage.warning('您的浏览器不支持复制：', e)
    }
  })
}

const handleAdd = () => {
  dataArrayInputDialogRef.value?.init()
}

const handleChangeStatus = (row?: any) => {
  if (row.bizStatus === 1) {
    ElMessageBox.confirm('禁用后将会影响正在执行的营销计划该权益的发放，请确认是否继续？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
      type: 'warning',
    }).then(() => {
      toggleStatus(row.id, row.bizStatus)
    })
  } else {
    toggleStatus(row.id, row.bizStatus)
  }
}

const handleDelete = (row?: any) => {
  ElMessageBox.confirm(`确认删除第三方权益 ${row?.benefitName}`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
    type: 'warning',
  }).then(() => {
    deleteData(row.id)
  })
}

const handleSearch = () => {
  tableData.pageIndex = 1
  getList()
}

const getProjectData = async () => {
  const res: any = await getProjectList()
  if (res.bizCode === 1 && res.data) {
    const result = res.data || []
    optionsSupportProjectIds.value = result.map((item: any) => {
      return {
        label: item.name,
        value: item.projectID,
      }
    })
  }
}

const getEditData = async (id, callback) => {
  const res: any = await getBenefit({
    id,
  })
  if (res?.bizCode === 1 && res.data) {
    callback && callback(res.data)
  } else {
    const errMsg = res?.e || res?.msg
    errMsg && ElMessage.error(errMsg)
  }
}

const getSupportTypeName = (value: any) => {
  const result = optionsSupportType.value.find((item) => item.value === value)?.label || ''
  return result
}

const getSendTypeName = (value: any) => {
  return optionsMarketingTypes
    .filter((item) => value?.includes(item.value))
    .map((item) => item.label)
    .join('、')
}

const handleUploadEventConfig = () => {
  showUploadAlert.value = true
  copyEventConfigData.value = ''
}

const uploadEventConfigData = async () => {
  if (copyEventConfigData.value === '') {
    ElMessage.error('导入数据不能为空')
    return
  }
  showUploadAlert.value = false
  try {
    const data = JSON.parse(copyEventConfigData.value)
    const editData = {
      id: data.id,
      benefitCode: data.benefitCode,
      benefitName: data.benefitName,
      customParams: data.customParams,
      requestHeader: data.requestHeader,
      requestMap: data.requestMap,
      requestType: data.requestType,
      supportProjectIds: data.supportProjectIds,
      supportType: data.supportType,
      url: data.url,
      group: data.group,
    }
    dataArrayInputDialogRef.value?.init({
      formData: editData,
    })
  } catch (e) {
    ElMessage.error('导入JSON数据格式错误')
  }
}

onMounted(() => {
  getList()
  getProjectData()
})
</script>
<style lang="scss" scoped></style>
