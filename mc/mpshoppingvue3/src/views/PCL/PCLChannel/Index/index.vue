<template>
  <el-card  >
    <h3>渠道管理</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="渠道名称" prop="Name">
            <el-input v-model="formData.Name" placeholder="请输入渠道名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="创建时间" prop="CreateTime">
            <el-date-picker
              v-model="dateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button v-if="!isGroup " type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%">
          <el-table-column prop="ID" label="序号" width="80" align="center" />
          <el-table-column prop="Name" label="渠道名称" min-width="150" align="center" show-overflow-tooltip />
          <el-table-column prop="CreateTime" label="创建时间" width="180" align="center" />
          <el-table-column label="运费模板" min-width="150" align="center">
            <template #default="{ row }">
              <el-link type="primary" :underline="false" @click="handleViewDeliver(row)">
                {{ row.DeliverTemplateName }}
              </el-link>
            </template>
          </el-table-column>
          <el-table-column prop="Comment" label="备注" min-width="200" align="center" show-overflow-tooltip />
          <el-table-column label="操作" width="200" align="center" fixed="right">
            <template #default="scope">
              <el-space wrap>
                <el-button icon="Edit" plain type="primary" size="small" @click="handleEdit(scope.row)">
                  编辑
                </el-button>
                <el-button
                  v-if="scope.row.SourceType === 6 || scope.row.SourceType === 12"
                  plain
                  type="primary"
                  size="small"
                  @click="handleViewBalance(scope.row)"
                >
                  资金池余额
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination
          v-model:page="tableData.pageIndex"
          v-model:limit="tableData.pageSize"
          :total="tableData.totalCount"
          @pagination="doPagination"
        />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 新增/编辑弹窗 -->
  <AddChannel
    v-if="showAddDialog"
    v-model:show="showAddDialog"
    @success="getList"
  />
  <UpdateChannel
    ref="updateChannelRef"
    @success="getList"
  />

  <!-- 资金池余额弹窗 -->
  <SettlementList
    v-if="showSettlementDialog"
    v-model:show="showSettlementDialog"
    :channel-id="currentChannelId"
  />
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft, Plus, Edit, Refresh } from '@element-plus/icons-vue'
import { useRoute } from 'vue-router'
import store from '@/store'
import checkPermission from '@/utils/permission'
import {
  getChannelList,
  getGroupChannelList,
  getVopAccountBalance
} from '../api'
import type { ProductChannelModel } from '../etypes'
import AddChannel from '../components/AddChannel.vue'
import UpdateChannel from '../components/UpdateChannel.vue'
import SettlementList from '../components/SettlementList.vue'
import { ProductSource3TP } from '../etypes'

const route = useRoute()
const formRef = ref()
const router = useRouter()
// 是否为集团模式
const isGroup = computed(() => !!store.getters.groupId)

// 搜索表单
const formData = reactive({
  Name: '',
  CreatedOn_Start: '',
  CreatedOn_End: '',
  GroupID: store.getters.groupId || 0
})

// 日期范围
const dateRange = ref<[string, string] | null>(null)

// 表格数据
const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 20,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})

// 弹窗控制
const showAddDialog = ref(false)
const showUpdateDialog = ref(false)
const showSettlementDialog = ref(false)
const currentChannelId = ref(0)
const updateChannelRef = ref()

// 权限检查
// const hasEditPermission = computed(() => checkPermission('PCL_ChannelEdit'))

// 获取列表数据
const getList = async () => {
  tableData.value.listLoading = true
  try {
    formData.CreatedOn_Start = dateRange.value?.[0] || ''
    formData.CreatedOn_End = dateRange.value?.[1] || ''
    formData.GroupID = store.getters.groupId || 0

    const searchParams = {
      ...formData,
      PageIndex: tableData.value.pageIndex,
      PageSize: tableData.value.pageSize
    }

    const res:any = isGroup.value
      ? await getGroupChannelList(searchParams)
      : await getChannelList(searchParams)

    if (res.Code === 1) {
      tableData.value.data = res.Data?.ProductChannels || []
      tableData.value.totalCount = res.Data?.ProductChannelCount || 0
      tableData.value.totalPage = Math.ceil(tableData.value.totalCount / tableData.value.pageSize)
    } else {
      ElMessage.error(res.Message || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 查询
const handleSearch = () => {
  tableData.value.pageIndex = 1
  tableData.value.pageSize = 20
  getList()
}

// 重置
const handleReset = () => {
  formRef.value.resetFields()
  dateRange.value = null
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 新增
const handleAdd = () => {
  
  showAddDialog.value = true
}

// 编辑
const handleEdit = async (row: ProductChannelModel) => {
  // if (!hasEditPermission.value) {
  //   ElMessage.warning('您没有编辑权限')
  //   return
  // }
  // 调用组件的 open 方法
  updateChannelRef.value?.open(row.ID)
}

// 查看运费模板
const handleViewDeliver = (row: ProductChannelModel) => {
  // const url = isGroup.value
  //   ? `/PCL/DeliverTemplate/UpdateForGroup?id=${row.DeliverTemplateID}&mgroupId=${store.getters.groupId}`
  //   : `/PCL/DeliverTemplate/Update?id=${row.DeliverTemplateID}`
  // window.open(url, '_blank')
  router.push({
    name: 'DeliverTemplate-Update',
    query: { id: row.DeliverTemplateID, mgroupID: store.getters.group,ispcl:1}
  })
}

// 查看资金池余额
const handleViewBalance = async (row: ProductChannelModel) => {
  if (row.SourceType === ProductSource3TP.JDVOP || row.SourceType === ProductSource3TP.ChengQuan) {
    try {
      const res:any = await getVopAccountBalance(row.SourceType)
      if (res.Code === 1) {
        // 使用Elmessagebox 弹框提示
        ElMessageBox.confirm(`当前账户余额：${res.Data}元`, '余额', {
          confirmButtonText: '确定',
          showClose: true,
          type: 'warning',
          showCancelButton: false,
          showConfirmButton:true,
        })
        // ElMessage.success(`当前账户余额：${res.Data}元`)
      } else {
        ElMessage.error(res.Message || '获取余额失败')
      }
    } catch (error) {
      ElMessage.error('获取余额失败')
    }
  } else if (row.SourceType === ProductSource3TP.Fulu) {
    currentChannelId.value = row.ID
    showSettlementDialog.value = true
  }
}

// 分页
const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getList()
}

// 初始化加载
getList()
</script>

<style scoped lang="scss"></style>