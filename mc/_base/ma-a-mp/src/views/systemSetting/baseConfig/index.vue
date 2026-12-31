<template>
  <el-container>
    <el-main>
      <el-row justify="space-between">
        <el-form :model="searchForm" inline size="large">
          <el-form-item style="margin-right: 10px">
            <el-input v-model="searchForm.name" clearable style="width: 240px" placeholder="请输入关键字" :prefix-icon="Search" @blur="handleSearch"></el-input>
          </el-form-item>
          <el-form-item>
            <el-select v-model="searchForm.type" @change="handleSearch" style="width: 150px">
              <el-option v-for="(item, index) in list" :key="index" :label="item.label" :value="item.value" placeholder="项目类型"></el-option>
            </el-select>
          </el-form-item>
        </el-form>
        <el-button type="primary" link @click="handleMutiSelect">批量操作</el-button>
      </el-row>
      <el-checkbox-group v-model="multipleSelection">
        <el-table :data="tableData.data" stripe border style="width: 100%">
          <el-table-column label="选择" prop="" width="55">
            <template #default="scope">
              <el-checkbox :label="' '" :value="scope.row.projectID" />
            </template>
          </el-table-column>
          <el-table-column label="项目ID" prop="projectID" width="120"></el-table-column>
          <el-table-column label="项目名称" prop="" min-width="150"></el-table-column>
          <el-table-column label="绑定MallID" prop="" min-width="150"></el-table-column>
          <el-table-column label="项目类型" prop="" width="150"></el-table-column>
          <el-table-column label="操作" fixed="right" width="200">
            <template v-slot="scope">
              <el-button type="primary" link @click="handlePreview(scope.row)">查看</el-button>
              <el-button type="primary" link @click="handleConfig(scope.row)">配置</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-checkbox-group>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>

  <el-dialog v-model="showDialog" align-center :title="title" width="600" style="max-width: 90%">
    <el-form ref="formDataRef" :model="formData" :disabled="editType === 1" style="width: 100%" label-width="auto">
      <el-form-item label="营销方式" prop="type">
        <el-checkbox-group v-model="formData.type">
          <el-checkbox label="周期执行" :value="1"></el-checkbox>
          <el-checkbox label="事件触发" :value="2"></el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="营销资源" prop="resourceType">
        <el-checkbox-group v-model="formData.resourceType">
          <el-checkbox label="权益发放" :value="1"></el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="其他" prop="extraType">
        <el-checkbox-group v-model="formData.extraType">
          <el-checkbox label="规则引擎" :value="1"></el-checkbox>
          <el-checkbox label="运营管家" :value="2"></el-checkbox>
          <el-checkbox label="满赠追溯" :value="3"></el-checkbox>
          <el-checkbox label="营销资源补发" :value="4"></el-checkbox>
        </el-checkbox-group>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <template v-if="editType === 1">
          <el-button round type="primary" @click="showDialog = false">关闭</el-button>
        </template>
        <template v-else>
          <el-button round @click="handleCancelDialog">取消</el-button>
          <el-button round type="primary" @click="handleConfirmDialog">确认</el-button>
        </template>
      </div>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
import Pagination from '@/components/Pagination/index.vue'

const formDataRef = ref(null)

const searchForm = reactive({
  name: '',
  type: -1,
})

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 10,
})

const formData = reactive({
  type: [],
  resourceType: [],
  extraType: [],
})

const list = reactive([
  {
    label: '全部',
    value: -1,
  },
  {
    label: '单商场',
    value: 1,
  },
  {
    label: '多商场',
    value: 2,
  },
])

const multipleSelection = ref([])
const editType = ref(-1) // 操作方式 1：查看 2：配置  3：批量操作
const showDialog = ref(false)
const title = computed(() => {
  if (editType.value === 1) {
    return '查看'
  } else if (editType.value === 2) {
    return '配置'
  } else if (editType.value === 3) {
    return '批量操作'
  } else {
    return ''
  }
})

const handleBlur = () => {
  tableData.pageIndex = 1
  getList()
}

const handlePreview = (row) => {
  showDialog.value = true
  editType.value = 1
}

const handleConfig = (row) => {
  showDialog.value = true
  editType.value = 2
}

const getList = async () => {
  // const res: any = await getPlanGroupList({
  //   pageIndex: tableData.pageIndex,
  //   pageSize: tableData.pageSize,
  //   ...searchForm,
  // })
  // if (res?.bizCode === 1) {
  //   tableData.data = res.data?.data || []
  //   tableData.totalCount = res.data?.totalCount || 0
  // } else {
  //   tableData.data = []
  //   tableData.totalCount = 0
  // }
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

const handleMutiSelect = () => {
  if (!multipleSelection.value.length) {
    ElMessage.error('请选择项目')
    return
  }
  editType.value = 3
  showDialog.value = true
}

const handleCancelDialog = () => {
  formDataRef.value?.resetFields()
  showDialog.value = false
}

const handleConfirmDialog = async () => {
  // const res: any = await getPlanGroupList({
  //   ...formData,
  // })
  // if (res?.bizCode === 1) {
  showDialog.value = false
  // }
}
</script>

<style lang="scss" scoped></style>
